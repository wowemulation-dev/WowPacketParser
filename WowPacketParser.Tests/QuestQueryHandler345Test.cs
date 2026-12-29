using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WotLKQuestHandler = WowPacketParserModule.V3_4_0_45166.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QuestQueryHandler345Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildQuestQueryResponse345(bool flagsEx3)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(BitConverter.GetBytes(0)); // Quest ID
            bytes.AddRange(new byte[(flagsEx3 ? 108 : 107) * 4]); // fixed fields through AreaGroupID
            bytes.AddRange(BitConverter.GetBytes(0L)); // TimeAllowed
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectiveCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // AllowableRaces
            bytes.AddRange(BitConverter.GetBytes(0u)); // TreasurePickerCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // TreasurePickerCount2
            bytes.AddRange(BitConverter.GetBytes(0)); // Expansion
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalDescriptionCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalCompletionLogCount
            bytes.AddRange(new byte[12]); // 89 length bits + ResetByScheduler, padded
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        public void TestQuestQueryResponse344HasThreeFlags(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse345(false);
            var packet = new Packet(bytes, 0x500016, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            WotLKQuestHandler.HandleQuestQueryResponse344(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_62824)]
        public void TestQuestQueryResponse345HasFourFlags(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse345(true);
            var packet = new Packet(bytes, 0x500016, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            WotLKQuestHandler.HandleQuestQueryResponse344(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
