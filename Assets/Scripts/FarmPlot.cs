using UnityEngine;

public class FarmPlot : MonoBehaviour
{
    public CropData[] availableCrops;
    public Sprite deadSprite;

    private CropData currentCrop;
    private SpriteRenderer sr;

    private int stage = 0;
    private float growTimer = 0f;
    private int plantedDay;
    private bool isDead = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        DayNightCycle.Instance.OnNewDay += OnNewDay;
    }

    void Update()
    {
        if (currentCrop == null || isDead) return;

        growTimer += Time.deltaTime;

        if (stage < currentCrop.growTimePerStage.Length &&
            growTimer >= currentCrop.growTimePerStage[stage])
        {
            growTimer = 0f;
            stage++;
            sr.sprite = currentCrop.growthSprites[stage];
        }
    }

    void OnMouseDown()
    {
        if (currentCrop == null)
        {
            Plant();
        }
        else if (isDead)
        {
            ClearPlot();
        }
        else if (stage >= currentCrop.growthSprites.Length - 1)
        {
            Harvest();
        }
    }

    void Plant()
    {
        currentCrop = availableCrops[Random.Range(0, availableCrops.Length)];
        stage = 0;
        growTimer = 0f;
        isDead = false;

        plantedDay = DayNightCycle.Instance.currentDay;
        sr.sprite = currentCrop.growthSprites[0];

        Debug.Log("Planted: " + currentCrop.cropName);
    }

    void Harvest()
    {
        FarmerStats.Instance.AddExp(currentCrop.expReward);
        FarmerStats.Instance.gold += currentCrop.goldReward;

        Debug.Log("Harvested: " + currentCrop.cropName);
        ClearPlot();
    }

    void OnNewDay(int today)
    {
        if (currentCrop == null || isDead) return;

        if (today - plantedDay >= currentCrop.maxIgnoredDays)
        {
            isDead = true;
            sr.sprite = deadSprite;
            Debug.Log("Crop died!");
        }
    }

    void ClearPlot()
    {
        currentCrop = null;
        stage = 0;
        growTimer = 0f;
        isDead = false;
        sr.sprite = null;
    }
}
