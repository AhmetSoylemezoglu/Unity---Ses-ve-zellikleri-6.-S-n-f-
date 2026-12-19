using System.Collections;
using UnityEngine;
using TMPro;

public class LightningActivity : MonoBehaviour
{
    [Header("Ekranlar")]
    public GameObject bg_end;
    [Header("Sahne UI Referansları")]
    public GameObject bg_normal;
    public GameObject bg_thunder;
    public GameObject bg_soundFound;
    public TextMeshProUGUI kronometreText;

    [Header("Soru Kutusu Referansları")]
    public GameObject questionBox;
    public GameObject posImg;
    public GameObject negativeImg;
    public TextMeshProUGUI soruText;
    public TMP_Dropdown cevapDropdown;

    [Header("1. Aşama Ayarları (1 KM)")]
    public float thunder1Delay = 2f;
    public float thunder1SoundDelay = 3f;
    private int phase1Answer = 1;

    [Header("2. Aşama Ayarları (2 KM)")]
    public float thunder2Delay = 2.5f;
    public float thunder2SoundDelay = 6f;
    private int phase2Answer = 2;

    [Header("Genel Ayarlar")]
    public float lightningVisibleDuration = 1.2f;

    private float currentTimer = 0f;
    private bool isTimerRunning = false;
    private int currentExpectedAnswer = 0;
    private int currentPhase = 0;

    void Start() { }

    public void TriggerActivity()
    {
        ResetScreens();
        questionBox.SetActive(false);
        UpdateTimerUI(0f);
        StartPhase1();
    }

    void Update()
    {
        if (isTimerRunning)
        {
            currentTimer += Time.deltaTime;
            UpdateTimerUI(currentTimer);
        }
    }

    public void StartPhase1()
    {
        currentPhase = 1;
        StartCoroutine(LightningSequence(thunder1Delay, thunder1SoundDelay, phase1Answer));
    }

    public void StartPhase2()
    {
        currentPhase = 2;
        StartCoroutine(LightningSequence(thunder2Delay, thunder2SoundDelay, phase2Answer));
    }

    private IEnumerator LightningSequence(float initialDelay, float soundDelay, int correctAnswer)
    {
        ResetScreens();
        questionBox.SetActive(false);
        isTimerRunning = false;
        currentTimer = 0f;
        UpdateTimerUI(0f);

        yield return new WaitForSeconds(initialDelay);

        bg_normal.SetActive(false);
        bg_thunder.SetActive(true);
        isTimerRunning = true;

        yield return new WaitForSeconds(lightningVisibleDuration);
        bg_thunder.SetActive(false);
        bg_normal.SetActive(true);

        float remainingWait = soundDelay - lightningVisibleDuration;
        if (remainingWait > 0)
        {
            yield return new WaitForSeconds(remainingWait);
        }

        isTimerRunning = false;
        UpdateTimerUI(soundDelay);

        bg_normal.SetActive(false);
        bg_soundFound.SetActive(true);

        yield return new WaitForSeconds(1f);
        ShowQuestionUI(soundDelay, correctAnswer);
    }

    private void ResetScreens()
    {
        bg_normal.SetActive(true);
        bg_thunder.SetActive(false);
        bg_soundFound.SetActive(false);
    }

    private void UpdateTimerUI(float timeInSeconds)
    {
        int seconds = Mathf.FloorToInt(timeInSeconds);
        int milliseconds = Mathf.FloorToInt((timeInSeconds - seconds) * 100);
        kronometreText.text = string.Format("{0:00}:{1:00}", seconds, milliseconds);
    }

    private void ShowQuestionUI(float delayPassed, int correctAnswer)
    {
        currentExpectedAnswer = correctAnswer;
        soruText.text = $"Şimşeğin sesinin bize gelmesi {delayPassed} saniye sürdü. O zaman bu şimşek bizden kaç km uzakta oluşmuştur?";
        cevapDropdown.value = 0;
        questionBox.SetActive(true);
    }

    public void CheckAnswer()
    {
        if (cevapDropdown.value == currentExpectedAnswer)
        {
            Debug.Log("DOĞRU CEVAP!");
            StartCoroutine(CorrectAnswerSequence());
        }
        else
        {
            Debug.Log("YANLIŞ CEVAP, TEKRAR DENE.");
            StartCoroutine(WrongAnswerSequence());
        }
    }

    private IEnumerator WrongAnswerSequence()
    {
        negativeImg.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        negativeImg.SetActive(false);
    }

    private IEnumerator CorrectAnswerSequence()
    {
        posImg.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        posImg.SetActive(false);
        questionBox.SetActive(false);

        if (currentPhase == 1)
        {
            StartPhase2();
        }
        else if (currentPhase == 2)
        {
            Debug.Log("Aktivite tamamlandı!");
            bg_end.SetActive(true);
            bg_soundFound.SetActive(false);
            kronometreText.text = "";
        }
    }
}
