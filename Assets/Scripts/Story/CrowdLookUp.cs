using System;
using DG.Tweening;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>うつむいていた人たちが、1 人ずつ顔を上げる（時計塔の場面）。始まりは全員うつむかせておく</summary>
    public class CrowdLookUp : MonoBehaviour
    {
        [Serializable]
        class Person
        {
            public Transform head;
            [Tooltip("顔を上げ始めるまでの時間（秒）")]
            [Min(0f)] public float delay;
            [Tooltip("うれしくて跳ねる体。跳ねない人は空のまま")]
            public Transform hopper;
        }

        [SerializeField] Person[] people = new Person[0];
        [Tooltip("うつむく角度（度）")]
        [SerializeField] float downAngle = 18f;
        [Tooltip("見上げる角度（度）")]
        [SerializeField] float upAngle = 26f;
        [SerializeField, Min(0.05f)] float turnTime = 1.1f;
        [SerializeField, Min(0f)] float hopHeight = 0.22f;

        void Awake()
        {
            foreach (Person person in people) person.head.localRotation *= Quaternion.Euler(downAngle, 0f, 0f);
        }

        public void Begin()
        {
            foreach (Person person in people)
            {
                Quaternion up = person.head.localRotation * Quaternion.Euler(-downAngle - upAngle, 0f, 0f);
                person.head.DOLocalRotateQuaternion(up, turnTime).SetDelay(person.delay).SetEase(Ease.InOutSine).SetLink(gameObject);
                if (person.hopper == null) continue;
                person.hopper.DOLocalJump(person.hopper.localPosition, hopHeight, 3, 1.2f).SetDelay(person.delay + turnTime).SetLink(gameObject);
            }
        }
    }
}
