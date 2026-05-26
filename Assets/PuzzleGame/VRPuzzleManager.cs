using UnityEngine;
using UnityEngine.Events;

public class VRPuzzleManager : MonoBehaviour
{
    [Header("Puzzle Settings")]
    [Tooltip("Total number of correct objects needed to solve the puzzle.")]
    public int totalRequiredObjects = 3;

    [Header("References")]
    [Tooltip("The teleportation anchor/area GameObject that should appear when won.")]
    public GameObject teleportZone;

    private int currentCorrectObjects = 0;

    void Start()
    {
        // Make sure the teleport zone is hidden at the start
        if (teleportZone != null)
        {
            teleportZone.SetActive(false);
        }
    }

    // Call this when a correct object is placed
    public void ObjectPlacedCorrectly()
    {
        currentCorrectObjects++;
        Debug.Log($"Correct object placed! Progress: {currentCorrectObjects}/{totalRequiredObjects}");

        CheckPuzzleState();
    }

    // Call this if a correct object is removed by the player
    public void ObjectRemoved()
    {
        currentCorrectObjects = Mathf.Max(0, currentCorrectObjects - 1);
        Debug.Log($"Object removed. Progress: {currentCorrectObjects}/{totalRequiredObjects}");
    }

    private void CheckPuzzleState()
    {
        if (currentCorrectObjects >= totalRequiredObjects)
        {
            CompletePuzzle();
        }
    }

    private void CompletePuzzle()
    {
        Debug.Log("Puzzle Solved! Activating teleportation zone.");
        if (teleportZone != null)
        {
            teleportZone.SetActive(true);
            // Optional: Play a win sound effect or particle effect here
        }
    }
}