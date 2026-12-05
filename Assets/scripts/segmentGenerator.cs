using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class segementGenerator : MonoBehaviour
{
    public GameObject[] segment;
    public Transform playerTransform;

    [SerializeField] int zPos = 50;
    [SerializeField] int segmentLength = 50;
    [SerializeField] float destroyBehindDistance = 60f;
    [SerializeField] bool creatingSegment = false;
    [SerializeField] int segmentNum;

    private readonly List<GameObject> spawnedSegments = new List<GameObject>();

    void Start()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                playerTransform = playerObj.transform;
        }
    }

    void Update()
    {
        if (!creatingSegment)
        {
            creatingSegment = true;
            StartCoroutine(SegmentGen());
        }

        CleanupPassedSegments();
    }

    IEnumerator SegmentGen()
    {
        if (segment != null && segment.Length > 0)
        {
            segmentNum = Random.Range(0, segment.Length);
            if (segment[segmentNum] != null)
            {
                GameObject spawned = Instantiate(
                    segment[segmentNum],
                    new Vector3(0f, 0f, zPos),
                    Quaternion.identity
                );
                spawnedSegments.Add(spawned);
            }
            zPos += segmentLength;
        }

        yield return new WaitForSeconds(3f);
        creatingSegment = false;
    }

    void CleanupPassedSegments()
    {
        if (playerTransform == null)
            return;

        for (int i = spawnedSegments.Count - 1; i >= 0; i--)
        {
            GameObject currentSegment = spawnedSegments[i];
            if (currentSegment == null)
            {
                spawnedSegments.RemoveAt(i);
                continue;
            }

            float segmentEndZ = currentSegment.transform.position.z + segmentLength;
            if (playerTransform.position.z > segmentEndZ + destroyBehindDistance)
            {
                Destroy(currentSegment);
                spawnedSegments.RemoveAt(i);
            }
        }
    }
}