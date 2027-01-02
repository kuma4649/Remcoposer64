namespace Remcoposer64.ProjectData
{
    /// <summary>
    /// 曲データごとの VSTi パレットの1行 (VSTi 1台分、16チャンネル)
    /// </summary>
    public class VstiPaletteItem
    {
        /// <summary>トラックから参照するための番号。並べ替えても変わらない</summary>
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        public string Name { get; set; } = "";
        public string PluginName { get; set; } = "";
        public string PluginPath { get; set; } = "";

        /// <summary>ミックスするときの音量 (%)。100 が元の音量</summary>
        public int Volume { get; set; } = 100;

        public bool Bypass { get; set; } = false;

        /// <summary>自動で分かる遅延に足す、手入力の補正 (ms)</summary>
        public int LatencyAdjust { get; set; } = 0;

        /// <summary>プラグインの状態 (音色や SoundFont)。まだ設定していなければ null</summary>
        public byte[] State { get; set; } = null;
    }
}
