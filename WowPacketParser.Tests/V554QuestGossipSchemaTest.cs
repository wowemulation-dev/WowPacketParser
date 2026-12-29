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
    public class V554QuestGossipSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        // 5.5.4 raw builds all use the V5_5_4_70032 defining build; the
        // variants are covered by the binary verification records, not separate enums.
        private static readonly ClientVersionBuild[] Builds =
        {
            ClientVersionBuild.V5_5_4_70032
        };

        private static IEnumerable<TestCaseData> BuildCases()
        {
            foreach (var build in Builds)
                yield return new TestCaseData(build);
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
            bytes.AddRange(BitConverter.GetBytes(10)); // FlagsEx3_Unused550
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

        [TestCaseSource(nameof(BuildCases))]
        public void TestQuestGossipHandlerRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550NpcHandler), nameof(V550NpcHandler.HandleGossipQuestUpdate),
                Opcode.SMSG_GOSSIP_QUEST_UPDATE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), nameof(V550QuestHandler.HandleIsQuestCompleteResponse),
                Opcode.SMSG_IS_QUEST_COMPLETE_RESPONSE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), nameof(V550QuestHandler.HandlQuestGiverQuestComplete),
                Opcode.SMSG_QUEST_GIVER_QUEST_COMPLETE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), nameof(V550QuestHandler.HandleQuestUpdateComplete),
                Opcode.SMSG_QUEST_UPDATE_COMPLETE), Is.True);
        }

        [TestCaseSource(nameof(BuildCases))]
        public void TestGossipQuestUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GossipGUID PackedGuid128
            AppendGossipQuest(bytes);
            AssertParsed(build, bytes.ToArray(), 0x640019, V550NpcHandler.HandleGossipQuestUpdate);
        }

        [TestCaseSource(nameof(BuildCases))]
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
            bytes.Add(0x02); // modification count = 1 (7-bit count at 5.5.4)
            bytes.Add(1); // modifier byte
            bytes.AddRange(BitConverter.GetBytes(9)); // modifier value
            AssertParsed(build, bytes.ToArray(), 0x640003, V550QuestHandler.HandlQuestGiverQuestComplete);
        }

        [TestCaseSource(nameof(BuildCases))]
        public void TestIsQuestCompleteResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.Add(0x80); // IsComplete
            AssertParsed(build, bytes.ToArray(), 0x640004, V550QuestHandler.HandleIsQuestCompleteResponse);
        }

        [TestCaseSource(nameof(BuildCases))]
        public void TestQuestUpdateComplete(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.Add(0x80); // HideCreditMessage
            AssertParsed(build, bytes.ToArray(), 0x640009, V550QuestHandler.HandleQuestUpdateComplete);
        }

        [TestCaseSource(nameof(BuildCases))]
        public void TestQuestPoiQueryResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // NumPOIs
            bytes.AddRange(BitConverter.GetBytes(1u)); // QuestPOIData
            bytes.AddRange(BitConverter.GetBytes(2)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(1u)); // QuestPOIBlobData
            for (var i = 0; i < 12; ++i)
                bytes.AddRange(BitConverter.GetBytes(i + 1)); // BlobIndex .. SpawnTrackingID
            bytes.AddRange(BitConverter.GetBytes(1u)); // QuestPOIBlobPoint
            bytes.AddRange(BitConverter.GetBytes((short)1)); // X
            bytes.AddRange(BitConverter.GetBytes((short)2)); // Y
            bytes.AddRange(BitConverter.GetBytes((short)3)); // Z
            bytes.Add(0x80); // AlwaysAllowMergingBlobs
            AssertParsed(build, bytes.ToArray(), 0x64001D, V550QuestHandler.HandleQuestPoiQueryResponse);
        }

        [TestCaseSource(nameof(BuildCases))]
        public void TestQuestPoiUpdateResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // SpawnTrackingCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // SpawnTrackingID
            bytes.AddRange(BitConverter.GetBytes(2)); // ObjectID
            bytes.AddRange(BitConverter.GetBytes(3)); // PhaseID
            bytes.AddRange(BitConverter.GetBytes(4)); // PhaseGroupID
            bytes.AddRange(BitConverter.GetBytes(5)); // PhaseUseFlags
            bytes.Add(0x80); // Visible
            AssertParsed(build, bytes.ToArray(), 0x64001F, V550QuestHandler.HandleQuestPOIUpdateResponse);
        }
    }
}
