using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundsManager : MonoBehaviour
{
    // Start is called before the first frame update

    [Header(" Sounds ")]
    [SerializeField] private AudioSource buttonSound;
    [SerializeField] private AudioSource doorHitSound;
    [SerializeField] private AudioSource levelCompleteSound;
    [SerializeField] private AudioSource gameoverSound;
    [SerializeField] private AudioSource runnerDieSound;
    [SerializeField] private AudioSource coinSound;

    void Start()
    {
        PlayerDetection.onDoorsHit += PlayDoorHitSound;

        PlayerDetection.coinHit += PlayCoinSound;

        GameManager.onGameStateChanged += GameStateChangedCalBack;

        Enemy.onRunnerDied += PlayRunnerDieSound;
    }

    private void OnDestroy()
    {
        PlayerDetection.onDoorsHit -= PlayDoorHitSound;

        PlayerDetection.coinHit -= PlayCoinSound;

        GameManager.onGameStateChanged -= GameStateChangedCalBack;

        Enemy.onRunnerDied -= PlayRunnerDieSound;
    }


    // Update is called once per frame
    void Update()
    {

    }

    private void PlayRunnerDieSound()
    {
        runnerDieSound.Play();
    }

    private void GameStateChangedCalBack(GameManager.GameState gameState)
    {
        if (gameState == GameManager.GameState.LevelComplete)
        {
            levelCompleteSound.Play();
        }
        else if (gameState == GameManager.GameState.GameOver)
        {
            gameoverSound.Play();
        }
    }


    private void PlayDoorHitSound()
    {
        doorHitSound.Play();
    }

    private void PlayCoinSound()
    {
        coinSound.Play();
    }

    public void DisableSounds()
    {
        buttonSound.volume = 0;
        doorHitSound.volume = 0;
        levelCompleteSound.volume = 0;
        gameoverSound.volume = 0;
        runnerDieSound.volume = 0;
        coinSound.volume = 0;
    }

    public void EnableSounds()
    {
        buttonSound.volume = 1;
        doorHitSound.volume = 1;
        levelCompleteSound.volume = 1;
        gameoverSound.volume = 1;
        runnerDieSound.volume = 1;
        coinSound.volume = 1;
    }
}
