using UnityEngine;

public class PickupItemModern : MonoBehaviour
{
    [Header("Item Settings")]
    public string itemName = "Not Set";
    public Sprite itemIcon;
    public float pickupRange = 2f;

    [Header("Player Detection")]
    public string playerTag = "Player";

    [Header("UI Feedback")]
    public bool showPickupPrompt = true;

    private Transform player;
    private bool isInRange = false;

    void Start()
    {
        FindPlayer();

        if (itemIcon == null)
        {
            Debug.LogWarning($"[PickupItem] No icon assigned for {itemName}. Please assign a sprite in the Inspector.");
        }
    }

    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null)
        {
            player = playerObj.transform;
            Debug.Log($"[PickupItem] Player found by tag: {playerTag}");
            return;
        }
    }

    void Update()
    {
        // Re-find player if it's null
        if (player == null)
        {
            FindPlayer();
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        isInRange = distance <= pickupRange;

        if (isInRange && Input.GetKeyDown(KeyCode.F))
        {
            PickUp();
        }
    }

    void PickUp()
    {
        ModernInventory inventory = FindObjectOfType<ModernInventory>();
        if (inventory != null)
        {
            bool success = inventory.AddItem(itemName, itemIcon);
            if (success)
            {
                Debug.Log($"Picked up: {itemName}");
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Inventory is full!");
            }
        }
        else
        {
            Debug.LogError("No ModernInventory found in scene!");
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }

    void OnGUI()
    {
        if (showPickupPrompt && isInRange && player != null)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
            if (screenPos.z > 0)
            {
                GUIStyle style = new GUIStyle();
                style.alignment = TextAnchor.MiddleCenter;
                style.fontSize = 16;
                style.fontStyle = FontStyle.Bold;
                style.normal.textColor = Color.yellow;

                GUI.color = Color.black;
                GUI.Label(new Rect(screenPos.x - 49, Screen.height - screenPos.y - 29, 100, 20),
                    "[F] Pick up " + itemName, style);
                GUI.Label(new Rect(screenPos.x - 51, Screen.height - screenPos.y - 31, 100, 20),
                    "[F] Pick up " + itemName, style);

                GUI.color = Color.white;
                GUI.Label(new Rect(screenPos.x - 50, Screen.height - screenPos.y - 30, 100, 20),
                    "[F] Pick up " + itemName, style);
            }
        }
    }
}