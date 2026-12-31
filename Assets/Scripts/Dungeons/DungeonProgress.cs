using System;
using System.Collections;
using FrameBlast.Player;
using FrameBlast.Saving;
using FrameBlast.UI;
using UnityEngine;

namespace FrameBlast.Dungeons
{
    /// <summary>
    /// 長いダンジョンを、途中でやめられるようにする。区切り（Checkpoint）に着くと、そこまで進んだことをセーブに残す。
    /// 外に出たりゲームを終えたりしても、次に入ると、着いた区切りから始まる。クリアすると、次は始めからになる。
    /// これを置いていないダンジョンは、入るたびに始めからになる。
    /// </summary>
    public class DungeonProgress : MonoBehaviour
    {
        [SerializeField] PlayerDefeat player;
        [Tooltip("区切り。進む順に並べる")]
        [SerializeField] DungeonSection[] sections = new DungeonSection[0];

        int reached;

        void OnEnable()
        {
            foreach (DungeonSection section in sections) section.Start.Passed += OnPassed;
        }

        void OnDisable()
        {
            foreach (DungeonSection section in sections) if (section.Start != null) section.Start.Passed -= OnPassed;
        }

        // セーブの続き（GameSaver）は、ほかの Start より先に読んである
        void Start()
        {
            if (GameSaver.Current == null) return;
            reached = Mathf.Clamp(GameSaver.Current.DungeonSectionOf(gameObject.scene.name), 0, sections.Length - 1);
            if (reached == 0) return;
            for (int i = 0; i < reached; i++) sections[i].Complete();

            Transform point = sections[reached].Start.transform;
            float yaw = point.eulerAngles.y;
            player.GetComponent<PlayerMovement>().Teleport(point.position, yaw);
            player.GetComponent<PlayerAim>().SnapThirdPerson(yaw);
            player.SetRespawn(point.position, yaw);
            StartCoroutine(WaitForLoading(sections[reached]));
        }

        /// <summary>ロード画面が出ている間に攻撃されないように、消えるまで敵を隠しておく</summary>
        IEnumerator WaitForLoading(DungeonSection section)
        {
            section.ShowEnemies(false);
            while (FindFirstObjectByType<LoadingScreen>() != null) yield return null;
            section.ShowEnemies(true);
        }

        void OnPassed(Checkpoint checkpoint)
        {
            int index = Array.FindIndex(sections, section => section.Start == checkpoint);
            if (index <= reached) return;
            reached = index;
            if (GameSaver.Current != null) GameSaver.Current.SetDungeonSection(index);
        }
    }
}
