
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DrawerInteraction : MonoBehaviour
{
    public XRSimpleInteractable handleInteractable;

    public Transform movementController;

    public float maxOpenDistance = 0.4f;
    public float maxCloseDistance = 0f;
    private Transform activeInteractor;
    private bool isGrabbed = false;
    private float grabStartControllerZ;
    private float grabStartDrawerZ;

    private void OnEnable()
    {
        handleInteractable.selectEntered.AddListener(OnGrab);
        handleInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        handleInteractable.selectEntered.RemoveListener(OnGrab);
        handleInteractable.selectExited.RemoveListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        isGrabbed = true;

        activeInteractor = args.interactorObject.transform;

        grabStartControllerZ =
    transform.parent.InverseTransformPoint(activeInteractor.position).z;
        grabStartDrawerZ = transform.localPosition.z;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = false;
    }

    private void Update()
    {
        if (!isGrabbed)
            return;

        float controllerZ =
    transform.parent.InverseTransformPoint(activeInteractor.position).z;

        float movement = controllerZ - grabStartControllerZ;

        float newZ = Mathf.Clamp(
            grabStartDrawerZ + movement,
            maxCloseDistance,
            maxOpenDistance
        );

        Vector3 position = transform.localPosition;
        position.z = newZ;
        transform.localPosition = position;
    }
}
