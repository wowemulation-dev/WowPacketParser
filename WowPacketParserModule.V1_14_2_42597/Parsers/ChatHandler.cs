using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_2_42597.Parsers
{
    public static class ChatHandler
    {
        // 1.14.2 builder 0x140ad6870: GUID, EmoteID, then sub-parser 0x140beb530
        // reads SpellVisualKitCount + SequenceVariation + SpellVisualKitID array.
        // 1.14.1 read GUID + 3x uint32. Matches WPP's V9_0_5/V9_2_0 gates.
        [Parser(Opcode.SMSG_EMOTE)]
        public static void HandleEmote(Packet packet)
        {
            packet.ReadPackedGuid128("GUID");
            packet.ReadInt32E<EmoteType>("Emote ID");
            var count = packet.ReadUInt32("SpellVisualKitCount");
            packet.ReadInt32("SequenceVariation");
            for (var i = 0; i < count; ++i)
                packet.ReadUInt32("SpellVisualKitID", i);
        }
    }
}
