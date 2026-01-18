using UnityEngine;

public class BuildingProcessor : MonoBehaviour
{
    public string inputCrop;   // "Orange"
    public string outputItem;  // "Orange Cake"
    public int unlockLevel = 10;

    public int goldPerProcess = 20;
    public int expPerProcess = 15;

    void OnMouseDown()
    {
        if (FarmerStats.Instance.level < unlockLevel)
        {
            Debug.Log("Building locked!");
            return;
        }

        Process();
    }

    void Process()
    {
        FarmerStats.Instance.gold += goldPerProcess;
        FarmerStats.Instance.AddExp(expPerProcess);

        Debug.Log($"Processed {inputCrop} → {outputItem}");
    }
}
