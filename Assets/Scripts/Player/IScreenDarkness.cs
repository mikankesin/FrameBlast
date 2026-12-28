namespace FrameBlast.Player
{
    /// <summary>移っている間に、画面を暗くするもの（穴に落ちたとき・目印へ移動するとき）</summary>
    public interface IScreenDarkness
    {
        /// <summary>画面の暗さ（0〜1）</summary>
        float Darkness { get; }
    }
}
