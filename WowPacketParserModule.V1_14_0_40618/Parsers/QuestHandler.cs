using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class QuestHandler
    {
        // SMSG_QUEST_PUSH_RESULT (0x2A90) — binary-verified 2026-10-11
        // (1.14.0.40618, builder 0x140bcb670). The client reads
        // PackedGuid, u8 Result, a 9-bit title length, then the title. The
        // inherited V9_0_1 parser gates the title on AddedInVersion(V9_1_5_40772)
        // — false for build 40618 (40618 < 40772) — so it would leave the
        // title unconsumed. The 1.14.0 client always sends it.
        //
        // Client read sequence: PackedGuid SenderGUID, u8 Result,
        //   u16/9-bit QuestTitle length, QuestTitle
        [Parser(Opcode.SMSG_QUEST_PUSH_RESULT)]
        public static void HandleQuestPushResult(Packet packet)
        {
            packet.ReadPackedGuid128("SenderGUID");
            packet.ReadByte("Result");

            var titleLength = packet.ReadBits(9);
            packet.ReadWoWString("QuestTitle", titleLength);
        }
    }
}
