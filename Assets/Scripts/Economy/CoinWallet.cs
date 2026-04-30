using System;
using UnityEngine;

namespace BmcArcade.Economy
{
    public class CoinWallet : MonoBehaviour
    {
        [SerializeField] private bool usePlayerPrefs = true;
        [SerializeField] private string saveKey = "bmc_arcade_coins";
        [SerializeField] private int startCoins;

        public int CurrentCoins { get; private set; }

        public event Action<int> OnCoinsChanged;

        private void Awake()
        {
            if (usePlayerPrefs)
            {
                CurrentCoins = Mathf.Max(0, PlayerPrefs.GetInt(saveKey, startCoins));
            }
            else
            {
                CurrentCoins = Mathf.Max(0, startCoins);
            }

            OnCoinsChanged?.Invoke(CurrentCoins);
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            CurrentCoins += amount;
            Persist();
            OnCoinsChanged?.Invoke(CurrentCoins);
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0 || CurrentCoins < amount)
            {
                return false;
            }

            CurrentCoins -= amount;
            Persist();
            OnCoinsChanged?.Invoke(CurrentCoins);
            return true;
        }

        private void Persist()
        {
            if (!usePlayerPrefs)
            {
                return;
            }

            PlayerPrefs.SetInt(saveKey, CurrentCoins);
            PlayerPrefs.Save();
        }
    }
}
