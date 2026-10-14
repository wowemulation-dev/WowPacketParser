using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_3_49821.Parsers
{
    public static class BattlegroundHandler
    {
        // 1.14.3 builder 0x141540530: header (sub-parser 0x141544aa0) then
        // AverageWaitTime/WaitTime/Unused920 + 3 bits. 1.14.2 read only two u32.
        // Matches the WPP V4_4_0 parser exactly.
        [Parser(Opcode.SMSG_BATTLEFIELD_STATUS_QUEUED)]
        public static void HandleBattlefieldStatusQueued(Packet packet)
        {
            V4_4_0_54481.Parsers.BattlegroundHandler.ReadBattlefieldStatus_Header(packet);
            packet.ReadInt32("AverageWaitTime");
            packet.ReadInt32("WaitTime");
            packet.ReadInt32("Unused920");

            packet.ResetBitReader();

            packet.ReadBit("AsGroup");
            packet.ReadBit("EligibleForMatchmaking");
            packet.ReadBit("SuspendedQueue");
        }
    }
}
