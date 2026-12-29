using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_3_49821.Parsers
{
    public static class CombatLogHandler
    {
        // 1.14.3 builder [addr] reads two packed GUIDs, two u32 values,
        // then count entries of: packed 5-bit name length byte, three u32
        // values, and the name bytes.
        [Parser(Opcode.SMSG_DAMAGE_CALC_LOG)]
        public static void HandleDamageCalcLog(Packet packet)
        {
            packet.ReadPackedGuid128("Guid 1");
            packet.ReadPackedGuid128("Guid 2");
            packet.ReadUInt32("Unk UInt32 1");
            packet.ReadUInt32("Unk UInt32 2");

            var count = packet.ReadUInt32("Entry Count");
            for (var i = 0u; i < count; ++i)
            {
                var nameLength = packet.ReadByte("Name Length", i) >> 3 & 0x1f;
                packet.ReadUInt32("Unk UInt32 3", i);
                packet.ReadUInt32("Unk UInt32 4", i);
                packet.ReadUInt32("Unk UInt32 5", i);
                packet.ReadWoWString("Name", nameLength, i);
            }
        }
    }
}
