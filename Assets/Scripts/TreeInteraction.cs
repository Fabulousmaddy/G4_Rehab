using System.Collections;
using UnityEngine;

public class TreeInteraction : MonoBehaviour
{
    public GameObject treeObject;
    public int repsNeeded = 5;
    public GameObject twistInstructionImage;
    public GameObject logPileObject;
    public bool showTutorial = true;
    public int treeIndex = 1;

    private int currentReps = 0;
    private bool playerInRange = false;
    private bool treeCompleted = false;
    private bool instructionPlaying = false;
    private bool tutorialFinished = false;

    private Vector3 originalRotation;

    void Start()
    {
        if (treeObject != null)
            originalRotation = treeObject.transform.eulerAngles;

        if (twistInstructionImage != null)
            twistInstructionImage.SetActive(false);

        if (logPileObject != null)
            logPileObject.SetActive(false);

        if (!showTutorial)
            tutorialFinished = true;
    }

    void Update()
    {
        if (treeCompleted) return;

        if (playerInRange && Input.GetKeyDown(KeyCode.Return))
        {
            if (TreeSequenceManager.Instance != null)
            {
                if (TreeSequenceManager.Instance.GetCurrentTreeIndex() != treeIndex)
                    return;
            }

            if (showTutorial && !tutorialFinished && !instructionPlaying)
            {
                StartCoroutine(ShowTutorial());
                return;
            }

            if (instructionPlaying) return;

            currentReps++;

            if (UIManager.Instance != null)
                UIManager.Instance.SetInstruction("Twist: " + currentReps + "/" + repsNeeded, 2f);

            UpdateTreeVisual();

            if (currentReps >= repsNeeded)
            {
                CompleteTree();
            }
        }
    }

    private void CompleteTree()
    {
        treeCompleted = true;

        if (UIManager.Instance != null)
            UIManager.Instance.SetInstruction("Collect the logs", 3f);

        if (treeObject != null)
            treeObject.SetActive(false);

        if (logPileObject != null)
        {
            logPileObject.SetActive(true);

            foreach (Transform child in logPileObject.transform)
            {
                child.gameObject.SetActive(true);
            }
        }
        else
        {
            Debug.LogWarning("NO LOG PILE ASSIGNED on object: " + gameObject.name, this);
        }

        if (TreeSequenceManager.Instance != null)
            TreeSequenceManager.Instance.CompleteTree(treeIndex);
    }

    private IEnumerator ShowTutorial()
    {
        instructionPlaying = true;

        if (UIManager.Instance != null)
            UIManager.Instance.HideInstruction();

        if (twistInstructionImage != null)
            twistInstructionImage.SetActive(true);

        yield return new WaitForSeconds(5f);

        if (twistInstructionImage != null)
            twistInstructionImage.SetActive(false);

        tutorialFinished = true;
        instructionPlaying = false;

        if (UIManager.Instance != null)
            UIManager.Instance.SetInstruction("Press OK to Begin chopping", 3f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;

        if (TreeSequenceManager.Instance != null)
        {
            if (TreeSequenceManager.Instance.GetCurrentTreeIndex() != treeIndex)
                return;
        }

        if (UIManager.Instance != null)
        {
            if (showTutorial && !tutorialFinished)
                UIManager.Instance.SetInstruction("Press OK to begin chopping", 3f);
            else
                UIManager.Instance.SetInstruction("Press OK to begin chopping", 3f);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;

        if (twistInstructionImage != null)
            twistInstructionImage.SetActive(false);

        instructionPlaying = false;
    }

    private void UpdateTreeVisual()
    {
        if (treeObject == null) return;

        float tiltAmount = (float)currentReps / repsNeeded * 25f;

        treeObject.transform.eulerAngles = new Vector3(
            tiltAmount,
            originalRotation.y,
            originalRotation.z
        );
    }
}