
using UnityEngine;

public class MonitorModelSwap : MonoBehaviour
{
    public GameObject inactiveMonitor;
    public GameObject activeMonitor;

    public void ActivateSolvedScreen()
    {
        if (inactiveMonitor != null)
            inactiveMonitor.SetActive(false);

        if (activeMonitor != null)
            activeMonitor.SetActive(true);
    }
}
