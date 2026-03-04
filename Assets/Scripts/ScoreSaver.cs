using UnityEngine;

public class ScoreSaver : MonoBehaviour
{
    private string bestScoreKey = "BestScore";

    public int SaveBestScore(int currentScore)
    {
        int currentBest = LoadBestScore();

        if (currentScore > currentBest)
        {
            PlayerPrefs.SetInt(bestScoreKey, currentScore);
            PlayerPrefs.Save();
            return currentScore;
        }

        return currentBest;
    }

    public int LoadBestScore()
    {
        return PlayerPrefs.GetInt(bestScoreKey, 0);
    }

}