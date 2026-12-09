
using UnityEngine;

public class Generator : MonoBehaviour
{
    public bool activated = false;

    [Header("Interaction")]
    public float interactRange = 2.5f; // how close player must be to push E

    [Header("Visuals")]
    public Light statusLight; // light turns red to green
    public Color offColor = Color.red;
    public Color onColor = Color.green;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip activationSound;

    private Transform player;

    private void Start()
    {
        // find the player by tag 
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }

        if (statusLight != null)
        {
            statusLight.color = offColor;
        }
    }

    private void Update()
    {
        if (activated || player == null)
        {
            return;
        }

        // activate with E when player is close enough
        if (Input.GetKeyDown(KeyCode.E) && Vector3.Distance(transform.position, player.position) <= interactRange)
        {
            ActivateGenerator();
        }
    }

    private void ActivateGenerator()
    {
        activated = true;

        if (statusLight != null)
        {
            statusLight.color = onColor;
        }

        // tell manager a generator was turned on
        GeneratorManager manager = FindAnyObjectByType<GeneratorManager>();
        if (manager != null)
        {
            manager.GeneratorActivated();
        }
        if (audioSource != null && activationSound != null)
        {
            audioSource.PlayOneShot(activationSound);
        }
    }
}
