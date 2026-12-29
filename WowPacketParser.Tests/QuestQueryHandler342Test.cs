using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ClassicQuestHandler = WowPacketParserModule.V3_4_0_45166.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QuestQueryHandler342Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildQuestQueryResponse342()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(BitConverter.GetBytes(0)); // Quest ID
            bytes.AddRange(new byte[107 * 4]); // QuestType through AreaGroupID
            bytes.AddRange(BitConverter.GetBytes(0)); // TimeAllowed (int32 in 3.4.2)
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectiveCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // AllowableRaces

            bytes.AddRange(BitConverter.GetBytes(0)); // QuestRewardID / TreasurePickerID
            bytes.AddRange(BitConverter.GetBytes(0)); // Expansion
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalDescriptionCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalCompletionLogCount

            // 89 bits of string lengths, padded to 12 bytes; no ResetByScheduler.
            bytes.AddRange(new byte[12]);
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        public void TestQuestQueryResponse342Layout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse342();
            var packet = new Packet(bytes, 0x2a96, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQuestHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildQuestQueryResponse340()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(BitConverter.GetBytes(0)); // Quest ID
            bytes.AddRange(new byte[107 * 4]); // QuestType through AreaGroupID
            bytes.AddRange(BitConverter.GetBytes(0)); // TimeAllowed (int32)
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectiveCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // AllowableRaces
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestRewardID
            bytes.AddRange(BitConverter.GetBytes(0)); // Expansion
            bytes.AddRange(new byte[12]); // 89-bit string lengths, padded
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        public void TestQuestQueryResponse340Layout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse340();
            var packet = new Packet(bytes, 0x2a96, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQuestHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
