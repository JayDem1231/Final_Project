using UnityEngine;

public class AnimationEventBridge : MonoBehaviour
{
    // CHANGE "PlayerController" to match your actual script name (e.g. ComboController) if it's different!
    [SerializeField] private ComboController targetController;

    private void Awake()
    {
        if (targetController == null)
            targetController = GetComponentInParent<ComboController>();
    }

    public void AnimationEvent_EnableHitbox() => targetController?.AnimationEvent_EnableHitbox();
    public void AnimationEvent_DisableHitbox() => targetController?.AnimationEvent_DisableHitbox();
    public void AnimationEvent_AttackFinished() => targetController?.AnimationEvent_AttackFinished();
}
