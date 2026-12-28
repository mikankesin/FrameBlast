using System.Collections;
using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Effects;
using FrameBlast.Facilities;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// カメラの能力が入っている宝箱。近づいて開けると、ふたが開いて能力が手に入る（画面は AbilityMenu が出す）。
    /// その能力をもう持っていれば、始めから開いている。
    /// </summary>
    public class AbilityChest : Facility
    {
        [Header("宝箱")]
        [SerializeField] CameraAbilityData ability;
        [Tooltip("ダンジョンをクリアするまでは、借りるだけにするか。クリアは DungeonClear が知らせる")]
        [SerializeField] bool keepsAfterClear;
        [Tooltip("ふた。ちょうつがいの位置を中心に回す")]
        [SerializeField] Transform lid;
        [Tooltip("開いたときの、ふたの角度")]
        [SerializeField] Vector3 openAngles = new Vector3(-105f, 0f, 0f);
        [Tooltip("ふたが開くのにかかる時間（秒）")]
        [SerializeField, Min(0.05f)] float openTime = 0.8f;
        [Tooltip("開け始めてから、能力が手に入るまでの時間（秒）")]
        [SerializeField, Min(0f)] float unlockDelay = 1.1f;
        [Tooltip("箱の中の光。開いたときに明るくなり、手に入れると消える")]
        [SerializeField] Light glow;
        [Tooltip("ふたが開くときに出すエフェクト。空なら出さない")]
        [SerializeField] OneShotEffect effect;
        [SerializeField] SoundData openSound;

        float glowIntensity;

        void Start()
        {
            glowIntensity = glow.intensity;
            glow.intensity = 0f;
            if (!PlayerAbilities.Current || !PlayerAbilities.Current.Has(ability)) return;
            lid.localRotation = Quaternion.Euler(openAngles);
            // もう開けられないようにする
            enabled = false;
        }

        void OnDestroy()
        {
            lid.DOKill();
            glow.DOKill();
        }

        public override void Use()
        {
            enabled = false;
            StartCoroutine(Open());
        }

        void GiveAbility()
        {
            PlayerAbilities player = PlayerAbilities.Current;
            if (player == null) return;
            if (keepsAfterClear) player.Borrow(ability);
            else player.Unlock(ability);
        }

        IEnumerator Open()
        {
            SoundPlayer.PlayAt(openSound, transform.position);
            lid.DOLocalRotate(openAngles, openTime).SetEase(Ease.OutCubic);
            glow.DOIntensity(glowIntensity, openTime);
            EffectPlayer.PlayAt(effect, glow.transform.position, Quaternion.identity, 1f);
            yield return new WaitForSeconds(unlockDelay);
            GiveAbility();
            glow.DOIntensity(0f, openTime);
        }
    }
}
