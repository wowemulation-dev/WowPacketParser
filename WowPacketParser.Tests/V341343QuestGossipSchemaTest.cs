using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V251NpcHandler = WowPacketParserModule.V2_5_1_38707.Parsers.NpcHandler;
using V251QuestHandler = WowPacketParserModule.V2_5_1_38707.Parsers.QuestHandler;
using V340NpcHandler = WowPacketParserModule.V3_4_0_45166.Parsers.NpcHandler;
using V340QuestHandler = WowPacketParserModule.V3_4_0_45166.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V341343QuestGossipSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_1_47612);
            yield return new TestCaseData(ClientVersionBuild.V3_4_1_49936);
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50063);
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50664);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_51666);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_54261);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_54948);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_56011);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_57635);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_58936);
        }

        private static void AppendBitFields(List<byte> bytes, params (uint Value, int Bits)[] fields)
        {
            var current = 0;
            var count = 0;
            foreach (var (value, bits) in fields)
            {
                for (var i = bits - 1; i >= 0; --i)
                {
                    current = (current << 1) | (int)((value >> i) & 1);
                    if (++count == 8)
                    {
                        bytes.Add((byte)current);
                        current = 0;
                        count = 0;
                    }
                }
            }

            if (count != 0)
                bytes.Add((byte)(current << (8 - count)));
        }

        private static void AppendGossipQuest(List<byte> bytes, ClientVersionBuild build)
        {
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(2)); // ContentTuningID
            bytes.AddRange(BitConverter.GetBytes(3)); // QuestType
            bytes.AddRange(BitConverter.GetBytes(4)); // QuestLevel
            bytes.AddRange(BitConverter.GetBytes(5)); // QuestMaxScalingLevel
            bytes.AddRange(BitConverter.GetBytes(6)); // QuestFlags[0]
            bytes.AddRange(BitConverter.GetBytes(7)); // QuestFlags[1]
            if (build >= ClientVersionBuild.V3_4_3_51505)
                AppendBitFields(bytes, (1u, 1), (1u, 1), (1u, 9)); // Repeatable, Important, title length
            else
                AppendBitFields(bytes, (1u, 1), (1u, 9)); // Repeatable, title length
            bytes.Add((byte)'q'); // QuestTitle
        }

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, int opcode, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipMessage(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GossipGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1u)); // GossipID
            bytes.AddRange(BitConverter.GetBytes(2)); // FriendshipFactionID
            bytes.AddRange(BitConverter.GetBytes(1)); // GossipOptionsCount
            bytes.AddRange(BitConverter.GetBytes(1)); // GossipQuestsCount
            AppendBitFields(bytes, (1u, 1), (1u, 1)); // HasBroadcastTextID, HasBroadcastTextID2
            bytes.AddRange(BitConverter.GetBytes(4)); // GossipOptionID
            bytes.Add(1); // OptionNPC
            bytes.Add(0); // OptionFlags
            bytes.AddRange(BitConverter.GetBytes(5u)); // OptionCost
            bytes.AddRange(BitConverter.GetBytes(1u)); // Language
            bytes.AddRange(BitConverter.GetBytes(6)); // Flags
            bytes.AddRange(BitConverter.GetBytes(7)); // OrderIndex
            AppendBitFields(bytes, (1u, 12), (1u, 12), (1u, 2), (1u, 1), (1u, 1));
            bytes.AddRange(BitConverter.GetBytes(1u)); // rewardsCount
            bytes.Add(0x80); // TreasureItem.Type
            bytes.AddRange(BitConverter.GetBytes(6)); // TreasureItem.ID
            bytes.AddRange(BitConverter.GetBytes(7)); // TreasureItem.Quantity
            bytes.Add((byte)'t'); // Text
            bytes.Add((byte)'c'); // Confirm
            bytes.AddRange(BitConverter.GetBytes(8)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(9)); // OverrideIconID
            bytes.AddRange(BitConverter.GetBytes(10)); // BroadcastTextID
            bytes.AddRange(BitConverter.GetBytes(11)); // BroadcastTextID2
            AppendGossipQuest(bytes, build);
            AssertParsed(build, bytes.ToArray(), 0x2A98, V340NpcHandler.HandleNpcGossip);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipQuestUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GossipGUID PackedGuid128
            AppendGossipQuest(bytes, build);
            Action<Packet> handler = build >= ClientVersionBuild.V3_4_3_51505
                ? V340NpcHandler.HandleGossipQuestUpdate
                : V251NpcHandler.HandleGossipQuestUpdate;
            AssertParsed(build, bytes.ToArray(), 0x2A99, handler);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverQuestComplete(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestId
            bytes.AddRange(BitConverter.GetBytes(2)); // XpReward
            bytes.AddRange(BitConverter.GetBytes(3L)); // MoneyReward
            bytes.AddRange(BitConverter.GetBytes(4)); // SkillLineIDReward
            bytes.AddRange(BitConverter.GetBytes(5)); // NumSkillUpsReward
            bytes.Add(0xF0); // four permission bits
            bytes.AddRange(BitConverter.GetBytes(6)); // ItemReward.ItemID
            bytes.AddRange(BitConverter.GetBytes(7u)); // RandomPropertiesSeed
            bytes.AddRange(BitConverter.GetBytes(8u)); // RandomPropertiesID
            bytes.Add(0x00); // no item bonuses
            bytes.Add(0x00); // zero modification bits
            AssertParsed(build, bytes.ToArray(), 0x2A83, V251QuestHandler.HandleQuestGiverQuestComplete);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestIsQuestCompleteResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.Add(0x80); // IsComplete
            AssertParsed(build, bytes.ToArray(), 0x2A84, V251QuestHandler.HandleIsQuestCompleteResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverInvalidQuest(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // Reason
            bytes.AddRange(BitConverter.GetBytes(1)); // ContributionRewardID
            bytes.Add(0x80); // SendErrorMessage = true
            bytes.Add(0x80); // 9-bit ReasonText length = 2
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2A85, V251QuestHandler.HandleQuestGiverInvalidQuest);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestConfirmAccept(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(new byte[2]); // InitiatedBy PackedGuid128
            bytes.Add(0x00); // upper 8 title bits = 0
            bytes.Add(0x80); // low 2 title bits = 2
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2A8F, V251QuestHandler.HandleQuestConfirmAccept);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverStatus(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0x100u)); // Status
            AssertParsed(build, bytes.ToArray(), 0x2A9B, V251QuestHandler.HandleQuestgiverStatus);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverStatusMultiple(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0x100u)); // Status
            AssertParsed(build, bytes.ToArray(), 0x2A91, V251QuestHandler.HandleQuestgiverStatusMultiple);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverQuestListMessage(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1u)); // GreetEmoteDelay
            bytes.AddRange(BitConverter.GetBytes(2u)); // GreetEmoteType
            bytes.AddRange(BitConverter.GetBytes(1u)); // GossipQuestsCount
            AppendBitFields(bytes, (1u, 11)); // greeting length = 1
            AppendGossipQuest(bytes, build);
            bytes.Add((byte)'g'); // Greeting
            Action<Packet> handler = build >= ClientVersionBuild.V3_4_3_51505
                ? V340QuestHandler.HandleQuestgiverQuestList
                : V251QuestHandler.HandleQuestgiverQuestList;
            AssertParsed(build, bytes.ToArray(), 0x2A9A, handler);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestCompletionNPCResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(BitConverter.GetBytes(2)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(1u)); // NpcCount
            bytes.AddRange(BitConverter.GetBytes(3u)); // Npc
            AssertParsed(build, bytes.ToArray(), 0x2A81, V251QuestHandler.HandleQuestCompletionNPCResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestUpdateAddCredit(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // VictimGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(2)); // ObjectID
            bytes.AddRange(BitConverter.GetBytes((ushort)3)); // Count
            bytes.AddRange(BitConverter.GetBytes((ushort)4)); // Required
            bytes.Add(5); // ObjectiveType
            AssertParsed(build, bytes.ToArray(), 0x2A8C, V251QuestHandler.HandleQuestUpdateAddCredit);
        }
    }
}
