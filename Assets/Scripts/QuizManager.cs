using UnityEngine;
using TMPro;
using UnityEngine.UI;



[System.Serializable]
public class Question
{
    [TextArea(3, 5)]
    public string questionText;
    public string[] options = new string[4];
    public int correctAnswerIndex;
}

public class QuizManager : MonoBehaviour
{
    [Header("Soru Havuzu")]
    public Question[] questions;
    private int currentQuestionIndex = 0;

    [Header("Ekran Referansları")]
    public GameObject introScreen;
    public GameObject quizScreen;
    public GameObject outroScreen;

    [Header("UI Referansları (Sadece Quiz Ekranındakiler)")]
    public TextMeshProUGUI questionTextUI;
    public TextMeshProUGUI[] optionTextsUI;
    public Button[] optionButtons;

    void Start()
    {

        introScreen.SetActive(true);
        quizScreen.SetActive(false);
        outroScreen.SetActive(false);
    }


    public void StartQuiz()
    {
        quizScreen.SetActive(true);
        currentQuestionIndex = 0;
        LoadQuestion();
    }

    private void LoadQuestion()
    {

        if (currentQuestionIndex >= questions.Length)
        {
            EndQuiz();
            return;
        }


        Question q = questions[currentQuestionIndex];
        

        questionTextUI.text = (currentQuestionIndex + 1) + ") " + q.questionText;


        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionTextsUI[i].text = q.options[i];
            

            optionButtons[i].onClick.RemoveAllListeners();
            

            int answerIndex = i; 
            

            optionButtons[i].onClick.AddListener(() => CheckAnswer(answerIndex));
        }
    }

    private void CheckAnswer(int selectedIndex)
    {
        if (selectedIndex == questions[currentQuestionIndex].correctAnswerIndex)
        {
            Debug.Log("Doğru Cevap!");

            currentQuestionIndex++;
            LoadQuestion();
        }
        else
        {
            Debug.Log("Yanlış Cevap!");



        }
    }

    private void EndQuiz()
    {
        quizScreen.SetActive(false);
        outroScreen.SetActive(true);
    }
}