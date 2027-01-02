using Remcoposer64.ProjectData;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.TrackEditor.Command
{
    public class ChangeTrackOutDeviceCommand : UndoRedoManager.ICommand
    {
        private readonly MIDITrack track;
        private readonly int oldValue;
        private readonly int newValue;
        private readonly string oldVstiId;
        private readonly string newVstiId;

        public ChangeTrackOutDeviceCommand(
            MIDITrack track,
            int oldValue,
            int newValue,
            string oldVstiId = null,
            string newVstiId = null)
        {
            this.track = track;
            this.oldValue = oldValue;
            this.newValue = newValue;
            this.oldVstiId = oldVstiId;
            this.newVstiId = newVstiId;
        }

        public void Execute()
        {
            track.OutDevice = newValue;
            track.VstiId = newVstiId;
        }

        public void Unexecute()
        {
            track.OutDevice = oldValue;
            track.VstiId = oldVstiId;
        }

        public override string ToString()
        {
            return $"OutDevice {oldVstiId ?? oldValue.ToString()}->{newVstiId ?? newValue.ToString()}";
        }
    }
}
