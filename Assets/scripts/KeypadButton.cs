using UnityEngine;

public class KeypadButton : MonoBehaviour
{
    public KeypadManager keypadManager;

    public bool isEnter = false;

    [Range(0, 9)]
    public int digit;

    public void OnPressed()
    {
        if (keypadManager == null)
            return;

        if (isEnter)
            keypadManager.SubmitCode();
        else
            keypadManager.PressDigit(digit);
    }
}