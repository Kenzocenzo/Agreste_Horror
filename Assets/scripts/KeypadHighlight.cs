using UnityEngine;

public class KeypadHighlight : MonoBehaviour
{
    public GameObject outlineObject;

    private void Awake()
    {
        MeshFilter modelMesh = GetComponent<MeshFilter>();
        MeshFilter outlineMesh = outlineObject.GetComponent<MeshFilter>();

        if (modelMesh != null && outlineMesh != null)
            outlineMesh.sharedMesh = modelMesh.sharedMesh;

        outlineObject.SetActive(false);
    }
}