using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    enum State { Idle, Running }

    [Header(" Settings ")]
    [SerializeField] private float searchRadius;
    [SerializeField] private float moveSpeed;
    private State state;
    private Transform targetRunner;

    [SerializeField] private LayerMask runnerMask;
    [SerializeField] private float retargetEvery = 0.25f;
    [SerializeField] private float killDistance = 0.5f;

    private float retargetTimer;

    [Header(" Events ")]
    public static Action onRunnerDied;

    void Update()
    {
        retargetTimer -= Time.deltaTime;
        if (targetRunner == null || !targetRunner.gameObject.activeInHierarchy || retargetTimer <= 0f)
        {
            SearchForTarget();
            retargetTimer = retargetEvery;
        }

        ManageState();
    }

    private void ManageState()
    {
        switch (state)
        {
            case State.Idle:
                SearchForTarget();
                break;
            case State.Running:
                RunTowardsTarget();
                break;
        }
    }

    private void SearchForTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, searchRadius, runnerMask);

        Runner best = null;
        float bestDistSq = float.MaxValue;

        foreach (var hit in hits)
        {
            if (!hit.TryGetComponent(out Runner r)) continue;
            if (r.IsDead) continue;
            if (r.IsTarget()) continue;

            float dSq = (r.transform.position - transform.position).sqrMagnitude;
            if (dSq < bestDistSq)
            {
                bestDistSq = dSq;
                best = r;
            }
        }

        if (best != null)
        {
            best.SetTarget();
            targetRunner = best.transform;
            StartRunningTowardsTarget();
        }
        else if (state != State.Running)
        {
            state = State.Idle;
        }
    }

    private void StartRunningTowardsTarget()
    {
        state = State.Running;
        GetComponent<Animator>().Play("Run");
    }

    private void RunTowardsTarget()
    {
        if (targetRunner == null || !targetRunner.gameObject.activeInHierarchy)
        {
            state = State.Idle;
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetRunner.position,
            moveSpeed * Time.deltaTime);

        if ((targetRunner.position - transform.position).sqrMagnitude < killDistance * killDistance)
        {
            onRunnerDied?.Invoke();

            Destroy(targetRunner.gameObject);
            Destroy(gameObject);
        }
    }
}
