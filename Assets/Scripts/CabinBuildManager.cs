using UnityEngine;
using TMPro;

public class CabinBuildManager : MonoBehaviour
{
    public static CabinBuildManager Instance;

    [Header("Cabin Objects")]
    public GameObject[] cabinParts;
    public GameObject finishedCabin;

    [Header("UI")]
    public GameObject elbowInstructionImage;
    public TextMeshProUGUI promptText;

    [Header("Build Settings")]
    public int repsNeeded = 5;

    public bool IsBuilding { get; private set; }

    private int currentReps = 0;
    private bool isComplete = false;
    private bool instructionsShowing = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        IsBuilding = false;
        instructionsShowing = false;

        foreach (GameObject part in cabinParts)
        {
            if (part != null)
                part.SetActive(false);
        }

        if (finishedCabin != null)
            finishedCabin.SetActive(false);

        if (elbowInstructionImage != null)
            elbowInstructionImage.SetActive(false);

        if (promptText != null)
            promptText.text = "Press B";
    }

    public void StartBuilding()
    {
        if (isComplete || instructionsShowing || IsBuilding) return;

        instructionsShowing = true;

        if (promptText != null)
            promptText.text = "";

        if (elbowInstructionImage != null)
            elbowInstructionImage.SetActive(true);

        Invoke(nameof(EnableBuildReps), 5f);
    }

    void EnableBuildReps()
    {
        instructionsShowing = false;
        IsBuilding = true;

        if (elbowInstructionImage != null)
            elbowInstructionImage.SetActive(false);

        if (promptText != null)
            promptText.text = "Press E";
    }

    public void AddBuildRep()
    {
        if (!IsBuilding || isComplete) return;

        currentReps++;

        if (promptText != null)
            promptText.text = "Rep " + currentReps + " / " + repsNeeded;

        // show only the first 4 rough cabin stages
        int index = currentReps - 1;

        if (index >= 0 && index < cabinParts.Length && currentReps < repsNeeded)
        {
            cabinParts[index].SetActive(true);
        }

        if (currentReps >= repsNeeded)
        {
            CompleteCabin();
        }
    }

    public void CompleteCabin()
    {
        if (isComplete) return;

        isComplete = true;
        IsBuilding = false;

        foreach (GameObject part in cabinParts)
        {
            if (part != null)
                part.SetActive(false);
        }

        if (finishedCabin != null)
            finishedCabin.SetActive(true);

        if (elbowInstructionImage != null)
            elbowInstructionImage.SetActive(false);

        if (promptText != null)
            promptText.text = "Cabin complete!";
    }
}