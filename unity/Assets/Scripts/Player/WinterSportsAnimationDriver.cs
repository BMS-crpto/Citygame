using UnityEngine;

namespace Citygame.Player
{
    /// <summary>
    /// Drives a skiing character rig from movement data supplied by a future
    /// winter-sports motor. This component does not pretend to provide ski
    /// physics or animation clips; it safely exposes a consistent Animator contract.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WinterSportsAnimationDriver : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string skiingParameter = "Skiing";
        [SerializeField] private string speedParameter = "SkiSpeed";
        [SerializeField] private string turnParameter = "SkiTurn";
        [SerializeField] private string airborneParameter = "SkiAirborne";
        [SerializeField] private string landingTrigger = "SkiLanding";
        [SerializeField, Min(0.01f)] private float smoothing = 8f;
        [SerializeField, Min(0.1f)] private float maximumSpeed = 24f;

        private int skiingHash;
        private int speedHash;
        private int turnHash;
        private int airborneHash;
        private int landingHash;
        private float smoothedSpeed;
        private float smoothedTurn;
        private bool skiing;

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            skiingHash = Animator.StringToHash(skiingParameter);
            speedHash = Animator.StringToHash(speedParameter);
            turnHash = Animator.StringToHash(turnParameter);
            airborneHash = Animator.StringToHash(airborneParameter);
            landingHash = Animator.StringToHash(landingTrigger);
        }

        private void Update()
        {
            if (animator == null) return;
            smoothedSpeed = Mathf.Lerp(smoothedSpeed, skiing ? smoothedSpeed : 0f, Time.deltaTime * smoothing);
            if (!skiing)
            {
                animator.SetBool(skiingHash, false);
                animator.SetFloat(speedHash, smoothedSpeed);
                animator.SetFloat(turnHash, 0f);
                animator.SetBool(airborneHash, false);
            }
        }

        public void SetSkiing(bool value)
        {
            skiing = value;
            if (animator != null) animator.SetBool(skiingHash, value);
            if (!value)
            {
                smoothedSpeed = 0f;
                smoothedTurn = 0f;
            }
        }

        /// <summary>Feed world-space speed, normalized steering (-1 to 1), and jump state.</summary>
        public void SetSkiMotion(float speed, float turn, bool airborne)
        {
            if (animator == null || !skiing) return;
            float targetSpeed = Mathf.Clamp01(Mathf.Abs(speed) / maximumSpeed);
            float targetTurn = Mathf.Clamp(turn, -1f, 1f);
            smoothedSpeed = Mathf.Lerp(smoothedSpeed, targetSpeed, Time.deltaTime * smoothing);
            smoothedTurn = Mathf.Lerp(smoothedTurn, targetTurn, Time.deltaTime * smoothing);
            animator.SetFloat(speedHash, smoothedSpeed);
            animator.SetFloat(turnHash, smoothedTurn);
            animator.SetBool(airborneHash, airborne);
        }

        public void NotifyLanding()
        {
            if (animator != null && skiing) animator.SetTrigger(landingHash);
        }

        private void OnDisable()
        {
            if (animator == null) return;
            animator.SetBool(skiingHash, false);
            animator.SetBool(airborneHash, false);
            animator.SetFloat(speedHash, 0f);
            animator.SetFloat(turnHash, 0f);
        }
    }
}
