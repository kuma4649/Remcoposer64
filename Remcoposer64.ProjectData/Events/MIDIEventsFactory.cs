using Remcoposer64.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Remcoposer64.ProjectData.Events
{
    public static class MIDIEventsFactory
    {
        public static MIDIEvent CreateMIDIEvent(MIDIEventType type)
        {
            switch (type)
            {
                case MIDIEventType.BarLine:
                    return new MIDIBarLineEvent();
                case MIDIEventType.ChannelAfterTouch:
                    return new MIDIChannelPressureEvent();
                case MIDIEventType.ControlChange:
                    return new MIDIControlChangeEvent();
                case MIDIEventType.KeyAfterTouch:
                    return new MIDIPolyphonicKeyPressureEvent();
                case MIDIEventType.Memo:

                case MIDIEventType.MetaLyric:
                    return new MIDIMemoEvent();
                case MIDIEventType.MetaTextEvent:
                    return new MIDIMemoEvent();
                case MIDIEventType.MetaTrackName:
                    return new MIDIMemoEvent();
                case MIDIEventType.MetaProgramName:
                    return new MIDIMemoEvent();
                case MIDIEventType.MetaCopyrightNotice:
                    return new MIDIMemoEvent();
                case MIDIEventType.MetaMarker:
                    return new MIDIMarkerEvent();

                case MIDIEventType.Meta:
                    return new MIDIMetaEvent();
                case MIDIEventType.MetaEndOfTrack:
                    return new MIDIEndEvent();
                case MIDIEventType.MetaTempo:
                    return new MIDITempoEvent();
                case MIDIEventType.NoteOff:
                    return new MIDINoteEvent();
                case MIDIEventType.NoteON:
                    return new MIDINoteEvent();
                case MIDIEventType.PitchBend:
                    return new MIDIPitchBendEvent();
                case MIDIEventType.ProgramChange:
                    return new MIDIProgramChangeEvent();
                case MIDIEventType.SameMeas:
                    return new MIDISameMeasEvent();
                case MIDIEventType.SysExF0:
                    return new MIDISysExEvent();
                case MIDIEventType.SysExF7:
                    return new MIDISysExEvent();
                case MIDIEventType.RolandBase:
                    return new MIDIRolandBaseEvent();
                case MIDIEventType.RolandPara:
                    return new MIDIRolandParaEvent();
                case MIDIEventType.RolandDevice:
                    return new MIDIRolandDeviceEvent();
                case MIDIEventType.YamahaBase:
                    return new MIDIYamahaBaseEvent();
                case MIDIEventType.YamahaDevice:
                    return new MIDIYamahaDeviceEvent();
                case MIDIEventType.BankProgramL:
                    return new MIDIBankProgramLEvent();
                case MIDIEventType.OutSideProc:
                    return new MIDIExtCmdEvent();
                case MIDIEventType.KeyScan:
                    return new MIDIKeyScanEvent();
                case MIDIEventType.KeyChange:
                    return new MIDIKeyChangeEvent();
                case MIDIEventType.MIDICh:
                    return new MIDIMidiChEvent();
                case MIDIEventType.XGPara:
                    return new MIDIXGParaEvent();
                case MIDIEventType.YamahaPara:
                    return new MIDIYamahaParaEvent();
                case MIDIEventType.LoopStart:
                    return new MIDILoopStartEvent();
                case MIDIEventType.LoopEnd:
                    return new MIDILoopEndEvent();
                case MIDIEventType.ChExclusive:
                    return new MIDISysExEvent();
                case MIDIEventType.BankProgram:
                    return new MIDIBankProgramEvent();
                case MIDIEventType.MetaTimeSignature:
                    return new MIDIBarLineEvent();
                case MIDIEventType.MetaSMPTEOffset:
                    return new MIDIMemoEvent();
                case MIDIEventType.TempoChange:
                    return new MIDITempoEvent();
                case MIDIEventType.UserExclusive1:
                case MIDIEventType.UserExclusive2:
                case MIDIEventType.UserExclusive3:
                case MIDIEventType.UserExclusive4:
                case MIDIEventType.UserExclusive5:
                case MIDIEventType.UserExclusive6:
                case MIDIEventType.UserExclusive7:
                case MIDIEventType.UserExclusive8:
                    return new MIDIUsrExEvent(type);
                case MIDIEventType.MetaPortPrefix:
                    return new MIDIPortPrefixEvent();
                default:
                    Log.Write(LogLevel.Warning, $" MIDIEventsFactory.cs : Detect unsupported commands.{type}");
                    return new MIDIMetaEvent();
            }
        }
    }
}
