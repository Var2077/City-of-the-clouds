using UnityEngine;

public class DeliveryWaypoint : MonoBehaviour
{
    public DeliveryBoard deliveryBoard;
    public Transform player;
    public GameObject deliveryBeam;

    public float deliveryDistance = 2.5f;
    public float beamHeight = 4f;

    private int currentHouseIndex = 0;
    private bool routeStarted = false;
    private bool routeFinished = false;

    void Start()
    {
        deliveryBeam.SetActive(false);
    }

    void Update()
    {
        if (routeFinished && deliveryBoard.selectedHouses.Count > 0)
        {
            routeFinished = false;
            routeStarted = false;
            currentHouseIndex = 0;
        }
        if (deliveryBoard.selectedHouses.Count == 0)
        return;
        
        if (!routeStarted && !routeFinished)
        {
            routeStarted = true;
            ShowNextHouse();
        }
        if (routeFinished)
        return;

        var house = deliveryBoard.selectedHouses[currentHouseIndex];
        float distance = Vector3.Distance(
            player.position,
            house.deliveryPoint.position
        );
        if (distance <= deliveryDistance)
        {
            deliveryBoard.RegisterDelivery();
            currentHouseIndex++;

            if (currentHouseIndex >= deliveryBoard.selectedHouses.Count)
            {
                deliveryBeam.SetActive(false);
                routeFinished = true;

                deliveryBoard.ResetDeliveries();
            }
            else
            {
                ShowNextHouse();
            }
        }
    }
    void ShowNextHouse()
    {
        Transform point = deliveryBoard.selectedHouses[currentHouseIndex].deliveryPoint;

        deliveryBeam.transform.position = point.position + Vector3.up * beamHeight;

        deliveryBeam.SetActive(true);
    }
}