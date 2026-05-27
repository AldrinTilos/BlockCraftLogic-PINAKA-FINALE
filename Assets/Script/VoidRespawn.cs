using UnityEngine;

public class VoidRespawn : MonoBehaviour
{
    [Header("Respawn Settings")]
    [Tooltip("The safe location where the player will reappear.")]
    public Transform spawnPoint;

    [Tooltip("If the player's Y position drops below this number, they respawn.")]
    public float voidThreshold = -10f;

    [Header("Character Controller Override")]
    [Tooltip("Optional: Automatically detects your Character Controller if you use one.")]
    private CharacterController characterController;

    void Start()
    {
        // Fixed: Correct component name matching the built-in Unity class
        characterController = GetComponent<CharacterController>();

        if (spawnPoint == null)
        {
            GameObject tempSpawn = new GameObject("Default_SpawnPoint");
            tempSpawn.transform.position = transform.position;
            spawnPoint = tempSpawn.transform;
        }
    }

    void Update()
    {
        if (transform.position.y < voidThreshold)
        {
            RespawnPlayer();
        }
    }

    public void RespawnPlayer()
    {
        if (characterController != null)
        {
            characterController.enabled = false;
        }

        transform.position = spawnPoint.position;
        transform.rotation = spawnPoint.rotation;

        if (characterController != null)
        {
            characterController.enabled = true;
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Debug.Log("Player fell into the void and respawned safely!");
    }
}