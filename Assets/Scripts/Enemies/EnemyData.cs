using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>敵の種類ごとの性格（気づく距離・速さ・ひるみやすさなど）。同じ種類の敵で共有する</summary>
    [CreateAssetMenu(fileName = "Enemy", menuName = "FrameBlast/敵データ")]
    public class EnemyData : ScriptableObject
    {
        [Header("気づく")]
        [Tooltip("前を見て気づける距離（m）")]
        [Min(0f)] public float sightRange = 14f;
        [Tooltip("見える範囲の角度（度、左右合わせて）")]
        [Range(0f, 360f)] public float sightAngle = 150f;
        [Tooltip("向きに関係なく気づく距離（m）")]
        [Min(0f)] public float senseRange = 4f;
        [Tooltip("気づいてから追い始めるまでの時間（秒）")]
        [Min(0f)] public float noticeTime = 0.7f;
        [Tooltip("この距離より離れたら追うのをやめる（m）")]
        [Min(0f)] public float loseRange = 22f;
        [Tooltip("縄張りの中心からこの距離より離れたら、追うのをやめて戻る（m）")]
        [Min(0f)] public float leashRange = 30f;

        [Tooltip("気づいたとき・攻撃されたときに、同じ種類の仲間に知らせる距離（m）。0 なら知らせない")]
        [Min(0f)] public float alertRadius = 0f;

        [Header("うろうろ")]
        [Tooltip("縄張りの中心から、歩き回る範囲（m）")]
        [Min(0f)] public float wanderRadius = 6f;
        [Tooltip("次に歩き出すまでの時間の範囲（秒）")]
        public Vector2 wanderWait = new Vector2(1.5f, 4f);

        [Header("動き")]
        [Tooltip("歩く速さ（m/秒）")]
        [Min(0f)] public float walkSpeed = 1.3f;
        [Tooltip("追うときの速さ（m/秒）。プレイヤーのふだんの速さは 4.5")]
        [Min(0f)] public float chaseSpeed = 3.4f;
        [Tooltip("向きを変える速さ（度/秒）")]
        [Min(0f)] public float turnSpeed = 300f;
        [Tooltip("追うときに、これより近づかない距離（m）")]
        [Min(0f)] public float keepDistance = 2f;

        [Tooltip("攻撃したあと、いったん離れる時間（秒）。0 なら離れない")]
        [Min(0f)] public float retreatTime = 0f;

        [Header("攻撃を受けたとき")]
        [Tooltip("ひるむ時間（秒）")]
        [Min(0f)] public float flinchTime = 0.5f;
        [Tooltip("ひるんだあと、次にひるむまでの時間（秒）。続けて当てられて、ずっと動けなくなるのを防ぐ")]
        [Min(0f)] public float flinchCooldown = 1.5f;
        [Tooltip("ひるんだときに押される速さ（m/秒）")]
        [Min(0f)] public float knockback = 4f;
        [Tooltip("コンボの「転倒」を受けて倒れている時間（秒）")]
        [Min(0f)] public float downTime = 3f;

        [Tooltip("ひるみ・転倒・凍結などから立ち直ったあと、攻撃できるようになるまでの時間（秒）")]
        [Min(0f)] public float recoverTime = 0.7f;

        [Tooltip("攻撃を受けてもひるまず、転ばないか（ボス）。倒れるのは、構えを崩されたときだけ")]
        public bool steadfast;

        [Header("捕まえる")]
        [Tooltip("体力の割合がこれ以下なら、使い捨てカメラで捕まえられる。1 なら、弱らせなくても捕まえられる")]
        [Range(0f, 1f)] public float captureRatio = 0.3f;
        [Tooltip("凍結・感電・転倒で動けない間の、捕まえられる体力の割合")]
        [Range(0f, 1f)] public float captureHelplessRatio = 0.5f;

        [Header("倒れたあと")]
        [Tooltip("倒れてから消え始めるまでの時間（秒）")]
        [Min(0f)] public float corpseTime = 1.8f;
    }
}
