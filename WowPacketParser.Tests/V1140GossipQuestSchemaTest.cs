using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1140NpcHandler = WowPacketParserModule.V1_14_0_40618.Parsers.NpcHandler;
using V1140QuestHandler = WowPacketParserModule.V1_14_0_40618.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1140GossipQuestSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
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
            bytes.AddRange(BitConverter.GetBytes(6)); // QuestFlags[0]
            bytes.AddRange(BitConverter.GetBytes(7)); // QuestFlags[1]
            AppendBitFields(bytes, (1u, 1), (1u, 9)); // Repeatable, 9-bit title length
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

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        [TestCase(ClientVersionBuild.V1_14_1_40962)]
        [TestCase(ClientVersionBuild.V1_14_1_42032)]
        [TestCase(ClientVersionBuild.V1_14_2_42214)]
        [TestCase(ClientVersionBuild.V1_14_2_42597)]
        [TestCase(ClientVersionBuild.V1_14_3_43154)]
        [TestCase(ClientVersionBuild.V1_14_3_49821)]
        public void TestGossipMessage(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GossipGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1u)); // GossipID
            bytes.AddRange(BitConverter.GetBytes(2)); // FriendshipFactionID
            bytes.AddRange(BitConverter.GetBytes(3u)); // TextID
            bytes.AddRange(BitConverter.GetBytes(1)); // GossipOptionsCount
            bytes.AddRange(BitConverter.GetBytes(1)); // GossipQuestsCount
            bytes.AddRange(BitConverter.GetBytes(4)); // OptionID
            bytes.Add(1); // OptionNPC
            bytes.Add(0); // OptionFlags
            bytes.AddRange(BitConverter.GetBytes(5u)); // OptionCost
            if (build >= ClientVersionBuild.V1_14_1_40962)
                bytes.AddRange(BitConverter.GetBytes(1u)); // Language
            AppendBitFields(bytes, (1u, 12), (1u, 12), (1u, 2), (1u, 1)); // text/confirm lengths, status, hasSpellId
            bytes.AddRange(BitConverter.GetBytes(1u)); // rewardsCount
            bytes.Add(0x80); // TreasureItem.Type
            bytes.AddRange(BitConverter.GetBytes(6)); // TreasureItem.ID
            bytes.AddRange(BitConverter.GetBytes(7)); // TreasureItem.Quantity
            bytes.Add((byte)'t'); // Text
            bytes.Add((byte)'c'); // Confirm
            bytes.AddRange(BitConverter.GetBytes(8)); // SpellID
            AppendGossipQuest(bytes);
            AssertParsed(build, bytes.ToArray(), 0x2A98, V1140NpcHandler.HandleNpcGossip);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        [TestCase(ClientVersionBuild.V1_14_1_40962)]
        [TestCase(ClientVersionBuild.V1_14_1_42032)]
        [TestCase(ClientVersionBuild.V1_14_2_42214)]
        [TestCase(ClientVersionBuild.V1_14_2_42597)]
        [TestCase(ClientVersionBuild.V1_14_3_43154)]
        [TestCase(ClientVersionBuild.V1_14_3_49821)]
        public void TestGossipQuestUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GossipGUID PackedGuid128
            AppendGossipQuest(bytes);
            AssertParsed(build, bytes.ToArray(), 0x2A99, V1140NpcHandler.HandleGossipQuestUpdate);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        [TestCase(ClientVersionBuild.V1_14_1_40962)]
        [TestCase(ClientVersionBuild.V1_14_1_42032)]
        [TestCase(ClientVersionBuild.V1_14_2_42214)]
        [TestCase(ClientVersionBuild.V1_14_2_42597)]
        [TestCase(ClientVersionBuild.V1_14_3_43154)]
        [TestCase(ClientVersionBuild.V1_14_3_49821)]
        public void TestQuestCompletionNPCResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(BitConverter.GetBytes(2)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(1u)); // NpcCount
            bytes.AddRange(BitConverter.GetBytes(3u)); // Npc
            AssertParsed(build, bytes.ToArray(), 0x2A81, V1140QuestHandler.HandleQuestCompletionNPCResponse);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        [TestCase(ClientVersionBuild.V1_14_1_40962)]
        [TestCase(ClientVersionBuild.V1_14_1_42032)]
        [TestCase(ClientVersionBuild.V1_14_2_42214)]
        [TestCase(ClientVersionBuild.V1_14_2_42597)]
        [TestCase(ClientVersionBuild.V1_14_3_43154)]
        [TestCase(ClientVersionBuild.V1_14_3_49821)]
        public void TestQuestUpdateAddCredit(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // VictimGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(2)); // ObjectID
            bytes.AddRange(BitConverter.GetBytes((ushort)3)); // Count
            bytes.AddRange(BitConverter.GetBytes((ushort)4)); // Required
            bytes.Add(5); // ObjectiveType
            AssertParsed(build, bytes.ToArray(), 0x2A8C, V1140QuestHandler.HandleQuestUpdateAddCredit);
        }
    }
}
