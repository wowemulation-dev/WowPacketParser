using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1132QuestHandler = WowPacketParserModule.V1_13_2_31446.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1132QuestSchemaValidationTest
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

        private static void AppendQuestRewards(List<byte> bytes)
        {
            bytes.AddRange(new byte[2 * 4]); // ChoiceItemCount, ItemCount
            bytes.AddRange(new byte[4 * 8]); // 4 x (ID, Quantity)
            bytes.AddRange(new byte[6 * 4]); // RewardMoney, XP, ArtifactXP, ArtifactCategoryID, Honor, Title
            bytes.AddRange(new byte[4]); // FactionFlags
            bytes.AddRange(new byte[5 * 4 * 4]); // 5 x (FactionID, FactionValue, FactionOverride, FactionCapIn)
            bytes.AddRange(new byte[4 * 4]); // 3 x SpellCompletionDisplayID, SpellCompletionID
            bytes.AddRange(new byte[4 * 2 * 4]); // 4 x (CurrencyID, CurrencyQty)
            bytes.AddRange(new byte[3 * 4]); // SkillLineID, NumSkillUps, TreasurePickerID
            for (var i = 0; i < 6; ++i)
            {
                bytes.AddRange(new byte[3 * 4]); // ItemInstance: ItemID, RandomPropertiesSeed, RandomPropertiesID
                bytes.Add(0x00); // no item bonuses or modifications
                bytes.AddRange(new byte[4]); // Quantity
            }
            bytes.Add(0x00); // IsBoostSpell bit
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

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestGiverQuestComplete(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestId
            bytes.AddRange(BitConverter.GetBytes(2)); // XpReward
            bytes.AddRange(BitConverter.GetBytes(3L)); // MoneyReward
            bytes.AddRange(BitConverter.GetBytes(4)); // SkillLineIDReward
            bytes.AddRange(BitConverter.GetBytes(5)); // NumSkillUpsReward
            bytes.Add(0xF0); // UseQuestReward, LaunchGossip, LaunchQuest, HideChatMessage
            bytes.AddRange(BitConverter.GetBytes(6)); // ItemReward.ItemID
            bytes.AddRange(BitConverter.GetBytes(7u)); // ItemReward.RandomPropertiesSeed
            bytes.AddRange(BitConverter.GetBytes(8u)); // ItemReward.RandomPropertiesID
            bytes.Add(0x00); // no item bonuses or modifications
            AssertParsed(build, bytes.ToArray(), 0x2A82, V1132QuestHandler.HandleQuestGiverQuestComplete);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestGiverInvalidQuest(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // Reason
            bytes.AddRange(BitConverter.GetBytes(1)); // ContributionRewardID
            bytes.Add(0x80); // SendErrorMessage = true, remaining 7 bits of 9-bit length = 0
            bytes.Add(0x80); // low 2 bits of 9-bit length = 2
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2A84, V1132QuestHandler.HandleQuestGiverInvalidQuest);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestConfirmAccept(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(new byte[2]); // InitiatedBy PackedGuid128
            bytes.Add(0x00); // upper 8 bits of 10-bit length = 0
            bytes.Add(0x80); // lower 2 bits of 10-bit length = 2
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2A8E, V1132QuestHandler.HandleQuestConfirmAccept);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestPushResult(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // SenderGUID PackedGuid128
            bytes.Add(3); // Result
            AssertParsed(build, bytes.ToArray(), 0x2A8F, V1132QuestHandler.HandleQuestPushResult);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestGiverStatus(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0x100u)); // Status
            AssertParsed(build, bytes.ToArray(), 0x2A9A, V1132QuestHandler.HandleQuestgiverStatus);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestGiverStatusMultiple(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0x100u)); // Status
            AssertParsed(build, bytes.ToArray(), 0x2A90, V1132QuestHandler.HandleQuestgiverStatusMultiple);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestGiverQuestListMessage(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1u)); // GreetEmoteDelay
            bytes.AddRange(BitConverter.GetBytes(2u)); // GreetEmoteType
            bytes.AddRange(BitConverter.GetBytes(1u)); // GossipQuestsCount
            bytes.Add(0x00); // upper 8 bits of 11-bit greeting length = 0
            bytes.Add(0x40); // lower 3 bits of 11-bit greeting length = 2
            bytes.AddRange(BitConverter.GetBytes(3u)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(4u)); // ContentTuningID
            bytes.AddRange(BitConverter.GetBytes(5u)); // QuestType
            bytes.AddRange(BitConverter.GetBytes(6u)); // QuestLevel
            bytes.AddRange(BitConverter.GetBytes(7u)); // QuestFlags[0]
            bytes.AddRange(BitConverter.GetBytes(8u)); // QuestFlags[1]
            bytes.Add(0x80); // Repeatable = true, remaining 7 bits of 9-bit title length = 0
            bytes.Add(0x80); // low 2 bits of 9-bit title length = 2
            bytes.AddRange(Encoding.ASCII.GetBytes("ab")); // QuestTitle
            bytes.AddRange(Encoding.ASCII.GetBytes("cd")); // Greeting
            AssertParsed(build, bytes.ToArray(), 0x2A99, V1132QuestHandler.HandleQuestgiverQuestList);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestGiverQuestDetails(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(new byte[2]); // InformUnit PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(2)); // QuestPackageID
            bytes.AddRange(BitConverter.GetBytes(3)); // PortraitGiver
            bytes.AddRange(BitConverter.GetBytes(4)); // PortraitGiverMount
            bytes.AddRange(BitConverter.GetBytes(5)); // PortraitTurnIn
            bytes.AddRange(BitConverter.GetBytes(6)); // QuestFlags[0]
            bytes.AddRange(BitConverter.GetBytes(7)); // QuestFlags[1]
            bytes.AddRange(BitConverter.GetBytes(8)); // SuggestedPartyMembers
            bytes.AddRange(BitConverter.GetBytes(0u)); // LearnSpellsCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // DescEmotesCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectivesCount
            bytes.AddRange(BitConverter.GetBytes(9)); // QuestStartItemID
            AppendBitFields(bytes, (1u, 9), (1u, 12), (1u, 12), (1u, 10), (1u, 8), (1u, 10), (1u, 8), (1u, 1), (1u, 1), (1u, 1));
            AppendQuestRewards(bytes);
            bytes.AddRange(Encoding.ASCII.GetBytes("abcdefg"));
            AssertParsed(build, bytes.ToArray(), 0x2A91, V1132QuestHandler.HandleQuestGiverQuestDetails);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestGiverOfferReward(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(2)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(3)); // QuestFlags[0]
            bytes.AddRange(BitConverter.GetBytes(4)); // QuestFlags[1]
            bytes.AddRange(BitConverter.GetBytes(5)); // SuggestedPartyMembers
            bytes.AddRange(BitConverter.GetBytes(0u)); // EmotesCount
            bytes.Add(0x80); // AutoLaunched
            AppendQuestRewards(bytes);
            bytes.AddRange(BitConverter.GetBytes(6)); // QuestPackageID
            bytes.AddRange(BitConverter.GetBytes(7)); // PortraitGiver
            bytes.AddRange(BitConverter.GetBytes(8)); // PortraitGiverMount
            bytes.AddRange(BitConverter.GetBytes(9)); // PortraitTurnIn
            AppendBitFields(bytes, (1u, 9), (1u, 12), (1u, 10), (1u, 8), (1u, 10), (1u, 8));
            bytes.AddRange(Encoding.ASCII.GetBytes("abcdef"));
            AssertParsed(build, bytes.ToArray(), 0x2A93, V1132QuestHandler.QuestGiverOfferReward);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestGiverRequestItems(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(2)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(3)); // EmoteDelay
            bytes.AddRange(BitConverter.GetBytes(4)); // EmoteType
            bytes.AddRange(BitConverter.GetBytes(5)); // QuestFlags[0]
            bytes.AddRange(BitConverter.GetBytes(6)); // QuestFlags[1]
            bytes.AddRange(BitConverter.GetBytes(7)); // SuggestedPartyMembers
            bytes.AddRange(BitConverter.GetBytes(8)); // MoneyToGet
            bytes.AddRange(BitConverter.GetBytes(1)); // CollectCount
            bytes.AddRange(BitConverter.GetBytes(1)); // CurrencyCount
            bytes.AddRange(BitConverter.GetBytes(0)); // StatusFlags
            bytes.AddRange(BitConverter.GetBytes(9)); // ObjectID
            bytes.AddRange(BitConverter.GetBytes(10)); // Amount
            bytes.AddRange(BitConverter.GetBytes(11u)); // Flags
            bytes.AddRange(BitConverter.GetBytes(12)); // CurrencyID
            bytes.AddRange(BitConverter.GetBytes(13)); // Currency Amount
            bytes.Add(0x80); // AutoLaunched
            AppendBitFields(bytes, (1u, 9), (1u, 12));
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2A92, V1132QuestHandler.HandleQuestGiverRequestItems);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestCompletionNPCResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(BitConverter.GetBytes(2)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(1u)); // NpcCount
            bytes.AddRange(BitConverter.GetBytes(3u)); // Npc
            AssertParsed(build, bytes.ToArray(), 0x2A81, V1132QuestHandler.HandleQuestCompletionNPCResponse);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQuestUpdateAddCredit(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // VictimGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(2)); // ObjectID
            bytes.AddRange(BitConverter.GetBytes((ushort)3)); // Count
            bytes.AddRange(BitConverter.GetBytes((ushort)4)); // Required
            bytes.Add(5); // ObjectiveType
            AssertParsed(build, bytes.ToArray(), 0x2A8B, V1132QuestHandler.HandleQuestUpdateAddCredit);
        }
    }
}
