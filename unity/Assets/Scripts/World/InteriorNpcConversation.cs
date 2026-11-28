using UnityEngine;
using Citygame.Player;

namespace Citygame.World
{
    /// <summary>Lightweight, proximity-based conversations for generated shop staff and customers.</summary>
    public sealed class InteriorNpcConversation : MonoBehaviour
    {
        [SerializeField] private bool staffMember;
        [SerializeField] private float interactionRange = 2.6f;

        private static InteriorNpcConversation nearest;
        private static float nextScanTime;
        private static ThirdPersonMotor player;
        private bool conversationOpen;
        private string dialogue = "";
        private InteriorNpc ambientMovement;

        public void Configure(bool isStaff)
        {
            staffMember = isStaff;
        }

        private void Start()
        {
            ambientMovement = GetComponent<InteriorNpc>();
        }

        private void Update()
        {
            if (Time.time >= nextScanTime)
            {
                nextScanTime = Time.time + 0.2f;
                if (player == null) player = FindObjectOfType<ThirdPersonMotor>();

                nearest = null;
                float nearestDistance = float.MaxValue;
                InteriorNpcConversation[] candidates = FindObjectsOfType<InteriorNpcConversation>();
                foreach (InteriorNpcConversation candidate in candidates)
                {
                    if (candidate == null || !candidate.isActiveAndEnabled) continue;
                    float distance = player != null
                        ? Vector3.Distance(player.transform.position, candidate.transform.position)
                        : float.MaxValue;
                    if (distance <= candidate.interactionRange && distance < nearestDistance)
                    {
                        nearest = candidate;
                        nearestDistance = distance;
                    }
                }
            }

            if (nearest != this && conversationOpen) CloseConversation();
        }

        private void OnGUI()
        {
            if (nearest != this || player == null) return;

            float width = Mathf.Min(360f, Screen.width - 24f);
            float x = (Screen.width - width) * 0.5f;
            float y = Screen.height - 150f;

            if (!conversationOpen)
            {
                if (GUI.Button(new Rect(x, y, width, 48f), staffMember ? "TALK TO STAFF" : "TALK TO CUSTOMER"))
                    OpenConversation();
                return;
            }

            GUI.Box(new Rect(x, y - 74f, width, 118f), staffMember ? "SHOP STAFF" : "CUSTOMER");
            GUI.Label(new Rect(x + 12f, y - 64f, width - 24f, 58f), dialogue);
            if (GUI.Button(new Rect(x + width - 104f, y + 2f, 92f, 34f), "Continue"))
                dialogue = NextDialogue();
            if (GUI.Button(new Rect(x + 8f, y + 2f, 88f, 34f), "Close"))
                CloseConversation();
        }

        private void OpenConversation()
        {
            conversationOpen = true;
            if (ambientMovement == null) ambientMovement = GetComponent<InteriorNpc>();
            if (ambientMovement != null) ambientMovement.enabled = false;
        }

        private void CloseConversation()
        {
            conversationOpen = false;
            if (ambientMovement != null) ambientMovement.enabled = true;
        }

        private string NextDialogue()
        {
            if (staffMember)
            {
                string[] lines =
                {
                    "Welcome in! Let me know what service you need.",
                    "We are open for business. Have a look around.",
                    "Thanks for visiting. Our team is here to help.",
                    "You can manage your own company from the Business app."
                };
                return lines[Random.Range(0, lines.Length)];
            }

            string[] customerLines =
            {
                "This place is looking good. I am checking out the shop.",
                "I am comparing a few options before I buy.",
                "The city has plenty of places to explore today.",
                "I hope the service here is quick. I have places to be."
            };
            return customerLines[Random.Range(0, customerLines.Length)];
        }

        private void Start()
        {
            dialogue = NextDialogue();
        }

        private void OnDisable()
        {
            if (nearest == this) nearest = null;
            CloseConversation();
        }
    }
}