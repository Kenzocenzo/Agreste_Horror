
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class FuseSlot : MonoBehaviour
{
    public Transform snapPoint;
    public XRGrabInteractable startingFuse;

    private XRGrabInteractable currentFuse;
    public XRGrabInteractable CurrentFuse => currentFuse;
    private XRGrabInteractable trackedFuse;

    private bool isInsideSlot;

    private void Start()
    {
        if (startingFuse != null)
        {
            trackedFuse = startingFuse;
            currentFuse = startingFuse;
            isInsideSlot = true;

            RegisterFuse(startingFuse);
            SnapFuse(startingFuse);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        XRGrabInteractable fuse =
            other.GetComponentInParent<XRGrabInteractable>();

        if (fuse == null)
            return;

        if (currentFuse != null && currentFuse != fuse)
            return;

        trackedFuse = fuse;
        isInsideSlot = true;

        RegisterFuse(fuse);

        
        if (!fuse.isSelected && currentFuse == null)
        {
            SnapFuse(fuse);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        XRGrabInteractable fuse =
            other.GetComponentInParent<XRGrabInteractable>();

        if (fuse != trackedFuse)
            return;

        isInsideSlot = false;

        if (!fuse.isSelected && currentFuse != fuse)
        {
            UnregisterFuse(fuse);
            trackedFuse = null;
        }
    }

    private void OnFuseGrabbed(SelectEnterEventArgs args)
    {
        XRGrabInteractable fuse =
            args.interactableObject as XRGrabInteractable;

        if (fuse == null)
            return;

        if (currentFuse == fuse)
        {
            currentFuse = null;
        }

        Rigidbody rb = fuse.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }


    private void OnFuseReleased(SelectExitEventArgs args)
    {
        XRGrabInteractable fuse =
            args.interactableObject as XRGrabInteractable;

        if (fuse == null)
            return;

        if (fuse == trackedFuse &&
            isInsideSlot &&
            currentFuse == null)
        {
            SnapFuse(fuse);
        }
        else
        {

            Rigidbody rb = fuse.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            UnregisterFuse(fuse);

            if (trackedFuse == fuse)
                trackedFuse = null;
        }
    }



    private void SnapFuse(XRGrabInteractable fuse)
    {
        if (snapPoint == null || fuse == null)
            return;

        // Informujemy FreezeUntilFirstDrop, ¿e bezpiecznik trafi³ do slotu.
        FreezeUntilFirstDrop freeze =
            fuse.GetComponent<FreezeUntilFirstDrop>();

        if (freeze != null)
            freeze.MarkPlacedInSlot();

        Rigidbody rb = fuse.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        fuse.transform.SetPositionAndRotation(
            snapPoint.position,
            snapPoint.rotation
        );

        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        currentFuse = fuse;
        trackedFuse = fuse;
        isInsideSlot = true;

        RegisterFuse(fuse);
    }


    private void RegisterFuse(XRGrabInteractable fuse)
    {
        fuse.selectEntered.RemoveListener(OnFuseGrabbed);
        fuse.selectExited.RemoveListener(OnFuseReleased);

        fuse.selectEntered.AddListener(OnFuseGrabbed);
        fuse.selectExited.AddListener(OnFuseReleased);
    }

    private void UnregisterFuse(XRGrabInteractable fuse)
    {
        fuse.selectEntered.RemoveListener(OnFuseGrabbed);
        fuse.selectExited.RemoveListener(OnFuseReleased);
    }

    private void OnDisable()
    {
        if (trackedFuse != null)
            UnregisterFuse(trackedFuse);
    }
}
