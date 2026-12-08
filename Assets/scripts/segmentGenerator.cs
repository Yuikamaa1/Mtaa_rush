using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class segementGenerator : MonoBehaviour
{
    public GameObject[] segment;
    public GameObject[] allowedStartSegments; // StartSegment, segment2, segment3, segment4, segment5, segment8
    public Transform playerTransform;

    [Header("Segment Measurements")]
    [SerializeField] int startSegmentZ = 0; // Starts at -25, ends at +25
    [SerializeField] int segmentLength = 50; // -25 to +25 = 50 units
    [SerializeField] float spawnAheadDistance = 200f;
    [SerializeField] float destroyBehindDistance = 15f; // How far past a segment's end before deleting it
    [SerializeField] float checkInterval = 0.2f;

    [Header("Runtime Spawn State")]
    [SerializeField] int zPos = 50;
    [SerializeField] int segmentNum;
    [SerializeField] bool isGameOver = false;

    private readonly List<GameObject> spawnedSegments = new List<GameObject>();
    private Coroutine generatorRoutine;

    void Start()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                playerTransform = playerObj.transform;
        }

        SpawnStartingSegment();
        EnsureSegmentsAhead();
        CleanupPassedSegments();

        if (generatorRoutine == null)
            generatorRoutine = StartCoroutine(SegmentGenLoop());
    }

    void OnDisable()
    {
        if (generatorRoutine != null)
        {
            StopCoroutine(generatorRoutine);
            generatorRoutine = null;
        }
    }

    // Call this from your collision / game-over logic when a fatal collision happens
    public void SetGameOver(bool gameOver = true)
    {
        isGameOver = gameOver;
    }

    public bool IsPausedOrEnded()
    {
        return isGameOver || Time.timeScale <= 0.001f;
    }

    void SpawnStartingSegment()
    {
        isGameOver = false;
        spawnedSegments.Clear();
        zPos = startSegmentZ + segmentLength;

        if (allowedStartSegments == null || allowedStartSegments.Length == 0)
            return;

        List<GameObject> validStarts = new List<GameObject>();
        for (int i = 0; i < allowedStartSegments.Length; i++)
        {
            if (allowedStartSegments[i] != null)
                validStarts.Add(allowedStartSegments[i]);
        }

        if (validStarts.Count == 0)
            return;

        GameObject chosenStart = validStarts[Random.Range(0, validStarts.Count)];

        if (chosenStart.scene.IsValid() && !string.IsNullOrEmpty(chosenStart.scene.name))
        {
            chosenStart.SetActive(true);
            chosenStart.transform.position = new Vector3(0f, chosenStart.transform.position.y, startSegmentZ);
            chosenStart.transform.rotation = Quaternion.identity;
            spawnedSegments.Add(chosenStart);
        }
        else
        {
            GameObject spawnedStart = Instantiate(
                chosenStart,
                new Vector3(0f, 0f, startSegmentZ),
                Quaternion.identity
            );
            spawnedStart.SetActive(true);
            spawnedSegments.Add(spawnedStart);
        }

        for (int i = 0; i < allowedStartSegments.Length; i++)
        {
            GameObject candidate = allowedStartSegments[i];
            if (candidate != null && candidate != chosenStart && candidate.scene.IsValid())
                candidate.SetActive(false);
        }
    }

    IEnumerator SegmentGenLoop()
    {
        while (true)
        {
            // Always clean up segments the player has already passed
            CleanupPassedSegments();

            // Only generate new segments when active (not paused and not game over)
            if (!IsPausedOrEnded())
            {
                EnsureSegmentsAhead();
            }

            yield return new WaitForSeconds(checkInterval);
        }
    }

    void EnsureSegmentsAhead()
    {
        if (IsPausedOrEnded() || segment == null || segment.Length == 0)
            return;

        float referenceZ = playerTransform != null ? playerTransform.position.z : startSegmentZ;
        float targetMaxZ = referenceZ + spawnAheadDistance;

        int safetyCounter = 0;
        while (zPos <= targetMaxZ && safetyCounter < 50)
        {
            safetyCounter++;
            segmentNum = Random.Range(0, segment.Length);
            GameObject chosenPrefab = segment[segmentNum];

            if (chosenPrefab == null)
                continue;

            GameObject spawned = Instantiate(
                chosenPrefab,
                new Vector3(0f, 0f, zPos),
                Quaternion.identity
            );
            spawned.SetActive(true);
            spawnedSegments.Add(spawned);

            zPos += segmentLength;
        }
    }

    public void CleanupPassedSegments()
    {
        if (playerTransform == null)
            return;

        float halfLength = segmentLength * 0.5f;

        for (int i = spawnedSegments.Count - 1; i >= 0; i--)
        {
            GameObject currentSegment = spawnedSegments[i];
            if (currentSegment == null)
            {
                spawnedSegments.RemoveAt(i);
                continue;
            }

            // Segment centered at pos.z runs from pos.z - halfLength to pos.z + halfLength
            float segmentEndZ = currentSegment.transform.position.z + halfLength;
            if (playerTransform.position.z > segmentEndZ + destroyBehindDistance)
            {
                Destroy(currentSegment);
                spawnedSegments.RemoveAt(i);
            }
        }
    }
}