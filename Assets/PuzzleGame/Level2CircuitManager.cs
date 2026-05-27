using UnityEngine;

public class Level2CircuitManager : MonoBehaviour
{
    // Unique static instance name so it won't conflict with Level 1
    public static Level2CircuitManager Instance;

    [Header("Initial Inputs")]
    public bool inputA = true;
    public bool inputB = true;
    public bool inputC = false;

    [Header("4 Sockets (Level 2 Layout)")]
    [Tooltip("Top-Left AND Gate (Takes raw Input A & B)")]
    public LogicSocket topAndSocket;

    [Tooltip("Bottom-Left AND Gate (Takes raw Input A & B)")]
    public LogicSocket bottomAndSocket;

    [Tooltip("Middle OR Gate (Takes Bottom AND Output & raw Input C)")]
    public LogicSocket middleOrSocket;

    [Tooltip("Final Right OR Gate (Takes Top AND Output & Middle OR Output)")]
    public LogicSocket finalOrSocket;

    [Header("Win Condition Target")]
    public GameObject teleportZone;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        // Force the portal to turn off immediately when the level loads
        if (teleportZone != null)
        {
            teleportZone.SetActive(false);
        }

        // Run an initial calculation check to make sure everything is locked down
        UpdateCircuit();
    }

    public void UpdateCircuit()
    {
        // 1. Send raw inputs directly to the first layer of gates (Top and Bottom ANDs)
        if (topAndSocket)
        {
            topAndSocket.inputA = inputA;
            topAndSocket.inputB = inputB;
        }

        if (bottomAndSocket)
        {
            bottomAndSocket.inputA = inputA;
            bottomAndSocket.inputB = inputB;
        }

        // 2. Feed Bottom AND output along with Input C into the Middle OR Gate
        if (middleOrSocket && bottomAndSocket)
        {
            middleOrSocket.inputA = bottomAndSocket.GetOutput();
            middleOrSocket.inputB = inputC;
        }

        // 3. Feed Top AND output and Middle OR output into the Final Right OR Gate
        if (finalOrSocket && topAndSocket && middleOrSocket)
        {
            finalOrSocket.inputA = topAndSocket.GetOutput();
            finalOrSocket.inputB = middleOrSocket.GetOutput();
        }

        // 4. Evaluate if the final circuit resolves to TRUE
        bool finalOutputQ = finalOrSocket ? finalOrSocket.GetOutput() : false;

        Debug.Log("Level 2 Output Q status: " + finalOutputQ);

        // Verify that all 4 sockets contain the correct blocks and the path resolves successfully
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
        if (!topAndSocket || !topAndSocket.isGateCorrect) return false;
        if (!bottomAndSocket || !bottomAndSocket.isGateCorrect) return false;
        if (!middleOrSocket || !middleOrSocket.isGateCorrect) return false;
        if (!finalOrSocket || !finalOrSocket.isGateCorrect) return false;

        return true;
    }
}