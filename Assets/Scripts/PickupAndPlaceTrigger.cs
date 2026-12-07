using UnityEngine;

public class PickupAndPlaceTrigger : MonoBehaviour
{
    [Header("Objects & Transforms")]
    [SerializeField] private Transform itemObject;
    [SerializeField] private Transform playerCarryPoint;   // Empty child on player's hand/chest
    [SerializeField] private Transform pedestalPlacePoint; // Where the item sits when put down

    [Header("Interaction Ranges & Input")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float interactDistance = 2.5f;
    [SerializeField] private KeyCode interactKey = KeyCode.Q;
    [SerializeField] private bool autoInteractInRange = false;

    [Header("Cutscene Reference")]
    [SerializeField] private BossEntranceCutscene bossCutscene;

    private bool isCarryingItem = false;
    private bool isPlaced = false;

    private void Awake()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }
    }

    private void Update()
    {
        if (isPlaced || playerTransform == null || itemObject == null) return;

        bool pressedInteract = autoInteractInRange || Input.GetKeyDown(interactKey);
        if (!pressedInteract) return;

        if (!isCarryingItem)
        {
            // Check distance to pick up the item
            if (Vector3.Distance(playerTransform.position, itemObject.position) <= interactDistance)
            {
                PickUpItem();
            }
        }
        else if (pedestalPlacePoint != null)
        {
            // Check distance to place the item down on the pedestal
            if (Vector3.Distance(playerTransform.position, pedestalPlacePoint.position) <= interactDistance)
            {
                PlaceItemDown();
            }
        }
    }

    private void PickUpItem()
    {
        isCarryingItem = true;

        if (playerCarryPoint != null)
        {
            itemObject.SetParent(playerCarryPoint);
            itemObject.localPosition = Vector3.zero;
            itemObject.localRotation = Quaternion.identity;
        }
        else
        {
            // Fallback: hide item in inventory until placed down
            itemObject.gameObject.SetActive(false);
        }
    }

    private void PlaceItemDown()
    {
        isCarryingItem = false;
        isPlaced = true;

        itemObject.gameObject.SetActive(true);
        itemObject.SetParent(pedestalPlacePoint);
        itemObject.localPosition = Vector3.zero;
        itemObject.localRotation = Quaternion.identity;

        if (bossCutscene != null)
        {
            bossCutscene.PlayEntranceCutscene();
        }

        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.AdvanceQuest(); // Advances from "Place the relic" -> "Defeat the boss"
        }
    }
}
