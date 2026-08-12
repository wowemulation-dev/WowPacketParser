using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class AccountDataHandler
    {
        // Binary-verified 2026-08-12 (1.14.0.40618, builder 0x140a80450): PackedGuid +
        // Time64 ServerTime + 10 x Time64. The client's loop is FIXED at 10 iterations
        // (lea 0xa(%rbp),%edi; stores +0x38..+0x80) — the 9.0.1-era AccountDataType
        // enum count. WPP's shared V9_1_5 parser reads 12 and would desync.
        [Parser(Opcode.SMSG_ACCOUNT_DATA_TIMES)]
        public static void HandleAccountDataTimes(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadTime64("ServerTime");

            for (var i = 0; i < 10; ++i)
                packet.ReadTime64($"[{(AccountDataType)i}] Time", i);
        }
    }
}
