using UnityEngine;
using System;

public class DayNightCycle : MonoBehaviour
{
    public static DayNightCycle Instance;

    public float dayLength = 120f; // 1 ngày = 2 phút
    private float timer;

    public int currentDay = 1;

    public Action<int> OnNewDay;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= dayLength)
        {
            timer = 0f;
            currentDay++;
            OnNewDay?.Invoke(currentDay);
            Debug.Log("New Day: " + currentDay);
        }
    }
}
