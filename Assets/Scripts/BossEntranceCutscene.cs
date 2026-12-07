using System.Collections;
using UnityEngine;

public class BossEntranceCutscene : MonoBehaviour
{
    [Header("Cutscene Dummy & Real Boss")]
    [SerializeField] private GameObject cutsceneDummyObject;
    [SerializeField] private Animator cutsceneDummyAnimator;
    [SerializeField] private BossController realBossController;
    [SerializeField] private Transform skySpawnPoint;
    [SerializeField] private Transform groundLandingPoint;

    [Header("Cameras & Player Lock")]
    [SerializeField] private Camera mainGameplayCamera;
    [SerializeField] private Camera cutsceneCamera;
    [SerializeField] private ComboController playerComboController;

    [Header("Cutscene Timing & Animations")]
    [SerializeField] private float dropDuration = 0.55f;
    [SerializeField] private AnimationCurve dropCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] private string landTrigger = "Land";
    [SerializeField] private string roarTrigger = "Roar";
    [SerializeField] private float delayBeforeRoar = 0.45f;
    [SerializeField] private float roarDuration = 2.2f;

    [Header("Optional Juice (Audio & Impact)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip landImpactSFX;
    [SerializeField] private AudioClip roarSFX;
    [SerializeField] private ParticleSystem landingDustVFX;
    [SerializeField] private float shakeIntensity = 0.25f;
    [SerializeField] private float shakeDuration = 0.35f;

    private bool hasPlayed = false;

    private void Awake()
    {
        if (cutsceneCamera != null)
            cutsceneCamera.gameObject.SetActive(false);

        if (cutsceneDummyObject != null)
            cutsceneDummyObject.SetActive(false);

        if (realBossController != null)
            realBossController.gameObject.SetActive(false);

        if (cutsceneDummyAnimator == null && cutsceneDummyObject != null)
            cutsceneDummyAnimator = cutsceneDummyObject.GetComponentInChildren<Animator>();
    }

    public void PlayEntranceCutscene()
    {
        if (hasPlayed) return;
        hasPlayed = true;
        StartCoroutine(CutsceneRoutine());
    }

    private IEnumerator CutsceneRoutine()
    {
        // At the start of CutsceneRoutine():
        if (QuestManager.Instance != null) QuestManager.Instance.SetQuestPanelVisible(false);

        SetPlayerControlEnabled(false);
        SetCutsceneCameraActive(true);

        Transform dummyTransform = cutsceneDummyObject != null ? cutsceneDummyObject.transform : null;
        Vector3 startPos = skySpawnPoint != null
            ? skySpawnPoint.position
            : groundLandingPoint.position + Vector3.up * 18f;
        Vector3 endPos = groundLandingPoint.position;

        if (dummyTransform != null)
        {
            dummyTransform.position = startPos;
            dummyTransform.rotation = groundLandingPoint.rotation;
            cutsceneDummyObject.SetActive(true);
        }

        // 1. Slam down from the sky
        float elapsed = 0f;
        while (elapsed < dropDuration)
        {
            elapsed += Time.deltaTime;
            float t = dropCurve.Evaluate(Mathf.Clamp01(elapsed / dropDuration));
            if (dummyTransform != null)
                dummyTransform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
        if (dummyTransform != null)
            dummyTransform.position = endPos;

        // 2. Landing impact
        if (cutsceneDummyAnimator != null && !string.IsNullOrEmpty(landTrigger))
            cutsceneDummyAnimator.SetTrigger(landTrigger);

        if (landingDustVFX != null)
            landingDustVFX.Play();

        if (audioSource != null && landImpactSFX != null)
            audioSource.PlayOneShot(landImpactSFX);

        if (cutsceneCamera != null && shakeIntensity > 0f)
            StartCoroutine(ShakeCamera(cutsceneCamera.transform, shakeDuration, shakeIntensity));

        yield return new WaitForSeconds(delayBeforeRoar);

        // 3. Roar
        if (cutsceneDummyAnimator != null && !string.IsNullOrEmpty(roarTrigger))
            cutsceneDummyAnimator.SetTrigger(roarTrigger);

        if (audioSource != null && roarSFX != null)
            audioSource.PlayOneShot(roarSFX);

        yield return new WaitForSeconds(roarDuration);

        // 4. Swap dummy mesh for the real boss at groundLandingPoint
        if (cutsceneDummyObject != null)
            cutsceneDummyObject.SetActive(false);

        if (realBossController != null)
        {
            realBossController.transform.position = endPos;
            realBossController.transform.rotation = groundLandingPoint.rotation;
            realBossController.gameObject.SetActive(true);
            realBossController.ActivateBossAfterCutscene();
        }

        SetCutsceneCameraActive(false);
        SetPlayerControlEnabled(true);

        // At the end of CutsceneRoutine(), right after realBossController activates:
        if (QuestManager.Instance != null) QuestManager.Instance.SetQuestPanelVisible(true);
    }

    private void SetCutsceneCameraActive(bool active)
    {
        if (cutsceneCamera != null) cutsceneCamera.gameObject.SetActive(active);
        if (mainGameplayCamera != null) mainGameplayCamera.gameObject.SetActive(!active);
    }

    private void SetPlayerControlEnabled(bool enabled)
    {
        if (playerComboController != null)
            playerComboController.enabled = enabled;
    }

    private IEnumerator ShakeCamera(Transform camTransform, float duration, float magnitude)
    {
        Vector3 originalLocalPos = camTransform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float damper = 1f - (elapsed / duration);
            Vector3 offset = Random.insideUnitSphere * (magnitude * damper);
            camTransform.localPosition = originalLocalPos + offset;
            yield return null;
        }

        camTransform.localPosition = originalLocalPos;
    }
}
