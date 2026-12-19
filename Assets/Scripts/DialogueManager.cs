using System;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public DialogueData currentDialogue;

    private int index = 0;

    void Start()
    {
        
    }

    public void DisplayNextSentence()
    {
        if (index >= currentDialogue.sentences.Length)
        {
            return;
        }
        index++;
        dialogueText.text = currentDialogue.sentences[index];
        
    }

    public void DisplayPrevSentence()
    {
        if (index <= 0) return;

        index--;
        dialogueText.text = currentDialogue.sentences[index];
    }
    
    
    
    
}
    