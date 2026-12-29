using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550GuildHandler = WowPacketParserModule.V5_5_0_61735.Parsers.GuildHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550GuildChannelValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet NewPacket(byte[] bytes, int opcode)
        {
            return new Packet(bytes, opcode, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static void AssertParsed(byte[] bytes, int opcode, Action<Packet> handler)
        {
            var packet = NewPacket(bytes, opcode);
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildSendRankChange(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]);
            bytes.AddRange(new byte[2]);
            bytes.AddRange(BitConverter.GetBytes(3));
            bytes.Add(0x80);
            AssertParsed(bytes.ToArray(), 0x520001, V550GuildHandler.HandleGuildRanksUpdate);
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildCommandResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            AssertParsed(new byte[] { 0, 0, 0 }, 0x520002, V550GuildHandler.HandleGuildCommandResult);
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildMemberUpdateNote(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            AssertParsed(new byte[] { 0, 0, 0, 0x80 }, 0x520011, V550GuildHandler.HandleGuildMemberUpdateNotes);
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildNameChanged(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            AssertParsed(new byte[] { 0, 0, 0 }, 0x520023, V550GuildHandler.HandleGuildNameChanged);
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildBankRemainingWithdrawMoney(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            AssertParsed(BitConverter.GetBytes(0UL), 0x520028, V550GuildHandler.HandleGuildBankMoneyWithdrawMoney);
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildBankTextQueryResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0));
            bytes.AddRange(new byte[2]); // 14-bit length
            AssertParsed(bytes.ToArray(), 0x52002B, V550GuildHandler.HandleGuildBankTextQueryResult);
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildEventMotd(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            AssertParsed(new byte[2], 0x520036, V550GuildHandler.HandleGuildEventMotd);
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildEventBankMoneyChanged(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            AssertParsed(BitConverter.GetBytes(0UL), 0x52003F, V550GuildHandler.HandleGuildEventBankMoneyChanged);
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestPlayerSaveGuildEmblem(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            AssertParsed(BitConverter.GetBytes(0), 0x520041, V550GuildHandler.HandlePlayerSaveGuildEmblem);
        }
    }
}
