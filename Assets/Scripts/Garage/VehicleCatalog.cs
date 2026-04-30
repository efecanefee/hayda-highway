using System;
using System.Collections.Generic;
using UnityEngine;

namespace BmcArcade.Garage
{
    [CreateAssetMenu(fileName = "VehicleCatalog", menuName = "BMC Arcade/Garage/Vehicle Catalog")]
    public class VehicleCatalog : ScriptableObject
    {
        public const string ComingSoonLabel = "Kilitli - Gelecek Güncellemede Eklenecek!";

        [SerializeField] private List<VehicleCatalogItem> vehicles = new List<VehicleCatalogItem>();

        public IReadOnlyList<VehicleCatalogItem> Vehicles => vehicles;

        [ContextMenu("Load Default Lineup")]
        private void LoadDefaultLineup()
        {
            vehicles = new List<VehicleCatalogItem>
            {
                VehicleCatalogItem.CreateUnlockedStarter("BMC_Starter", "BMC Kasa", Color.white),
                VehicleCatalogItem.CreateComingSoon("FordTransit_Pickup", "Ford Transit Kasa", new Color(0.7f, 0.7f, 0.7f, 0.72f)),
                VehicleCatalogItem.CreateComingSoon("SmallMotorbike", "Kucuk Motor", new Color(0.7f, 0.7f, 0.7f, 0.72f))
            };
        }
    }

    [Serializable]
    public class VehicleCatalogItem
    {
        public string id;
        public string displayName;
        public bool isUnlocked;
        public bool isComingSoon;
        public bool isStarterVehicle;
        public Color displayTint = Color.white;
        public string lockLabel;

        public static VehicleCatalogItem CreateUnlockedStarter(string id, string displayName, Color tint)
        {
            return new VehicleCatalogItem
            {
                id = id,
                displayName = displayName,
                isUnlocked = true,
                isComingSoon = false,
                isStarterVehicle = true,
                displayTint = tint,
                lockLabel = string.Empty
            };
        }

        public static VehicleCatalogItem CreateComingSoon(string id, string displayName, Color tint)
        {
            return new VehicleCatalogItem
            {
                id = id,
                displayName = displayName,
                isUnlocked = false,
                isComingSoon = true,
                isStarterVehicle = false,
                displayTint = tint,
                lockLabel = VehicleCatalog.ComingSoonLabel
            };
        }
    }
}
