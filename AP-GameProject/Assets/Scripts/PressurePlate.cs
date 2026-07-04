using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public WallController targetWall;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("box"))
            targetWall.Open();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("box"))
            targetWall.Close();
    }
}
