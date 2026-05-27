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

    void Start()
    {
        // Safe Default: Force the socket to be marked incorrect at spawn 
        // until a physical block is dropped inside.
        isGateCorrect = false;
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
        // If empty or incorrect block, do not transmit electricity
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
        string objectTag = args.interactableObject.transform.tag;

        // Verify if the block matches the socket requirements
        if (requiredGate == GateType.AND && objectTag == "ANDGate") isGateCorrect = true;
        else if (requiredGate == GateType.OR && objectTag == "ORGate") isGateCorrect = true;
        else if (requiredGate == GateType.NOT && objectTag == "NOTGate") isGateCorrect = true;
        else isGateCorrect = false;

        if (indicatorRenderer != null)
        {
            indicatorRenderer.material.color = isGateCorrect ? correctColor : wrongColor;
        }

        // ALERT SYSTEM: Dynamically alert whichever level manager is alive in the scene
        NotifyActiveCircuitManager();
    }

    private void OnGateRemoved(SelectExitEventArgs args)
    {
        isGateCorrect = false;

        if (indicatorRenderer != null)
        {
            indicatorRenderer.material.color = defaultColor;
        }

        NotifyActiveCircuitManager();
    }

    // Helper method to ping the current level's manager script
    private void NotifyActiveCircuitManager()
    {
        // Check Level 1 Manager
        if (CircuitManager.Instance != null)
        {
            CircuitManager.Instance.UpdateCircuit();
        }

        // Check Level 2 Manager (1_CircuitManager)
        if (Level2CircuitManager.Instance != null)
        {
            Level2CircuitManager.Instance.UpdateCircuit();
        }
    }
}