using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550LootHandler = WowPacketParserModule.V5_5_0_61735.Parsers.LootHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159256554LootSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<ClientVersionBuild> Builds()
        {
            yield return ClientVersionBuild.V1_15_9_69722;
            yield return ClientVersionBuild.V2_5_6_68502;
            yield return ClientVersionBuild.V2_5_6_70006;
            yield return ClientVersionBuild.V5_5_4_70032;
        }

        private static bool HasRegisteredParser(string methodName, Opcode opcode)
        {
            var method = typeof(V550LootHandler).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        private static void AssertParsed(ClientVersionBuild build, int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestLootRemoved(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser("HandleLootRemoved", Opcode.SMSG_LOOT_REMOVED), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Owner
            bytes.AddRange(new byte[2]); // LootObj
            bytes.Add(1); // LootListId
            AssertParsed(build, 0x4600C0, bytes.ToArray(), V550LootHandler.HandleLootRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestLootMoneyNotify(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser("HandleLootMoneyNotify", Opcode.SMSG_LOOT_MONEY_NOTIFY), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(100UL)); // Money
            bytes.AddRange(BitConverter.GetBytes(10UL)); // Mod
            bytes.Add(0x80); // SoleLooter bit
            AssertParsed(build, 0x4600C7, bytes.ToArray(), V550LootHandler.HandleLootMoneyNotify);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestLootRollsComplete(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser("HandleLootRollsComplete", Opcode.SMSG_LOOT_ROLLS_COMPLETE), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // LootObj
            bytes.Add(1); // LootListID
            bytes.AddRange(BitConverter.GetBytes(7)); // DungeonEncounterID
            AssertParsed(build, 0x4600CB, bytes.ToArray(), V550LootHandler.HandleLootRollsComplete);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestMasterLootCandidateList(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser("HandleMasterLootCandidateList", Opcode.SMSG_MASTER_LOOT_CANDIDATE_LIST), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // LootObj
            bytes.AddRange(BitConverter.GetBytes(2u)); // CandidateCount
            bytes.AddRange(new byte[2]); // Player 1
            bytes.AddRange(new byte[2]); // Player 2
            AssertParsed(build, 0x4600CA, bytes.ToArray(), V550LootHandler.HandleMasterLootCandidateList);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestLootReleaseAll(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser("HandleLootZero", Opcode.SMSG_LOOT_RELEASE_ALL), Is.True);
            AssertParsed(build, 0x4600C5, Array.Empty<byte>(), V550LootHandler.HandleLootZero);
        }
    }
}
