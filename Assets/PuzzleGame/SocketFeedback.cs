using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SocketFeedback : MonoBehaviour
{
    public Renderer indicatorRenderer;
    public Color defaultColor = Color.white;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    [Header("Puzzle Manager Reference")]
    [Tooltip("Drag your _PuzzleManager GameObject here")]
    public VRPuzzleManager puzzleManager;

    private XRSocketInteractor socket;
    private bool hasContributedToScore = false;

    void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
    }

    void OnEnable()
    {
        socket.selectEntered.AddListener(OnObjectSocketed);
        socket.selectExited.AddListener(OnObjectRemoved);
    }

    void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnObjectSocketed);
        socket.selectExited.RemoveListener(OnObjectRemoved);
    }

    private void OnObjectSocketed(SelectEnterEventArgs args)
    {
        // Check if the object has the correct tag
        if (args.interactableObject.transform.CompareTag("KeyObject"))
        {
            SetIndicatorColor(correctColor);

            // Only tell the manager if we haven't already counted this slot
            if (puzzleManager != null && !hasContributedToScore)
            {
                puzzleManager.ObjectPlacedCorrectly();
                hasContributedToScore = true;
            }
        }
        else
        {
            SetIndicatorColor(wrongColor);
            // It's the wrong object, so we DO NOT tell the puzzle manager!
        }
    }

    private void OnObjectRemoved(SelectExitEventArgs args)
    {
        SetIndicatorColor(defaultColor);

        // Only penalize the score if a CORRECT object was pulled out
        if (hasContributedToScore)
        {
            if (puzzleManager != null)
            {
                puzzleManager.ObjectRemoved();
            }
            hasContributedToScore = false;
        }
    }

    private void SetIndicatorColor(Color color)
    {
        if (indicatorRenderer != null)
        {
            indicatorRenderer.material.color = color;
        }
    }
}