
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SimonSaysManager : MonoBehaviour
{
    [Header("Przyciski")]
    public SimonSaysButton[] buttons;

    [Header("Lampki rund")]
    public SimonSaysRoundLamp[] roundLamps;

    [Header("Sekwencja")]
    public int[] sequence = { 3, 1, 4, 5, 5 };

    [Header("Czasy")]
    public float idleInterval = 3f;
    public float startDelay = 1f;
    public float flashDuration = 0.5f;
    public float sequenceInterval = 0.5f;
    public float errorFlashSpeed = 0.15f;

    [Header("Po ukoñczeniu")]
    public UnityEvent onCompleted;

    private enum GameState { Idle, Showing, Input, Error, Complete }
    private GameState state = GameState.Idle;

    private int inputIndex = 0;
    private int currentRoundLength = 0;
    private Coroutine currentRoutine;

    private XRSimpleInteractable[] interactables;

    private void Start()
    {
        interactables = new XRSimpleInteractable[buttons.Length];

        for (int i = 0; i < buttons.Length; i++)
            interactables[i] = buttons[i].GetComponent<XRSimpleInteractable>();

        SetAllButtons(false);
        SetAllLamps(false);
        SetButtonsInteractable(true);

        currentRoutine = StartCoroutine(IdleRoutine());
    }

    private void SetButtonsInteractable(bool enabled)
    {
        foreach (XRSimpleInteractable interactable in interactables)
        {
            if (interactable != null)
                interactable.enabled = enabled;
        }
    }

    private IEnumerator IdleRoutine()
    {
        while (state == GameState.Idle)
        {
            yield return new WaitForSeconds(idleInterval);

            if (state != GameState.Idle)
                yield break;

            SetButtonVisual(sequence[0], true);
            yield return new WaitForSeconds(flashDuration);
            SetButtonVisual(sequence[0], false);
        }
    }

    public void PressButton(int buttonNumber)
    {
        if (state == GameState.Complete ||
            state == GameState.Showing ||
            state == GameState.Error)
            return;

        if (state == GameState.Idle)
        {
            if (buttonNumber == sequence[0])
            {
                SetLamp(0, true);
                StartRound(2);
            }
            else
                StartError();

            return;
        }

        if (state == GameState.Input)
        {
            if (buttonNumber != sequence[inputIndex])
            {
                StartError();
                return;
            }

            inputIndex++;

            if (inputIndex >= currentRoundLength)
            {
                SetLamp(currentRoundLength - 1, true);

                if (currentRoundLength >= sequence.Length)
                    CompleteGame();
                else
                    StartRound(currentRoundLength + 1);
            }
        }
    }

    private void StartRound(int length)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoundLength = length;
        inputIndex = 0;
        state = GameState.Showing;

        SetButtonsInteractable(false);
        currentRoutine = StartCoroutine(ShowSequence());
    }

    private IEnumerator ShowSequence()
    {
        yield return new WaitForSeconds(startDelay);

        for (int i = 0; i < currentRoundLength; i++)
        {
            SetButtonVisual(sequence[i], true);
            yield return new WaitForSeconds(flashDuration);
            SetButtonVisual(sequence[i], false);
            yield return new WaitForSeconds(sequenceInterval);
        }

        state = GameState.Input;
        SetButtonsInteractable(true);
    }

    private void StartError()
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        state = GameState.Error;
        SetButtonsInteractable(false);
        currentRoutine = StartCoroutine(ErrorRoutine());
    }

    private IEnumerator ErrorRoutine()
    {
        SetAllLamps(false);
        for (int i = 0; i < 6; i++)
        {
            SetAllButtons(true);
            yield return new WaitForSeconds(errorFlashSpeed);

            SetAllButtons(false);
            yield return new WaitForSeconds(errorFlashSpeed);
        }

    

        inputIndex = 0;
        currentRoundLength = 0;
        state = GameState.Idle;

        SetButtonsInteractable(true);
        currentRoutine = StartCoroutine(IdleRoutine());
    }

    private void CompleteGame()
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        state = GameState.Complete;
        SetButtonsInteractable(false);
        SetAllButtons(true);
        onCompleted.Invoke();
    }

    private void SetButtonVisual(int number, bool active)
    {
        if (number < 1 || number > buttons.Length)
            return;

        buttons[number - 1].SetActiveVisual(active);
    }

    private void SetAllButtons(bool active)
    {
        foreach (SimonSaysButton button in buttons)
            button.SetActiveVisual(active);
    }

    private void SetLamp(int index, bool active)
    {
        if (index < 0 || index >= roundLamps.Length)
            return;

        roundLamps[index].SetActive(active);
    }

    private void SetAllLamps(bool active)
    {
        foreach (SimonSaysRoundLamp lamp in roundLamps)
            lamp.SetActive(active);
    }
}
