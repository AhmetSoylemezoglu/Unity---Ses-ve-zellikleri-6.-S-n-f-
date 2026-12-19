using UnityEngine;
using TMPro;
using UnityEngine.UI;


[System.Serializable]
public class NoteBlank
{
    public TMP_Dropdown dropdown;
    public int correctIndex;
}

public class NotebookManager : MonoBehaviour
{
    [Header("Boşluk Doldurma Ayarları")]
    public NoteBlank[] blanks;

    [Header("Ekran Referansları")]
    public GameObject notebookPanel;
    public Button btn_next;
    




    public void CheckAnswers()
    {
        bool isAllCorrect = true;


        for (int i = 0; i < blanks.Length; i++)
        {
            if (blanks[i].dropdown.value != blanks[i].correctIndex)
            {

                isAllCorrect = false;
                

                blanks[i].dropdown.GetComponent<Image>().color = new Color(1f, 0.8f, 0.8f);
            }
            else
            {

                blanks[i].dropdown.GetComponent<Image>().color = Color.white;
            }
        }

        if (isAllCorrect)
        {
            Debug.Log("Tebrikler, tüm boşluklar doğru dolduruldu!");
            CloseNotebook();
        }
        else
        {
            Debug.Log("Hatalı veya eksik doldurulan yerler var.");

        }
    }

    private void CloseNotebook()
    {
        notebookPanel.SetActive(false);
        btn_next.interactable = true;
    }
}