
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ObjectHighlight : MonoBehaviour
{
    public GameObject outlineObject;

    private XRGrabInteractable grabInteractable;
    private int hoverCount = 0;
    private bool isSelected = false;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        MeshFilter modelMesh = GetComponent<MeshFilter>();
        MeshFilter outlineMesh = outlineObject.GetComponent<MeshFilter>();

        if (modelMesh != null && outlineMesh != null)
        {
            outlineMesh.sharedMesh = modelMesh.sharedMesh;
        }

        outlineObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (grabInteractable == null)
            return;

        grabInteractable.hoverEntered.AddListener(OnHoverEntered);
        grabInteractable.hoverExited.AddListener(OnHoverExited);
        grabInteractable.selectEntered.AddListener(OnSelectEntered);
        grabInteractable.selectExited.AddListener(OnSelectExited);
    }

    private void OnDisable()
    {
        if (grabInteractable == null)
            return;

        grabInteractable.hoverEntered.RemoveListener(OnHoverEntered);
        grabInteractable.hoverExited.RemoveListener(OnHoverExited);
        grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
        grabInteractable.selectExited.RemoveListener(OnSelectExited);

        if (outlineObject != null)
            outlineObject.SetActive(false);
    }

    private void OnHoverEntered(HoverEnterEventArgs args)
    {
        hoverCount++;
        UpdateOutline();
    }

    private void OnHoverExited(HoverExitEventArgs args)
    {
        hoverCount = Mathf.Max(0, hoverCount - 1);
        UpdateOutline();
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        isSelected = true;
        UpdateOutline();
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        isSelected = false;
        UpdateOutline();
    }

    private void UpdateOutline()
    {
        if (outlineObject != null)
            outlineObject.SetActive(hoverCount > 0 && !isSelected);
    }
}
