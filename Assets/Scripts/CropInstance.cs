using UnityEngine;

public class CropInstance
{
    public CropData data;
    public int stage = 0;
    public float growTimer = 0f;

    public bool IsMature => stage >= 3;

    public CropInstance(CropData crop)
    {
        data = crop;
        stage = 0;
        growTimer = 0f;
    }

    public void UpdateGrowth(float delta)
    {
        growTimer += delta;

        if (stage == 0 && growTimer >= data.growTimeStage1) stage = 1;
        else if (stage == 1 && growTimer >= data.growTimeStage2) stage = 2;
        else if (stage == 2 && growTimer >= data.growTimeStage3) stage = 3;
    }
}
