using UnityEngine;

public class AnimalPen : MonoBehaviour
{
    public string animalName;
    public int goldPerDay = 10;
    public int expPerDay = 5;

    void Start()
    {
        DayNightCycle.Instance.OnNewDay += OnNewDay;
    }

    void OnNewDay(int day)
    {
        FarmerStats.Instance.gold += goldPerDay;
        FarmerStats.Instance.AddExp(expPerDay);

        Debug.Log($"{animalName} produced goods");
    }
}
