using UnityEngine;
using System.Collections;

public class PowerUpx2Manager : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {

            // Disable the collider and sprite renderer of the power-up object
            GetComponent<Collider2D>().enabled = false;
            transform.GetChild(0).GetComponent<SpriteRenderer>().enabled = false;

            // Start the scaling coroutine
            DoubleScore(other.transform);
        }
    }

    private void DoubleScore(Transform player)
    {
        PlayerController playerController = player.GetComponent<PlayerController>();
        playerController.setPoints(200);

        // Destroy the power-up
        Destroy(gameObject);
        return;
    }

}
