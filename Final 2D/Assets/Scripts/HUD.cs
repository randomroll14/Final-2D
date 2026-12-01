using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private TextMeshProUGUI _commonPointsText;
    [SerializeField] private TextMeshProUGUI _uncommonPointsText;
    [SerializeField] private TextMeshProUGUI _rarePointsText;
    [SerializeField] private TextMeshProUGUI _timerText;

    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        for (int i = 0; i < items.Count; i++) 
        {
            ChecklistItemUI newChecklistItem = Instantiate(_checklistItemPrefab, _checklistParent);
            newChecklistItem.SetItem(items[i]);
            newChecklistItem.transform.Translate(Vector3.down * 90 * i);
            _checklistItems.Add(newChecklistItem);
        }
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
        foreach (var checklistItem in _checklistItems)
        {
            if (checklistItem._requiredItem == item)
            {
                checklistItem.FoundItem();
                Debug.Log("found item:" + checklistItem._requiredItem);
                return;
            }
        }
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        // Update all of the text.
        _commonPointsText.text = "Common: " + commonPoints;
        _uncommonPointsText.text = "Uncommon: " + uncommonPoints;
        _rarePointsText.text = "Rare: " + rarePoints;
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        // Update the timer text.
        _timerText.text = timeLeft.ToString();
    }
}