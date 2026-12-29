using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ModernClassicQuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QuestQueryHandler255Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildQuestQueryResponse255(bool objective = false)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(BitConverter.GetBytes(0)); // Quest ID
            bytes.AddRange(new byte[108 * 4]); // fixed fields through AreaGroupID (4 flags, no RewardFavor)
            bytes.AddRange(BitConverter.GetBytes(0L)); // TimeAllowed
            bytes.AddRange(BitConverter.GetBytes(objective ? 1u : 0u)); // ObjectiveCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // AllowableRaces (UInt64 on 2.5.5)
            bytes.AddRange(BitConverter.GetBytes(0u)); // TreasurePickerCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // TreasurePickerCount2
            bytes.AddRange(BitConverter.GetBytes(0)); // Expansion
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalDescriptionCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalCompletionLogCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // RewardHouseRoomCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // RewardHouseDecorCount
            bytes.AddRange(new byte[12]); // 89 length bits + ResetByScheduler, padded

            if (objective)
            {
                bytes.AddRange(BitConverter.GetBytes(0u)); // Objective ID
                bytes.AddRange(BitConverter.GetBytes(0u)); // Type
                bytes.Add(0); // StorageIndex
                bytes.AddRange(BitConverter.GetBytes(0)); // ObjectID
                bytes.AddRange(BitConverter.GetBytes(0)); // Amount
                bytes.AddRange(BitConverter.GetBytes(0)); // ConditionalAmount
                bytes.AddRange(BitConverter.GetBytes(0)); // Flags
                bytes.AddRange(BitConverter.GetBytes(0u)); // Flags2
                bytes.AddRange(BitConverter.GetBytes(0f)); // ProgressBarWeight
                bytes.AddRange(BitConverter.GetBytes(0u)); // VisualEffects
                bytes.AddRange(BitConverter.GetBytes(0)); // ParentObjectiveID
                bytes.Add(0); // description length
                bytes.Add(0); // Visible bit
            }

            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V2_5_5_65417, false)]
        [TestCase(ClientVersionBuild.V2_5_5_65417, true)]
        [TestCase(ClientVersionBuild.V2_5_5_68101, false)]
        [TestCase(ClientVersionBuild.V2_5_5_68101, true)]
        public void TestQuestQueryResponse255HybridSchema(ClientVersionBuild build, bool objective)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse255(objective);
            var packet = new Packet(bytes, 0x610016, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ModernClassicQuestHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
