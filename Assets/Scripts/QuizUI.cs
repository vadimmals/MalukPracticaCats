using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI questionText;
    public Button[] answerButtons;
    public TextMeshProUGUI progressText;

    private QuizManager quizManager;

    void Start()
    {
        quizManager = FindObjectOfType<QuizManager>();

        SetupButtons();

        DisplayCurrentQuestion();
    }

    void SetupButtons()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;

            answerButtons[i].onClick.RemoveAllListeners();

            answerButtons[i].onClick.AddListener(() => OnAnswerClick(index));
        }
    }

    void DisplayCurrentQuestion()
    {
        if (quizManager == null) return;

        Question currentQuestion = quizManager.GetCurrentQuestion();

        if (currentQuestion != null)
        {
            questionText.text = currentQuestion.questionText;

            for (int i = 0; i < answerButtons.Length; i++)
            {
                TextMeshProUGUI buttonText = answerButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = currentQuestion.answers[i];
                }
            }

            int current = quizManager.GetCurrentQuestionIndex() + 1;
            int total = quizManager.GetTotalQuestions();
            progressText.text = $"Вопрос {current}/{total}";
        }
    }

    void OnAnswerClick(int index)
    {
        if (quizManager == null)
        {
            quizManager = FindObjectOfType<QuizManager>();
            if (quizManager == null) return;
        }

        quizManager.AnswerQuestion(index);

        if (!quizManager.IsQuizFinished())
        {
            DisplayCurrentQuestion();
        }
    }
}