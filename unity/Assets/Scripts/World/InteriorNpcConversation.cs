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
        private string businessName = "this business";
        private string businessCategory = "";

        public void Configure(bool isStaff, string name, string category)
        {
            staffMember = isStaff;
            businessName = string.IsNullOrWhiteSpace(name) ? "this business" : name;
            businessCategory = category ?? "";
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
                string[] lines;
                switch (businessCategory)
                {
                    case "Barbershop":
                        lines = new[] { "Welcome to " + businessName + ". Would you like a haircut today?", "Our barber chairs are ready. Take a look around.", "You can register and manage your own shop from the Business app." };
                        break;
                    case "FashionStore":
                        lines = new[] { "Welcome to " + businessName + ". Feel free to browse the clothing racks.", "We have different styles on display today.", "You can manage your own fashion business from the Business app." };
                        break;
                    case "Restaurant":
                        lines = new[] { "Welcome to " + businessName + ". Find a table and make yourself comfortable.", "Our kitchen team is getting things ready.", "You can run your own restaurant through the Business app." };
                        break;
                    case "Supermarket":
                        lines = new[] { "Welcome to " + businessName + ". The shelves are ready for browsing.", "You can find everyday items along the aisles.", "You can register and manage a store using the Business app." };
                        break;
                    case "CarWash":
                        lines = new[] { "Welcome to " + businessName + ". We are ready to help with your car.", "Please bring your vehicle into the wash bay.", "You can manage your own car wash from the Business app." };
                        break;
                    case "Lounge":
                        lines = new[] { "Welcome to " + businessName + ". Make yourself comfortable.", "Our lounge is open for visitors.", "You can run your own lounge using the Business app." };
                        break;
                    case "Pharmacy":
                        lines = new[] { "Welcome to " + businessName + ". Tell us what everyday health item you need.", "A staff member can help you find the right shelf.", "You can manage your own store from the Business app." };
                        break;
                    case "Technology":
                        lines = new[] { "Welcome to " + businessName + ". Take a look at our device displays.", "Ask our team if you need help with a product.", "You can register your own tech shop through the Business app." };
                        break;
                    default:
                        lines = new[] { "Welcome to " + businessName + ". How can we help?", "Thanks for visiting. Our team is here to help.", "You can manage your own company from the Business app." };
                        break;
                }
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
            ambientMovement = GetComponent<InteriorNpc>();
            dialogue = NextDialogue();
        }

        private void OnDisable()
        {
            if (nearest == this) nearest = null;
            CloseConversation();
        }
    }
}