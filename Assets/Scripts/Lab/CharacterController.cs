using System;
using UnityEngine;

namespace Xuan.Lab
{
    public class CharacterController : MonoBehaviour
    {
        private Animator animator;
        public Transform target;

        public Vector3 leftFootOriPos;
        public Quaternion leftFootRot;
        public Vector3 rightFootOriPos;
        public Quaternion rightFootRot;
        public float leftOffset;
        public float rightOffset;

        public float footHeight;
        public bool leftFootNeedIK;
        public bool rightFootNeedIK;
        public Vector3 leftFootIKTarPos;
        public Quaternion leftFootIKTarRot;

        public Vector3 rightFootIKTarPos;
        public Quaternion rightFootIKTarRot;
        public float preOffset;
        public float targetOffset;
        public Vector3 oriBodyPos;
        public Ray leftRay;
        public Ray rightRay;
        public Transform leftFootTrans;
        public Transform rightFootTrans;
        private void Awake()
        {
            animator = GetComponent<Animator>();
            // leftFootTrans = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            // rightFootTrans = animator.GetBoneTransform(HumanBodyBones.RightFoot);

        }

        private void Update()
        {

        }

        private void OnAnimatorIK(int layerIndex)
        {
            // var leftFootOriPos = animator.GetBoneTransform(HumanBodyBones.LeftFoot).position;
            var defaultMask = LayerMask.GetMask("Default");
            leftFootOriPos = animator.GetBoneTransform(HumanBodyBones.LeftFoot).position;
            rightFootOriPos = animator.GetBoneTransform(HumanBodyBones.RightFoot).position;
            leftRay = new Ray(leftFootOriPos + Vector3.up, Vector3.down);
            rightRay = new Ray(rightFootOriPos + Vector3.up, Vector3.down);

            // var leftOffset = 0f;
            if (Physics.Raycast(leftRay, out RaycastHit leftHit, 2f, defaultMask))
            {
                leftFootIKTarPos = leftHit.point;

                leftFootNeedIK = true;
            }
            else
            {
                leftFootNeedIK = false;
            }

            // var rightFootOriPos = animator.GetBoneTransform(HumanBodyBones.RightFoot).position;

            // var rightOffset = 0f;

            if (Physics.Raycast(rightRay, out RaycastHit rightHit, 2f, defaultMask))
            {
                rightFootIKTarPos = rightHit.point;
                rightFootIKTarRot = Quaternion.FromToRotation(Vector3.up, rightHit.normal) * transform.rotation;

                // rightFootTrans.position = rightHit.point + footHeight * Vector3.up;
                // rightFootRot = Quaternion.FromToRotation(Vector3.up, rightHit.normal) * transform.rotation;
                rightFootNeedIK = true;
            }
            else
            {
                rightFootNeedIK = false;
            }


            animator.SetIKPositionWeight(AvatarIKGoal.LeftFoot, 1);
            animator.SetIKRotationWeight(AvatarIKGoal.LeftFoot, 1);
            animator.SetIKPositionWeight(AvatarIKGoal.RightFoot, 1);
            animator.SetIKRotationWeight(AvatarIKGoal.RightFoot, 1);

            oriBodyPos = animator.bodyPosition;
            // leftOffset = leftFootTrans.position.y - leftFootIKTarget.y;
            // rightOffset = rightFootTrans.position.y - rightFootIKTarget.y;

            targetOffset = Math.Max(leftOffset, rightOffset);



            if (leftFootNeedIK)
            {
                animator.SetIKPosition(AvatarIKGoal.LeftFoot, leftFootIKTarPos);
                leftFootIKTarRot = Quaternion.FromToRotation(Vector3.up, leftHit.normal) *animator.GetIKRotation(AvatarIKGoal.LeftFoot);
                animator.SetIKRotation(AvatarIKGoal.LeftFoot, leftFootIKTarRot);

            }
            if (rightFootNeedIK)
            {
                animator.SetIKPosition(AvatarIKGoal.RightFoot, rightFootIKTarPos);
                leftFootIKTarRot = Quaternion.FromToRotation(Vector3.up, leftHit.normal) *animator.GetIKRotation(AvatarIKGoal.RightFoot);
                animator.SetIKRotation(AvatarIKGoal.RightFoot, rightFootIKTarRot);

            }
            // var smoothOffset = Mathf.Lerp(preOffset, targetOffset, 2f * Time.deltaTime);

            // animator.bodyPosition = oriBodyPos - smoothOffset * Vector3.up;
            // animator.SetLookAtWeight(1.0f,   // 总权重
            //     0.3f,   // 身体
            //     0.6f,   // 头
            //     1.0f,   // 眼睛
            //     0.2f    // clamp
            // );
            // animator.SetLookAtPosition(target.position);


            // var headTrans = animator.GetBoneTransform(HumanBodyBones.Head);
            // var dir = target.position - headTrans.position;
            // Quaternion lookRot = Quaternion.LookRotation(dir);
            // headTrans.rotation = lookRot;
        }
        private void LateUpdate()
        {
            // preOffset = targetOffset;
        }
        private void OnDrawGizmos()
        {
            if (!Application.isPlaying)
                return;
            Gizmos.color = Color.red;
            Gizmos.DrawLine(leftFootOriPos + Vector3.up, leftFootIKTarPos);
            Gizmos.DrawLine(rightFootOriPos + Vector3.up, rightFootIKTarPos);
            Gizmos.DrawCube(leftFootIKTarPos, new Vector3(0.5f, 0.5f, 0.5f));
            Gizmos.DrawCube(rightFootIKTarPos, new Vector3(0.5f, 0.5f, 0.5f));
        }
    }
}