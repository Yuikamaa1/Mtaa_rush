using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class segementGenerator : MonoBehaviour
{
    public GameObject[] segment; // Put segment2..segment8 here (exclude StartSegment)
    public GameObject[] allowedStartSegments; // StartSegment, segment2, segment3, segment4, segment5, segment8
    public Transform playerTransform;

    [Header("External Start Controller")]
    [Tooltip("Check this if SegmentsAvatarStart handles spawning/positioning the starting segment.")]
    [SerializeField] bool useExternalStartController = false;

    [Header("Segment Measurements")]
    [SerializeField] int startSegmentZ = -24; // Center of starting segment (-49 to +1 if length is 50)
    [SerializeField] int segmentLength = 50;
    [SerializeField] float spawnAheadDistance = 200f;
    [SerializeField] float destroyBehindDistance = 15f;
    [SerializeField] float checkInterval = 0.2f;

    [Header("Anti-Repeat Cycle")]
    [Tooltip("Cycles through all non-null prefabs in 'segment' before any can repeat.")]
    [SerializeField] bool useCycleWithoutRepeats = true;

    [Header("Runtime Spawn State")]
    [SerializeField] int zPos = 26;
    [SerializeField] int segmentNum;
    [SerializeField] bool isGameOver = false;

    private readonly List<GameObject> spawnedSegments = new List<GameObject>();
    private readonly List<int> segmentBag = new List<int>();
    private int lastSpawnedIndex = -1;
    private Coroutine generatorRoutine;

    void Start()
    {
        RefreshActivePlayerTransform();
        ResetCycleBag();

        if (!useExternalStartController)
        {
            SpawnStartingSegment();
        }
        else
        {
            // Next segment begins immediately after the starting segment's front edge
            zPos = startSegmentZ + segmentLength;
        }

        EnsureSegmentsAhead();
        CleanupPassedSegments();

        if (generatorRoutine == null)
            generatorRoutine = StartCoroutine(SegmentGenLoop());
    }

    // Call this from SegmentsAvatarStart after it places/spawns the starting segment
    public void RegisterExternalStartSegment(GameObject startSegmentObj, int customStartZ = int.MinValue)
    {
        int effectiveStartZ = (customStartZ == int.MinValue) ? startSegmentZ : customStartZ;
        startSegmentZ = effectiveStartZ;
        zPos = effectiveStartZ + segmentLength;

        if (startSegmentObj != null && !spawnedSegments.Contains(startSegmentObj))
            spawnedSegments.Add(startSegmentObj);
    }

    private Transform RefreshActivePlayerTransform()
    {
        if (playerTransform != null && playerTransform.gameObject.activeInHierarchy)
            return playerTransform;

        playerMovement[] allMovements = FindObjectsByType<playerMovement>(FindObjectsSortMode.None);
        for (int i = 0; i < allMovements.Length; i++)
        {
            if (allMovements[i] != null && allMovements[i].gameObject.activeInHierarchy)
            {
                playerTransform = allMovements[i].transform;
                return playerTransform;
            }
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null && playerObj.activeInHierarchy)
        {
            playerTransform = playerObj.transform;
            return playerTransform;
        }

        return playerTransform;
    }

    void OnDisable()
    {
        if (generatorRoutine != null)
        {
            StopCoroutine(generatorRoutine);
            generatorRoutine = null;
        }
    }

    public void SetGameOver(bool gameOver = true)
    {
        isGameOver = gameOver;
    }

    public bool IsPausedOrEnded()
    {
        return isGameOver || Time.timeScale <= 0.001f;
    }

    private void ResetCycleBag()
    {
        segmentBag.Clear();
        if (segment == null || segment.Length == 0)
            return;

        for (int i = 0; i < segment.Length; i++)
        {
            if (segment[i] != null)
                segmentBag.Add(i);
        }

        ShuffleBag();
    }

    private void ShuffleBag()
    {
        for (int i = segmentBag.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = segmentBag[i];
            segmentBag[i] = segmentBag[j];
            segmentBag[j] = temp;
        }

        // Prevent back-to-back repeat across cycle boundaries
        if (segmentBag.Count > 1 && segmentBag[segmentBag.Count - 1] == lastSpawnedIndex)
        {
            int swapIndex = Random.Range(0, segmentBag.Count - 1);
            int temp = segmentBag[segmentBag.Count - 1];
            segmentBag[segmentBag.Count - 1] = segmentBag[swapIndex];
            segmentBag[swapIndex] = temp;
        }
    }

    private int GetNextSegmentIndex()
    {
        if (segment == null || segment.Length == 0)
            return -1;

        if (!useCycleWithoutRepeats)
        {
            int pick = Random.Range(0, segment.Length);
            if (segment.Length > 1 && pick == lastSpawnedIndex)
                pick = (pick + 1) % segment.Length;
            lastSpawnedIndex = pick;
            return pick;
        }

        if (segmentBag.Count == 0)
            ResetCycleBag();

        if (segmentBag.Count == 0)
            return -1;

        int lastIdx = segmentBag.Count - 1;
        int chosenIndex = segmentBag[lastIdx];
        segmentBag.RemoveAt(lastIdx);
        lastSpawnedIndex = chosenIndex;
        return chosenIndex;
    }

    void SpawnStartingSegment()
    {
        isGameOver = false;
        spawnedSegments.Clear();
        lastSpawnedIndex = -1;
        ResetCycleBag();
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
            RefreshActivePlayerTransform();
            CleanupPassedSegments();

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

        Transform activePlayer = RefreshActivePlayerTransform();
        float referenceZ = activePlayer != null ? activePlayer.position.z : startSegmentZ;
        float targetMaxZ = referenceZ + spawnAheadDistance;

        int safetyCounter = 0;
        while (zPos <= targetMaxZ && safetyCounter < 50)
        {
            safetyCounter++;
            segmentNum = GetNextSegmentIndex();
            if (segmentNum < 0)
                break;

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
        Transform activePlayer = RefreshActivePlayerTransform();
        if (activePlayer == null)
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

            float segmentEndZ = currentSegment.transform.position.z + halfLength;
            if (activePlayer.position.z > segmentEndZ + destroyBehindDistance)
            {
                Destroy(currentSegment);
                spawnedSegments.RemoveAt(i);
            }
        }
    }
}