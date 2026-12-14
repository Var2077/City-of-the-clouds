using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class DeliveryBoard : MonoBehaviour
{
    [Header("Delivery Settings")]
    public int deliveriesPerDay = 5;
    public float interactionDistance = 3f;

    [Header("Player")]
    public Transform player;

    [Header("UI")]
    public TMP_Text deliveryPrompt;
    public GameObject deliveryStatusPanel;
    public TMP_Text breadCounterText;
    public TMP_Text deliveredCounterText;
    public TMP_Text deliveryListText;

    [Header("Gold System")]
    public int gold = 0;
    public int rewardPerSet = 25;
    public TMP_Text goldCounterText;

    private bool rewardPaidThisSet = false;

    [Header("Tutorial")]
    public TutorialManager tutorialManager;

    [Header("Available Houses")]
    public List<HouseDeliveryTarget> selectedHouses = new List<HouseDeliveryTarget>();

    private bool deliveriesStarted = false;
    private bool playerNearby = false;
    private int breadAvailable = 0;
    private int breadDelivered = 0;

    void Start()
    {
        if (deliveryPrompt != null)
        {
            deliveryPrompt.gameObject.SetActive(false);
        }

        if (deliveryStatusPanel != null)
        {
            deliveryStatusPanel.SetActive(false);
        }

        UpdateGoldUI();
    }

    void Update()
    {
        if (player == null)
        return;

        float distance = Vector3.Distance(
           player.position,
           transform.position 
        );
        playerNearby = distance <= interactionDistance;
        if (deliveryPrompt != null)
        {
            deliveryPrompt.gameObject.SetActive(
                playerNearby && !deliveriesStarted
            );
        }

        if (playerNearby && !deliveriesStarted && Input.GetKeyDown(KeyCode.F))
        {
            StartDeliveries();
        }
    }

    void StartDeliveries()
    {
        HouseDeliveryTarget[] allHouses = FindObjectsByType<HouseDeliveryTarget>(
            FindObjectsSortMode.None);
        
        List<HouseDeliveryTarget> availableHouses = new List<HouseDeliveryTarget>(allHouses);

        selectedHouses.Clear();

        if (availableHouses.Count == 0)
        return;

        int amountToSelect = Mathf.Min(deliveriesPerDay, availableHouses.Count);

        for (int i = 0; i < amountToSelect; i++)
        {
            int randomIndex = Random.Range(0, availableHouses.Count);

            selectedHouses.Add(availableHouses[randomIndex]);
            availableHouses.RemoveAt(randomIndex);
        }
        deliveriesStarted = true;

        breadAvailable = amountToSelect;
        breadDelivered = 0;
        rewardPaidThisSet = false;

        if (tutorialManager != null)
        {
            tutorialManager.HideTutorial();
        }

        UpdateDeliveryUI();

        if (deliveryStatusPanel != null)
        {
            deliveryStatusPanel.SetActive(true);
        }

        if (deliveryPrompt != null)
        {
            deliveryPrompt.gameObject.SetActive(false);
        }
    }

    void UpdateDeliveryUI()
    {
        if (breadCounterText != null)
        {
            breadCounterText.text = "Bread: " + breadAvailable;
        }
        if (deliveredCounterText != null)
        {
            deliveredCounterText.text = "Delivered: " + breadDelivered + "/" + selectedHouses.Count;
        }
        if (deliveryListText != null)
        {
            string houseList = "DELIVER TO:\n";
            for (int i = 0; i < selectedHouses.Count; i++)
            {
                houseList += "House #" + selectedHouses[i].houseNumber + "\n";
            }
            deliveryListText.text = houseList;
        }
    }
    public void RegisterDelivery()
    {
        if (breadAvailable <= 0)
        return;

        breadAvailable--;
        breadDelivered++;

        UpdateDeliveryUI();

        if (breadDelivered >= selectedHouses.Count && !rewardPaidThisSet && selectedHouses.Count > 0)
        {
            gold += rewardPerSet;
            rewardPaidThisSet = true;

            UpdateGoldUI();
        }
    }
    public void ResetDeliveries()
    {
        deliveriesStarted = false;

        breadAvailable = 0;
        breadDelivered = 0;

        selectedHouses.Clear();

        UpdateDeliveryUI();

        if (deliveryStatusPanel != null)
        {
            deliveryStatusPanel.SetActive(false);
        }
    }

    void UpdateGoldUI()
    {
        if (goldCounterText != null)
        {
            goldCounterText.text = gold + " Gold";
        }
    }
}