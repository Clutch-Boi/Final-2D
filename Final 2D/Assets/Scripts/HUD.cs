using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private ChecklistItemUI ChecklistItemUI;
    [SerializeField] private TMP_Text _timerText;
    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();


    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {

        foreach (GameObject item in items)
        {
            ChecklistItemUI newItem = Instantiate( ChecklistItemUI, _checklistParent);
            _checklistItems.Add(newItem);         
            newItem.SetItem(item);
        }
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.

    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        foreach (ChecklistItemUI checklistItem in _checklistItems)
        {
            if (checklistItem._requiredItem == item)
            {
                checklistItem.FoundItem();
            }
        }
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        _commonPointsText.text = "Common: " + commonPoints;
        _uncommonPointsText.text = "Uncommon: " + uncommonPoints;
        _rarePointsText.text = "rare: " + rarePoints;
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        _timerText.text = timeLeft.ToString();
        // Update the timer text.
    }
}