using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int logCount = 0;
    public int logsNeededToBuild = 3;

    public void AddLogs(int amount)
    {
        logCount += amount;
        Debug.Log("Logs collected: " + logCount);
    }

    public bool HasEnoughLogsToBuild()
    {
        return logCount >= logsNeededToBuild;
    }
}