using UnityEngine;

public class CircuitManager : MonoBehaviour
{
    public static CircuitManager Instance;

    [Header("Initial Inputs")]
    public bool inputA = true;
    public bool inputB = true;
    public bool inputC = false;

    [Header("7 Sockets mapped to your drawing")]
    public LogicSocket socket1; // Top-Left AND (Takes Input A & B)
    public LogicSocket socket2; // Middle-Left OR (Takes Input B & C)
    public LogicSocket socket3; // Bottom-Left AND (Takes Input B & C)
    public LogicSocket socket4; // Middle-Right AND (Takes Socket 2 & Socket 3)
    public LogicSocket socket5; // Final OR (Takes Socket 1 & Socket 4)
    // Add socket6 and socket7 based on your full map expanding outward!

    [Header("Win Condition Target")]
    public GameObject teleportZone;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void UpdateCircuit()
    {
        // 1. Send hardcoded level inputs to the first layer of sockets
        if (socket1) { socket1.inputA = inputA; socket1.inputB = inputB; }
        if (socket2) { socket2.inputA = inputB; socket2.inputB = inputC; }
        if (socket3) { socket3.inputA = inputB; socket3.inputB = inputC; }

        // 2. Feed the outputs of Layer 1 into Layer 2
        if (socket4 && socket2 && socket3)
        {
            socket4.inputA = socket2.GetOutput();
            socket4.inputB = socket3.GetOutput();
        }

        // 3. Feed into the Final Gate (Socket 5)
        if (socket5 && socket1 && socket4)
        {
            socket5.inputA = socket1.GetOutput();
            socket5.inputB = socket4.GetOutput();
        }

        // 4. Evaluate if final output Q is TRUE
        bool finalOutputQ = socket5 ? socket5.GetOutput() : false;

        Debug.Log("Current Output Q status: " + finalOutputQ);

        // Check overall puzzle win condition: All gates correct AND circuit path is powered
        bool allGatesCorrect = CheckAllGatesCorrect();

        if (finalOutputQ && allGatesCorrect)
        {
            teleportZone.SetActive(true);
        }
        else
        {
            teleportZone.SetActive(false);
        }
    }

    private bool CheckAllGatesCorrect()
    {
        // Add all your 7 sockets here to make sure they aren't empty/wrong
        if (!socket1 || !socket1.isGateCorrect) return false;
        if (!socket2 || !socket2.isGateCorrect) return false;
        if (!socket3 || !socket3.isGateCorrect) return false;
        if (!socket4 || !socket4.isGateCorrect) return false;
        if (!socket5 || !socket5.isGateCorrect) return false;
        return true;
    }
}