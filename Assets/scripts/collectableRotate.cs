using UnityEngine;

public class collectableRotate : MonoBehaviour
{
    [SerializeField] float rotateSpeed = 3;
    void Update()
    {
        transform.Rotate(0, rotateSpeed, 0, Space.World);
    }
}
