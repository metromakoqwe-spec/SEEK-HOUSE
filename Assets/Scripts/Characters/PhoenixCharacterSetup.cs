
using UnityEngine;

namespace SeekHouse.Characters
{
    public class PhoenixCharacterSetup : MonoBehaviour
    {
        [Header("Character")]
        [SerializeField] private Animator characterAnimator;
        [SerializeField] private Transform knifePoint;
        [SerializeField] private Transform cameraPoint;

        public Animator CharacterAnimator => characterAnimator;
        public Transform KnifePoint => knifePoint;
        public Transform CameraPoint => cameraPoint;

        private void Awake()
        {
            if (characterAnimator == null)
                characterAnimator = GetComponentInChildren<Animator>();

            if (characterAnimator == null)
                Debug.LogWarning("Phoenix: Animator не назначен.");
        }
    }
}
