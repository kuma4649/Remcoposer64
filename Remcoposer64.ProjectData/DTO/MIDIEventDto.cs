using System.Xml.Serialization;

namespace Remcoposer64.ProjectData.DTO
{
    [XmlInclude(typeof(MIDINoteEventDto))]
    [XmlInclude(typeof(MIDIControlChangeEventDto))]
    [XmlInclude(typeof(MIDIProgramChangeEventDto))]
    [XmlInclude(typeof(MIDIPitchBendEventDto))]
    [XmlInclude(typeof(MIDIPolyphonicKeyPressureEventDto))]
    [XmlInclude(typeof(MIDIChannelPressureEventDto))]
    [XmlInclude(typeof(MIDITempoEventDto))]
    [XmlInclude(typeof(MIDIMemoEventDto))]
    [XmlInclude(typeof(MIDIMetaEventDto))]
    [XmlInclude(typeof(MIDIBarLineEventDto))]
    [XmlInclude(typeof(MIDIEndEventDto))]
    [XmlInclude(typeof(MIDIYamahaBaseEventDto))]
    [XmlInclude(typeof(MIDIYamahaDeviceEventDto))]
    [XmlInclude(typeof(MIDIYamahaParaEventDto))]
    [XmlInclude(typeof(MIDIBankProgramLEventDto))]
    [XmlInclude(typeof(MIDIKeyScanEventDto))]
    [XmlInclude(typeof(MIDIExtCmdEventDto))]
    [XmlInclude(typeof(MIDIKeyChangeEventDto))]
    [XmlInclude(typeof(MIDIMidiChEventDto))]
    [XmlInclude(typeof(MIDIXGParaEventDto))]
    [XmlInclude(typeof(MIDIRolandBaseEventDto))]
    [XmlInclude(typeof(MIDIRolandDeviceEventDto))]
    [XmlInclude(typeof(MIDIRolandParaEventDto))]
    [XmlInclude(typeof(MIDISysExEventDto))]
    [XmlInclude(typeof(MIDISameMeasEventDto))]
    [XmlInclude(typeof(MIDILoopStartEventDto))]
    [XmlInclude(typeof(MIDILoopEndEventDto))]
    [XmlInclude(typeof(MIDIBankProgramEventDto))]
    [XmlInclude(typeof(MIDIMarkerEventDto))]
    [XmlInclude(typeof(MIDIUsrExEventDto))]
    [XmlInclude(typeof(MIDIPortPrefixEventDto))]
    public abstract class MIDIEventDto
    {
        public MIDIEventType Type { get; set; }
        public int Meas { get; set; }
        public int Step { get; set; }
        public int ST { get; set; }

        public byte[] MIDIMessage { get; set; }
        public byte[][] MIDIMessageLst { get; set; }
    }

}
