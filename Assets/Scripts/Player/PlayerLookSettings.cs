using System.Collections.Generic;
using FrameBlast.Settings;
using Unity.Cinemachine;
using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>設定の「見回しの速さ」と「上下を逆にする」を、2 つのカメラに反映する</summary>
    public class PlayerLookSettings : MonoBehaviour
    {
        /// <summary>Cinemachine の入力の並び。0 が左右、1 が上下</summary>
        const int Horizontal = 0;
        const int Vertical = 1;

        [Tooltip("ふだんの三人称カメラの入力")]
        [SerializeField] CinemachineInputAxisController thirdPerson;
        [Tooltip("構えたときの一人称カメラの入力")]
        [SerializeField] CinemachineInputAxisController firstPerson;

        readonly Dictionary<CinemachineInputAxisController, Vector2> baseGains = new Dictionary<CinemachineInputAxisController, Vector2>();

        void Awake()
        {
            foreach (CinemachineInputAxisController input in new[] { thirdPerson, firstPerson })
            {
                baseGains[input] = new Vector2(input.Controllers[Horizontal].Input.Gain, input.Controllers[Vertical].Input.Gain);
            }
        }

        void OnEnable()
        {
            GameSettings.Changed += Apply;
            Apply();
        }

        void OnDisable()
        {
            GameSettings.Changed -= Apply;
        }

        void Apply()
        {
            SettingsData settings = GameSettings.Current;
            Apply(thirdPerson, settings.lookSpeed, settings.invertY);
            Apply(firstPerson, settings.aimLookSpeed, settings.invertY);
        }

        void Apply(CinemachineInputAxisController input, float speed, bool invertY)
        {
            Vector2 gain = baseGains[input] * speed;
            input.Controllers[Horizontal].Input.Gain = gain.x;
            input.Controllers[Vertical].Input.Gain = invertY ? -gain.y : gain.y;
        }
    }
}
