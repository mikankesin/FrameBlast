using UnityEngine;

namespace FrameBlast.Guides
{
    /// <summary>案内の 1 行ごとの目標。プレイヤーが実際にやると、次の行に進む。並び順はデータに残るので、足すときは最後に足す</summary>
    public enum GuideGoal
    {
        [InspectorName("なし（場所を離れるまで出す）")] None,
        [InspectorName("歩く")] Move,
        [InspectorName("ダッシュする")] Dash,
        [InspectorName("ジャンプする")] Jump,
        [InspectorName("よける")] Dodge,
        [InspectorName("構える")] Aim,
        [InspectorName("何かを撮る")] TakePhoto,
        [InspectorName("モンスターを撮る")] TakeMonster,
        [InspectorName("手札の写真を選ぶ")] SelectPhoto,
        [InspectorName("写真を撃つ")] Fire,
        [InspectorName("写真をまとめて撃つ")] FireMany,
        [InspectorName("アイテムを拾う")] PickUp,
        [InspectorName("使い捨てカメラに持ち替える")] SwitchCamera,
        [InspectorName("捕まえる")] Capture,
        [InspectorName("スキルを使う")] UseSkill,
        [InspectorName("カメラの能力を手に入れる")] UnlockAbility,
        [InspectorName("属性の反応を起こす")] React,
        [InspectorName("スイッチを入れる")] SwitchOn,
        [InspectorName("時間がたつ")] Wait,
    }
}
