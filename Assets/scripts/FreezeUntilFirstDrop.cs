
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRGrabInteractable))]
public class FreezeUntilFirstDrop : MonoBehaviour
{
    [Header("Physics")]
    public bool freezeUntilFirstDrop = false;

    private Rigidbody rb;
    private XRGrabInteractable grabInteractable;
    private bool hasBeenGrabbed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (freezeUntilFirstDrop)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    private void OnEnable()
    {
        if (grabInteractable == null)
            grabInteractable = GetComponent<XRGrabInteractable>();

        grabInteractable.selectEntered.AddListener(OnGrabbed);
        grabInteractable.selectExited.AddListener(OnReleased);
    }

    private void OnDisable()
    {
        if (grabInteractable == null)
            return;

        grabInteractable.selectEntered.RemoveListener(OnGrabbed);
        grabInteractable.selectExited.RemoveListener(OnReleased);
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        if (freezeUntilFirstDrop)
            hasBeenGrabbed = true;
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (!freezeUntilFirstDrop || !hasBeenGrabbed)
            return;

        StartCoroutine(RestorePhysics());
    }

    private IEnumerator RestorePhysics()
    {
        yield return null;

        // Jeœli bezpiecznik trafi³ do slotu, nie przywracamy fizyki.
        if (!freezeUntilFirstDrop || grabInteractable.isSelected)
            yield break;

        rb.isKinematic = false;
        rb.useGravity = true;

        freezeUntilFirstDrop = false;
    }

    public void MarkPlacedInSlot()
    {
        freezeUntilFirstDrop = false;
        hasBeenGrabbed = false;
    }
}
