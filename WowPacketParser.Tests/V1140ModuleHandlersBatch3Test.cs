using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1140GuildHandler = WowPacketParserModule.V1_14_0_40618.Parsers.GuildHandler;
using V1140GuildLeaderHandler = WowPacketParserModule.V1_14_0_40618.Parsers.GuildHandlerLeader;
using V1140GuildNotesHandler = WowPacketParserModule.V1_14_0_40618.Parsers.GuildHandlerNotes;
using V1140GuildRewardHandler = WowPacketParserModule.V1_14_0_40618.Parsers.GuildRewardHandler;
using V1140QuestHandler = WowPacketParserModule.V1_14_0_40618.Parsers.QuestHandler;
using V1140SpellCooldownHandler = WowPacketParserModule.V1_14_0_40618.Parsers.SpellCooldownHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1140ModuleHandlersBatch3Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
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
        public void TestGuildCriteriaUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // ProgressCount
            bytes.AddRange(BitConverter.GetBytes(1)); // CriteriaID
            bytes.AddRange(new byte[24]); // DateCreated, DateStarted, DateUpdated
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Quantity
            bytes.AddRange(new byte[2]); // PlayerGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // Flags
            AssertParsed(build, bytes.ToArray(), 0x29C3, V1140GuildHandler.HandleGuildCriteriaUpdate);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestGuildEventNewLeader(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Unk bit + 6-bit + 6-bit lengths
            bytes.AddRange(new byte[2]); // Guid1 PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0u)); // Unk1
            bytes.AddRange(new byte[2]); // Guid2 PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0u)); // Unk2
            AssertParsed(build, bytes.ToArray(), 0x29EC, V1140GuildLeaderHandler.HandleGuildEventNewLeader);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestGuildMemberUpdateNote(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.Add(2); // Note length
            bytes.Add(0); // IsPublic
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x29C9, V1140GuildNotesHandler.HandleGuildMemberUpdateNote);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestGuildRewardList(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0L)); // Version Time64
            bytes.AddRange(BitConverter.GetBytes(1u)); // RewardItemsCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // ItemID
            bytes.AddRange(BitConverter.GetBytes(2u)); // Unk4
            bytes.AddRange(BitConverter.GetBytes(0)); // AchievementsRequiredCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // RaceMask
            bytes.AddRange(BitConverter.GetBytes(0)); // MinGuildLevel
            bytes.AddRange(BitConverter.GetBytes(0)); // MinGuildRep
            bytes.AddRange(BitConverter.GetBytes(0L)); // Cost
            AssertParsed(build, bytes.ToArray(), 0x29C0, V1140GuildRewardHandler.HandleGuildRewardsList);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestQuestPushResult(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // SenderGUID PackedGuid128
            bytes.Add(0); // Result
            bytes.Add(0x01); // 9-bit title length high bits for value 2
            bytes.Add(0x00); // 9-bit title length low bit
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2A90, V1140QuestHandler.HandleQuestPushResult);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestSpellCategoryCooldown(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[12]); // Category, Unk1, Unk2
            bytes.Add(0); // Unk3 bit
            AssertParsed(build, bytes.ToArray(), 0x2C17, V1140SpellCooldownHandler.HandleSpellCategoryCooldown);
        }
    }
}
