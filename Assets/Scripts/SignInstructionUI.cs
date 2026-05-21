using UnityEngine;
using TMPro;
using System.Collections;

public class SignInstructionUI : MonoBehaviour
{
    public GameObject signPanel;
    public TMP_Text instructionText;

    public void ShowMessage(string message, float seconds = 3f)
    {
        StopAllCoroutines();
        StartCoroutine(ShowRoutine(message, seconds));
    }

    private IEnumerator ShowRoutine(string message, float seconds)
    {
        signPanel.SetActive(true);
        instructionText.text = message;

        yield return new WaitForSeconds(seconds);

        signPanel.SetActive(false);
    }
}