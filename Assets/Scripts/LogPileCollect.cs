using UnityEngine;

public class LogPileCollect : MonoBehaviour
{
    public int logsToGive = 1;
    public int logIndex = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (TreeSequenceManager.Instance != null)
        {
            if (TreeSequenceManager.Instance.GetCurrentLogIndex() != logIndex)
                return;
        }

        PlayerInventory inventory = other.GetComponent<PlayerInventory>();

        if (inventory != null)
        {
            inventory.AddLogs(logsToGive);
        }

        if (TreeSequenceManager.Instance != null)
        {
            TreeSequenceManager.Instance.CompleteLog(logIndex);
        }

        gameObject.SetActive(false);
    }
}