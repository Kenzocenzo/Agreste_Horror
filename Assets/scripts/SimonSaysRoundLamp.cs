
using UnityEngine;

public class SimonSaysRoundLamp : MonoBehaviour
{
    private GameObject normalModel;
    private GameObject activeModel;

    private void Awake()
    {
        normalModel = transform.Find("NormalModel").gameObject;
        activeModel = transform.Find("ActiveModel").gameObject;

        SetActive(false);
    }

    public void SetActive(bool active)
    {
        normalModel.SetActive(!active);
        activeModel.SetActive(active);
    }
}
