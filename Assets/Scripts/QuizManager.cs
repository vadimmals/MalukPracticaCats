using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance;

    private List<Question> allQuestions;
    private int currentQuestionIndex = 0;
    private int score = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeQuestions();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeQuestions()
    {
        if (allQuestions != null && allQuestions.Count > 0)
            return;
        allQuestions = new List<Question>();

        allQuestions.Add(new Question(
            "Сколько часов в сутки в среднем спит домашняя кошка?",
            new string[] { "8–10 часов", "12–16 часов", "18–20 часов", "6–8 часов" },
            2  //18–20 часов
        ));

        allQuestions.Add(new Question(
            "Как называется боязнь кошек?",
            new string[] { "Айлурофобия", "Арахнофобия", "Клаустрофобия", "Акрофобия" },
            0  //Айлурофобия
        ));

        allQuestions.Add(new Question(
            "Сколько зубов у взрослой кошки?",
            new string[] { "20", "30", "40", "32" },
            1  //30
        ));

        allQuestions.Add(new Question(
            "Какая порода кошек считается гипоаллергенной?",
            new string[] { "Мейн-кун", "Персидская", "Сиамская", "Сфинкс" },
            3  //Сфинкс
        ));

        allQuestions.Add(new Question(
            "Как кошки пьют воду?",
            new string[] { "Лакают языком", "Втягивают губами", "Захватывают зубами", "Тыкают носом и слизывают" },
            0  //Лакают языком
        ));

        allQuestions.Add(new Question(
            "Сколько пальцев на передних лапах у большинства кошек?",
            new string[] { "4", "5", "6", "7" },
            1  //5
        ));

        allQuestions.Add(new Question(
            "Какая часть тела кошки отвечает за равновесие?",
            new string[] { "Уши", "Хвост", "Глаза", "Усы" },
            1  //Хвост
        ));

        allQuestions.Add(new Question(
            "Какой витамин кошки вырабатывают сами?",
            new string[] { "A", "C", "D", "K" },
            1  //C
        ));

        allQuestions.Add(new Question(
            "Как называется самая маленькая дикая кошка в мире?",
            new string[] { "Каракал", "Ржавая кошка", "Сервал", "Манул" },
            1  //Ржавая кошка
        ));

        allQuestions.Add(new Question(
            "Что означает, если кошка трётся о вас головой?",
            new string[] { "Просит есть", "Метит как свою территорию", "Хочет играть", "Боится" },
            1  //Метит как свою территорию
        ));
    }

    public Question GetCurrentQuestion()
    {
        if (currentQuestionIndex < allQuestions.Count)
        {
            return allQuestions[currentQuestionIndex];
        }
        return null;
    }

    public void AnswerQuestion(int selectedIndex)
    {
        Question current = GetCurrentQuestion();
        if (current != null && current.IsAnswerCorrect(selectedIndex))
        {
            score++;
        }

        currentQuestionIndex++;

        if (IsQuizFinished())
        {
            // Сохраняем лучший результат (потом добавим)
            SceneManager.LoadScene("Result");
        }
        else
        {
            // Остаёмся на той же сцене, но UI обновится (через другой скрипт)
        }
    }

    public bool IsQuizFinished()
    {
        return currentQuestionIndex >= allQuestions.Count;
    }

    public int GetScore()
    {
        return score;
    }

    public int GetTotalQuestions()
    {
        return allQuestions.Count;
    }

    public void RestartQuiz()
    {
        currentQuestionIndex = 0;
        score = 0;
    }
    public int GetCurrentQuestionIndex()
    {
        return currentQuestionIndex;
    }

}