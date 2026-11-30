using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    private const string HighScoreKey = "lasthighScore";

    [SerializeField] TextMeshProUGUI scoreText;

    [SerializeField] TextMeshProUGUI highScoreText;

    private void Start()
    {
        //PlayerPrefs.DeleteKey(HighScoreKey); // Descomentar esta línea para eliminar el HI-SCORE
        UpdateScore(0);
        RefreshHighScoreUI();
    }

    /// <summary>
    /// Updates the score display with the given score value.
    /// </summary>
    /// <param name="score"></param>
    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = score.ToString("00000");
    }

    public void UpdateHighScore(int score)
    {
        int lastHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (score > lastHighScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, score);
            PlayerPrefs.Save();
        }

        RefreshHighScoreUI();
    }

    public void RefreshHighScoreUI()
    {
        if (highScoreText != null)
        {
            int savedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
            highScoreText.text = savedHighScore.ToString("00000");
        }
    }
}
