using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    // Reference to the particle system
    [SerializeField] private ParticleSystem crashParticles;

    [SerializeField] private AudioClip crashSound;

    AudioSource audioSource;

    bool hasCrashed = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // This method is called when another collider enters the trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        int layer = LayerMask.NameToLayer("Floor");

        if (other.gameObject.layer == layer)
        {
           Crash();
        }
    }

    public void Crash()
    {
        if (hasCrashed)
            return;

        hasCrashed = true;

        Debug.Log("CRASH!!!");

        // Play Particles
        crashParticles.Play();

        // Play Sound
        audioSource.PlayOneShot(crashSound);

        // Reload Scene after 1.5 second
        Invoke(nameof(ReloadScene), 1.5f);
    }

    /// <summary>
    /// Reloads the current scene after a delay.
    /// </summary>
    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
