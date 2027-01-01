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
        [InspectorName("モンスター図鑑を開く")] OpenBook,
        [InspectorName("図鑑の条件に合う写真を撮る")] FillBook,
        [InspectorName("技の写真を撃つ")] UseSkill,
        [InspectorName("カメラの能力を手に入れる")] UnlockAbility,
        [InspectorName("属性の反応を起こす")] React,
        [InspectorName("スイッチを入れる")] SwitchOn,
        [InspectorName("時間がたつ")] Wait,
        [InspectorName("地図の目印を撮る")] FindPoint,
        [InspectorName("地図を開く")] OpenMap,
        [InspectorName("モンスターを左から撮る")] TakeLeft,
        [InspectorName("モンスターを右から撮る")] TakeRight,
        [InspectorName("2 枚に印を付ける")] MarkTwo,
        [InspectorName("コンボの「プレス」を決める")] Press,
    }
}
