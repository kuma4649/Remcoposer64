using Remcoposer64.Common;
using Remcoposer64.Core;
using Remcoposer64.ProjectData;
using WeifenLuo.WinFormsUI.Docking;

namespace Remcoposer64.App.form
{
    /// <summary>
    /// 曲データごとの VSTi パレット
    /// </summary>
    public partial class frmVstiPalette : DockContent
    {
        public Action afterClose;

        // パレットの内容が変わったことを知らせる
        public Action paletteChanged;

        // VSTi の設定画面を開く
        public Action<VstiPaletteItem> openEditor;

        // 行の削除や VSTi の変更で、読み込んだ VSTi が不要になったことを知らせる
        public Action<VstiPaletteItem> itemRemoved;

        // 自動で分かる遅延を調べる。読み込んでいなければ null
        public Func<VstiPaletteItem, double?> autoLatency;

        private MIDIProject project;
        private bool refreshing;

        public frmVstiPalette()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnUp.Click += (s, e) => MoveSelected(-1);
            btnDown.Click += (s, e) => MoveSelected(1);
            dgvPalette.CellValueChanged += dgvPalette_CellValueChanged;
            dgvPalette.CurrentCellDirtyStateChanged += dgvPalette_CurrentCellDirtyStateChanged;
            dgvPalette.CellContentClick += dgvPalette_CellContentClick;
            dgvPalette.DataError += (s, e) => e.ThrowException = false;

            var cursor = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            foreach (var vsti in VstiCatalog.Installed)
                clmPlugin.Items.Add(vsti.Name);
            Cursor.Current = cursor;

            RefreshRows(-1);
        }

        // セルの入力中かどうか (メイン画面のショートカットを止めるために使う)
        public bool IsEditing => dgvPalette.IsCurrentCellInEditMode && ContainsFocus;

        // 入力中の値を確定する (保存の前に呼ぶ)
        public void CommitEdit() => dgvPalette.EndEdit();

        public void SetProject(MIDIProject value)
        {
            if (project == value) return;
            project = value;
            RefreshRows(0);
        }

        private void RefreshRows(int select)
        {
            refreshing = true;
            dgvPalette.Rows.Clear();
            if (project != null)
            {
                foreach (var item in project.VstiPalette)
                {
                    // インストールされていない VSTi も、名前は表示して残す
                    if (!clmPlugin.Items.Contains(item.PluginName))
                        clmPlugin.Items.Add(item.PluginName);

                    dgvPalette.Rows.Add(dgvPalette.Rows.Count + 1, item.Name, item.PluginName,
                        null, item.Volume, item.Bypass, LatencyText(item), item.LatencyAdjust);
                }
            }

            if (select >= 0 && dgvPalette.Rows.Count > 0)
            {
                int index = Math.Min(select, dgvPalette.Rows.Count - 1);
                dgvPalette.CurrentCell = dgvPalette.Rows[index].Cells[clmName.Index];
            }
            refreshing = false;

            btnAdd.Enabled = project != null;
            btnDelete.Enabled = btnUp.Enabled = btnDown.Enabled = dgvPalette.Rows.Count > 0;
        }

        private string LatencyText(VstiPaletteItem item)
            => autoLatency?.Invoke(item)?.ToString("0") ?? "-";

        // VSTi を読み込んだ後などに、遅延の表示を更新する
        public void UpdateLatencyCells()
        {
            if (project == null) return;

            for (int i = 0; i < dgvPalette.Rows.Count && i < project.VstiPalette.Count; i++)
                dgvPalette.Rows[i].Cells[clmAutoLatency.Index].Value = LatencyText(project.VstiPalette[i]);
        }

        private void Changed()
        {
            project.VstiPaletteModified = true;
            paletteChanged?.Invoke();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (project == null) return;
            CommitEdit();

            var vsti = VstiCatalog.Installed.FirstOrDefault();
            if (vsti == null)
            {
                CenteredMessageBox.Show(this, "No VST3 instrument is installed.", Text);
                return;
            }

            project.VstiPalette.Add(new VstiPaletteItem
            {
                Name = vsti.Name,
                PluginName = vsti.Name,
                PluginPath = vsti.Path,
            });
            Changed();
            RefreshRows(project.VstiPalette.Count - 1);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            CommitEdit();
            int index = dgvPalette.CurrentCell?.RowIndex ?? -1;
            if (project == null || index < 0) return;

            var item = project.VstiPalette[index];
            var users = project.Track.Where(t => t.VstiId == item.Id).ToList();
            string message = $"Delete \"{item.Name}\" from the palette?";
            if (users.Count > 0)
                message += $"\r\n{users.Count} track(s) using it will return to the hardware output.";

            var result = CenteredMessageBox.Show(this, message, Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            foreach (var track in users) track.VstiId = null;
            itemRemoved?.Invoke(item);

            project.VstiPalette.RemoveAt(index);
            Changed();
            RefreshRows(index);
        }

        private void MoveSelected(int offset)
        {
            CommitEdit();
            int index = dgvPalette.CurrentCell?.RowIndex ?? -1;
            if (project == null || index < 0) return;

            int target = index + offset;
            if (target < 0 || target >= project.VstiPalette.Count) return;

            var list = project.VstiPalette;
            (list[index], list[target]) = (list[target], list[index]);
            Changed();
            RefreshRows(target);
        }

        // ドロップダウンとチェックボックスは、選んだ時点で確定する
        private void dgvPalette_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPalette.CurrentCell is DataGridViewComboBoxCell or DataGridViewCheckBoxCell)
                dgvPalette.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvPalette_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (refreshing || project == null || e.RowIndex < 0) return;

            var item = project.VstiPalette[e.RowIndex];
            var cell = dgvPalette.Rows[e.RowIndex].Cells[e.ColumnIndex];
            string text = cell.Value?.ToString() ?? "";

            if (e.ColumnIndex == clmName.Index)
            {
                item.Name = text;
            }
            else if (e.ColumnIndex == clmPlugin.Index)
            {
                if (text == item.PluginName) return;

                // 名前を変えていなければ、新しいプラグイン名にする
                if (item.Name == item.PluginName)
                {
                    item.Name = text;
                    refreshing = true;
                    dgvPalette.Rows[e.RowIndex].Cells[clmName.Index].Value = text;
                    refreshing = false;
                }
                item.PluginName = text;
                item.PluginPath = VstiCatalog.Installed.FirstOrDefault(v => v.Name == text)?.Path ?? "";
                item.State = null; // 状態はプラグインごとに別物
                itemRemoved?.Invoke(item);
            }
            else if (e.ColumnIndex == clmVolume.Index)
            {
                // 0～200 の数値でなければ、元の値に戻す
                if (int.TryParse(text, out int volume))
                    item.Volume = Math.Clamp(volume, 0, 200);
                refreshing = true;
                cell.Value = item.Volume;
                refreshing = false;
            }
            else if (e.ColumnIndex == clmAdjust.Index)
            {
                // -1000～1000 の数値でなければ、元の値に戻す
                if (int.TryParse(text, out int adjust))
                    item.LatencyAdjust = Math.Clamp(adjust, -1000, 1000);
                refreshing = true;
                cell.Value = item.LatencyAdjust;
                refreshing = false;
            }
            else if (e.ColumnIndex == clmBypass.Index)
            {
                item.Bypass = cell.Value is true;
            }
            else
            {
                return;
            }

            Changed();
        }

        private void dgvPalette_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != clmEdit.Index) return;

            CommitEdit();
            if (project != null) openEditor?.Invoke(project.VstiPalette[e.RowIndex]);
        }

        private void frmVstiPalette_FormClosed(object sender, FormClosedEventArgs e)
        {
            afterClose?.Invoke();
        }
    }
}
