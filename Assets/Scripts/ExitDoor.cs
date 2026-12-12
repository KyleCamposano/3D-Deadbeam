
using UnityEngine;
using TMPro;

public class ExitDoor : MonoBehaviour
{
    [Header("interaction")]
    public Transform panel; // button next to exit sign
    public float interactRange = 2.5f;
    public TextMeshPro promptText; // 3D text shown near the panel

    [Header("Visuals")]
    public Light statusLight;
    public Color lockedColor = Color.red; // red = no power, green = power on
    public Color unlockedColor = Color.green;

    private bool powered = false;
    private bool used = false;
    private GeneratorManager generatorManager;
    private Transform player;

    private void Start()
    {
        generatorManager = FindAnyObjectByType<GeneratorManager>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }

        if (statusLight != null)
        {
            statusLight.color = lockedColor;
        }

        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (generatorManager == null || player == null || used)
        {
            return;
        }

        int total = generatorManager.GetTotalGenerators();
        int remaining = Mathf.Max(0, total - generatorManager.generatorsActivated);

        // power up once every generator is on
        if (!powered && total > 0 && remaining == 0)
        {
            powered = true;
            if (statusLight != null)
            {
                statusLight.color = unlockedColor;
            }
        }

        // is the player close enough to the button
        Transform checkFrom = panel != null ? panel : transform;
        bool near = Vector3.Distance(checkFrom.position, player.position) <= interactRange;

        // show right message when player is close
        if (promptText != null)
        {
            promptText.gameObject.SetActive(near);

            if (near)
            {
                if (powered)
                {
                    promptText.text = "Power restored \nPress E to exit";
                }
                else
                {
                    promptText.text = "Need " + remaining + " more generator" + (remaining == 1 ? "" : "s") + "\nto power the door";
                }
            }
        }

        if (near && powered && Input.GetKeyDown(KeyCode.E))
        {
            Escape();
        }
    }

    private void Escape()
    {
        used = true;

        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }

        // show victory screen
        GameManager gameManager = FindAnyObjectByType<GameManager>();

        if (gameManager != null)
        {
            gameManager.Victory();
        }

        Debug.Log("Escaped! Victory!");
    }
}
