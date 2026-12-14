using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
#endif

public class playerMovement : MonoBehaviour
{
    [Header("Speed & Lane Settings")]
    public float playerSpeed = 6f;
    public float laneSwitchSpeed = 12f;
    public float laneDistance = 2f;
    private int currentLane = 1; // 0 = Left, 1 = Middle, 2 = Right

    [Header("Jump & Slide Timing")]
    public float jumpHeight = 1.3f;
    public float jumpDuration = 0.68f;
    public float slideDuration = 0.75f;

    [Header("Swipe Settings")]
    [Tooltip("Minimum swipe distance in pixels (scaled automatically for high-DPI screens).")]
    public float minSwipeDistance = 45f;
    [Tooltip("Trigger swipe as soon as distance is reached instead of waiting for finger lift.")]
    public bool triggerOnDragThreshold = true;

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
    private bool swipeConsumedThisTouch = false;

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
#if ENABLE_INPUT_SYSTEM
        EnhancedTouchSupport.Enable();
#endif
        if (distanceCoroutine == null)
            distanceCoroutine = StartCoroutine(AddDistanceRoutine());
    }

    void OnDisable()
    {
#if ENABLE_INPUT_SYSTEM
        EnhancedTouchSupport.Disable();
#endif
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

    private float GetEffectiveMinSwipeDistance()
    {
        // Scale relative to a 1080p reference height so 1080p/1440p/2400p screens feel consistent
        float scale = Mathf.Clamp(Screen.height / 1080f, 0.75f, 2.2f);
        return Mathf.Max(20f, minSwipeDistance * scale);
    }

    void HandleInput()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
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
            UnityEngine.Touch touch = Input.GetTouch(0);
            ProcessTouchSample(touch.position, touch.phase);
        }
#endif

#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame)
                MoveLeft();

            if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame)
                MoveRight();

            if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
                Jump();

            if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame)
                Slide();
        }

        var activeTouches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
        if (activeTouches.Count > 0)
        {
            var touch = activeTouches[0];
            UnityEngine.TouchPhase mappedPhase = touch.phase switch
            {
                UnityEngine.InputSystem.TouchPhase.Began => UnityEngine.TouchPhase.Began,
                UnityEngine.InputSystem.TouchPhase.Moved => UnityEngine.TouchPhase.Moved,
                UnityEngine.InputSystem.TouchPhase.Stationary => UnityEngine.TouchPhase.Stationary,
                UnityEngine.InputSystem.TouchPhase.Ended => UnityEngine.TouchPhase.Ended,
                UnityEngine.InputSystem.TouchPhase.Canceled => UnityEngine.TouchPhase.Canceled,
                _ => UnityEngine.TouchPhase.Stationary
            };
            ProcessTouchSample(touch.screenPosition, mappedPhase);
        }
#endif
    }

    private void ProcessTouchSample(Vector2 currentPos, UnityEngine.TouchPhase phase)
    {
        if (phase == UnityEngine.TouchPhase.Began)
        {
            touchStartPos = currentPos;
            isTrackingTouch = true;
            swipeConsumedThisTouch = false;
            return;
        }

        if (!isTrackingTouch)
            return;

        Vector2 delta = currentPos - touchStartPos;
        float threshold = GetEffectiveMinSwipeDistance();

        if (!swipeConsumedThisTouch && (triggerOnDragThreshold || phase == UnityEngine.TouchPhase.Ended))
        {
            if (delta.magnitude >= threshold)
            {
                DispatchSwipeDirection(delta);
                swipeConsumedThisTouch = true;

                // Reset origin so continuous swipes work without lifting finger
                touchStartPos = currentPos;
            }
        }

        if (phase == UnityEngine.TouchPhase.Ended || phase == UnityEngine.TouchPhase.Canceled)
        {
            isTrackingTouch = false;
            swipeConsumedThisTouch = false;
        }
    }

    private void DispatchSwipeDirection(Vector2 delta)
    {
        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            if (delta.x < 0f)
                MoveLeft();
            else
                MoveRight();
        }
        else
        {
            if (delta.y > 0f)
                Jump();
            else
                Slide();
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