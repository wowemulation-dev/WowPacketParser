using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class RafHandler
    {
        [Parser(Opcode.SMSG_RAF_ACTIVITY_STATE_CHANGED, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleRafActivityStateChanged(Packet packet)
        {
            // Opcode value shifts per patch (0x286A in 3.4.0, 0x2870 in 3.4.1,
            // 0x286F in 3.4.2, 0x2869 in 3.4.3); the packet is absent from the
            // 3.4.4/3.4.5 tables and binaries. Count-driven entry loop proven
            // by disassembly (count helper [addr]/[addr] resizes the
            // result vector to the first UInt32; entry helper [addr] reads
            // a bit-flag byte + UInt64 + UInt32 per entry). No TrinityCore/WPP
            // struct exists (TC master: UNKNOWN_OPCODE), so field roles beyond
            // widths are unproven.
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
            {
                packet.ResetBitReader();
                packet.ReadBit("UnkBit", i);
                packet.ReadUInt64("UnkUInt64", i);
                packet.ReadUInt32("UnkUInt32", i);
            }
        }
    }
}