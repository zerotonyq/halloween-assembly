using System.Collections.Generic;
using System.Linq;
using App.Core.Entities;
using App.Services.Ghosts.Parts.Views;
using UnityEngine;

namespace App.Services.Ghosts.Views
{
    public class GhostView : MonoBehaviour, IView
    {
        [SerializeField] private List<GhostPartSlotView> slots = new();

        public void Activate() => gameObject.SetActive(true);

        public void Deactivate() => gameObject.SetActive(false);

        public void AddPart(GhostPartView part)
        {
            var slot = slots.First(s => s.partType == part.PartType);

            if (!slot)
            {
                Debug.LogError("There is no slot for this part type " + part.PartType);
                return;
            }

            slot.Setup(part);
        }

        public void ToDefaults()
        {
            foreach (var slot in slots)
            {
                slot.ToDefaults();
            }
            
            slots.Clear();
        }
    }
}