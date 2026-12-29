using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ClassicQuestHandler = WowPacketParserModule.V4_4_0_54481.Parsers.QuestHandler;
using ModernClassicQuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QuestQueryHandler1154Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildQuestQueryResponse1154()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Entry
            bytes.Add(0x80); // HasData bit (MSB)
            bytes.AddRange(BitConverter.GetBytes(0)); // Quest ID (ReadEntry)

            // 107 fixed 4-byte fields from QuestType through AreaGroupID.
            bytes.AddRange(new byte[107 * 4]);
            bytes.AddRange(BitConverter.GetBytes(0L)); // TimeAllowed
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectiveCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // AllowableRaces

            // 1.15.4 post-57294 schema: two treasure-picker counts before
            // Expansion/QuestGiverCreatureID and the two conditional counts.
            bytes.AddRange(BitConverter.GetBytes(0u)); // TreasurePickerCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // TreasurePickerCount2
            bytes.AddRange(BitConverter.GetBytes(0)); // Expansion
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalDescriptionCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalCompletionLogCount

            // 89 bits of string lengths plus ResetByScheduler (1 bit) = 90 bits,
            // padded to 12 bytes by the bit reader.
            bytes.AddRange(new byte[12]);
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_4_56738)]
        [TestCase(ClientVersionBuild.V1_15_4_57134)]
        [TestCase(ClientVersionBuild.V1_15_5_57638)]
        [TestCase(ClientVersionBuild.V1_15_5_58555)]
        [TestCase(ClientVersionBuild.V1_15_6_58797)]
        [TestCase(ClientVersionBuild.V1_15_6_59415)]
        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V4_4_1_57294)]
        [TestCase(ClientVersionBuild.V4_4_1_59069)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestQuestQueryResponse1154Post57294Schema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse1154();
            var packet = new Packet(bytes, 0x2a96, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQuestHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildQuestQueryResponse440()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Entry
            bytes.Add(0x80); // HasData bit (MSB)
            bytes.AddRange(BitConverter.GetBytes(0)); // Quest ID
            bytes.AddRange(new byte[107 * 4]); // QuestType through AreaGroupID
            bytes.AddRange(BitConverter.GetBytes(0L)); // TimeAllowed
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectiveCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // AllowableRaces

            // 4.4.0 pre-57294 schema: five U32 fields after AllowableRaces.
            bytes.AddRange(BitConverter.GetBytes(0)); // TreasurePickerID / QuestRewardID
            bytes.AddRange(BitConverter.GetBytes(0)); // Expansion
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalDescriptionCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalCompletionLogCount

            // 89 bits of string lengths (no ResetByScheduler), padded to 12 bytes.
            bytes.AddRange(new byte[12]);
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V4_4_0_54481)]
        [TestCase(ClientVersionBuild.V4_4_0_57244)]
        public void TestQuestQueryResponse440Pre57294Schema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse440();
            var packet = new Packet(bytes, 0x2a96, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQuestHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_7_62797)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestQuestQueryResponse1157LateModule(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse1154();
            var packet = new Packet(bytes, 0x400016, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ModernClassicQuestHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildQuestQueryResponse1158(bool objective = false)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(BitConverter.GetBytes(0)); // Quest ID
            bytes.AddRange(new byte[108 * 4]); // 1.15.8: 11 ints + float + ... + 4 flags through AreaGroupID
            bytes.AddRange(BitConverter.GetBytes(0L)); // TimeAllowed
            bytes.AddRange(BitConverter.GetBytes(objective ? 1u : 0u)); // ObjectiveCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // AllowableRaces
            bytes.AddRange(BitConverter.GetBytes(0u)); // TreasurePickerCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // TreasurePickerCount2
            bytes.AddRange(BitConverter.GetBytes(0)); // Expansion
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalDescriptionCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalCompletionLogCount

            // 89 bits of string lengths plus ResetByScheduler = 90 bits, padded to 12 bytes.
            bytes.AddRange(new byte[12]);

            if (objective)
            {
                bytes.AddRange(BitConverter.GetBytes(0u)); // Objective ID
                bytes.AddRange(BitConverter.GetBytes(0u)); // Type
                bytes.Add(0); // StorageIndex
                bytes.AddRange(BitConverter.GetBytes(0)); // ObjectID
                bytes.AddRange(BitConverter.GetBytes(0)); // Amount
                bytes.AddRange(BitConverter.GetBytes(0)); // Flags
                bytes.AddRange(BitConverter.GetBytes(0u)); // Flags2
                bytes.AddRange(BitConverter.GetBytes(0f)); // ProgressBarWeight
                bytes.AddRange(BitConverter.GetBytes(0u)); // VisualEffects
                bytes.Add(0); // description length (8 bits)
                bytes.Add(0); // Visible bit
            }

            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V5_5_0_62959)]
        [TestCase(ClientVersionBuild.V5_5_1_63311)]
        [TestCase(ClientVersionBuild.V5_5_1_63698)]
        [TestCase(ClientVersionBuild.V5_5_2_64068)]
        [TestCase(ClientVersionBuild.V5_5_2_64481)]
        [TestCase(ClientVersionBuild.V5_5_3_64802)]
        [TestCase(ClientVersionBuild.V5_5_3_67509)]
        public void TestQuestQueryResponse1158Schema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse1158();
            var packet = new Packet(bytes, 0x4f0016, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ModernClassicQuestHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildQuestQueryResponseModernClassic(bool objective = false)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(BitConverter.GetBytes(0)); // Quest ID

            // 1.15.9+/2.5.6+/5.5.4+: old fixed fields plus RewardFavor, 4 flags through AreaGroupID.
            bytes.AddRange(new byte[109 * 4]);

            bytes.AddRange(BitConverter.GetBytes(0L)); // TimeAllowed
            bytes.AddRange(BitConverter.GetBytes(objective ? 1u : 0u)); // ObjectiveCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // RaceMask[0]
            bytes.AddRange(BitConverter.GetBytes(0u)); // RaceMask[1]
            bytes.AddRange(BitConverter.GetBytes(0u)); // TreasurePickerCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // NonDisplayableTreasurePickerCount
            bytes.AddRange(BitConverter.GetBytes(0)); // Expansion
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalDescriptionCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalCompletionLogCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // RewardHouseRoomCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // RewardHouseDecorCount

            // 89 bits of string lengths plus ResetByScheduler = 90 bits, padded to 12 bytes.
            bytes.AddRange(new byte[12]);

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
                bytes.Add(0); // description length (8 bits)
                bytes.Add(0); // Visible bit
            }

            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestQuestQueryResponseModernClassicSchema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponseModernClassic();
            var packet = new Packet(bytes, 0x640016, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ModernClassicQuestHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestQuestQueryResponseModernClassicObjectiveSchema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponseModernClassic(true);
            var packet = new Packet(bytes, 0x640016, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ModernClassicQuestHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
