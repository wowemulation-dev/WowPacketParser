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
    public class V550GuildRanksTabCountTest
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

        private static byte[] BuildGuildRanksResponse(int tabCount)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.Add(0); // RankID
            bytes.AddRange(BitConverter.GetBytes(0)); // RankOrder
            bytes.AddRange(BitConverter.GetBytes(0)); // Flags
            bytes.AddRange(BitConverter.GetBytes(0)); // WithdrawGoldLimit
            for (var j = 0; j < tabCount; ++j)
            {
                bytes.AddRange(BitConverter.GetBytes(0)); // TabFlags
                bytes.AddRange(BitConverter.GetBytes(0)); // TabWithdrawItemLimit
            }
            bytes.Add(0); // 7-bit RankName length
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_7_62797, 6)]
        [TestCase(ClientVersionBuild.V1_15_7_63696, 6)]
        [TestCase(ClientVersionBuild.V1_15_8_63829, 6)]
        [TestCase(ClientVersionBuild.V1_15_8_66564, 6)]
        [TestCase(ClientVersionBuild.V1_15_9_69722, 6)]
        [TestCase(ClientVersionBuild.V2_5_5_65417, 6)]
        [TestCase(ClientVersionBuild.V2_5_5_68101, 6)]
        [TestCase(ClientVersionBuild.V2_5_6_68502, 6)]
        [TestCase(ClientVersionBuild.V2_5_6_70006, 6)]
        [TestCase(ClientVersionBuild.V5_5_0_61735, 8)]
        [TestCase(ClientVersionBuild.V5_5_4_70032, 8)]
        public void TestGuildRanksTabCount(ClientVersionBuild build, int tabCount)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildGuildRanksResponse(tabCount);
            var packet = NewPacket(bytes, 0x520010);

            V550GuildHandler.HandleGuildRanks(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
