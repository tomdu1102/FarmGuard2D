using UnityEngine;

public class SeedShopNPC : MonoBehaviour
{
    public CropData cropForSale;
    public int seedPrice = 20;

    void OnMouseDown()
    {
        BuySeed();
    }

    void BuySeed()
    {
        if (FarmerStats.Instance.SpendGold(seedPrice))
        {
            Debug.Log($"Bought seed: {cropForSale.cropName}");
            // Sau này: add vào inventory
        }
        else
        {
            Debug.Log("Not enough gold!");
        }
    }
}
