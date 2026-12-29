using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1140GmHandler = WowPacketParserModule.V1_14_0_40618.Parsers.GmPlayerInfoHandler;
using V1140GuildEventsHandler = WowPacketParserModule.V1_14_0_40618.Parsers.GuildHandlerEvents;
using V1140GuildRosterHandler = WowPacketParserModule.V1_14_0_40618.Parsers.GuildRosterHandler;
using V1140MiscHandler = WowPacketParserModule.V1_14_0_40618.Parsers.MiscellaneousHandler;
using V1140TutorialHandler = WowPacketParserModule.V1_14_0_40618.Parsers.TutorialHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1140ModuleHandlersBatch2Test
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
        public void TestGmPlayerInfo(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.AddRange(new byte[12 * 4]); // 12 UInt32 fields
            bytes.AddRange(new byte[5]); // 6+7+11+11 length bits
            AssertParsed(build, bytes.ToArray(), 0x3006, V1140GmHandler.HandleGmPlayerInfo);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestGuildMoved(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.Add(2); // Name Length
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x29DA, V1140GuildEventsHandler.HandleGuildMoved);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestGuildRosterUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // MemberCount
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.AddRange(new byte[20]); // five UInt32 fields
            bytes.AddRange(new byte[24]); // 2 x three UInt32 fields
            bytes.AddRange(new byte[4]); // Unk9 UInt32
            bytes.AddRange(new byte[4]); // Unk10..Unk13 bytes
            bytes.AddRange(new byte[3]); // 6+8+8 length bits + two flag bits
            AssertParsed(build, bytes.ToArray(), 0x29BC, V1140GuildRosterHandler.HandleGuildRosterUpdate);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestPlayerTutorialHighlightSpell(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // SpellID
            bytes.Add(0x04); // 7-bit name length of 2
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x300E, V1140TutorialHandler.HandlePlayerTutorialHighlightSpell);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestWorldServerInfo(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // DifficultyID
            bytes.Add(0); // IsTournamentRealm
            bytes.Add(0xF0); // XRealmPvpAlert + three restricted fields present
            bytes.AddRange(BitConverter.GetBytes(10u)); // RestrictedAccountMaxLevel
            bytes.AddRange(BitConverter.GetBytes(20UL)); // RestrictedAccountMaxMoney
            bytes.AddRange(BitConverter.GetBytes(30u)); // InstanceGroupSize
            AssertParsed(build, bytes.ToArray(), 0x25AC, V1140MiscHandler.HandleWorldServerInfo);
        }
    }
}
