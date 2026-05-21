using UnityEngine;

public class BuildZone : MonoBehaviour
{
    private bool playerInZone = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("BuildZone entered by: " + other.name);

        if (!IsPlayer(other)) return;

        playerInZone = true;
        Debug.Log("Player ENTERED build zone");

        if (TreeSequenceManager.Instance != null && TreeSequenceManager.Instance.CanBuild())
        {
            if (UIManager.Instance != null)
                UIManager.Instance.SetInstruction("Press OK to build", 3f);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!IsPlayer(other)) return;

        playerInZone = true;
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("BuildZone exited by: " + other.name);

        if (!IsPlayer(other)) return;

        playerInZone = false;
        Debug.Log("Player EXITED build zone");

        if (UIManager.Instance != null)
            UIManager.Instance.HideInstruction();
    }

    private bool IsPlayer(Collider other)
    {
        // Checks the object itself
        if (other.CompareTag("Player"))
            return true;

        // Checks the parent player object, useful when legs/arms have colliders
        if (other.GetComponentInParent<PlayerMovement>() != null)
            return true;

        return false;
    }

    public bool IsPlayerInZone()
    {
        return playerInZone;
    }
}