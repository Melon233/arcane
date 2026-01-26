using System;
using NUnit.Framework.Constraints;
using UnityEngine;

namespace Xuan.Lab
{
    public class CharacterController : MonoBehaviour
    {
        private Animator animator;
        public Transform target;
        public Transform weapon;
        public float leftOffset;
        public float rightOffset;

        public float footHeight;
        public bool leftFootNeedIK;
        public bool rightFootNeedIK;

        public Vector3 leftFootIKTarPos;
        public Quaternion leftFootIKTarRot;
        public Vector3 rightFootIKTarPos;
        public Quaternion rightFootIKTarRot;

        public Vector3 leftHandIKTarPos;
        public Quaternion leftHandIKTarRot;
        public Vector3 rightHandIKTarPos;
        public Quaternion rightHandIKTarRot;

        public Ray leftRay;
        public Ray rightRay;
        public Transform leftFootTrans;
        public Transform rightFootTrans;
        public Transform leftHandTrans;
        public Transform rightHandTrans;
        public bool leftFootGrounded;
        public bool rightFootGrounded;
        public bool isClimbing;

        public AnimationCurve curve;
        private void Start()
        {
            animator = GetComponent<Animator>();
            leftFootTrans = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            rightFootTrans = animator.GetBoneTransform(HumanBodyBones.RightFoot);
            leftHandTrans = animator.GetBoneTransform(HumanBodyBones.LeftHand);
            rightHandTrans = animator.GetBoneTransform(HumanBodyBones.RightHand);
            if (!weapon) return;
            weapon.SetParent(leftHandTrans, false);
            weapon.localScale = new Vector3(0.01f, 0.01f, 0.01f);
            weapon.localRotation *= Quaternion.Euler(new Vector3(-70f, 0, 0));
        }

        private void Update()
        {

        }

        private void OnAnimatorIK(int layerIndex)
        {
            var defaultMask = LayerMask.GetMask("Default");
            animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1);
            animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, 1);
            animator.SetIKPositionWeight(AvatarIKGoal.RightHand, 1);
            animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 1);

            animator.SetIKPositionWeight(AvatarIKGoal.LeftFoot, 1);
            animator.SetIKRotationWeight(AvatarIKGoal.LeftFoot, 1);
            animator.SetIKPositionWeight(AvatarIKGoal.RightFoot, 1);
            animator.SetIKRotationWeight(AvatarIKGoal.RightFoot, 1);

            var wallRay = new Ray(transform.position, transform.forward);
            if (isClimbing = Physics.Raycast(wallRay, out var wallHit, 2f, defaultMask))
            {
                var leftHandRay = new Ray(leftHandTrans.position, transform.forward);
                var rightHandRay = new Ray(rightHandTrans.position, transform.forward);
                var leftFootRay = new Ray(leftFootTrans.position, transform.forward);
                var rightFootRay = new Ray(rightFootTrans.position, transform.forward);

                Physics.Raycast(leftHandRay, out var LHHit, 2f, defaultMask);
                Physics.Raycast(rightHandRay, out var RHHit, 2f, defaultMask);
                Physics.Raycast(leftFootRay, out var LFHit, 2f, defaultMask);
                Physics.Raycast(rightFootRay, out var RFHit, 2f, defaultMask);

                leftHandIKTarPos = LHHit.point;
                leftHandIKTarRot = Quaternion.FromToRotation(Vector3.up, LHHit.normal) * transform.rotation;
                rightHandIKTarPos = RHHit.point;
                rightHandIKTarRot = Quaternion.FromToRotation(Vector3.up, RHHit.normal) * transform.rotation;

                leftFootIKTarPos = LFHit.point;
                leftFootIKTarRot = Quaternion.FromToRotation(Vector3.up, LFHit.normal) * transform.rotation;
                rightFootIKTarPos = RFHit.point;
                rightFootIKTarRot = Quaternion.FromToRotation(Vector3.up, RFHit.normal) * transform.rotation;

                animator.SetIKPosition(AvatarIKGoal.LeftHand, leftHandIKTarPos);
                animator.SetIKRotation(AvatarIKGoal.LeftHand, leftHandIKTarRot);
                animator.SetIKPosition(AvatarIKGoal.RightHand, rightHandIKTarPos);
                animator.SetIKRotation(AvatarIKGoal.RightHand, rightHandIKTarRot);

                animator.SetIKPosition(AvatarIKGoal.LeftFoot, leftFootIKTarPos);
                animator.SetIKRotation(AvatarIKGoal.LeftFoot, leftFootIKTarRot);
                animator.SetIKPosition(AvatarIKGoal.RightFoot, rightFootIKTarPos);
                animator.SetIKRotation(AvatarIKGoal.RightFoot, rightFootIKTarRot);

            }
            else
            {
                leftRay = new Ray(leftFootTrans.position + Vector3.up, Vector3.down);
                rightRay = new Ray(rightFootTrans.position + Vector3.up, Vector3.down);

                if (leftFootNeedIK = Physics.Raycast(leftRay, out RaycastHit leftHit, 2f, defaultMask))
                {
                    leftFootIKTarPos = leftHit.point + footHeight * Vector3.up;
                    leftFootIKTarRot = Quaternion.FromToRotation(Vector3.up, leftHit.normal) * transform.rotation;
                    animator.SetIKPosition(AvatarIKGoal.LeftFoot, leftFootIKTarPos);
                    // leftFootIKTarRot = Quaternion.FromToRotation(Vector3.up, leftHit.normal) *animator.GetIKRotation(AvatarIKGoal.LeftFoot);
                    animator.SetIKRotation(AvatarIKGoal.LeftFoot, leftFootIKTarRot);
                }

                if (rightFootNeedIK = Physics.Raycast(rightRay, out RaycastHit rightHit, 2f, defaultMask))
                {
                    rightFootIKTarPos = rightHit.point + footHeight * Vector3.up;
                    rightFootIKTarRot = Quaternion.FromToRotation(Vector3.up, rightHit.normal) * transform.rotation;
                    animator.SetIKPosition(AvatarIKGoal.RightFoot, rightFootIKTarPos);
                    // leftFootIKTarRot = Quaternion.FromToRotation(Vector3.up, leftHit.normal) *animator.GetIKRotation(AvatarIKGoal.RightFoot);
                    animator.SetIKRotation(AvatarIKGoal.RightFoot, rightFootIKTarRot);
                }




                leftOffset = leftFootTrans.position.y - leftFootIKTarPos.y;
                rightOffset = rightFootTrans.position.y - rightFootIKTarPos.y;
                leftFootGrounded = leftOffset < 0 ? true : false;
                rightFootGrounded = rightOffset < 0 ? true : false;

                if (leftFootGrounded == !rightFootGrounded)
                {
                    // animator.applyRootMotion = true;
                    animator.bodyPosition -= Math.Abs(leftOffset - rightOffset) * Vector3.up;
                }
            }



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
        private void OnDrawGizmos()
        {
            if (!Application.isPlaying)
                return;
            Gizmos.color = Color.red;

            if (isClimbing)
            {
                Gizmos.DrawLine(leftHandTrans.position, leftHandIKTarPos);
                Gizmos.DrawLine(rightHandTrans.position, rightHandIKTarPos);
                Gizmos.DrawCube(leftHandIKTarPos, new Vector3(0.5f, 0.5f, 0.5f));
                Gizmos.DrawCube(rightHandIKTarPos, new Vector3(0.5f, 0.5f, 0.5f));

            }

            Gizmos.DrawLine(leftFootTrans.position + Vector3.up, leftFootIKTarPos);
            Gizmos.DrawLine(rightFootTrans.position + Vector3.up, rightFootIKTarPos);
            Gizmos.DrawCube(leftFootIKTarPos, new Vector3(0.5f, 0.5f, 0.5f));
            Gizmos.DrawCube(rightFootIKTarPos, new Vector3(0.5f, 0.5f, 0.5f));
        }
    }
}