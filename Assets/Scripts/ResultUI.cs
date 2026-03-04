using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ResultUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI bestScoreText;
    public Button restartButton;
    public Button menuButton;

    private QuizManager quizManager;
    private ScoreSaver scoreSaver;

    void Start()
    {
        quizManager = FindObjectOfType<QuizManager>();
        scoreSaver = FindObjectOfType<ScoreSaver>();

        if (quizManager == null)
        {
            Debug.LogError("QuizManager не найден в сцене!");
            return;
        }

        int score = quizManager.GetScore();
        int total = quizManager.GetTotalQuestions();

        if (resultText != null)
        {
            resultText.text = $"Вы ответили правильно на {score} из {total}";
        }

        if (scoreSaver != null)
        {
            int bestScore = scoreSaver.SaveBestScore(score);
            if (bestScoreText != null)
            {
                bestScoreText.text = $"Лучший результат: {bestScore}";
            }
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartQuiz);
        }

        if (menuButton != null)
        {
            menuButton.onClick.AddListener(GoToMenu);
        }
    }

    void RestartQuiz()
    {
        quizManager.RestartQuiz();
        SceneManager.LoadScene("Quiz");
    }

    void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}