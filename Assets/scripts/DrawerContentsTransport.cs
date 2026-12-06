
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DrawerContentsTransport : MonoBehaviour
{
    public Transform drawer;

    private Vector3 lastDrawerPosition;

    private Dictionary<XRGrabInteractable, HashSet<Collider>> contents
        = new Dictionary<XRGrabInteractable, HashSet<Collider>>();

    private void Awake()
    {
        if (drawer == null)
            drawer = transform.parent;

        lastDrawerPosition = drawer.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        XRGrabInteractable item =
            other.GetComponentInParent<XRGrabInteractable>();

        if (item == null)
            return;

        if (!contents.ContainsKey(item))
            contents[item] = new HashSet<Collider>();

        contents[item].Add(other);
    }

    private void OnTriggerExit(Collider other)
    {
        XRGrabInteractable item =
            other.GetComponentInParent<XRGrabInteractable>();

        if (item == null || !contents.ContainsKey(item))
            return;

        contents[item].Remove(other);

        if (contents[item].Count == 0)
            contents.Remove(item);
    }

    private void LateUpdate()
    {
        Vector3 movement = drawer.position - lastDrawerPosition;

        foreach (var item in contents.Keys)
        {
            if (item == null || item.isSelected)
                continue;

            Rigidbody rb = item.GetComponent<Rigidbody>();

            if (rb != null)
                rb.position += movement;
            else
                item.transform.position += movement;
        }

        lastDrawerPosition = drawer.position;
    }
}
