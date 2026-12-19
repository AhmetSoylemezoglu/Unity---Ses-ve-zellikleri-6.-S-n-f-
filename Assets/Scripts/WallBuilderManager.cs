using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class WallBuilderManager : MonoBehaviour
{
    [Header("Materyal Veritabanı")]

    public SoundMaterial[] materials; 

    [Header("Duvar Yuvaları (UI Images)")]
    public Image[] wallSlots;
    private int[] currentCombo = new int[3] { -1, -1, -1 };
    private int filledSlotCount = 0;

    [Header("Doğru Kombinasyon (ID'ye göre)")]

    public int[] correctCombo = new int[3] { 3, 1, 0 }; 

    [Header("Mutluluk Metresi (Slider)")]
    public Slider happinessSlider;
    
    [Header("UI Kontrolleri")]
    public GameObject successScreen; 
    public GameObject currentScene;

    void Start()
    {
        ResetWall();
        if (successScreen != null) successScreen.SetActive(false);
    }


    public void OnMaterialButtonClicked(int materialID)
    {
        if (filledSlotCount >= 3) return;

        SoundMaterial selectedMat = materials[materialID];


        wallSlots[filledSlotCount].sprite = selectedMat.materialSprite;
        wallSlots[filledSlotCount].color = Color.white;


        currentCombo[filledSlotCount] = materialID;
        

        filledSlotCount++;
        UpdateHappinessMeter();


        if (filledSlotCount == 3)
        {
            CheckResult();
        }
    }


    public void ResetWall()
    {
        filledSlotCount = 0;
        for (int i = 0; i < wallSlots.Length; i++)
        {
            wallSlots[i].sprite = null;
            wallSlots[i].color = new Color(1, 1, 1, 0);
            currentCombo[i] = -1;
        }

        happinessSlider.value = happinessSlider.minValue;
    }

    private void UpdateHappinessMeter()
    {






        float max = happinessSlider.maxValue;
        if (filledSlotCount == 1) happinessSlider.value = max * 0.3f;
        else if (filledSlotCount == 2) happinessSlider.value = max * 0.6f;
    }

    private void CheckResult()
    {
        bool isCorrect = true;

        for (int i = 0; i < 3; i++)
        {
            if (currentCombo[i] != correctCombo[i])
            {
                isCorrect = false;
                break;
            }
        }

        if (isCorrect)
        {
            Debug.Log("Doğru Kombinasyon! İnsanlar mutlu.");
            happinessSlider.value = happinessSlider.maxValue;
            StartCoroutine(ShowSuccessRoutine());
        }
        else
        {
            Debug.Log("Yanlış Kombinasyon! Ses hala sızıyor.");

            happinessSlider.value = happinessSlider.maxValue * 0.2f;
            StartCoroutine(FailRoutine());
        }
    }

    private IEnumerator FailRoutine()
    {

        yield return new WaitForSeconds(1.5f);
        ResetWall();
    }

    private IEnumerator ShowSuccessRoutine()
    {
        yield return new WaitForSeconds(0.5f);
        if (successScreen != null) successScreen.SetActive(true);
        if (currentScene != null) currentScene.SetActive(false);
    }
}


[System.Serializable]
public class SoundMaterial
{
    public string materialName;
    public Sprite materialSprite;
}