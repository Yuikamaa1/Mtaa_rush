using UnityEngine;

public class collectCoin : MonoBehaviour
{
    [SerializeField] AudioSource coinFx;
    private void OnTriggerEnter(Collider other)
    {
        coinFx.Play();
        masterInfo.coinCount += 1;
        this.gameObject.SetActive(false);
    }
}
