using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TextMeshProUGUI _finalCommonPoints;
    [SerializeField] private TextMeshProUGUI _finalUncommonPoints;
    [SerializeField] private TextMeshProUGUI _finalRarePoints;
    [SerializeField] private TextMeshProUGUI _finalScore;

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        _finalCommonPoints.text = "Common: " + commonPoints.ToString();
        _finalUncommonPoints.text = "Uncommon: " + uncommonPoints.ToString();
        _finalRarePoints.text = "Rare: " + rarePoints.ToString();
        _itemString += finalPoints;
        _finalScore.text = _itemString;
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
