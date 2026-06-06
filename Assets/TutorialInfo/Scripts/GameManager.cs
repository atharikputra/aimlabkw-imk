using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject inGameUIPanel;
    public GameObject countdownPanel; // TARIK OBJEK 'CountdownPanel' KE SINI
    public GameObject endgameUIPanel;

    [Header("In-Game UI Elements")]
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI scoreboardText; // Ini objek 'Scoreboard' murni angka skor
    public TextMeshProUGUI countdownTextPlaceholder; // TARIK 'CountdownTextPlaceholder' KE SINI

    [Header("Endgame UI Elements")]
    public TextMeshProUGUI endgameScoreText; // Ini objek 'Score Placeholder' kamu

    [Header("Settings Elements")]
    public TMP_InputField sensitivityInput; 
    public TMP_Dropdown soundDropdown;       

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip popSound;

    [Header("References")]
    public MouseLook mouseLookScript;
    public TargetSpawner targetSpawnerScript; 
    public float gameDuration = 30f;

    private int score = 0;
    private float timeRemaining;
    private bool isGamePlaying = false;
    private bool useSound = true;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        if (mouseLookScript != null && sensitivityInput != null)
        {
            sensitivityInput.text = mouseLookScript.valorantSensitivity.ToString("F2");
        }

        // Matikan total fungsional saat pertama kali play di menu utama
        SetGameplayScripts(false, false);
        if (targetSpawnerScript != null) targetSpawnerScript.enabled = false;

        if (countdownPanel != null) countdownPanel.SetActive(false);

        ShowPanel(mainMenuPanel);
        Time.timeScale = 0f; 
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (isGamePlaying)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.unscaledDeltaTime;
                if (timeText != null) timeText.text = Mathf.CeilToInt(timeRemaining).ToString();
            }
            else
            {
                EndGame();
            }
        }
    }

    public void OpenSettings() => ShowPanel(settingsPanel);
    public void CloseSettingsToMenu() => ShowPanel(mainMenuPanel);

    private void ShowPanel(GameObject panelToChange)
    {
        if(mainMenuPanel != null) mainMenuPanel.SetActive(panelToChange == mainMenuPanel);
        if(settingsPanel != null) settingsPanel.SetActive(panelToChange == settingsPanel);
        if(inGameUIPanel != null) inGameUIPanel.SetActive(panelToChange == inGameUIPanel);
        if(endgameUIPanel != null) endgameUIPanel.SetActive(panelToChange == endgameUIPanel);
    }

    // --- ALUR PRE-MATCH REVOLUSI LU ---
    public void TriggerStartGame()
    {
        Time.timeScale = 1f; 
        ApplySettings();

        // 1. Masuk ke In-Game UI, Main Menu ilang
        ShowPanel(inGameUIPanel);

        // 2. Kunci kursor, dan aktifkan nengok kamera SEJAK COUNTDOWN MULAI
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // PARAMETER: (MouseLook Aktif = True, PlayerShoot Aktif = False) -> Bisa gerak tapi gabisa nembak!
        SetGameplayScripts(true, false); 

        // 3. Munculkan panel hitung mundurnya
        if (countdownPanel != null) countdownPanel.SetActive(true);

        StartCoroutine(PreMatchCountdownRoutine());
    }

    IEnumerator PreMatchCountdownRoutine()
    {
        if (timeText != null) timeText.gameObject.SetActive(false);
        if (scoreboardText != null) scoreboardText.text = "0"; 

        // Proses Hitung Mundur 3, 2, 1 di dalam panel placeholder
        for (int i = 3; i > 0; i--)
        {
            if (countdownTextPlaceholder != null) countdownTextPlaceholder.text = i.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }

        // COUNTDOWN SELESAI -> MASUK MATCH SEBENARNYA
        if (countdownPanel != null) countdownPanel.SetActive(false); // Hilangkan panel countdown
        if (timeText != null) timeText.gameObject.SetActive(true);
        
        StartRealMatch();
    }

    private void StartRealMatch()
    {
        score = 0;
        timeRemaining = gameDuration;
        isGamePlaying = true;

        if (scoreboardText != null) scoreboardText.text = score.ToString();

        // 1. Izinkan pemain menembak sekarang!
        SetGameplayScripts(true, true); 

        // 2. Bola-bola target baru diizinkan keluar melayang
        if (targetSpawnerScript != null)
        {
            targetSpawnerScript.enabled = true;
            targetSpawnerScript.StartSpawning(); 
        }
    }

    // Fungsi pembantu biar kodenya rapi untuk nyalain/matiin script menengok & menembak
    private void SetGameplayScripts(bool lookStatus, bool shootStatus)
    {
        if (mouseLookScript != null) mouseLookScript.enabled = lookStatus;
        
        if (mouseLookScript != null)
        {
            PlayerShoot shootScript = mouseLookScript.GetComponent<PlayerShoot>();
            if (shootScript != null) shootScript.enabled = shootStatus;
        }
    }

    public void RegisterShot(bool isHit)
    {
        if (!isGamePlaying) return;

        if (isHit)
        {
            score += 100;
            PlayPopSound();
        }

        UpdateGameplayUI();
    }

    void UpdateGameplayUI()
    {
        if (scoreboardText != null) scoreboardText.text = score.ToString();
    }

    public void EndGame()
    {
        isGamePlaying = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Target[] activeTargets = FindObjectsByType<Target>(FindObjectsSortMode.None);
        foreach (Target t in activeTargets) Destroy(t.gameObject);

        if (targetSpawnerScript != null) targetSpawnerScript.enabled = false;
        SetGameplayScripts(false, false);

        if (endgameScoreText != null) endgameScoreText.text = score.ToString();

        ShowPanel(endgameUIPanel);
    }

    public void ApplySettings()
    {
        if (sensitivityInput != null && mouseLookScript != null)
        {
            if (float.TryParse(sensitivityInput.text, out float newSens))
            {
                mouseLookScript.valorantSensitivity = newSens;
            }
        }

        if (soundDropdown != null)
        {
            useSound = (soundDropdown.value == 0);
        }
    }

    public void PlayPopSound()
    {
        if (useSound && audioSource != null && popSound != null)
        {
            audioSource.PlayOneShot(popSound);
        }
    }
}   