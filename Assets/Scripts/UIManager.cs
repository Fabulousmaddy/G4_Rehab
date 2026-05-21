using TMPro;
using UnityEngine;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject instructionSign;   // the whole sign panel
    public TMP_Text instructionText;     // the text

    private Coroutine hideCoroutine;

    private void Awake()
    {
        Instance = this;

        if (instructionSign != null)
            instructionSign.SetActive(false);
    }

    public void SetInstruction(string message, float duration = 0f)
    {
        if (instructionText == null || instructionSign == null) return;

        instructionText.text = message;
        instructionSign.SetActive(true);

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        if (duration > 0f)
        {
            hideCoroutine = StartCoroutine(HideInstructionAfterDelay(duration));
        }
    }

    public void HideInstruction()
    {
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        if (instructionSign != null)
        {
            instructionSign.SetActive(false);
        }
    }

    private IEnumerator HideInstructionAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (instructionSign != null)
        {
            instructionSign.SetActive(false);
        }
    }
}