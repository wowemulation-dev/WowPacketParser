using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V440NpcHandler = WowPacketParserModule.V4_4_0_54481.Parsers.NpcHandler;
using V440QuestHandler = WowPacketParserModule.V4_4_0_54481.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V440442QuestGossipSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_54481);
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_54558);
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_54670);
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_55006);
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_57244);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_57294);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_57564);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_57916);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_59069);
            yield return new TestCaseData(ClientVersionBuild.V4_4_2_59185);
            yield return new TestCaseData(ClientVersionBuild.V4_4_2_60895);
        }

        private static bool Is442(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V4_4_2_59185;
        }

        private static int Opcode(ClientVersionBuild build, int low, int high)
        {
            return Is442(build) ? high : low;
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
            if (build >= ClientVersionBuild.V4_4_1_57294)
            {
                bytes.AddRange(BitConverter.GetBytes(6)); // Unused1102
                bytes.AddRange(BitConverter.GetBytes(7)); // Flags
                bytes.AddRange(BitConverter.GetBytes(8)); // FlagsEx
                bytes.AddRange(BitConverter.GetBytes(9)); // FlagsEx2
                AppendBitFields(bytes, (1u, 1), (0u, 1), (1u, 1), (0u, 1), (1u, 9));
            }
            else
            {
                bytes.AddRange(BitConverter.GetBytes(6)); // QuestFlags[0]
                bytes.AddRange(BitConverter.GetBytes(7)); // QuestFlags[1]
                AppendBitFields(bytes, (1u, 1), (1u, 1), (1u, 9));
            }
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
            if (build >= ClientVersionBuild.V4_4_1_57294)
                bytes.AddRange(BitConverter.GetBytes(2)); // LfgDungeonsID
            bytes.AddRange(BitConverter.GetBytes(3)); // FriendshipFactionID
            bytes.AddRange(BitConverter.GetBytes(1)); // GossipOptionsCount
            bytes.AddRange(BitConverter.GetBytes(1)); // GossipQuestsCount
            AppendBitFields(bytes, (1u, 1), (1u, 1)); // HasTextID, HasBroadcastTextID
            bytes.AddRange(BitConverter.GetBytes(4)); // GossipOptionID
            bytes.Add(1); // OptionNPC
            bytes.Add(0); // OptionFlags
            bytes.AddRange(BitConverter.GetBytes(5)); // OptionCost
            bytes.AddRange(BitConverter.GetBytes(1u)); // Language
            bytes.AddRange(BitConverter.GetBytes(6)); // Flags
            bytes.AddRange(BitConverter.GetBytes(7)); // OrderIndex
            if (build >= ClientVersionBuild.V4_4_1_57294)
                AppendBitFields(bytes, (1u, 12), (1u, 12), (1u, 2), (1u, 1), (1u, 1), (0u, 8));
            else
                AppendBitFields(bytes, (1u, 12), (1u, 12), (1u, 2), (1u, 1), (1u, 1));
            bytes.AddRange(BitConverter.GetBytes(1u)); // rewardsCount
            bytes.Add(0x80); // TreasureItem.Type
            bytes.AddRange(BitConverter.GetBytes(6)); // TreasureItem.ID
            bytes.AddRange(BitConverter.GetBytes(7)); // TreasureItem.Quantity
            if (build >= ClientVersionBuild.V4_4_1_57294)
                bytes.Add(1); // TreasureItem.ItemContext
            bytes.Add((byte)'t'); // Text
            bytes.Add((byte)'c'); // Confirm
            bytes.AddRange(BitConverter.GetBytes(8)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(9)); // OverrideIconID
            bytes.AddRange(BitConverter.GetBytes(10)); // TextID
            bytes.AddRange(BitConverter.GetBytes(11)); // BroadcastTextID
            AppendGossipQuest(bytes, build);
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A98, 0x4F0018), V440NpcHandler.HandleNpcGossip);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipQuestUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GossipGUID PackedGuid128
            AppendGossipQuest(bytes, build);
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A99, 0x4F0019), V440NpcHandler.HandleGossipQuestUpdate);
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
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A83, 0x4F0003), V440QuestHandler.HandlQuestGiverQuestComplete);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestIsQuestCompleteResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.Add(0x80); // IsComplete
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A84, 0x4F0004), V440QuestHandler.HandleIsQuestCompleteResponse);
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
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A85, 0x4F0005), V440QuestHandler.HandleQuestGiverInvalidQuest);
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
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A8F, 0x4F000F), V440QuestHandler.HandleQuestConfirmAccept);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverStatus(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0x100UL)); // Status (UInt64)
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A9B, 0x4F001B), V440QuestHandler.HandleQuestgiverStatus);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverStatusMultiple(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0x100UL)); // Status (UInt64)
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A91, 0x4F0011), V440QuestHandler.HandleQuestgiverStatusMultiple);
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
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A9A, 0x4F001A), V440QuestHandler.HandleQuestgiverQuestList);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestCompletionNPCResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(BitConverter.GetBytes(2)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(1u)); // NpcCount
            bytes.AddRange(BitConverter.GetBytes(3u)); // Npc
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A81, 0x4F0001), V440QuestHandler.HandleQuestCompletionNPCResponse);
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
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2A8C, 0x4F000C), V440QuestHandler.HandleQuestUpdateAddCredit);
        }
    }
}
