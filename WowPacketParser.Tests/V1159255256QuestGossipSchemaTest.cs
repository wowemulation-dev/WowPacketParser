using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550NpcHandler = WowPacketParserModule.V5_5_0_61735.Parsers.NpcHandler;
using V550QuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159255256QuestGossipSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            foreach (var build in new[]
            {
                ClientVersionBuild.V2_5_5_65417,
                ClientVersionBuild.V2_5_5_65534,
                ClientVersionBuild.V2_5_5_65676,
                ClientVersionBuild.V2_5_5_65795,
                ClientVersionBuild.V2_5_5_65895,
                ClientVersionBuild.V2_5_5_66150,
                ClientVersionBuild.V2_5_5_66265,
                ClientVersionBuild.V2_5_5_66383,
                ClientVersionBuild.V2_5_5_66567,
                ClientVersionBuild.V2_5_5_66765,
                ClientVersionBuild.V2_5_5_67157,
                ClientVersionBuild.V2_5_5_67511,
                ClientVersionBuild.V2_5_5_67852,
                ClientVersionBuild.V2_5_5_68101,
                ClientVersionBuild.V2_5_6_68502,
                ClientVersionBuild.V2_5_6_68749,
                ClientVersionBuild.V2_5_6_68775,
                ClientVersionBuild.V2_5_6_68941,
                ClientVersionBuild.V2_5_6_69110,
                ClientVersionBuild.V2_5_6_69546,
                ClientVersionBuild.V2_5_6_69795,
                ClientVersionBuild.V2_5_6_70006
            })
                yield return new TestCaseData(build);
        }

        private static IEnumerable<TestCaseData> StructuredQuestUpdateCompleteBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
        }

        private static bool Is255(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V2_5_5_64796 && build <= ClientVersionBuild.V2_5_5_68101;
        }

        private static int Opcode4256(ClientVersionBuild build, int offset)
        {
            return (Is255(build) ? 0x610000 : 0x640000) + offset;
        }

        private static bool UsesSevenBitItemModCount(ClientVersionBuild build)
        {
            return build == ClientVersionBuild.V1_15_9_69722 || build >= ClientVersionBuild.V2_5_6_68502;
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

        private static void AppendGossipQuest(List<byte> bytes)
        {
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(2)); // ContentTuningID
            bytes.AddRange(BitConverter.GetBytes(3)); // QuestType
            bytes.AddRange(BitConverter.GetBytes(4)); // QuestLevel
            bytes.AddRange(BitConverter.GetBytes(5)); // QuestMaxScalingLevel
            bytes.AddRange(BitConverter.GetBytes(6)); // Unused1102
            bytes.AddRange(BitConverter.GetBytes(7)); // Flags
            bytes.AddRange(BitConverter.GetBytes(8)); // FlagsEx
            bytes.AddRange(BitConverter.GetBytes(9)); // FlagsEx2
            bytes.AddRange(BitConverter.GetBytes(10)); // FlagsEx3
            AppendBitFields(bytes, (1u, 1), (0u, 1), (1u, 1), (0u, 1), (1u, 9));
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

        private static bool HasRegisteredParser(Type type, string methodName, Opcode opcode)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGossipHandlerRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550NpcHandler), nameof(V550NpcHandler.HandleNpcGossip),
                Opcode.SMSG_GOSSIP_MESSAGE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550NpcHandler), nameof(V550NpcHandler.HandleGossipQuestUpdate),
                Opcode.SMSG_GOSSIP_QUEST_UPDATE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550NpcHandler), nameof(V550NpcHandler.HandleGossipComplete),
                Opcode.SMSG_GOSSIP_COMPLETE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), nameof(V550QuestHandler.HandleIsQuestCompleteResponse),
                Opcode.SMSG_IS_QUEST_COMPLETE_RESPONSE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), nameof(V550QuestHandler.HandlQuestGiverQuestComplete),
                Opcode.SMSG_QUEST_GIVER_QUEST_COMPLETE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), nameof(V550QuestHandler.HandleQuestUpdateComplete),
                Opcode.SMSG_QUEST_UPDATE_COMPLETE), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipMessage(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GossipGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1u)); // GossipID
            bytes.AddRange(BitConverter.GetBytes(2)); // LfgDungeonsID
            bytes.AddRange(BitConverter.GetBytes(3)); // FriendshipFactionID
            bytes.AddRange(BitConverter.GetBytes(1)); // GossipOptionsCount
            bytes.AddRange(BitConverter.GetBytes(1)); // GossipQuestsCount
            AppendBitFields(bytes, (1u, 1), (1u, 1)); // HasTextID, HasBroadcastTextID
            bytes.AddRange(BitConverter.GetBytes(4)); // GossipOptionID
            bytes.AddRange(BitConverter.GetBytes(1)); // OptionNPC (int32)
            bytes.Add(0); // OptionFlags
            bytes.AddRange(BitConverter.GetBytes(5UL)); // OptionCost
            bytes.AddRange(BitConverter.GetBytes(1u)); // Language
            bytes.AddRange(BitConverter.GetBytes(6)); // Flags
            bytes.AddRange(BitConverter.GetBytes(7)); // OrderIndex
            AppendBitFields(bytes, (1u, 12), (1u, 12), (1u, 2), (1u, 1), (1u, 1), (0u, 8));
            bytes.AddRange(BitConverter.GetBytes(1u)); // rewardsCount
            bytes.Add(0x80); // TreasureItem.Type
            bytes.AddRange(BitConverter.GetBytes(6)); // TreasureItem.ID
            bytes.AddRange(BitConverter.GetBytes(7)); // TreasureItem.Quantity
            bytes.Add(1); // TreasureItem.ItemContext
            bytes.Add((byte)'t'); // Text
            bytes.Add((byte)'c'); // Confirm
            bytes.AddRange(BitConverter.GetBytes(8)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(9)); // OverrideIconID
            bytes.AddRange(BitConverter.GetBytes(10)); // TextID
            bytes.AddRange(BitConverter.GetBytes(11)); // BroadcastTextID
            AppendGossipQuest(bytes);
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x18), V550NpcHandler.HandleNpcGossip);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipQuestUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GossipGUID PackedGuid128
            AppendGossipQuest(bytes);
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x19), V550NpcHandler.HandleGossipQuestUpdate);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipComplete(ClientVersionBuild build)
        {
            var bytes = new List<byte> { 0x80 };
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x17), V550NpcHandler.HandleGossipComplete);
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
            bytes.Add(0x00); // no item bonuses (bit7 = 0)
            bytes.Add((byte)(UsesSevenBitItemModCount(build) ? 0x02 : 0x04)); // modification count = 1
            bytes.Add(1); // modifier byte
            bytes.AddRange(BitConverter.GetBytes(9)); // modifier value
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x03), V550QuestHandler.HandlQuestGiverQuestComplete);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestIsQuestCompleteResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.Add(0x80); // IsComplete
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x04), V550QuestHandler.HandleIsQuestCompleteResponse);
        }

        [TestCaseSource(nameof(StructuredQuestUpdateCompleteBuilds))]
        public void TestQuestUpdateComplete(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.Add(0x80); // HideCreditMessage
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x09), V550QuestHandler.HandleQuestUpdateComplete);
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
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x05), V550QuestHandler.HandleQuestGiverInvalidQuest);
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
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x0F), V550QuestHandler.HandleQuestConfirmAccept);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverStatus(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0x100UL)); // Status (UInt64)
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x1B), V550QuestHandler.HandleQuestgiverStatus);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverStatusMultiple(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0x100UL)); // Status (UInt64)
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x11), V550QuestHandler.HandleQuestgiverStatusMultiple);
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
            AppendGossipQuest(bytes);
            bytes.Add((byte)'g'); // Greeting
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x1A), V550QuestHandler.HandleQuestgiverQuestList);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestCompletionNPCResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(BitConverter.GetBytes(2)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(1u)); // NpcCount
            bytes.AddRange(BitConverter.GetBytes(3u)); // Npc
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x01), V550QuestHandler.HandleQuestCompletionNPCResponse);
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
            bytes.AddRange(BitConverter.GetBytes(5u)); // ObjectiveType (wide)
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x0C), V550QuestHandler.HandleQuestUpdateAddCredit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestUpdateAddCreditSimple(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(2)); // ObjectID
            bytes.AddRange(BitConverter.GetBytes(3u)); // ObjectiveType (wide)
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x0D), V550QuestHandler.HandleQuestUpdateAddCreditSimple);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestPushResult(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // SenderGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // Result (wide)
            bytes.Add(0); // 9-bit QuestTitle length
            bytes.Add(0); // second byte for 9-bit length
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x10), V550QuestHandler.HandleQuestPushResult);
        }
    }
}
