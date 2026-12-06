
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class FuseBoxManager : MonoBehaviour
{
    [Header("Slots - od lewej do prawej")]
    public FuseSlot[] slots;

    [Header("Poprawna kolejnoœæ bezpieczników")]
    public XRGrabInteractable[] correctFuseOrder;

    [Header("Event po rozwi¹zaniu")]
    public UnityEvent puzzleSolved;

    private bool isSolved;

    private void Update()
    {
        if (isSolved)
            return;

        if (CheckCorrectOrder())
        {
            isSolved = true;

            LockAllFuses();

            puzzleSolved.Invoke();

            Debug.Log("Fuse puzzle solved!");
        }
    }

    private bool CheckCorrectOrder()
    {
        if (slots == null || correctFuseOrder == null)
            return false;

        if (slots.Length != correctFuseOrder.Length)
            return false;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null || correctFuseOrder[i] == null)
                return false;

            if (slots[i].CurrentFuse != correctFuseOrder[i])
                return false;
        }

        return true;
    }
    private void LockAllFuses()
    {
        foreach (FuseSlot slot in slots)
        {
            if (slot == null || slot.CurrentFuse == null)
                continue;

            XRGrabInteractable fuse = slot.CurrentFuse;

            // Wy³¹cza mo¿liwoœæ chwytania
            fuse.enabled = false;

            // Wy³¹cza podœwietlenie outline
            ObjectHighlight highlight =
                fuse.GetComponentInChildren<ObjectHighlight>(true);

            if (highlight != null)
                highlight.enabled = false;
        }
    }
}
