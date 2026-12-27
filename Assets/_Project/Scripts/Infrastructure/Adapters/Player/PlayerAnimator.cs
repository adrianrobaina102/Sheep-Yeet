using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerAnimator : MonoBehaviour
    {
        private const float DampSpeed = 10f;
        private const float IkBlendSpeed = 12f;
        private const float GrabHandLateralOffset = 0.22f;
        private static readonly Vector3 RightArmOffset = new Vector3(0.04f, 0.02f, -0.07f);
        private static readonly Vector3 WristRotationOffset = new Vector3(0f, 0f, -90f);
        private static readonly Vector3 WeaponOnHandPositionOffset = new Vector3(-0.03f, -0.02f, 0.05f);

        private static readonly int HorHash = Animator.StringToHash("Hor");
        private static readonly int VertHash = Animator.StringToHash("Vert");
        private static readonly int StateHash = Animator.StringToHash("State");
        private static readonly int IsJumpHash = Animator.StringToHash("IsJump");

        private static readonly string[] HeadPartNames =
        {
            "Faces",
            "Hairstyle",
            "Hat",
            "Glasses",
            "Mustache",
            "Accessories"
        };

        [SerializeField] private Animator animator;

        private PlayerInputReader input;
        private PlayerJump playerJump;
        private PlayerGrab playerGrab;
        private PlayerMelee playerMelee;
        private AnimatorIkRelay ikRelay;
        private Transform rightHandBone;
        private float currentHor;
        private float currentVert;
        private float currentState;
        private float leftHandWeight;
        private float rightHandWeight;

        public void Initialize(
            PlayerInputReader input,
            PlayerJump playerJump,
            PlayerGrab playerGrab,
            PlayerMelee playerMelee,
            Camera playerCamera,
            int headLayer)
        {
            this.input = input;
            this.playerJump = playerJump;
            this.playerGrab = playerGrab;
            this.playerMelee = playerMelee;

            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (animator != null)
            {
                rightHandBone = animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.RightHand) : null;
                AttachIkRelay();

                if (headLayer >= 0)
                    ConfigureFirstPersonHeadCulling(animator.transform, playerCamera, headLayer);
            }
        }

        private void OnDestroy()
        {
            if (ikRelay != null)
                ikRelay.OnAnimatorIkPass -= HandleAnimatorIK;
        }

        private void Update()
        {
            if (animator == null || input == null)
                return;

            Vector2 move = input.MoveInput;
            float targetState = Mathf.Clamp01(move.magnitude);
            float step = Time.deltaTime * DampSpeed;

            currentHor = Mathf.MoveTowards(currentHor, move.x, step);
            currentVert = Mathf.MoveTowards(currentVert, move.y, step);
            currentState = Mathf.MoveTowards(currentState, targetState, step);

            animator.SetFloat(HorHash, currentHor);
            animator.SetFloat(VertHash, currentVert);
            animator.SetFloat(StateHash, currentState);
            animator.SetBool(IsJumpHash, playerJump != null && !playerJump.IsGrounded);
        }

        private void LateUpdate()
        {
            if (rightHandBone == null || playerMelee == null || !playerMelee.HasWeapon)
                return;

            Transform weaponHold = playerMelee.WeaponHoldPoint;
            Transform weaponTransform = playerMelee.EquippedWeaponTransform;
            if (weaponHold == null || weaponTransform == null)
                return;

            Quaternion weaponRot = weaponHold.rotation;
            Vector3 weaponPos = rightHandBone.position + weaponRot * WeaponOnHandPositionOffset;
            weaponTransform.SetPositionAndRotation(weaponPos, weaponRot);
        }

        private void AttachIkRelay()
        {
            if (ikRelay != null)
                ikRelay.OnAnimatorIkPass -= HandleAnimatorIK;

            if (!animator.TryGetComponent(out ikRelay))
                ikRelay = animator.gameObject.AddComponent<AnimatorIkRelay>();

            ikRelay.OnAnimatorIkPass += HandleAnimatorIK;
        }

        private void HandleAnimatorIK(int layerIndex)
        {
            if (layerIndex != 0 || animator == null)
                return;

            bool holdingSheep = playerGrab != null && playerGrab.IsHolding && playerGrab.HoldPoint != null;
            bool holdingWeapon = !holdingSheep && playerMelee != null && playerMelee.HasWeapon && playerMelee.WeaponHoldPoint != null;

            float step = Time.deltaTime * IkBlendSpeed;
            leftHandWeight = Mathf.MoveTowards(leftHandWeight, holdingSheep ? 1f : 0f, step);
            rightHandWeight = Mathf.MoveTowards(rightHandWeight, (holdingSheep || holdingWeapon) ? 1f : 0f, step);

            if (holdingSheep)
            {
                Transform hold = playerGrab.HoldPoint;
                Vector3 offset = hold.right * GrabHandLateralOffset;
                ApplyHandIk(AvatarIKGoal.LeftHand, leftHandWeight, hold.position - offset, Quaternion.identity, false);
                ApplyHandIk(AvatarIKGoal.RightHand, rightHandWeight, hold.position + offset, Quaternion.identity, false);
                return;
            }

            ApplyHandIk(AvatarIKGoal.LeftHand, leftHandWeight, Vector3.zero, Quaternion.identity, false);

            if (holdingWeapon)
            {
                Transform weaponHold = playerMelee.WeaponHoldPoint;
                Vector3 handPos = weaponHold.TransformPoint(RightArmOffset);
                Quaternion handRot = weaponHold.rotation * Quaternion.Euler(WristRotationOffset);
                ApplyHandIk(AvatarIKGoal.RightHand, rightHandWeight, handPos, handRot, true);
                return;
            }

            ApplyHandIk(AvatarIKGoal.RightHand, rightHandWeight, Vector3.zero, Quaternion.identity, false);
        }

        private void ApplyHandIk(
            AvatarIKGoal goal,
            float weight,
            Vector3 targetPosition,
            Quaternion targetRotation,
            bool applyRotation)
        {
            animator.SetIKPositionWeight(goal, weight);
            animator.SetIKRotationWeight(goal, applyRotation ? weight : 0f);

            if (weight <= 0.001f)
                return;

            animator.SetIKPosition(goal, targetPosition);
            if (applyRotation)
                animator.SetIKRotation(goal, targetRotation);
        }

        private static void ConfigureFirstPersonHeadCulling(Transform visualRoot, Camera playerCamera, int headLayer)
        {
            if (playerCamera != null)
                playerCamera.cullingMask &= ~(1 << headLayer);

            Transform[] children = visualRoot.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                if (!IsHeadPart(children[i].name))
                    continue;

                SetLayerRecursively(children[i], headLayer);
            }
        }

        private static bool IsHeadPart(string objectName)
        {
            for (int i = 0; i < HeadPartNames.Length; i++)
            {
                if (objectName == HeadPartNames[i])
                    return true;
            }

            return false;
        }

        private static void SetLayerRecursively(Transform root, int layer)
        {
            root.gameObject.layer = layer;
            for (int i = 0; i < root.childCount; i++)
                SetLayerRecursively(root.GetChild(i), layer);
        }
    }
}
