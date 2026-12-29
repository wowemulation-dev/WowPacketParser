using NUnit.Framework;
using System;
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
    public class V554QuestSimplePacketsSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static void AssertParsed(int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static void AssertRegistered(string methodName, params Opcode[] opcodes)
        {
            var method = typeof(V550QuestHandler).GetMethod(methodName,
                BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            var registered = method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Select(attr => attr.Opcode)
                .ToArray();
            foreach (var opcode in opcodes)
                Assert.That(registered, Does.Contain(opcode));
        }

        [Test]
        public void TestZeroLengthQuestPacketRegistrations()
        {
            AssertRegistered("HandleQuestZeroLengthPackets",
                Opcode.SMSG_DAILY_QUESTS_RESET,
                Opcode.SMSG_QUEST_LOG_FULL,
                Opcode.SMSG_RESET_QUEST_POI);
            AssertParsed(0x640000, Array.Empty<byte>(), V550QuestHandler.HandleQuestZeroLengthPackets);
            AssertParsed(0x640007, Array.Empty<byte>(), V550QuestHandler.HandleQuestZeroLengthPackets);
            AssertParsed(0x640020, Array.Empty<byte>(), V550QuestHandler.HandleQuestZeroLengthPackets);
        }

        [Test]
        public void TestQuestGiverQuestFailed()
        {
            AssertRegistered("HandleQuestFailed", Opcode.SMSG_QUEST_GIVER_QUEST_FAILED);
            AssertParsed(0x640006, BitConverter.GetBytes(42) .Concat(BitConverter.GetBytes(7u)).ToArray(),
                V550QuestHandler.HandleQuestFailed);
        }

        [Test]
        public void TestQuestNonLogUpdateComplete()
        {
            AssertRegistered("HandleQuestNonLogUpdateComplete", Opcode.SMSG_QUEST_NON_LOG_UPDATE_COMPLETE);
            AssertParsed(0x640008, BitConverter.GetBytes(42), V550QuestHandler.HandleQuestNonLogUpdateComplete);
        }

        [Test]
        public void TestQuestUpdateFailed()
        {
            AssertRegistered("HandleQuestUpdateFailed", Opcode.SMSG_QUEST_UPDATE_FAILED);
            AssertParsed(0x64000A, BitConverter.GetBytes(42), V550QuestHandler.HandleQuestUpdateFailed);
        }

        [Test]
        public void TestQuestUpdateFailedTimer()
        {
            AssertRegistered("HandleQuestUpdateFailedTimer", Opcode.SMSG_QUEST_UPDATE_FAILED_TIMER);
            AssertParsed(0x64000B, BitConverter.GetBytes(42), V550QuestHandler.HandleQuestUpdateFailedTimer);
        }

        [Test]
        public void TestQuestUpdateAddPvPCredit()
        {
            AssertRegistered("HandleQuestUpdateAddPvPCredit", Opcode.SMSG_QUEST_UPDATE_ADD_PVP_CREDIT);
            var bytes = BitConverter.GetBytes(42).Concat(BitConverter.GetBytes((ushort)3)).ToArray();
            AssertParsed(0x64000E, bytes, V550QuestHandler.HandleQuestUpdateAddPvPCredit);
        }

        [Test]
        public void TestQuestForceRemoved()
        {
            AssertRegistered("HandleQuestForceRemoved", Opcode.SMSG_QUEST_FORCE_REMOVED);
            AssertParsed(0x64001C, BitConverter.GetBytes(42), V550QuestHandler.HandleQuestForceRemoved);
        }

        [Test]
        public void TestDisplayQuestPopup()
        {
            AssertRegistered("HandleDisplayQuestPopup", Opcode.SMSG_DISPLAY_QUEST_POPUP);
            AssertParsed(0x64001E, BitConverter.GetBytes(42), V550QuestHandler.HandleDisplayQuestPopup);
        }
    }
}
