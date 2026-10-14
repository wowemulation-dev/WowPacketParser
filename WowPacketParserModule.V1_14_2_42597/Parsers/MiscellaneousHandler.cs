using WowPacketParser.Misc;
using WowPacketParser.Enums;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_2_42597.Parsers
{
    public static class MiscellaneousHandler
    {
        // 1.14.2 builder 0x140ad1bf0 -> sub-parser 0x140beb530: reads a uint32
        // "SequenceVariation" between the kit count and the SpellVisualKitID array
        // (absent in 1.14.1). Matches the WPP V9_0_1 parser's
        // AddedInVersion(V9_2_0_42423) gate.
        [Parser(Opcode.SMSG_SPECIAL_MOUNT_ANIM)]
        public static void HandleSpecialMountAnim(Packet packet)
        {
            packet.ReadPackedGuid128("UnitGUID");
            var spellVisualKitCount = packet.ReadUInt32();
            packet.ReadInt32("SequenceVariation");
            for (var i = 0u; i < spellVisualKitCount; ++i)
                packet.ReadInt32("SpellVisualKitID", i);
        }
    }
}
