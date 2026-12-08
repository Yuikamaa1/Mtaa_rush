using UnityEngine;

public class collectCoin : MonoBehaviour
{
    [SerializeField] AudioSource coinFx;

    private void OnTriggerEnter(Collider other)
    {
        if (coinFx != null)
            coinFx.Play();

        masterInfo.coinCount += 1;
        RunStats.coinsCollected += 1;
        this.gameObject.SetActive(false);
    }
}