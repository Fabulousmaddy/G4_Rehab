using UnityEngine;

public class TreeSequenceManager : MonoBehaviour
{
    public static TreeSequenceManager Instance;

    [Header("Arrows")]
    public GameObject arrowTree1;
    public GameObject arrowLog1;
    public GameObject arrowTree2;
    public GameObject arrowLog2;
    public GameObject arrowTree3;
    public GameObject arrowLog3;
    public GameObject arrowBuildSite;

    private int currentStep = 0;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateSequence();
    }

    public int GetCurrentTreeIndex()
    {
        if (currentStep == 0) return 1;
        if (currentStep == 2) return 2;
        if (currentStep == 4) return 3;

        return -1;
    }

    public int GetCurrentLogIndex()
    {
        if (currentStep == 1) return 1;
        if (currentStep == 3) return 2;
        if (currentStep == 5) return 3;

        return -1;
    }

    public bool CanBuild()
    {
        return currentStep >= 6;
    }

    public void CompleteTree(int treeIndex)
    {
        Debug.Log("CompleteTree called with treeIndex: " + treeIndex);
        Debug.Log("Current expected tree index: " + GetCurrentTreeIndex());

        if (GetCurrentTreeIndex() != treeIndex)
        {
            Debug.LogWarning("Wrong tree completed. Sequence did not move.");
            return;
        }

        currentStep++;
        Debug.Log("Tree complete. Current step is now: " + currentStep);

        UpdateSequence();
    }

    public void CompleteLog(int logIndex)
    {
        Debug.Log("CompleteLog called with logIndex: " + logIndex);
        Debug.Log("Current expected log index: " + GetCurrentLogIndex());

        if (GetCurrentLogIndex() != logIndex)
        {
            Debug.LogWarning("Wrong log collected. Sequence did not move.");
            return;
        }

        currentStep++;
        Debug.Log("Log complete. Current step is now: " + currentStep);

        UpdateSequence();
    }

    private void UpdateSequence()
    {
        Debug.Log("Updating sequence. Current step: " + currentStep);

        HideAllArrows();

        if (currentStep == 0)
        {
            ShowArrow(arrowTree1);
            ShowSign("Walk to Tree 1", 3f);
        }
        else if (currentStep == 1)
        {
            ShowArrow(arrowLog1);
            ShowSign("Collect the logs", 3f);
        }
        else if (currentStep == 2)
        {
            ShowArrow(arrowTree2);
            ShowSign("Walk to Tree 2", 3f);
        }
        else if (currentStep == 3)
        {
            ShowArrow(arrowLog2);
            ShowSign("Collect the logs", 3f);
        }
        else if (currentStep == 4)
        {
            ShowArrow(arrowTree3);
            ShowSign("Walk to Tree 3", 3f);
        }
        else if (currentStep == 5)
        {
            ShowArrow(arrowLog3);
            ShowSign("Collect the logs", 3f);
        }
        else if (currentStep >= 6)
        {
            ShowArrow(arrowBuildSite);
            ShowSign("Go to the building site", 4f);
        }
    }

    private void ShowSign(string message, float seconds)
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetInstruction(message, seconds);
        }
    }

    private void HideAllArrows()
    {
        SetArrow(arrowTree1, false);
        SetArrow(arrowLog1, false);
        SetArrow(arrowTree2, false);
        SetArrow(arrowLog2, false);
        SetArrow(arrowTree3, false);
        SetArrow(arrowLog3, false);
        SetArrow(arrowBuildSite, false);
    }

    private void ShowArrow(GameObject arrow)
    {
        if (arrow == null)
        {
            Debug.LogWarning("Missing arrow for current step: " + currentStep);
            return;
        }

        arrow.SetActive(true);
        Debug.Log("Showing arrow: " + arrow.name);
    }

    private void SetArrow(GameObject arrow, bool active)
    {
        if (arrow != null)
        {
            arrow.SetActive(active);
        }
    }
}