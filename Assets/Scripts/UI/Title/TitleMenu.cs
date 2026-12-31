using System;
using System.Globalization;
using FrameBlast.Core;
using FrameBlast.Saving;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>
    /// タイトル画面。つづきから・はじめから・設定・終わる を選ぶ。
    /// 続きを読むのはゲームのシーン（GameSaver）なので、ここでは「はじめから」のときに前のセーブを消すだけ。
    /// </summary>
    public class TitleMenu : MonoBehaviour
    {
        [Tooltip("ゲームのシーンの名前")]
        [SerializeField] string gameScene = "World";
        [SerializeField] LoadingScreen loadingScreen;
        [SerializeField] MonochromePhotos photos;
        [Tooltip("InputSystem_Actions の UI/Cancel（確認をやめる）")]
        [SerializeField] InputActionReference cancelAction;

        [Header("メニュー")]
        [SerializeField] CanvasGroup menu;
        [SerializeField] MenuButtonView continueButton;
        [SerializeField] MenuButtonView newGameButton;
        [SerializeField] MenuButtonView settingsButton;
        [SerializeField] MenuButtonView quitButton;
        [Tooltip("続きの日時とコイン。セーブがなければ隠す")]
        [SerializeField] TMP_Text saveLabel;
        [Tooltip("セーブを読めない・消せないときのお知らせ")]
        [SerializeField] TMP_Text problemLabel;

        [SerializeField] UiSoundSet sounds;

        [Header("設定")]
        [SerializeField] SettingsScreen settings;

        [Header("はじめからの確認")]
        [SerializeField] GameObject confirm;
        [SerializeField] MenuButtonView confirmBackButton;
        [SerializeField] MenuButtonView confirmStartButton;

        bool hasSave;
        /// <summary>これから始めるゲームで、世界の色がなくなっているか</summary>
        bool isColorless;

        void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            continueButton.Clicked += StartGame;
            newGameButton.Clicked += OnNewGame;
            settingsButton.Clicked += settings.Open;
            settings.Closed += settingsButton.Select;
            quitButton.Clicked += GameExit.Quit;
            confirmBackButton.Clicked += CloseConfirm;
            confirmStartButton.Clicked += StartNewGame;

            confirm.SetActive(false);
            ReadSave();
        }

        void ReadSave()
        {
            SaveData data = null;
            string problem = "";
            try
            {
                SaveFile file = new SaveFile(SaveFolder.Root);
                data = file.Read();
                hasSave = data != null;
                if (data == null && file.HadUnreadable) problem = "前のセーブが壊れていて、読めませんでした";
            }
            catch (Exception exception)
            {
                // セーブはあるのに開けない。はじめからを選んだら、消す前に確認する
                hasSave = true;
                problem = "セーブを開けませんでした。ほかのソフトが使っていないか、確かめてください";
                Debug.LogWarning($"[Title] {exception}", this);
            }

            isColorless = data != null && data.IsColorless;
            photos.Show(isColorless);
            problemLabel.text = problem;
            continueButton.gameObject.SetActive(data != null);
            if (data != null) saveLabel.text = Describe(data);
            FirstButton.Select();
        }

        MenuButtonView FirstButton => continueButton.gameObject.activeSelf ? continueButton : newGameButton;

        static string Describe(SaveData data)
        {
            string money = $"{data.money:N0} コイン";
            return DateTime.TryParse(data.savedAt, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime time)
                ? $"{time.Month}月{time.Day}日 {time:HH:mm}　{money}"
                : money;
        }

        void Update()
        {
            if (loadingScreen.IsLoading) return;
            if (!cancelAction.action.WasPressedThisFrame()) return;
            if (settings.IsOpen) settings.Close();
            else if (confirm.activeSelf) CloseConfirm();
        }

        void OnNewGame()
        {
            if (!hasSave)
            {
                StartGame();
                return;
            }
            // 後ろのメニューが選ばれないようにする
            menu.interactable = false;
            confirm.SetActive(true);
            confirmBackButton.Select();
            sounds.Play(UiSound.Confirm);
        }

        void CloseConfirm()
        {
            sounds.Play(UiSound.Cancel);
            HideConfirm();
        }

        void HideConfirm()
        {
            confirm.SetActive(false);
            menu.interactable = true;
            newGameButton.Select();
        }

        void StartNewGame()
        {
            try
            {
                SaveFolder.Delete();
                isColorless = false;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Title] {exception}", this);
                HideConfirm();
                sounds.Play(UiSound.Error);
                problemLabel.text = "前のセーブを消せませんでした。ほかのソフトが使っていないか、確かめてください";
                return;
            }
            StartGame();
        }

        void StartGame()
        {
            sounds.Play(UiSound.Start);
            menu.interactable = false;
            loadingScreen.Load(gameScene, isColorless);
        }
    }
}
