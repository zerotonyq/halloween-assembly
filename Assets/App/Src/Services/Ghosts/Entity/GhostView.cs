using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace App.Services.Ghosts.Entity
{
    public class GhostView : MonoBehaviour
    {
        [SerializeField] private List<GhostPartSlotView> slots = new();

        public void Deactivate() => gameObject.SetActive(false);

        public void Activate() => gameObject.SetActive(true);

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
    }
}