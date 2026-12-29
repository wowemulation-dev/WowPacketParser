using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V251NpcHandler = WowPacketParserModule.V2_5_1_38707.Parsers.NpcHandler;
using V251QuestHandler = WowPacketParserModule.V2_5_1_38707.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V251QuestGossipSchemaTest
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
            AppendBitFields(bytes, (1u, 1), (1u, 9));
            bytes.Add((byte)'q');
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

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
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
            if (build >= ClientVersionBuild.V2_5_3_41812)
                bytes.AddRange(BitConverter.GetBytes(1u)); // Language
            AppendBitFields(bytes, (1u, 12), (1u, 12), (1u, 2), (1u, 1));
            bytes.AddRange(BitConverter.GetBytes(1u)); // rewardsCount
            bytes.Add(0x80); // TreasureItem.Type
            bytes.AddRange(BitConverter.GetBytes(6)); // TreasureItem.ID
            bytes.AddRange(BitConverter.GetBytes(7)); // TreasureItem.Quantity
            bytes.Add((byte)'t'); // Text
            bytes.Add((byte)'c'); // Confirm
            bytes.AddRange(BitConverter.GetBytes(8)); // SpellID
            AppendGossipQuest(bytes);
            AssertParsed(build, bytes.ToArray(), 0x2A98, V251NpcHandler.HandleNpcGossip);
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestGossipQuestUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]);
            AppendGossipQuest(bytes);
            AssertParsed(build, bytes.ToArray(), 0x2A99, V251NpcHandler.HandleGossipQuestUpdate);
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestQuestGiverQuestComplete(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1));
            bytes.AddRange(BitConverter.GetBytes(2));
            bytes.AddRange(BitConverter.GetBytes(3L));
            bytes.AddRange(BitConverter.GetBytes(4));
            bytes.AddRange(BitConverter.GetBytes(5));
            bytes.Add(0xF0);
            bytes.AddRange(BitConverter.GetBytes(6));
            bytes.AddRange(BitConverter.GetBytes(7u));
            bytes.AddRange(BitConverter.GetBytes(8u));
            bytes.Add(0x00);
            bytes.Add(0x00);
            AssertParsed(build, bytes.ToArray(), 0x2A83, V251QuestHandler.HandleQuestGiverQuestComplete);
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestIsQuestCompleteResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1));
            bytes.Add(0x80);
            AssertParsed(build, bytes.ToArray(), 0x2A84, V251QuestHandler.HandleIsQuestCompleteResponse);
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestQuestGiverInvalidQuest(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u));
            bytes.AddRange(BitConverter.GetBytes(1));
            bytes.Add(0x80);
            bytes.Add(0x80);
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2A85, V251QuestHandler.HandleQuestGiverInvalidQuest);
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestQuestConfirmAccept(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1));
            bytes.AddRange(new byte[2]);
            bytes.Add(0x00);
            bytes.Add(0x80);
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2A8F, V251QuestHandler.HandleQuestConfirmAccept);
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestQuestGiverStatus(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]);
            bytes.AddRange(BitConverter.GetBytes(0x100u));
            AssertParsed(build, bytes.ToArray(), 0x2A9B, V251QuestHandler.HandleQuestgiverStatus);
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestQuestGiverStatusMultiple(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u));
            bytes.AddRange(new byte[2]);
            bytes.AddRange(BitConverter.GetBytes(0x100u));
            AssertParsed(build, bytes.ToArray(), 0x2A91, V251QuestHandler.HandleQuestgiverStatusMultiple);
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestQuestGiverQuestListMessage(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]);
            bytes.AddRange(BitConverter.GetBytes(1u));
            bytes.AddRange(BitConverter.GetBytes(2u));
            bytes.AddRange(BitConverter.GetBytes(1u));
            AppendBitFields(bytes, (1u, 11));
            AppendGossipQuest(bytes);
            bytes.Add((byte)'g');
            AssertParsed(build, bytes.ToArray(), 0x2A9A, V251QuestHandler.HandleQuestgiverQuestList);
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestQuestCompletionNPCResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u));
            bytes.AddRange(BitConverter.GetBytes(2));
            bytes.AddRange(BitConverter.GetBytes(1u));
            bytes.AddRange(BitConverter.GetBytes(3u));
            AssertParsed(build, bytes.ToArray(), 0x2A81, V251QuestHandler.HandleQuestCompletionNPCResponse);
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestQuestUpdateAddCredit(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]);
            bytes.AddRange(BitConverter.GetBytes(1));
            bytes.AddRange(BitConverter.GetBytes(2));
            bytes.AddRange(BitConverter.GetBytes((ushort)3));
            bytes.AddRange(BitConverter.GetBytes((ushort)4));
            bytes.Add(5);
            AssertParsed(build, bytes.ToArray(), 0x2A8C, V251QuestHandler.HandleQuestUpdateAddCredit);
        }
    }
}
