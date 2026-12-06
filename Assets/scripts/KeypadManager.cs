using UnityEngine;
using TMPro;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class KeypadManager : MonoBehaviour
{
    [Header("Kod")]
    public string correctCode = "1234";

    [Header("Ekran")]
    public TMP_Text screenText;

    [Header("Przyciski")]
    public GameObject buttonsRoot;

    [Header("Akcja po poprawnym kodzie")]
    public UnityEvent onCorrectCode;

    private string enteredCode = "";
    private bool isUnlocked = false;

    private void Start()
    {
        UpdateScreen();
    }

    public void PressDigit(int digit)
    {
        if (isUnlocked || enteredCode.Length >= correctCode.Length)
            return;

        enteredCode += digit.ToString();
        UpdateScreen();
    }

    public void SubmitCode()
    {
        if (isUnlocked || enteredCode.Length != correctCode.Length)
            return;

        if (enteredCode == correctCode)
        {
            isUnlocked = true;

            if (screenText != null)
                screenText.text = new string('*', correctCode.Length);

            LockButtons();
            onCorrectCode.Invoke();
        }
        else
        {
            enteredCode = "";
            UpdateScreen();
        }
    }

    private void UpdateScreen()
    {
        if (screenText == null)
            return;

        screenText.text = enteredCode +
            new string('-', correctCode.Length - enteredCode.Length);
    }

    private void LockButtons()
    {
        if (buttonsRoot == null)
            return;

        XRSimpleInteractable[] buttons =
            buttonsRoot.GetComponentsInChildren<XRSimpleInteractable>();

        foreach (XRSimpleInteractable button in buttons)
        {
            button.enabled = false;
        }
    }
}