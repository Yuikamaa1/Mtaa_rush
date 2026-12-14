using System.Collections;
using UnityEngine;

public class PlayerStartDelay : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float idleDelaySeconds = 1.5f;
    [SerializeField] private float transitionBlendTime = 0.15f;

    [Header("References")]
    [SerializeField] private MonoBehaviour playerMovementScript;
    [SerializeField] private Animator playerAnimator;

    [Header("Animator State & Parameter Names")]
    [SerializeField] private string idleStateName = "Breathing Idle";
    [SerializeField] private string runStateName = "Running";
    [SerializeField] private string isRunningBoolParam = "isRunning";

    public bool CanRun { get; private set; }

    void Awake()
    {
        // Guarantee normal time scale on every restart
        Time.timeScale = 1f;
        CanRun = false;

        // Disable movement BEFORE any Start() method runs
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;
    }

    void Start()
    {
        StartCoroutine(StartRunAfterDelay());
    }

    private IEnumerator StartRunAfterDelay()
    {
        if (playerAnimator == null)
            playerAnimator = GetComponentInChildren<Animator>();

        if (playerAnimator != null && playerAnimator.runtimeAnimatorController != null)
        {
            // Reset all triggers/states from the previous run
            playerAnimator.Rebind();
            playerAnimator.Update(0f);

            if (HasParameter(playerAnimator, isRunningBoolParam))
                playerAnimator.SetBool(isRunningBoolParam, false);

            if (HasState(playerAnimator, idleStateName))
                playerAnimator.Play(idleStateName, 0, 0f);
        }

        // Wait 1.5 real seconds in Idle before running
        yield return new WaitForSecondsRealtime(idleDelaySeconds);

        CanRun = true;

        if (playerAnimator != null && playerAnimator.runtimeAnimatorController != null)
        {
            if (HasParameter(playerAnimator, isRunningBoolParam))
                playerAnimator.SetBool(isRunningBoolParam, true);
            else if (HasState(playerAnimator, runStateName))
                playerAnimator.CrossFadeInFixedTime(runStateName, transitionBlendTime, 0);
        }

        if (playerMovementScript != null)
            playerMovementScript.enabled = true;
    }

    private bool HasState(Animator anim, string stateName)
    {
        if (string.IsNullOrEmpty(stateName)) return false;
        return anim.HasState(0, Animator.StringToHash(stateName));
    }

    private bool HasParameter(Animator anim, string paramName)
    {
        if (string.IsNullOrEmpty(paramName)) return false;
        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == paramName) return true;
        }
        return false;
    }
}