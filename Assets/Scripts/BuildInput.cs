using UnityEngine;

public class BuildInput : MonoBehaviour
{
    public BuildZone buildZone;

    private void Start()
    {
        if (buildZone == null)
            buildZone = FindFirstObjectByType<BuildZone>();

        if (buildZone == null)
            Debug.LogError("BuildInput: No BuildZone found in scene.");
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Return)) return;

        Debug.Log("ENTER pressed for build");

        if (buildZone == null)
        {
            Debug.LogError("BuildInput: BuildZone is missing.");
            return;
        }

        if (!buildZone.IsPlayerInZone())
        {
            Debug.LogWarning("BuildInput: Player is not in build zone.");
            return;
        }

        if (TreeSequenceManager.Instance == null)
        {
            Debug.LogError("BuildInput: TreeSequenceManager missing.");
            return;
        }

        if (!TreeSequenceManager.Instance.CanBuild())
        {
            Debug.LogWarning("BuildInput: You cannot build yet. Current sequence is not finished.");
            return;
        }

        if (CabinBuildManager.Instance == null)
        {
            Debug.LogError("BuildInput: CabinBuildManager missing.");
            return;
        }

        if (!CabinBuildManager.Instance.IsBuilding)
        {
            Debug.Log("BuildInput: Showing elbow instruction.");
            CabinBuildManager.Instance.StartBuilding();
        }
        else
        {
            Debug.Log("BuildInput: Adding build rep.");
            CabinBuildManager.Instance.AddBuildRep();
        }
    }
}