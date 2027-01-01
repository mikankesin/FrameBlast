using System;
using FrameBlast.Abilities;
using FrameBlast.Core;
using FrameBlast.Dungeons;
using FrameBlast.Saving;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>
    /// 遊んでいる途中に開くメニュー。ゲームに戻る・設定・タイトルに戻る・ゲームを終わる を選ぶ。ダンジョンの中では、ダンジョンを出ることもできる。
    /// タイトルに戻る前と終わる前には、必ずセーブする（セーブの係がいないシーンでは、しない）。
    /// </summary>
    public class PauseMenu : GameMenu
    {
        const string SavedNote = "タイトルに戻るとき、ゲームを終わるときは、ここまでをセーブします";
        const string DungeonNote = "持っているものはセーブされます。\nダンジョンの続きは残らず、次は始めからになります";
        const string ProgressNote = "持っているものはセーブされます。\n次に入ると、最後に通った区切りから続けられます";
        const string BorrowedNote = "ダンジョンの続きは残らず、次は始めからになります。\nここで手に入れた能力も、ヌシを倒すまでは残りません";
        const string NoSaverNote = "ここではセーブされません";
        const string BlockedNote = "前のセーブを開けなかったので、今回の分は残りません";
        const string FailedNote = "セーブできませんでした。もう一度選ぶと、セーブしないで進みます";

        [Header("入力")]
        [Tooltip("InputSystem_Actions の UI/Pause（開く・閉じる）")]
        [SerializeField] InputActionReference pauseAction;

        [Header("メニュー")]
        [SerializeField] CanvasGroup buttons;
        [SerializeField] MenuButtonView resumeButton;
        [SerializeField] MenuButtonView mapButton;
        [SerializeField] MenuButtonView questButton;
        [SerializeField] MenuButtonView bookButton;
        [SerializeField] MenuButtonView freePhotoButton;
        [SerializeField] MenuButtonView memoryButton;
        [SerializeField] MenuButtonView notesButton;
        [SerializeField] MenuButtonView settingsButton;
        [SerializeField] MenuButtonView titleButton;
        [SerializeField] MenuButtonView quitButton;
        [SerializeField] TMP_Text noteLabel;
        [SerializeField] Color noteColor = new Color(0.72f, 0.69f, 0.64f);
        [SerializeField] Color warningColor = new Color(1f, 0.6f, 0.5f);

        [Header("地図")]
        [Tooltip("今のシーンに地図があるときだけ、地図のボタンを出す")]
        [SerializeField] TravelMenu travelMenu;

        [Header("クエスト")]
        [SerializeField] QuestMenu questMenu;

        [Header("図鑑")]
        [SerializeField] MonsterBookMenu bookMenu;

        [Header("フォトモード")]
        [SerializeField] FreePhotoMenu freePhotoMenu;
        [SerializeField] MemoryMenu memoryMenu;

        [Header("遊び方メモ")]
        [SerializeField] NotesMenu notesMenu;

        [Header("設定")]
        [SerializeField] SettingsScreen settings;

        [Header("ダンジョンを出る")]
        [Tooltip("今のシーンがこの一覧にあれば、ダンジョンを出るボタンを出す")]
        [SerializeField] DungeonList dungeons;
        [SerializeField] MenuButtonView exitDungeonButton;

        [Header("タイトルに戻る")]
        [SerializeField] LoadingScreen loadingScreenPrefab;
        [SerializeField] string titleScene = "Title";

        /// <summary>セーブできなくて、もう一度選ぶのを待っている行き先</summary>
        Action waiting;
        bool leaving;
        bool inDungeon;
        /// <summary>途中でやめても、続きから始められるダンジョンか</summary>
        bool keepsProgress;

        /// <summary>まだ自分のものになっていない能力があれば、なくなることを知らせる</summary>
        string InDungeonNote => keepsProgress ? ProgressNote : PlayerAbilities.Current != null && PlayerAbilities.Current.HasBorrowed ? BorrowedNote : DungeonNote;

        protected override void Awake()
        {
            base.Awake();
            resumeButton.Clicked += Close;
            mapButton.Clicked += OpenMap;
            questButton.Clicked += OpenQuests;
            bookButton.Clicked += OpenBook;
            freePhotoButton.Clicked += OpenFreePhoto;
            memoryButton.Clicked += OpenMemories;
            notesButton.Clicked += OpenNotes;
            settingsButton.Clicked += settings.Open;
            settings.Closed += settingsButton.Select;
            inDungeon = dungeons.Find(gameObject.scene.name) != null;
            keepsProgress = FindFirstObjectByType<DungeonProgress>() != null;
            exitDungeonButton.gameObject.SetActive(inDungeon);
            exitDungeonButton.Clicked += () => Leave(GoToWorld);
            titleButton.Clicked += () => Leave(GoToTitle);
            quitButton.Clicked += () => Leave(GameExit.Quit);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            pauseAction.action.Enable();
        }

        // ほかのメニューが同じフレームの Esc で閉じるのを待つので、LateUpdate で見る
        void LateUpdate()
        {
            bool pressed = pauseAction.action.WasPressedThisFrame();
            if (!IsOpen)
            {
                if (pressed && CanOpen) OpenMenu();
                return;
            }
            if (!leaving && (pressed || CancelPressed))
            {
                if (!settings.IsOpen)
                {
                    Close();
                    return;
                }
                settings.Close();
            }
            KeepPlayerStopped();
        }

        void OpenMenu()
        {
            waiting = null;
            mapButton.gameObject.SetActive(travelMenu.HasMap);
            GameSaver saver = GameSaver.Current;
            bool blocked = saver != null && saver.IsBlocked;
            ShowNote(saver == null ? NoSaverNote : blocked ? BlockedNote : inDungeon ? InDungeonNote : SavedNote, blocked);
            Open();
            resumeButton.Select();
        }

        void OpenMap()
        {
            Close();
            travelMenu.OpenAfterClose();
        }

        void OpenQuests()
        {
            Close();
            questMenu.OpenAfterClose();
        }

        void OpenBook()
        {
            Close();
            bookMenu.OpenAfterClose();
        }

        void OpenFreePhoto()
        {
            if (freePhotoMenu.BlockedNote != null)
            {
                ShowNote(freePhotoMenu.BlockedNote, true);
                sounds.Play(UiSound.Error);
                return;
            }
            Close();
            freePhotoMenu.OpenAfterClose();
        }

        void OpenMemories()
        {
            Close();
            memoryMenu.OpenAfterClose();
        }

        void OpenNotes()
        {
            Close();
            notesMenu.OpenAfterClose();
        }

        /// <summary>セーブしてから go に進む。セーブできなければ知らせて、もう一度選ばれたら進む</summary>
        void Leave(Action go)
        {
            if (leaving) return;
            bool saved = GameSaver.Current == null || GameSaver.Current.Finish();
            if (!saved && waiting != go)
            {
                waiting = go;
                ShowNote(FailedNote, true);
                sounds.Play(UiSound.Error);
                return;
            }
            leaving = true;
            buttons.interactable = false;
            go();
        }

        void GoToWorld()
        {
            GameSaver.ContinueQuietly();
            Instantiate(loadingScreenPrefab).Load(dungeons.WorldScene);
        }

        void GoToTitle() => Instantiate(loadingScreenPrefab).Load(titleScene);

        void ShowNote(string text, bool warning)
        {
            noteLabel.text = text;
            noteLabel.color = warning ? warningColor : noteColor;
        }
    }
}
