using UnityEngine;

namespace BmcArcade.Core
{
    public class PlatformBootstrap : MonoBehaviour
    {
        [SerializeField] private int targetFrameRateMobile = 60;
        [SerializeField] private bool lockLandscape = true;

        private void Awake()
        {
            Application.targetFrameRate = targetFrameRateMobile;
            QualitySettings.vSyncCount = 0;

            if (!lockLandscape)
            {
                return;
            }

            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
        }
    }
}
