using UnityEngine;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class ThrowChargeUI : MonoBehaviour
    {
        [SerializeField] private GameObject barRoot;
        [SerializeField] private Slider chargeSlider;

        private void Awake()
        {
            Hide();
        }

        public void ShowCharge(float charge01)
        {
            if (barRoot != null && !barRoot.activeSelf)
                barRoot.SetActive(true);

            if (chargeSlider != null)
                chargeSlider.SetValueWithoutNotify(charge01);
        }

        public void Hide()
        {
            if (barRoot != null)
                barRoot.SetActive(false);
        }
    }
}
