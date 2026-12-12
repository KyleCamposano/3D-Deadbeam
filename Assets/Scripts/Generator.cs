
using UnityEngine;
using TMPro;

public class Generator : MonoBehaviour
{
    public bool activated = false;

    [Header("Interaction")]
    public float interactRange = 2.5f; // how close player must be to push E

    [Header("Visuals")]
    public Light statusLight; // light turns red to green
    public Color offColor = Color.red;
    public Color onColor = Color.green;

    [Header("Prompt")]
    public TextMeshPro promptText;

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

        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        bool near = Vector3.Distance(transform.position, player.position) <= interactRange;

        // show the prompt only when close and not yet activated
        if (promptText != null)
        {
            bool show = near && !activated;
            promptText.gameObject.SetActive(show);

            // turn the text to face the camera so its always readable
            if (show && Camera.main != null)
            {
                promptText.transform.rotation = Quaternion.LookRotation(promptText.transform.position - Camera.main.transform.position);
            }
        }

        if (!activated && near && Input.GetKeyDown(KeyCode.E))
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
