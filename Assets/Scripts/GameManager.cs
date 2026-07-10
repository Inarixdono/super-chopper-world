using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public string[] levelScenes = { "Level1", "Level2", "Level3" };
    public string mainMenuScene = "MainMenu";
    public int startingLives = 3;
    public float defaultTimeLimit = 90f;
    public float[] levelTimeLimits = { 75f, 90f, 90f };
    public AudioClip normalMusic;
    public AudioClip bossMusic;
    public string bossScene = "Level3";


    public int CurrentLives { get; private set; }
    public float CurrentTime { get; private set; }

    private int currentLevelIndex;
    private bool isPlaying;
    private bool sequenceRunning;
    private HudUI hud;
    private AudioSource musicSource;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        CurrentLives = startingLives;

        var hudGo = new GameObject("HUD");
        hudGo.transform.SetParent(transform);
        hud = hudGo.AddComponent<HudUI>();

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = 0.5f;

    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        HandleSceneChange(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HandleSceneChange(scene.name);
    }

    private void HandleSceneChange(string sceneName)
    {
        Time.timeScale = 1f;
        sequenceRunning = false;
        UpdateMusic(sceneName);


        int index = Array.IndexOf(levelScenes, sceneName);
        if (index >= 0)
        {
            currentLevelIndex = index;
            CurrentTime = GetTimeLimit(index);
            isPlaying = true;
            hud.ShowGameplay();
            hud.SetLives(CurrentLives);
            hud.SetTime(CurrentTime);
            hud.HideMessage();
        }
        else
        {
            isPlaying = false;
            hud.HideGameplay();
            hud.HideMessage();
        }
    }

    private void UpdateMusic(string sceneName)
    {
        if (musicSource == null)
        {
            return;
        }

        AudioClip target = sceneName == bossScene ? bossMusic : normalMusic;
        if (target == null)
        {
            musicSource.Stop();
            return;
        }

        if (musicSource.clip == target && musicSource.isPlaying)
        {
            return;
        }

        musicSource.clip = target;
        musicSource.Play();
    }


    private float GetTimeLimit(int index)
    {
        if (levelTimeLimits != null && index < levelTimeLimits.Length)
        {
            return levelTimeLimits[index];
        }

        return defaultTimeLimit;
    }

    private void Update()
    {
        if (!isPlaying)
        {
            return;
        }

        CurrentTime -= Time.deltaTime;
        if (CurrentTime <= 0f)
        {
            CurrentTime = 0f;
            hud.SetTime(CurrentTime);
            isPlaying = false;
            PlayerDied();
            return;
        }

        hud.SetTime(CurrentTime);
    }

    public void StartGame()
    {
        CurrentLives = startingLives;
        currentLevelIndex = 0;
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelScenes[0]);
    }

    public void PlayerDied()
    {
        if (sequenceRunning)
        {
            return;
        }

        isPlaying = false;
        sequenceRunning = true;
        NotifyPlayerDeath();
        CurrentLives--;
        hud.SetLives(Mathf.Max(CurrentLives, 0));

        if (CurrentLives > 0)
        {
            StartCoroutine(DeathSequence());
        }
        else
        {
            StartCoroutine(GameOverSequence());
        }
    }

    private void NotifyPlayerDeath()
    {
        var playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            var controller = playerObject.GetComponent<PlayerController>();
            if (controller != null)
            {
                controller.SetDead();
            }
        }
    }


    public void LevelComplete()
    {
        if (sequenceRunning)
        {
            return;
        }

        isPlaying = false;
        sequenceRunning = true;

        if (currentLevelIndex + 1 >= levelScenes.Length)
        {
            StartCoroutine(GameCompleteSequence());
        }
        else
        {
            StartCoroutine(LevelCompleteSequence());
        }
    }

    private IEnumerator DeathSequence()
    {
        Time.timeScale = 0f;
        hud.ShowMessage("HAS MUERTO", new Color(0.9f, 0.3f, 0.3f));
        yield return new WaitForSecondsRealtime(1.5f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelScenes[currentLevelIndex]);
    }

    private IEnumerator GameOverSequence()
    {
        Time.timeScale = 0f;
        hud.ShowMessage("GAME OVER", new Color(0.9f, 0.2f, 0.2f));
        yield return new WaitForSecondsRealtime(2.5f);
        Time.timeScale = 1f;
        CurrentLives = startingLives;
        SceneManager.LoadScene(mainMenuScene);
    }

    private IEnumerator LevelCompleteSequence()
    {
        Time.timeScale = 0f;
        hud.ShowMessage("NIVEL COMPLETADO", new Color(0.4f, 0.85f, 0.4f));
        yield return new WaitForSecondsRealtime(1.5f);
        Time.timeScale = 1f;
        currentLevelIndex++;
        SceneManager.LoadScene(levelScenes[currentLevelIndex]);
    }

    private IEnumerator GameCompleteSequence()
    {
        hud.ShowLabel("GANASTE", new Color(1f, 0.85f, 0.2f));
        yield return new WaitForSeconds(4f);
        CurrentLives = startingLives;
        SceneManager.LoadScene(mainMenuScene);
    }
}
