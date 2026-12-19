using UnityEngine;
using UnityEngine.Events;
using TMPro;
using UnityEngine.UI;

[System.Serializable]
public class DialogueAction
{
    [Tooltip("Hangi diyalog sırasına (index) gelindiğinde çalışsın? (İlk satır 0'dır)")]
    public int triggerIndex;

    [Tooltip("Bu adımda listedeki kaçıncı text bileşeni kullanılsın? (Default: 0)")]
    public int targetTextIndex = 0;

    [Tooltip("Bu sıraya gelindiğinde ne olsun?")]
    public UnityEvent action;
}

public class LocalDialogueController : MonoBehaviour
{
    [Header("Diyalog Verisi")]
    [Tooltip("Bu sayfada gösterilecek diyalog dosyası")]
    public DialogueData dialogueData;

    [Header("UI Metin Bileşenleri")]
    [Tooltip("+ Butonu ile buraya sahnedeki farklı metin objelerini ekle.")]
    public TextMeshProUGUI[] dialogTexts;

    [Header("Sahneler")]
    public GameObject currentScene;
    public GameObject nextScene;

    [Header("Navigasyon")]
    [Tooltip("Geri butonu — ilk satırda otomatik olarak interactable=false yapılır.")]
    public Button btn_prev;

    [Header("Özel Olaylar (Events)")]
    [Tooltip("Belirli bir satıra gelindiğinde Inspector'dan bağladığınız olayları tetikler.")]
    public DialogueAction[] customActions;

    private int currentIndex = 0;

    private void OnEnable()
    {
        currentIndex = 0;
        UpdateText();
    }

    public void NextLine()
    {
        if (dialogueData == null || dialogueData.sentences.Length == 0) return;

        if (currentIndex < dialogueData.sentences.Length - 1)
        {
            currentIndex++;
            UpdateText();
        }
        else
        {
            Debug.Log(gameObject.name + " diyaloğu sona erdi.");
            currentScene.SetActive(false);
            nextScene.SetActive(true);
        }
    }

    public void PreviousLine()
    {
        if (dialogueData == null || dialogueData.sentences.Length == 0) return;

        if (currentIndex > 0)
        {
            currentIndex--;
            UpdateText();
        }
    }

    private void UpdateText()
    {
        if (dialogueData == null || dialogTexts == null || dialogueData.sentences.Length == 0) return;

        if (btn_prev != null)
            btn_prev.interactable = currentIndex > 0;


        int activeTextIndex = 0;
        DialogueAction currentAction = null;
        foreach (var action in customActions)
        {
            if (action.triggerIndex <= currentIndex)
            {
                activeTextIndex = action.targetTextIndex;
                if (action.triggerIndex == currentIndex)
                    currentAction = action;
            }
        }

        string rawText = dialogueData.sentences[currentIndex];
        string formattedText = rawText.Replace("%isim%", GameManagerScript.isim);

        for (int i = 0; i < dialogTexts.Length; i++)
        {
            if (dialogTexts[i] == null) continue;
            if (i == activeTextIndex)
                dialogTexts[i].text = formattedText;
        }

        currentAction?.action.Invoke();
    }
}
