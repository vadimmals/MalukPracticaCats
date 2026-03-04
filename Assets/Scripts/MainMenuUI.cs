using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    public Button startButton;
    public Button exitButton;

    [Header("Best Score Display")]
    public TextMeshProUGUI bestScoreText;  // Текст для показа рекорда

    private ScoreSaver scoreSaver;

    void Start()
    {
        // Находим ScoreSaver
        scoreSaver = FindObjectOfType<ScoreSaver>();

        // Назначаем обработчики кнопок
        if (startButton != null)
            startButton.onClick.AddListener(StartQuiz);

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);

        // Показываем лучший результат сразу
        if (bestScoreText != null && scoreSaver != null)
        {
            int best = scoreSaver.LoadBestScore();
            bestScoreText.text = $"Лучший результат: {best}";
        }
    }

    void StartQuiz()
    {
        QuizManager quizManager = FindObjectOfType<QuizManager>();
        if (quizManager != null)
        {
            quizManager.RestartQuiz(); // сбрасываем индекс и счёт
        }
        SceneManager.LoadScene("Quiz");
    }

    void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}