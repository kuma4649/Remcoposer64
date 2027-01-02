using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    public abstract class MdlEvent
    {
        // 派生クラスが種類を識別できるようにする
        public abstract MIDIEventType Type { get; }
        public const string ClipboardStr = "各クラスで宣言せよ";


        public EventManager parent;

        public static readonly int ST_MAXLEN = 4;
        public static readonly string ST_SPACE = "    ";
        public static readonly int ST_MINVALUE = 0;
        public static readonly int ST_MAXVALUE = 9999;
        
        public static readonly int GT_MAXLEN = 4;
        public static readonly string GT_SPACE = "    ";
        public static readonly int GT_MINVALUE = 0;
        public static readonly int GT_MAXVALUE = 9999;

        public static readonly int VEL_MAXLEN = 3;
        public static readonly string VEL_SPACE = "    ";
        public static readonly int VEL_MINVALUE = 0;
        public static readonly int VEL_MAXVALUE = 127;


        //public string MeasString(int Meas)
        //{
        //    return editing ? "- :" : $"{Meas + 1}:";
        //}

        //public string StepString(int Step)
        //{
        //    return editing ? "- :" : $"{Step + 1}:";
        //}


        public MIDITieCache[] TieCache { get; set; } = null;

        public MdlEvent(EventManager parent)
        {
            this.parent = parent;
        }


        public abstract void Commit(MIDIEvent me, CursorInfo cursorInfo, CommitKeyPattern keyPattern);
        public abstract string GetVal(MIDIEvent me, CursorInfo cursorInfo);

        // ★ クリップボード用の文字列
        public abstract string ToClipboardString(MIDIEvent me);
        public static MIDIEvent FromClipboard(string type, EventManager parent, int meas, int step, string body)
        {
            return type switch
            {
                MdlChannelPressureEvent.ClipboardStr => MdlChannelPressureEvent.FromClipboardBody(parent, meas, step, body),
                MdlControlChangeEvent.ClipboardStr => MdlControlChangeEvent.FromClipboardBody(parent, meas, step, body),
                MdlMemoEvent.ClipboardStr => MdlMemoEvent.FromClipboardBody(parent, meas, step, body),
                MdlMarkerEvent.ClipboardStr => MdlMarkerEvent.FromClipboardBody(parent, meas, step, body),
                MdlMetaEvent.ClipboardStr => MdlMetaEvent.FromClipboardBody(parent, meas, step, body),
                MdlNoteEvent.ClipboardStr => MdlNoteEvent.FromClipboardBody(parent, meas, step, body),
                MdlPolyphonicKeyPressureEvent.ClipboardStr => MdlPolyphonicKeyPressureEvent.FromClipboardBody(parent, meas, step, body),
                MdlProgramChangeEvent.ClipboardStr => MdlProgramChangeEvent.FromClipboardBody(parent, meas, step, body),
                MdlBankProgramEvent.ClipboardStr => MdlBankProgramEvent.FromClipboardBody(parent, meas, step, body),
                MdlPitchBendEvent.ClipboardStr => MdlPitchBendEvent.FromClipboardBody(parent, meas, step, body),
                MdlTempoEvent.ClipboardStr => MdlTempoEvent.FromClipboardBody(parent, meas, step, body),
                MdlSysExEvent.ClipboardStr => MdlSysExEvent.FromClipboardBody(parent, meas, step, body),
                MdlBarLineEvent.ClipboardStr => MdlBarLineEvent.FromClipboardBody(parent, meas, step, body),
                MdlSameMeasEvent.ClipboardStr => MdlSameMeasEvent.FromClipboardBody(parent, meas, step, body),
                MdlRolandDeviceEvent.ClipboardStr => MdlRolandDeviceEvent.FromClipboardBody(parent, meas, step, body),
                MdlRolandBaseEvent.ClipboardStr => MdlRolandBaseEvent.FromClipboardBody(parent, meas, step, body),
                MdlRolandParaEvent.ClipboardStr => MdlRolandParaEvent.FromClipboardBody(parent, meas, step, body),
                MdlYamahaDeviceEvent.ClipboardStr => MdlYamahaDeviceEvent.FromClipboardBody(parent, meas, step, body),
                MdlYamahaBaseEvent.ClipboardStr => MdlYamahaBaseEvent.FromClipboardBody(parent, meas, step, body),
                MdlLoopStartEvent.ClipboardStr => MdlLoopStartEvent.FromClipboardBody(parent, meas, step, body),
                MdlLoopEndEvent.ClipboardStr => MdlLoopEndEvent.FromClipboardBody(parent, meas, step, body),
                MdlBankProgramLEvent.ClipboardStr => MdlBankProgramLEvent.FromClipboardBody(parent, meas, step, body),
                MdlExtCmdEvent.ClipboardStr => MdlExtCmdEvent.FromClipboardBody(parent, meas, step, body),
                MdlKeyScanEvent.ClipboardStr => MdlKeyScanEvent.FromClipboardBody(parent, meas, step, body),
                MdlKeyChangeEvent.ClipboardStr => MdlKeyChangeEvent.FromClipboardBody(parent, meas, step, body),
                MdlMidiChEvent.ClipboardStr => MdlMidiChEvent.FromClipboardBody(parent, meas, step, body),
                MdlPortPrefixEvent.ClipboardStr => MdlPortPrefixEvent.FromClipboardBody(parent, meas, step, body),
                MdlXGParaEvent.ClipboardStr => MdlXGParaEvent.FromClipboardBody(parent, meas, step, body),
                MdlYamahaParaEvent.ClipboardStr => MdlYamahaParaEvent.FromClipboardBody(parent, meas, step, body),
                _ when MdlUsrExEvent.IsClipboardStr(type) => MdlUsrExEvent.FromClipboardBody(type, meas, step, body),
                _ => null
            };
        }


        public virtual bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            keyb.inputState = Keyboard.InputState.EditEvent;
            cursor.Position = 0;
            me.editing = true;
            return true;
        }

        public virtual void EndEdit(MIDIEvent me, Keyboard keyb)
        {
            me.editing = false;
            keyb.inputState = Keyboard.InputState.None;
        }

        protected void ExecuteUndoRedoCommand(UndoRedoManager.ICommand cmd)
        {
            parent.parent.undoRedoManager.Execute(cmd);
        }

        public virtual bool UpdateActiveEvent(MIDIEvent me,char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            // デフォルトは編集終了しない
            return false;
        }

        public virtual int AdjustCursorPosition(int rawPos)
        {
            return rawPos;
        }

        public static byte[] ParseHexBytes(string hex)
        {
            var parts = hex.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var bytes = new byte[parts.Length];

            for (int i = 0; i < parts.Length; i++)
                bytes[i] = Convert.ToByte(parts[i], 16);

            return bytes;
        }

        public virtual void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            // 編集状態系
            srcMe.editing = otherMe.editing;
            srcMe.editVal = otherMe.editVal;
            srcMe.virVal = otherMe.virVal;
        }

    }
}
