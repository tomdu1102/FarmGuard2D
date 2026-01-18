using UnityEngine;

public class FishingSpot : MonoBehaviour
{
    public int goldReward = 15;
    public int expReward = 10;
    public float fishTime = 3f;

    bool fishing = false;

    void OnMouseDown()
    {
        if (!fishing)
            StartCoroutine(Fish());
    }

    System.Collections.IEnumerator Fish()
    {
        fishing = true;
        Debug.Log("Fishing...");
        yield return new WaitForSeconds(fishTime);

        FarmerStats.Instance.gold += goldReward;
        FarmerStats.Instance.AddExp(expReward);

        Debug.Log("Caught fish!");
        fishing = false;
    }
}
