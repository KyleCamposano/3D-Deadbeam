
using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
    // amount of flashlight batt. restored when collected
    public float batteryAmount = 25f;

    // how close the player must get
    public float pickupRange = 1.5f;

    [Header("Idle Animation")]
    public float spinSpeed = 90f; // degrees per second
    public float bobHeight = 0.15f;
    public float bobSpeed = 2f;

    private Transform player;
    private Vector3 startPos;

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        
        if (p != null)
        {
            player = p.transform;
        }

        startPos = transform.position;
    }

    private void Update()
    {
        // spin and bob for player to notice it
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;

        if (player == null)
        {
            return;
        }

        // pick up automatically when player walks close
        if (Vector3.Distance(transform.position, player.position) <= pickupRange)
        {
            TryPickup();
        }
    }

    private void TryPickup()
    {
        // flashlight script may be on player or a child
        FlashlightController flashlight = player.GetComponentInChildren<FlashlightController>();

        if (flashlight == null)
        {
            Debug.Log("Player reached battery, but no FlashlightController found");
            return;
        }

        flashlight.AddBattery(batteryAmount);
        Debug.Log("Battery collected: + " + batteryAmount);
        Destroy(gameObject);
    }
}
