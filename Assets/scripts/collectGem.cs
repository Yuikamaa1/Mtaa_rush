using UnityEngine;

public class collectGem : MonoBehaviour
{
    [SerializeField] AudioSource GemFx;
    private void OnTriggerEnter(Collider other)
    {
        GemFx.Play();
        masterInfo.gemCount += 1;
        this.gameObject.SetActive(false);
    }
}
