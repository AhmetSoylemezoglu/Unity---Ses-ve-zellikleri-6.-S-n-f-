using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
public class DropObject : MonoBehaviour, IDropHandler
{
    public string objedegeri="";
    public TextMeshProUGUI MakineYazi;
    public GameObject BrokenMachine;
    public GameObject ActivityEnd;
    public GameObject fb_positive;
    public GameObject fb_negative;
    
    Vector2 pos;
    RectTransform rt;
    string objeTuru;
    public static int correctNumber = 0;
    CanvasGroup cg;


    
    private void Start()
    {
        correctNumber = 0;
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject suruklenen= eventData.pointerDrag;
        suruklenen.GetComponent<DragObject>().ismatched=true;
        objeTuru = suruklenen.GetComponent<DragObject>().hedefobje;
        cg = suruklenen.GetComponent<CanvasGroup>();

        
        if (objedegeri == "machine")
        {
            suruklenen.GetComponent<RectTransform>().position = this.GetComponent<RectTransform>().position;
            if (objeTuru == "yapay")
            {
                MakineYazi.text = "İnsan Yapımı";
            }
            else
            {
                MakineYazi.text = "İnsan Yapımı Değil";
            }
            cg.blocksRaycasts=true;
        }

        


        else if (objedegeri == "dogalSack")
        {
            MakineYazi.text = "";
            Debug.Log("dogalSack");
            if (objeTuru == "dogal")
            {
                correctNumber++;
                cg.interactable=false;
                cg.blocksRaycasts=false;
                Debug.Log(correctNumber + "dogal");
                fb_positive.SetActive(true);
                if (correctNumber == 4)
                {
                    BrokenMachine.SetActive(true);
                }
                else if(correctNumber == 9)
                {
                    ActivityEnd.SetActive(true);
                }
                
            }
            else
            {
                fb_negative.SetActive(true);
                cg.blocksRaycasts=true;
                Debug.Log("yanlış kart");
            }
        }
        else if (objedegeri == "yapaySack")
        {
            MakineYazi.text = "";
            if (objeTuru == "yapay")
            {
                correctNumber++;
                cg.interactable=false;
                cg.blocksRaycasts=false;
                Debug.Log(correctNumber + "yapay");
                fb_positive.SetActive(true);
                if (correctNumber == 4)
                {
                    BrokenMachine.SetActive(true);
                }
                else if (correctNumber == 9)
                {
                    ActivityEnd.SetActive(true);
                }
            }
            else
            {
                fb_negative.SetActive(true);
                cg.blocksRaycasts=true;
                Debug.Log("yanlış kart");
            }
            Debug.Log("yapaySack");
        }
        
    }
    
}
