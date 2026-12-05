using UnityEngine;

public class SaveLoad : MonoBehaviour
{
    public static int loadCoins;
    public static int loadgGems;
    public static int loadDistance;
    public static bool saveData;

    [SerializeField] int internalCoin;
    [SerializeField] int internalGem;
    [SerializeField] int internalDistance;
    void Start()
    {
        loadCoins = PlayerPrefs.GetInt("COINSAVE");
        loadgGems = PlayerPrefs.GetInt("GEMSAVE");
        loadDistance = PlayerPrefs.GetInt("DISTANCESAVE");
    }

    // Update is called once per frame
    void Update()
    {
        internalCoin = loadCoins + masterInfo.coinCount;
        internalGem = loadgGems + masterInfo.gemCount;
        internalDistance = loadDistance + masterInfo.distanceRun;

        if(saveData == true)
        {
            saveData = false;
            PlayerPrefs.SetInt("COINSAVE", internalCoin);
            PlayerPrefs.SetInt("GEMSAVE", internalGem);
            PlayerPrefs.SetInt("DISTANCESAVE", internalDistance);
        }
    }
}
