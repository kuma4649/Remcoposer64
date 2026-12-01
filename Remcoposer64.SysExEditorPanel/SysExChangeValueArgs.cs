namespace Remcoposer64.SysExEditorPanel
{
    public class SysExChangeValueArgs
    {
        public byte ChangedValue { get; }

        public SysExChangeValueArgs(byte changedValue)
        {
            ChangedValue = changedValue;
        }
    }
}