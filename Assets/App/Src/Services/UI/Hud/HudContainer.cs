using TMPro;
using UnityEngine;

namespace App.Services.UI.Hud
{
    public class HudContainer : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI soulCounter; 

        public void ChangeSoulCount(int newCount) => soulCounter.text = newCount.ToString();
    }
}