using UnityEngine;
using System.Collections.Generic;

public class DeliveryBoard : MonoBehaviour
{
    [Header("Delivery Settings")]
    public int deliveriesPerDay = 5;

    [Header("Available Houses")]
    public List<HouseDeliveryTarget> selectedHouses = new List<HouseDeliveryTarget>();

    private bool deliveriesStarted = false;

    void Update()
    {
        if (deliveriesStarted)
        return;

        if (Input.GetKeyDown(KeyCode.F))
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
    }
}