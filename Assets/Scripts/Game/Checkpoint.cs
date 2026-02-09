using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Color checkpointColor = Color.green;
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object colliding is the player
        if (other.CompareTag("Player"))
        {
            // Change the color of the checkpoint to indicate it has been activated
            GetComponent<Renderer>().material.color = checkpointColor;
            Debug.Log("Checkpoint activated!");
            // Implement further logic for checkpoint detection here.
        }
    }
}