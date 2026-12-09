
using UnityEngine;
using SeekHouse.Combat;

namespace SeekHouse.UI
{
    public class KnifeMobileButtons : MonoBehaviour
    {
        [SerializeField] private KnifeAnimator knifeAnimator;

        public void AttackButton()
        {
            if (knifeAnimator == null)
                return;

            knifeAnimator.PlayAttack();
        }

        public void InspectButton()
        {
            if (knifeAnimator == null)
                return;

            knifeAnimator.PlayInspect();
        }
    }
}
