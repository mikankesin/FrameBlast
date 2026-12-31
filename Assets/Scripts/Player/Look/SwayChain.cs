using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>
    /// 揺れる骨のつながり 1 本（すその片側、結んだ髪など）。
    /// 骨の先の点を、慣性・元の形へ戻る力・重さで動かし、骨をその点へ向ける。
    /// </summary>
    [Serializable]
    public class SwayChain
    {
        [Tooltip("いちばん根もとの骨。子を先までたどる")]
        public Transform root;
        [Tooltip("元の形へ戻る力。大きいほど固い")]
        [Min(0f)] public float stiffness = 18f;
        [Tooltip("勢いの弱まりやすさ（0〜1）。大きいほど早く止まる")]
        [Range(0f, 1f)] public float damping = 0.14f;
        [Tooltip("下へ引く力（m/秒²）")]
        [Min(0f)] public float gravity = 2f;
        [Tooltip("元の向きから曲がってよい角度（度）")]
        [Range(0f, 90f)] public float maxAngle = 35f;
        [Tooltip("体に当たるときの太さ（m）")]
        [Min(0f)] public float radius = 0.02f;
        [Tooltip("使う当たりの番号（SwayBones の Colliders）。空なら当たりを見ない")]
        public int[] colliders = new int[0];

        [Header("腕などに付いていく（ケープ）")]
        [Tooltip("付いていく骨。空なら付いていかない")]
        public Transform follow;
        [Tooltip("follow の先の骨。follow からこの骨への向きを見る")]
        public Transform followTip;
        [Tooltip("服を作ったときの、その向き（root の親から見た向き）")]
        public Vector3 followRest = Vector3.down;
        [Tooltip("どれだけ付いていくか（0〜1）")]
        [Range(0f, 1f)] public float followAmount = 0.8f;
        [Tooltip("付いていく角度の上限（度）")]
        [Range(0f, 90f)] public float followLimit = 55f;

        class Joint
        {
            public Transform bone;
            public Quaternion restRotation;
            public Vector3 axis;
            public float length;
            public Vector3 tail;
            public Vector3 previousTail;
        }

        readonly List<Joint> joints = new();

        /// <summary>骨の元の形を覚える</summary>
        public void Build()
        {
            joints.Clear();
            for (Transform bone = root; bone != null; bone = bone.childCount > 0 ? bone.GetChild(0) : null)
            {
                // 先の骨には子がないので、手前の骨と同じ長さで、同じ向きに伸ばす
                Vector3 tail = bone.childCount > 0 ? bone.GetChild(0).localPosition
                    : joints.Count > 0 ? joints[joints.Count - 1].axis * joints[joints.Count - 1].length : Vector3.up * 0.05f;
                joints.Add(new Joint { bone = bone, restRotation = bone.localRotation, axis = tail.normalized, length = tail.magnitude * bone.lossyScale.y });
            }
        }

        /// <summary>揺れを消して、元の形に戻す</summary>
        public void ResetPose()
        {
            foreach (Joint joint in joints)
            {
                joint.bone.localRotation = joint.restRotation;
                joint.tail = joint.previousTail = joint.bone.position + joint.bone.rotation * joint.axis * joint.length;
            }
        }

        /// <summary>体が動いたぶんの一部を、先の点にも足す。足したぶんは、なびきに使わない</summary>
        public void Carry(Vector3 offset)
        {
            foreach (Joint joint in joints)
            {
                joint.tail += offset;
                joint.previousTail += offset;
            }
        }

        public void Simulate(float deltaTime, SwayCollider[] allColliders)
        {
            float keep = Mathf.Pow(1f - damping, deltaTime * 60f);
            Quaternion carried = FollowRotation();
            foreach (Joint joint in joints)
            {
                Transform bone = joint.bone;
                Vector3 head = bone.position;
                Quaternion rest = bone.parent.rotation * joint.restRotation;
                // 2 つ目からの骨は、親がもう回っているので足さない
                if (bone == root) rest = carried * rest;
                Vector3 restDirection = rest * joint.axis;

                Vector3 next = joint.tail + (joint.tail - joint.previousTail) * keep;
                next += (head + restDirection * joint.length - joint.tail) * (1f - Mathf.Exp(-stiffness * deltaTime));
                next += Vector3.down * (gravity * deltaTime * deltaTime);

                foreach (int index in colliders)
                {
                    if (index >= 0 && index < allColliders.Length) next = allColliders[index].PushOut(next, radius);
                }

                Vector3 direction = Vector3.RotateTowards(restDirection, (next - head).normalized, maxAngle * Mathf.Deg2Rad, 0f);
                joint.previousTail = joint.tail;
                joint.tail = head + direction * joint.length;
                bone.rotation = Quaternion.FromToRotation(restDirection, direction) * rest;
            }
        }

        /// <summary>follow の骨が、服を作ったときの向きからどれだけ回っているか</summary>
        Quaternion FollowRotation()
        {
            if (follow == null || followTip == null) return Quaternion.identity;
            Quaternion turn = Quaternion.FromToRotation(root.parent.TransformDirection(followRest), followTip.position - follow.position);
            return Quaternion.RotateTowards(Quaternion.identity, Quaternion.Slerp(Quaternion.identity, turn, followAmount), followLimit);
        }
    }
}
