namespace Remcoposer64.ProjectData.DTO
{
    public class VstiPaletteItemDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string PluginName { get; set; }
        public string PluginPath { get; set; }
        public int Volume { get; set; } = 100;
        public bool Bypass { get; set; }
        public int LatencyAdjust { get; set; }
        public byte[] State { get; set; }
    }
}
