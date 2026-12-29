using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550QuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V554QuestDetailsOfferRewardSchemaTest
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
            bytes.AddRange(new byte[32]); // 4 reward items: ID + Quantity
            bytes.AddRange(new byte[48]); // 4 rewards: CurrencyID + CurrencyQty + BonusQty
            bytes.AddRange(new byte[16]); // ChoiceItemCount, ItemCount, RewardMoney, XP
            bytes.AddRange(new byte[24]); // ArtifactXP (UInt64) + 4 Int32 fields
            bytes.AddRange(new byte[80]); // 5 factions x 4 Int32
            bytes.AddRange(new byte[12]); // 3 SpawnTracking displays? SpellCompletionDisplayID
            bytes.AddRange(new byte[12]); // SpellCompletionID, SkillLineID, NumSkillUps
            bytes.AddRange(new byte[4]); // treasurePickerCount = 0
            for (var i = 0; i < 6; ++i)
            {
                bytes.Add(0x00); // LootItemType bits
                bytes.AddRange(new byte[12]); // ItemID, Seed, RandomPropertiesID

                bytes.Add(0x00); // no item bonuses
                bytes.Add(0x00); // modification count = 0 (7-bit)
                bytes.AddRange(new byte[4]); // Quantity
            }
            bytes.Add(0x00); // IsBoostSpell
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

        [Test]
        public void TestQuestDetailsOfferRewardRegistration()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), "HandleQuestGiverQuestDetails",
                Opcode.SMSG_QUEST_GIVER_QUEST_DETAILS), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), "QuestGiverOfferReward",
                Opcode.SMSG_QUEST_GIVER_OFFER_REWARD_MESSAGE), Is.True);
        }

        [Test]
        public void TestQuestGiverQuestDetails()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(new byte[2]); // InformUnit PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(new byte[20]); // QuestPackageID + 4 portrait fields
            bytes.AddRange(new byte[16]); // 4 quest flags
            bytes.AddRange(BitConverter.GetBytes(0)); // SuggestedPartyMembers
            bytes.AddRange(BitConverter.GetBytes(0u)); // LearnSpellsCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // DescEmotesCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectivesCount
            bytes.AddRange(new byte[16]); // QuestStartItemID, QuestInfoID, QuestSessionBonus, QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalDescriptionTextCount
            AppendBitFields(bytes, (0u, 9), (0u, 12), (0u, 12), (0u, 10), (0u, 8), (0u, 10), (0u, 8),
                (0u, 1), (0u, 1), (0u, 1), (0u, 1), (0u, 1), (0u, 1));
            AppendQuestRewards(bytes);
            AssertParsed(ClientVersionBuild.V5_5_4_70032, bytes.ToArray(), 0x640012,
                V550QuestHandler.HandleQuestGiverQuestDetails);
        }

        [Test]
        public void TestQuestGiverOfferReward()
        {
            var bytes = new List<byte>();
            AppendQuestRewards(bytes);
            bytes.AddRange(BitConverter.GetBytes(0u)); // EmotesCount
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            bytes.AddRange(new byte[16]); // 4 quest flags
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(0)); // SuggestedPartyMembers
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestInfoID
            bytes.Add(0x00); // AutoLaunched / Unused / ResetByScheduler bits
            bytes.AddRange(new byte[24]); // 6 Int32 top-level fields
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalRewardTextCount
            AppendBitFields(bytes, (0u, 9), (0u, 12), (0u, 10), (0u, 8), (0u, 10), (0u, 8));
            AssertParsed(ClientVersionBuild.V5_5_4_70032, bytes.ToArray(), 0x640014,
                V550QuestHandler.QuestGiverOfferReward);
        }
    }
}
