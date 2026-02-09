using UnityEngine;

public class WinCondition : MonoBehaviour
{
    public int winningScore = 100;
    private int playerScore = 0;

    void Update()
    {
        if (playerScore >= winningScore)
        {
            TriggerWin();
        }
    }

    public void AddScore(int score)
    {
        playerScore += score;
    }

    private void TriggerWin()
    {
        Debug.Log("Race Won!");
        // You can add additional win handling logic here
    }
}