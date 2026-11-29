namespace Remcoposer64.SysExEditorPanel
{
    internal class SysExItem
    {
        public SysExItem()
        {
        }

        public string Name { get; internal set; } = "";
        public string HexString { get; internal set; } = "";

        public byte[] Data;
    }
}