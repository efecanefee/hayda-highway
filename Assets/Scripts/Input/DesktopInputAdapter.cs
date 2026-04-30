using BmcArcade.Core;
using UnityEngine;

namespace BmcArcade.Input
{
    public class DesktopInputAdapter : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        [SerializeField] private bool activeInEditor = true;
        [SerializeField] private bool activeInStandalone = true;

        private void Update()
        {
            if (playerController == null || !ShouldRunForCurrentPlatform())
            {
                return;
            }

            bool left = UnityEngine.Input.GetKey(KeyCode.LeftArrow) || UnityEngine.Input.GetKey(KeyCode.A);
            bool right = UnityEngine.Input.GetKey(KeyCode.RightArrow) || UnityEngine.Input.GetKey(KeyCode.D);
            bool gas = UnityEngine.Input.GetKey(KeyCode.UpArrow) || UnityEngine.Input.GetKey(KeyCode.W);
            bool brake = UnityEngine.Input.GetKey(KeyCode.DownArrow) || UnityEngine.Input.GetKey(KeyCode.S) || UnityEngine.Input.GetKey(KeyCode.Space);

            playerController.SetSteerLeft(left);
            playerController.SetSteerRight(right);
            playerController.SetGas(gas);
            playerController.SetBrake(brake);
        }

        private bool ShouldRunForCurrentPlatform()
        {
            if (Application.isEditor)
            {
                return activeInEditor;
            }

            return activeInStandalone && (Application.platform == RuntimePlatform.WindowsPlayer ||
                                          Application.platform == RuntimePlatform.OSXPlayer ||
                                          Application.platform == RuntimePlatform.LinuxPlayer);
        }
    }
}
