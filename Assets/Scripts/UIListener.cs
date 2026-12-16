using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIListener : MonoBehaviour
{
    // SerializeField
    [SerializeField] private List<RacerController> allRacers;
    [SerializeField] private TextMeshProUGUI goalReachedText;
    
    // Constants
    private const float SECONDS_ON_SCREEN = 5F;
    
    // private vars
    private Coroutine current;
    
    
    private void OnEnable()
    {
        // Protection
        if (goalReachedText == null) enabled = false;
        
        // Subscribes to the goal reached event in all the racers
        foreach (var racer in allRacers)
        {
            racer.OnGoalReached += GoalReachedHandler;
        }
    }

    private void OnDisable()
    {
        // Unsubscribes from all the goal reached events
        foreach (var racer in allRacers)
        {
            racer.OnGoalReached -= GoalReachedHandler;
        }
    }

    // Handles the text when a racer reaches the goal
    private void GoalReachedHandler(string racer)
    {
        UpdateGoalText(racer);
        
        // protection
        if (current != null)
        {
            StopCoroutine(current);
            current = null;
        }
        
        current = StartCoroutine(PopText());
    }

    // Updates the text when a racer reaches the goal
    private void UpdateGoalText(string racer)
    {
        goalReachedText.text = $"{racer} reached Peach!";
    }
    
    // Makes the text visible for a few seconds and then invisible again
    private IEnumerator PopText()
    {
        goalReachedText.enabled = true;

        yield return new WaitForSeconds(SECONDS_ON_SCREEN);
        
        goalReachedText.enabled = false;
        current = null;
    }
}
