using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    public GameObject houseLevel1;
    public GameObject houseLevel2;
    public GameObject workshop;

    void Start()
    {
        FarmerStats.OnLevelUp += CheckUnlocks;
    }

    void CheckUnlocks(int level)
    {
        if (level >= 10)
        {
            houseLevel1.SetActive(true);
            Debug.Log("Unlocked House Level 1");
        }

        if (level >= 20)
        {
            houseLevel2.SetActive(true);
            Debug.Log("Unlocked House Level 2");
        }

        if (level >= 30)
        {
            workshop.SetActive(true);
            Debug.Log("Unlocked Workshop");
        }
    }
}
