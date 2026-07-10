using UnityEngine;

/// <summary>
/// Quản lý tham chiếu các bone (xương) chính của nhân vật enemy,
/// dùng để hệ thống AiLock xác định điểm ngắm (đầu, thân, tay, chân).
/// Gắn script này vào GameObject gốc của enemy (nơi có Animator).
/// </summary>
public class EnemySkeleton : MonoBehaviour
{
    [Header("Xương chính (kéo thả từ Rig vào)")]
    public Transform head;         // Sọ / đầu - điểm headshot
    public Transform neck;
    public Transform spine;        // Thân trên
    public Transform hips;         // Thân dưới / gốc thân

    [Header("Tay")]
    public Transform leftUpperArm;
    public Transform leftForeArm;
    public Transform leftHand;
    public Transform rightUpperArm;
    public Transform rightForeArm;
    public Transform rightHand;

    [Header("Chân")]
    public Transform leftUpperLeg;
    public Transform leftLowerLeg;
    public Transform leftFoot;
    public Transform rightUpperLeg;
    public Transform rightLowerLeg;
    public Transform rightFoot;

    [Header("Tùy chọn: tự động lấy từ Animator (Humanoid Avatar)")]
    public bool autoFillFromAnimator = true;

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();

        if (autoFillFromAnimator && animator != null && animator.isHuman)
        {
            AutoFillBones();
        }
    }

    void AutoFillBones()
    {
        head = animator.GetBoneTransform(HumanBodyBones.Head);
        neck = animator.GetBoneTransform(HumanBodyBones.Neck);
        spine = animator.GetBoneTransform(HumanBodyBones.Spine);
        hips = animator.GetBoneTransform(HumanBodyBones.Hips);

        leftUpperArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        leftForeArm = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
        leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);

        rightUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
        rightForeArm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
        rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);

        leftUpperLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
        leftLowerLeg = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
        leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);

        rightUpperLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
        rightLowerLeg = animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
        rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot);
    }

    public Transform GetAimPoint(AimBodyPart part = AimBodyPart.Head)
    {
        switch (part)
        {
            case AimBodyPart.Head: return head != null ? head : spine;
            case AimBodyPart.Spine: return spine;
            case AimBodyPart.Hips: return hips;
            case AimBodyPart.LeftHand: return leftHand;
            case AimBodyPart.RightHand: return rightHand;
            default: return head;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (head != null) Gizmos.DrawWireSphere(head.position, 0.12f);

        Gizmos.color = Color.yellow;
        if (spine != null) Gizmos.DrawWireSphere(spine.position, 0.1f);
        if (hips != null) Gizmos.DrawWireSphere(hips.position, 0.1f);

        Gizmos.color = Color.cyan;
        if (leftHand != null) Gizmos.DrawWireSphere(leftHand.position, 0.06f);
        if (rightHand != null) Gizmos.DrawWireSphere(rightHand.position, 0.06f);

        Gizmos.color = Color.green;
        if (leftFoot != null) Gizmos.DrawWireSphere(leftFoot.position, 0.06f);
        if (rightFoot != null) Gizmos.DrawWireSphere(rightFoot.position, 0.06f);
    }
}

public enum AimBodyPart
{
    Head,
    Spine,
    Hips,
    LeftHand,
    RightHand
}
