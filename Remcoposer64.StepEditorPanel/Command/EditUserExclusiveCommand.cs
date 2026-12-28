using System;
using Remcoposer64.ProjectData;
using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.StepEditorPanelControl.Command
{
    /// <summary>
    /// UsrExc の本体と名前の変更 (曲全体で共有するデータ)
    /// </summary>
    //public class EditUserExclusiveCommand : ICommand
    //{
    //    private MIDIProject project;
    //    private int no;
    //    private Action refresh;
    //    private byte[] newData;
    //    private string newName;
    //    private byte[] oldData;
    //    private string oldName;
    //    private int oldCount;

    //    public EditUserExclusiveCommand(MIDIProject project, int no, byte[] newData, string newName, Action refresh)
    //    {
    //        this.project = project;
    //        this.no = no;
    //        this.newData = newData;
    //        this.newName = newName;
    //        this.refresh = refresh;
    //    }

    //    public void Execute()
    //    {
    //        var list = project.UserExclusive;

    //        oldCount = list.Count;
    //        while (list.Count <= no)
    //            list.Add(new MIDIUserExclusive());

    //        oldData = list[no].Exclusive;
    //        oldName = list[no].Name;
    //        list[no].Exclusive = newData;
    //        list[no].Name = newName;

    //        refresh?.Invoke();
    //    }

    //    public void Unexecute()
    //    {
    //        var list = project.UserExclusive;

    //        list[no].Exclusive = oldData;
    //        list[no].Name = oldName;

    //        // 実行時に追加した分は取り除く
    //        while (list.Count > oldCount)
    //            list.RemoveAt(list.Count - 1);

    //        refresh?.Invoke();
    //    }

    //    public override string ToString()
    //    {
    //        return $"EditUserExclusiveCommand: No={no}, Name={oldName} -> {newName}";
    //    }
    //}
}
