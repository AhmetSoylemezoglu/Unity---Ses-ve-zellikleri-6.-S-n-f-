using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class GameManagerScript : MonoBehaviour
{
    public string[] dialogList1;
    public GameObject dialogBubble1;

    public static string isim;
    public void getName(GameObject input)
    {
        isim=input.GetComponent<TMPro.TMP_InputField>().text;
        Debug.Log("Alınan isim: "+isim);
    }
    
    public void exitTheGame()
    {
        Application.Quit();
    }
    
}
    
    