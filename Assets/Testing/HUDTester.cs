
using UnityEngine;
using TMPro;

public class HUDTester : MonoBehaviour
{
    [Header("UI Test References")]
    public PlayerHealth playerHealth;
    public FlashlightController flashlight;
    public TextMeshProUGUI generatorText;
    public GameManager gameManager;

    [Header("Generator Test")]
    public int generatorsActivated = 0;
    public int totalGenerators = 3;

    private void Start()
    {
        UpdateGeneratorText();
    }

    private void Update()
    {
        // H: Simulate player damage.
        if (Input.GetKeyDown(KeyCode.H))
        {
            if (playerHealth != null)
                playerHealth.TakeDamage(1);
        }

        // B: Drain flashlight battery.
        if (Input.GetKeyDown(KeyCode.B))
        {
            if (flashlight != null)
            {
                flashlight.currentBattery = Mathf.Max(
                    0f,
                    flashlight.currentBattery - 20f
                );
            }
        }

        // R: Recharge flashlight battery during gameplay.
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (flashlight != null)
            {
                flashlight.currentBattery = Mathf.Min(
                    flashlight.maxBattery,
                    flashlight.currentBattery + 20f
                );
            }
        }

        // G: Simulate generator activation.
        if (Input.GetKeyDown(KeyCode.G))
        {
            generatorsActivated = Mathf.Min(
                generatorsActivated + 1,
                totalGenerators
            );

            UpdateGeneratorText();
        }

        // K: Simulate Game Over.
        if (Input.GetKeyDown(KeyCode.K))
        {
            if (gameManager != null)
                gameManager.GameOver();
        }

        // V: Simulate Victory.
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (gameManager != null)
                gameManager.Victory();
        }
    }

    private void UpdateGeneratorText()
    {
        if (generatorText != null)
        {
            generatorText.text =
                "Generators: " + generatorsActivated +
                " / " + totalGenerators;
        }
    }
}
