using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionDetect : MonoBehaviour
{
    [SerializeField] GameObject thePlayer;
    [SerializeField] GameObject playerAnim;
    [SerializeField] AudioSource collisionFX;
    [SerializeField] GameObject mainCam;
    [SerializeField] GameObject fadeOut;

    private bool isHandlingCollision = false;

    void OnTriggerEnter(Collider other)
    {
        if (isHandlingCollision) return;

        playerMovement movement = thePlayer != null ? thePlayer.GetComponent<playerMovement>() : null;
        if (movement == null)
            movement = other.GetComponentInParent<playerMovement>();

        // Ignore triggers entered by non-player objects
        if (movement == null) return;

        CameraShake shake = mainCam != null ? mainCam.GetComponent<CameraShake>() : null;
        if (shake != null)
            shake.TriggerShockShake();

        isHandlingCollision = true;
        SaveLoad.saveData = true;
        StartCoroutine(CollisionEnd());
    }

    IEnumerator CollisionEnd()
    {
        collisionFX.Play();
        thePlayer.GetComponent<playerMovement>().enabled = false;
        playerAnim.GetComponent<Animator>().Play("Falling Back Death");
        mainCam.GetComponent<Animator>().Play("collisionCam");
        yield return new WaitForSeconds(1);
        fadeOut.SetActive(true);
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(4);
    }
}