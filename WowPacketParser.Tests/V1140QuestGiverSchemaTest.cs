using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1140QuestHandler = WowPacketParserModule.V1_14_0_40618.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1140QuestGiverSchemaTest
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
            bytes.Add(0x00); // no item bonus
            bytes.Add(0x00); // zero modification bits
            AssertParsed(build, bytes.ToArray(), 0x2A83, V1140QuestHandler.HandleQuestGiverQuestComplete);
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
        public void TestIsQuestCompleteResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.Add(0x80); // IsComplete
            AssertParsed(build, bytes.ToArray(), 0x2A84, V1140QuestHandler.HandleIsQuestCompleteResponse);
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
        public void TestQuestGiverInvalidQuest(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // Reason
            bytes.AddRange(BitConverter.GetBytes(1)); // ContributionRewardID
            bytes.Add(0x80); // SendErrorMessage = true, remaining 7 title bits = 0
            bytes.Add(0x80); // low 2 title bits = 2
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2A85, V1140QuestHandler.HandleQuestGiverInvalidQuest);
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
        public void TestQuestConfirmAccept(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(new byte[2]); // InitiatedBy PackedGuid128
            bytes.Add(0x00); // upper 8 title bits = 0
            bytes.Add(0x80); // low 2 title bits = 2
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2A8F, V1140QuestHandler.HandleQuestConfirmAccept);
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
        public void TestQuestGiverStatus(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0x100u)); // Status
            AssertParsed(build, bytes.ToArray(), 0x2A9B, V1140QuestHandler.HandleQuestgiverStatus);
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
        public void TestQuestGiverStatusMultiple(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0x100u)); // Status
            AssertParsed(build, bytes.ToArray(), 0x2A91, V1140QuestHandler.HandleQuestgiverStatusMultiple);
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
        public void TestQuestGiverQuestListMessage(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1u)); // GreetEmoteDelay
            bytes.AddRange(BitConverter.GetBytes(2u)); // GreetEmoteType
            bytes.AddRange(BitConverter.GetBytes(1u)); // GossipQuestsCount
            AppendBitFields(bytes, (1u, 11)); // greeting length = 1
            bytes.AddRange(BitConverter.GetBytes(3)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(4)); // ContentTuningID
            bytes.AddRange(BitConverter.GetBytes(5)); // QuestType
            bytes.AddRange(BitConverter.GetBytes(6)); // QuestLevel
            bytes.AddRange(BitConverter.GetBytes(7)); // QuestMaxScalingLevel
            bytes.AddRange(BitConverter.GetBytes(8)); // QuestFlags[0]
            bytes.AddRange(BitConverter.GetBytes(9)); // QuestFlags[1]
            AppendBitFields(bytes, (1u, 1), (1u, 9)); // Repeatable, 9-bit title length
            bytes.Add((byte)'q'); // QuestTitle
            bytes.Add((byte)'g'); // Greeting
            AssertParsed(build, bytes.ToArray(), 0x2A9A, V1140QuestHandler.HandleQuestgiverQuestList);
        }
    }
}
