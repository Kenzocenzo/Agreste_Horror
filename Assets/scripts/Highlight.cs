using UnityEngine;

public class Highlight : MonoBehaviour
{
    public GameObject originObject;
    public GameObject outlineObject;

    private void Awake()
    {
        MeshFilter modelMesh;
        MeshFilter outlineMesh;
        
        if (originObject != null)
        {
            Debug.Log(originObject);
            modelMesh = originObject.GetComponent<MeshFilter>();
            outlineMesh = outlineObject.GetComponent<MeshFilter>();
            outlineMesh.transform.localRotation = originObject.transform.localRotation;
            outlineMesh.transform.localScale = originObject.transform.localScale*1.03f;
        }
        else {
            modelMesh = GetComponent<MeshFilter>();
            outlineMesh = outlineObject.GetComponent<MeshFilter>();
        }        
        if (modelMesh != null && outlineMesh != null)
            outlineMesh.sharedMesh = modelMesh.sharedMesh;

        outlineObject.SetActive(false);
    }
}