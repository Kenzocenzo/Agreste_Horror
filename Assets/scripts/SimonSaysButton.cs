
using UnityEngine;
using System.Collections;

public class SimonSaysButton : MonoBehaviour
{
    public SimonSaysManager manager;
    [Range(1, 9)]
    public int buttonNumber = 1;

    public float clickFlashDuration = 0.15f;

    private GameObject normalModel;
    private GameObject activeModel;

    private bool sequenceActive = false;
    private Coroutine clickRoutine;

    private void Awake()
    {
        normalModel = transform.Find("NormalModel").gameObject;
        activeModel = transform.Find("ActiveModel").gameObject;

        SetActiveVisual(false);
    }

    public void OnPressed()

    {
        Debug.Log("KLIKNIÊTO KLAWIATURÊ");
        if (clickRoutine != null)
            StopCoroutine(clickRoutine);

        clickRoutine = StartCoroutine(ClickFlash());

        if (manager != null)
            manager.PressButton(buttonNumber);
    }

    private IEnumerator ClickFlash()
    {
        activeModel.SetActive(true);
        normalModel.SetActive(false);

        yield return new WaitForSeconds(clickFlashDuration);

        SetActiveVisual(sequenceActive);
        clickRoutine = null;
    }

    public void SetActiveVisual(bool active)
    {
        sequenceActive = active;

        if (normalModel == null || activeModel == null)
            return;

        normalModel.SetActive(!active);
        activeModel.SetActive(active);
    }
}
