using NAudio.Vst3;
using Remcoposer64.Common;

namespace Remcoposer64.Core
{
    public record VstiInfo(string Name, string Path);

    /// <summary>
    /// インストール済みの VSTi の一覧。エフェクトは除く。
    /// 調べるにはプラグインを一度読み込む必要があるので、結果は起動中ずっと使い回す。
    /// </summary>
    public static class VstiCatalog
    {
        private static List<VstiInfo> installed = null;

        public static IReadOnlyList<VstiInfo> Installed => installed ??= Scan();

        private static List<VstiInfo> Scan()
        {
            var result = new List<VstiInfo>();
            // プラグインを読み込むとカレントディレクトリが変わることがあるので、後で戻す
            string currentDirectory = Environment.CurrentDirectory;
            try
            {
                foreach (var info in Vst3PluginScanner.EnumerateInstalled())
                {
                    try
                    {
                        using var module = Vst3Module.Load(info.Path);
                        foreach (var cls in module.GetClasses())
                        {
                            // 同じ名前は最初の1つだけ
                            if (cls.IsInstrument && !result.Any(r => r.Name == cls.Name))
                                result.Add(new VstiInfo(cls.Name, info.Path));
                        }
                    }
                    catch (Exception ex)
                    {
                        // 読めないプラグインは一覧に出さない
                        Log.ForcedWrite(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.ForcedWrite(ex);
            }
            finally
            {
                Environment.CurrentDirectory = currentDirectory;
            }
            return result.OrderBy(r => r.Name).ToList();
        }
    }
}
