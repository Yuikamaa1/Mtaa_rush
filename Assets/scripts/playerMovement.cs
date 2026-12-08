using System.Collections;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    [Header("Speed & Lane Settings")]
    public float playerSpeed = 9f;
    public float laneSwitchSpeed = 12f;
    public float laneDistance = 2f;
    private int currentLane = 1; // 0 = Left, 1 = Middle, 2 = Right

    [Header("Jump & Slide Timing")]
    public float jumpHeight = 1.3f;
    public float jumpDuration = 0.68f;
    public float slideDuration = 0.75f;

    [Header("Swipe Settings")]
    public float minSwipeDistance = 50f; // Pixels required to count as a swipe

    [Header("Respawn / Second-Chance Settings")]
    public int respawnsLeft = 1;
    public float respawnInvulnerableTime = 1.5f;
    private bool isInvulnerable = false;
    private float baseSpeed;

    [Header("References")]
    public Animator playerAnimator;
    public Transform visualMeshTransform; // Optional: assign child character mesh if animation has Z offset
    public string runStateName = "Running";
    public string jumpStateName = "Jump";
    public string slideStateName = "Slide";

    [Header("Movement FX")]
    public AudioSource jumpFX;
    public AudioSource slideFX;

    private CapsuleCollider capsuleCollider;
    private BoxCollider boxCollider;
    private float originalColliderHeight;
    private Vector3 originalColliderCenter;
    private Vector3 initialVisualLocalPos;

    private bool isJumping = false;
    private bool isSliding = false;
    private float groundY;

    private Coroutine jumpCoroutine;
    private Coroutine slideCoroutine;
    private Coroutine distanceCoroutine;

    private Vector2 touchStartPos;
    private bool isTrackingTouch = false;

    void Start()
    {
        baseSpeed = playerSpeed;

        if (playerAnimator == null)
            playerAnimator = GetComponentInChildren<Animator>();

        if (playerAnimator != null)
        {
            playerAnimator.applyRootMotion = false;
            if (visualMeshTransform == null && playerAnimator.transform != transform)
                visualMeshTransform = playerAnimator.transform;
        }

        if (visualMeshTransform != null)
            initialVisualLocalPos = visualMeshTransform.localPosition;

        capsuleCollider = GetComponent<CapsuleCollider>();
        boxCollider = GetComponent<BoxCollider>();

        groundY = transform.position.y;

        if (capsuleCollider != null)
        {
            originalColliderHeight = capsuleCollider.height;
            originalColliderCenter = capsuleCollider.center;
        }
        else if (boxCollider != null)
        {
            originalColliderHeight = boxCollider.size.y;
            originalColliderCenter = boxCollider.center;
        }

        PlayAnim(runStateName);
    }

    void OnEnable()
    {
        if (distanceCoroutine == null)
            distanceCoroutine = StartCoroutine(AddDistanceRoutine());
    }

    void OnDisable()
    {
        if (distanceCoroutine != null)
        {
            StopCoroutine(distanceCoroutine);
            distanceCoroutine = null;
        }
    }

    void Update()
    {
        // 1. Continuous forward movement (same during run, jump, and slide)
        transform.Translate(Vector3.forward * (playerSpeed * Time.deltaTime), Space.World);

        // Keep child visual mesh centered on the root so slide animations don't lurch forward/back
        if (visualMeshTransform != null)
        {
            visualMeshTransform.localPosition = new Vector3(
                initialVisualLocalPos.x,
                initialVisualLocalPos.y,
                initialVisualLocalPos.z
            );
        }

        // 2. Keyboard & touch inputs
        HandleInput();

        // 3. Smooth lane movement (keep current Y and Z)
        float targetX = (currentLane - 1) * laneDistance;
        Vector3 desiredPos = new Vector3(targetX, transform.position.y, transform.position.z);
        float lerpFactor = 1f - Mathf.Exp(-laneSwitchSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desiredPos, lerpFactor);
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            MoveLeft();

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            MoveRight();

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
            Jump();

        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            Slide();

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                touchStartPos = touch.position;
                isTrackingTouch = true;
            }
            else if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) && isTrackingTouch)
            {
                isTrackingTouch = false;
                Vector2 delta = touch.position - touchStartPos;

                if (delta.magnitude < minSwipeDistance)
                    return;

                if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                {
                    if (delta.x < 0f) MoveLeft();
                    else MoveRight();
                }
                else
                {
                    if (delta.y > 0f) Jump();
                    else Slide();
                }
            }
        }
    }

    public void MoveLeft()
    {
        if (currentLane > 0)
            currentLane--;
    }

    public void MoveRight()
    {
        if (currentLane < 2)
            currentLane++;
    }

    public void Jump()
    {
        if (isJumping) return;

        if (isSliding)
            StopSlideImmediate();

        if (jumpCoroutine != null)
            StopCoroutine(jumpCoroutine);

        if (jumpFX != null)
        {
            jumpFX.Stop();
            jumpFX.Play();
        }

        jumpCoroutine = StartCoroutine(JumpRoutine());
    }

    private IEnumerator JumpRoutine()
    {
        isJumping = true;
        PlayAnim(jumpStateName);

        float halfDuration = Mathf.Max(0.05f, jumpDuration * 0.5f);
        float peakY = groundY + jumpHeight;

        // Ascend
        float elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / halfDuration);
            float smoothT = Mathf.Sin(t * Mathf.PI * 0.5f);
            float y = Mathf.Lerp(groundY, peakY, smoothT);
            transform.position = new Vector3(transform.position.x, y, transform.position.z);
            yield return null;
        }

        // Descend
        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / halfDuration);
            float smoothT = 1f - Mathf.Cos(t * Mathf.PI * 0.5f);
            float y = Mathf.Lerp(peakY, groundY, smoothT);
            transform.position = new Vector3(transform.position.x, y, transform.position.z);
            yield return null;
        }

        transform.position = new Vector3(transform.position.x, groundY, transform.position.z);
        isJumping = false;
        jumpCoroutine = null;

        if (!isSliding)
            PlayAnim(runStateName);
    }

    public void Slide()
    {
        if (isSliding || isJumping) return;

        if (slideCoroutine != null)
            StopCoroutine(slideCoroutine);

        if (slideFX != null)
        {
            slideFX.Stop();
            slideFX.Play();
        }

        slideCoroutine = StartCoroutine(SlideRoutine());
    }

    private IEnumerator SlideRoutine()
    {
        isSliding = true;
        PlayAnim(slideStateName);
        ApplySlideCollider();

        yield return new WaitForSeconds(slideDuration);

        StopSlideImmediate();

        if (!isJumping)
            PlayAnim(runStateName);
    }

    private void StopSlideImmediate()
    {
        if (slideCoroutine != null)
        {
            StopCoroutine(slideCoroutine);
            slideCoroutine = null;
        }

        ResetCollider();
        isSliding = false;
    }

    private void ApplySlideCollider()
    {
        float newHeight = originalColliderHeight * 0.5f;
        float heightDelta = originalColliderHeight - newHeight;

        if (capsuleCollider != null)
        {
            capsuleCollider.height = newHeight;
            capsuleCollider.center = new Vector3(
                originalColliderCenter.x,
                originalColliderCenter.y - (heightDelta * 0.5f),
                originalColliderCenter.z
            );
        }
        else if (boxCollider != null)
        {
            boxCollider.size = new Vector3(
                boxCollider.size.x,
                newHeight,
                boxCollider.size.z
            );
            boxCollider.center = new Vector3(
                originalColliderCenter.x,
                originalColliderCenter.y - (heightDelta * 0.5f),
                originalColliderCenter.z
            );
        }
    }

    private void ResetCollider()
    {
        if (capsuleCollider != null)
        {
            capsuleCollider.height = originalColliderHeight;
            capsuleCollider.center = originalColliderCenter;
        }
        else if (boxCollider != null)
        {
            boxCollider.size = new Vector3(boxCollider.size.x, originalColliderHeight, boxCollider.size.z);
            boxCollider.center = originalColliderCenter;
        }
    }

    // Returns true if respawned; false if no respawns remain
    public bool TryRespawn()
    {
        if (isInvulnerable) return true;
        if (respawnsLeft <= 0) return false;

        respawnsLeft--;
        enabled = true;
        playerSpeed = baseSpeed;

        if (isSliding)
            StopSlideImmediate();

        if (jumpCoroutine != null)
        {
            StopCoroutine(jumpCoroutine);
            jumpCoroutine = null;
            isJumping = false;
        }

        transform.position = new Vector3(transform.position.x, groundY, transform.position.z);
        PlayAnim(runStateName);
        StartCoroutine(RespawnInvulnerability());
        return true;
    }

    private IEnumerator RespawnInvulnerability()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(respawnInvulnerableTime);
        isInvulnerable = false;
    }

    private void PlayAnim(string stateName)
    {
        if (playerAnimator == null || string.IsNullOrEmpty(stateName)) return;

        int layer = 0;
        int hash = Animator.StringToHash(stateName);
        if (playerAnimator.HasState(layer, hash))
        {
            playerAnimator.CrossFadeInFixedTime(hash, 0.08f, layer, 0f);
        }
        else
        {
            Debug.LogWarning($"Animator state '{stateName}' not found on layer {layer} of {playerAnimator.name}.", this);
        }
    }

    private IEnumerator AddDistanceRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.35f);
            masterInfo.distanceRun += 1;
        }
    }
}