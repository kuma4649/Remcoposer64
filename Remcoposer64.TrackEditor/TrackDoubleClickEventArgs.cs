using Remcoposer64.ProjectData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.TrackEditor
{
    public sealed class TrackDoubleClickEventArgs : EventArgs
    {
        public LinkedListNode<MIDITrack> TrackNode { get; }

        /// <summary>ダブルクリックしたパート。パート以外を選んだ場合は null</summary>
        public MIDIPart Part { get; }

        /// <summary>パート先頭からの位置 (tick)</summary>
        public long Tick { get; }

        public TrackDoubleClickEventArgs(
            LinkedListNode<MIDITrack> trackNode,
            MIDIPart part = null,
            long tick = 0)
        {
            TrackNode = trackNode;
            Part = part;
            Tick = tick;
        }
    }
}
