using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    public class MdlLoopStartEvent : MdlEvent
    {
        public new const string ClipboardStr = "LoopStart";
        public override MIDIEventType Type => MIDIEventType.LoopStart;

        public MdlLoopStartEvent(EventManager parent) : base(parent)
        {
        }

        public override void Commit(MIDIEvent me, CursorInfo cursorInfo, CommitKeyPattern keyPattern)
        {
        }

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return "";
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            return $"{me.Meas + 1},{me.Step + 1}: {ClipboardStr}: ";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            return new MIDILoopStartEvent()
            {
                Meas = meas,
                Step = step
            };
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            // 編集する項目が無いので、編集モードはキャンセルし次の行へ移動する
            cursor.Position = 0;
            if (cursor.EventNode.Next != null)
            {
                cursor.EventNode = cursor.EventNode.Next;
                cursor.Index++;
            }
            me.editing = false;
            keyb.inputState = Keyboard.InputState.None;

            return true;
        }
    }
}
