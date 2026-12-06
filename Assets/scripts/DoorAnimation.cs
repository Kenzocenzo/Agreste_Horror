
using UnityEngine;
using System.Collections;

public class DoorAnimation : MonoBehaviour
{
    public float openDistance = 2f;
    public float openDuration = 2f;

    private bool isOpen = false;

    public void OpenDoor()
    {
        if (isOpen)
            return;

        isOpen = true;
        StartCoroutine(OpenAnimation());
    }

    private IEnumerator OpenAnimation()
    {
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + Vector3.up * openDistance;

        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / openDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        transform.position = targetPosition;
    }
}
