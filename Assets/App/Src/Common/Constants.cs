using UnityEngine;

namespace App.Common
{
    public static class Constants
    {
        public const int WholeRealDaySeconds = 84600;
        public const int SecondsInHour = 3600;
        public const string InteractablesSortingLayer = "Interactables";
        public const string InventorySortingLayer = "Inventory";
        public static readonly int InteractablesSortingLayerId = SortingLayer.NameToID("Interactables");
        public static readonly int InventorySortingLayerId = SortingLayer.NameToID("Inventory");
    }
}