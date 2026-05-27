using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class LogicSocket : MonoBehaviour
{
    public enum GateType { AND, OR, NOT }

    [Header("Socket Settings")]
    public GateType requiredGate;

    [Header("Visual Feedback Indicator")]
    public Renderer indicatorRenderer;
    public Color defaultColor = Color.white;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    [Header("Inputs")]
    public bool inputA = false;
    public bool inputB = false;

    [HideInInspector]
    public bool isGateCorrect = false;

    private XRSocketInteractor socket;

    void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
    }

    void OnEnable()
    {
        socket.selectEntered.AddListener(OnGateInserted);
        socket.selectExited.AddListener(OnGateRemoved);
    }

    void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnGateInserted);
        socket.selectExited.RemoveListener(OnGateRemoved);
    }

    // Runs the mathematical logic calculation for this gate slot
    public bool GetOutput()
    {
        // CRITICAL: If the wrong physical block is placed inside, 
        // the socket stops transmitting electricity entirely (returns false)
        if (!isGateCorrect) return false;

        switch (requiredGate)
        {
            case GateType.AND:
                return inputA && inputB;
            case GateType.OR:
                return inputA || inputB;
            case GateType.NOT:
                return !inputA;
            default:
                return false;
        }
    }

    private void OnGateInserted(SelectEnterEventArgs args)
    {
        // Read the tag of whatever object the player just dropped inside
        string objectTag = args.interactableObject.transform.tag;

        // Verify if the block's real identity matches what this socket mathematically needs
        if (requiredGate == GateType.AND && objectTag == "ANDGate") isGateCorrect = true;
        else if (requiredGate == GateType.OR && objectTag == "ORGate") isGateCorrect = true;
        else if (requiredGate == GateType.NOT && objectTag == "NOTGate") isGateCorrect = true;
        else isGateCorrect = false; // It's a mismatch!

        // Update the visual indicator light color dynamically
        if (indicatorRenderer != null)
        {
            indicatorRenderer.material.color = isGateCorrect ? correctColor : wrongColor;
        }

        // Tell the central Circuit Manager to re-calculate the power grid math
        if (CircuitManager.Instance != null)
        {
            CircuitManager.Instance.UpdateCircuit();
        }
    }

    private void OnGateRemoved(SelectExitEventArgs args)
    {
        isGateCorrect = false;

        if (indicatorRenderer != null)
        {
            indicatorRenderer.material.color = defaultColor;
        }

        if (CircuitManager.Instance != null)
        {
            CircuitManager.Instance.UpdateCircuit();
        }
    }
}