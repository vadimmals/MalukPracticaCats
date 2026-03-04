using System;

[Serializable]
public class Question
{
    public string questionText;
    public string[] answers;
    public int correctAnswerIndex;

    public Question(string text, string[] answerOptions, int correctIndex)
    {
        questionText = text;
        answers = answerOptions;
        correctAnswerIndex = correctIndex;
    }

    public bool IsAnswerCorrect(int selectedIndex)
    {
        return selectedIndex == correctAnswerIndex;
    }
}