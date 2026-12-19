using UnityEngine;
using UnityEngine.Events;
using TMPro;

[System.Serializable]
public class DialogueAction1
{
    [Tooltip("Hangi diyalog indexinde bu olay gerçekleşsin?")]
    public int triggerIndex;
    
    [Tooltip("Bu adımda listedeki kaçıncı text bileşeni kullanılsın? (Default: 0)")]
    public int targetTextIndex = 0;

    [Tooltip("Ekstra tetiklenecek olaylar (Panel açma, ses vb.)")]
    public UnityEvent action;
}

public class LocalDialogueController1 : MonoBehaviour
{
    [Header("Diyalog Verisi")]
    public DialogueData dialogueData;

    [Header("UI Metin Bileşenleri")]
    [Tooltip("+ Butonu ile buraya sahnedeki farklı metin objelerini ekle.")]
    public TextMeshProUGUI[] textComponents;

    [Header("Özel Olaylar ve Text Seçimi")]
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
        if (dialogueData == null || textComponents.Length == 0) return;


        int activeTextIndex = 0;
        DialogueAction currentAction = null;

        foreach (var action in customActions)
        {
            if (action.triggerIndex == currentIndex)
            {
                activeTextIndex = action.targetTextIndex;
                currentAction = action;
                break;
            }
        }


        string rawText = dialogueData.sentences[currentIndex];
        string formattedText = rawText.Replace("%isim%", GameManagerScript.isim);


        for (int i = 0; i < textComponents.Length; i++)
        {
            if (textComponents[i] == null) continue;

            bool isTarget = (i == activeTextIndex);
            

            textComponents[i].gameObject.SetActive(isTarget);

            if (isTarget)
            {
                textComponents[i].text = formattedText;
            }
        }


        if (currentAction != null)
        {
            currentAction.action.Invoke();
        }
    }
}