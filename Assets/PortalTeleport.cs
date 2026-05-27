using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalTeleport : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("Type the exact name of the scene you want to load here.")]
    public string destinationSceneName;
    public Transform playerRig;

    [Header("Minecraft Fade Settings")]
    [Tooltip("Drag the Canvas Group component of your FadeCanvas here.")]
    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 1.5f; // How long the transition takes

    private bool canTeleport = true;
    private CharacterController cc;

    private void Start()
    {
        cc = playerRig.GetComponent<CharacterController>();

        // Ensure the screen is completely clear when the level starts
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canTeleport) return;

        if (other.CompareTag("Player"))
        {
            StartCoroutine(TeleportWithFade());
        }
    }

    private System.Collections.IEnumerator TeleportWithFade()
    {
        canTeleport = false;

        if (cc != null)
            cc.enabled = false;

        // --- 1. SMOOTH FADE TO BLACK/PURPLE ---
        float timer = 0f;
        if (fadeCanvasGroup != null)
        {
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                // Linearly increases alpha from 0 to 1 over time
                fadeCanvasGroup.alpha = Mathf.Clamp01(timer / fadeDuration);
                yield return null;
            }
            fadeCanvasGroup.alpha = 1f; // Ensure it's completely dark
        }

        // Give the XR manager an extra split-second frame to clear inputs safely
        yield return new WaitForSeconds(0.1f);

        // --- 2. LOAD THE NEXT LEVEL ---
        if (!string.IsNullOrEmpty(destinationSceneName))
        {
            SceneManager.LoadScene(destinationSceneName);
        }
        else
        {
            Debug.LogError("Destination Scene Name is empty!");

            // If it fails, fade back out so the player isn't stuck in the dark
            if (fadeCanvasGroup != null) fadeCanvasGroup.alpha = 0f;
            if (cc != null) cc.enabled = true;
            canTeleport = true;
        }
    }
}