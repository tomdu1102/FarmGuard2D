using UnityEngine;

[CreateAssetMenu(menuName = "Farm/Crop")]
public class CropData : ScriptableObject
{
    public string cropName;

    public float[] growTimePerStage; // ví dụ: 3 stage
    public Sprite[] growthSprites;   // 4 sprite (0–3)

    public int maxIgnoredDays = 3;

    public int expReward = 10;
    public int goldReward = 5;
}
