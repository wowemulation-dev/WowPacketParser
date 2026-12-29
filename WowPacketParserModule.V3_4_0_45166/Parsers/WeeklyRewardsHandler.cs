using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class WeeklyRewardsHandler
    {
        private static void ReadWeeklyRewardsNested(Packet packet, params object[] index)
        {
            packet.ReadUInt32("UnkUInt32_1", index);
            packet.ReadUInt32("UnkUInt32_2", index);
            packet.ReadUInt32("UnkUInt32_3", index);

            packet.ResetBitReader();
            var hasConditional = packet.ReadBit("UnkBool", index);
            packet.ResetBitReader();

            var count = packet.ReadBits("Count", 6, index);
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadUInt32("UnkUInt32", index, i);
                packet.ReadByte("UnkByte", index, i);
            }

            if (hasConditional)
            {
                packet.ReadByte("UnkByte", index);
                var conditionalCount = packet.ReadUInt32("Count", index);
                for (var i = 0u; i < conditionalCount; ++i)
                    packet.ReadUInt32("UnkUInt32", index, i);
            }
        }

        private static void ReadWeeklyRewardsResultEntry(Packet packet, int index)
        {
            packet.ReadUInt32("UnkUInt32_1", index);
            var innerCount = packet.ReadUInt32("InnerCount", index);
            for (var i = 0u; i < innerCount; ++i)
            {
                packet.ReadUInt32("UnkUInt32_2", index, i);
                packet.ReadUInt32("UnkUInt32_3", index, i);

                packet.ResetBitReader();
                var hasUInt64_1 = packet.ReadBit("UnkBool_1", index, i);
                var hasUInt64_2 = packet.ReadBit("UnkBool_2", index, i);
                var hasUInt32 = packet.ReadBit("UnkBool_3", index, i);
                var hasNested = packet.ReadBit("UnkBool_4", index, i);
                packet.ResetBitReader();

                if (hasNested)
                    ReadWeeklyRewardsNested(packet, index, i);
                if (hasUInt64_1)
                    packet.ReadUInt64("UnkUInt64_1", index, i);
                if (hasUInt64_2)
                    packet.ReadUInt64("UnkUInt64_2", index, i);
                if (hasUInt32)
                    packet.ReadUInt32("UnkUInt32_4", index, i);
            }
        }

        [Parser(Opcode.SMSG_WEEKLY_REWARDS_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleWeeklyRewardsResult(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            packet.ReadUInt32("UnkUInt32");
            for (var i = 0u; i < count; ++i)
                ReadWeeklyRewardsResultEntry(packet, (int)i);
        }

        private static void ReadWeeklyRewardsProgressEntry(Packet packet, int index)
        {
            packet.ReadUInt32("UnkUInt32_1", index);
            packet.ReadUInt32("UnkUInt32_2", index);
            packet.ReadUInt32("UnkUInt32_3", index);

            var pairCount = packet.ReadUInt32("PairCount", index);
            for (var i = 0u; i < pairCount; ++i)
            {
                packet.ReadUInt32("UnkUInt32_4", index, i);
                packet.ReadUInt32("UnkUInt32_5", index, i);
            }

            packet.ResetBitReader();
            packet.ReadBit("UnkBool_1", index);
            var hasNested1 = packet.ReadBit("UnkBool_2", index);
            var hasNested2 = packet.ReadBit("UnkBool_3", index);
            packet.ResetBitReader();

            if (hasNested1)
                ReadWeeklyRewardsNested(packet, index, 0);
            if (hasNested2)
                ReadWeeklyRewardsNested(packet, index, 1);
        }

        [Parser(Opcode.SMSG_WEEKLY_REWARDS_PROGRESS_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleWeeklyRewardsProgressResult(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            var count = packet.ReadUInt32("Count");
            packet.ReadUInt32("UnkUInt32_3");
            for (var i = 0u; i < count; ++i)
                ReadWeeklyRewardsProgressEntry(packet, (int)i);
        }

        [Parser(Opcode.SMSG_WEEKLY_REWARD_CLAIM_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleWeeklyRewardClaimResult(Packet packet)
        {
            packet.ReadToEnd();
        }
    }
}
