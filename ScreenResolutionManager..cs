using UnityEngine;

public class ScreenResolutionManager : MonoBehaviour
{
    void Start()
    {
        // Set custom resolution for PC testing (not for mobile)
        Screen.SetResolution(1920, 1080, true);
    }
}
