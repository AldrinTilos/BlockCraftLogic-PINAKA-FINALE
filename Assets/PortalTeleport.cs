using UnityEngine;
using UnityEngine.SceneManagement; // Required for changing scenes

public class PortalTeleport : MonoBehaviour
{
    [Tooltip("Type the exact name of the scene you want to load here.")]
    public string destinationSceneName;
    public Transform playerRig;

    private bool canTeleport = true;

    private CharacterController cc;

    private void Start()
    {
        cc = playerRig.GetComponent<CharacterController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canTeleport) return;

        if (other.CompareTag("Player"))
        {
            StartCoroutine(Teleport());
        }
    }

    private System.Collections.IEnumerator Teleport()
    {
        canTeleport = false;

        if (cc != null)
            cc.enabled = false;

        // --- Changed Section Start ---
        // Instead of moving the player's position, we tell Unity to load the new scene
        if (!string.IsNullOrEmpty(destinationSceneName))
        {
            SceneManager.LoadScene(destinationSceneName);
        }
        else
        {
            Debug.LogError("Destination Scene Name is empty! Please type a scene name in the Inspector.");
        }
        // --- Changed Section End ---

        yield return null;

        if (cc != null)
            cc.enabled = true;

        yield return new WaitForSeconds(1f);

        canTeleport = true;
    }
}