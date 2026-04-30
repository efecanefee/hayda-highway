using BmcArcade.Core;
using BmcArcade.Economy;
using UnityEngine;

namespace BmcArcade.Demo
{
    public class DemoHud : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        [SerializeField] private CoinWallet wallet;
        [SerializeField] private OvertakeManager overtakeManager;

        private float distanceKm;

        private void Update()
        {
            if (playerController == null)
            {
                return;
            }

            float speedMs = playerController.CurrentSpeed;
            distanceKm += (speedMs * Time.deltaTime) / 1000f;
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(16, 16, 300, 140), "BMC Arcade Demo");

            float speedKmh = playerController != null ? playerController.CurrentSpeed * 3.6f : 0f;
            int coins = wallet != null ? wallet.CurrentCoins : 0;
            int combo = overtakeManager != null ? overtakeManager.CurrentMultiplier : 1;

            GUI.Label(new Rect(28, 46, 280, 24), $"Hiz: {speedKmh:0} km/h");
            GUI.Label(new Rect(28, 70, 280, 24), $"Mesafe: {distanceKm:0.00} km");
            GUI.Label(new Rect(28, 94, 280, 24), $"Coin: {coins}");
            GUI.Label(new Rect(28, 118, 280, 24), $"Combo: x{combo}");
        }
    }
}
