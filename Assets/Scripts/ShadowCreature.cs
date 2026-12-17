using UnityEngine;

public class ShadowCreature : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public Transform player;

    [Header("Flashlight")]
    public Light flashlight;

    [Header("Detection")]
    public float detectionRange = 8f;
    public LayerMask wallLayer;

    [Header("Damage")]
    public int damage = 1;
    public float damageCooldown = 1.5f;
    public float knockbackForce = 3f;

    private Rigidbody rb;
    private bool frozen;
    private bool canSeePlayer;
    private float nextDamageTime;

    private void Awake()
    {
        // get creature's Rigidbody for movement and physics
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // check whether creature is illuminated by flashlight
        frozen = IsInFlashlight();

        // check whether player is visible and within detection range
        canSeePlayer = CanSeePlayer();
    }

    private void FixedUpdate()
    {
        // stop movement if player is missing, creature is
        // frozen, or the player is outside its line of sight.
        if (player == null || frozen || !canSeePlayer)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        // move creature toward player's curr pos
        Vector3 direction = Vector3.ProjectOnPlane(player.position - rb.position, Vector3.up).normalized;
        rb.linearVelocity = new Vector3(direction.x * moveSpeed, rb.linearVelocity.y, direction.z * moveSpeed);
    }

    private bool CanSeePlayer()
    {
        if (player == null)
            return false;

        // calculate dir and distance to player
        Vector3 origin = rb.position + Vector3.up * 0.5f;
        Vector3 target = player.position + Vector3.up * 0.5f;
        Vector3 direction = target - origin;
        float distance = direction.magnitude;

        // stop detecting player beyond detection range
        if (distance > detectionRange)
            return false;

        // check whether wall blocks creature's line of sight
        RaycastHit hit;
        bool wallBlocked = Physics.Raycast(origin, direction.normalized, out hit, distance, wallLayer);

        // player is visible if no wall blocks raycast
        return !wallBlocked;
    }

    private bool IsInFlashlight()
    {
        // creature cannot freeze if flashlight is off
        if (flashlight == null || !flashlight.enabled || flashlight.type != LightType.Spot)
            return false;

        Vector3 origin = flashlight.transform.position;

        // calc dir and distance from flashlight
        Vector3 toEnemy = transform.position - origin;
        float distance = toEnemy.magnitude;

        // check whether creature is within flashlight range
        if (distance > flashlight.range)
            return false;

        Vector3 flashlightDirection = flashlight.transform.forward;

        // calc angle between beam and creature
        float angle = Vector3.Angle(
            flashlightDirection,
            toEnemy
        );

        // The creature must be inside the flashlight's cone.
        if (angle > flashlight.spotAngle / 2f)
            return false;

        // Check whether a wall blocks the flashlight beam.
        RaycastHit hit;
        bool wallBlocked = Physics.Raycast(origin, toEnemy.normalized, out hit, distance, wallLayer);

        // freeze creature only if beam is unobstructed
        return !wallBlocked;
    }

    private void OnCollisionStay(Collision collision)
    {
        // only apply dmg when colliding with player
        if (!collision.gameObject.CompareTag("Player"))
            return;

        // prevent repeated damage during cooldown period
        if (Time.time < nextDamageTime)
            return;

        PlayerHealth health =
            collision.gameObject.GetComponent<PlayerHealth>();

        if (health != null)
        {
            // reduce player's HP
            health.TakeDamage(damage);

            // set next time creature can deal dmg
            nextDamageTime = Time.time + damageCooldown;

            // calc dir away from player
            Vector3 pushDirection = Vector3.ProjectOnPlane(transform.position - collision.transform.position, Vector3.up).normalized;

            // push creature backward after attacking
            rb.AddForce(pushDirection * knockbackForce, ForceMode.Impulse);
        }
    }
}