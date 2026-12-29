using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550BattlegroundHandler = WowPacketParserModule.V5_5_0_61735.Parsers.BattlegroundHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class ArenaTeamQueryResponseTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet NewPacket(byte[] bytes)
        {
            return new Packet(bytes, 0, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static byte[] U32(uint value) => BitConverter.GetBytes(value);

        private static byte[] BuildArenaTeamQueryResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(U32(1001)); // outer TeamID
            bytes.Add(0x80); // Allow bit
            for (var i = 0; i < 7; ++i)
                bytes.AddRange(U32((uint)(0x2000 + i))); // TeamID..EmblemBorderColor
            bytes.Add(0); // zero 7-bit Name length (padded to byte boundary)
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_7_62797)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V5_5_0_62959)]
        [TestCase(ClientVersionBuild.V5_5_1_63311)]
        [TestCase(ClientVersionBuild.V5_5_1_63698)]
        [TestCase(ClientVersionBuild.V5_5_2_64068)]
        [TestCase(ClientVersionBuild.V5_5_2_64481)]
        [TestCase(ClientVersionBuild.V5_5_3_64802)]
        [TestCase(ClientVersionBuild.V5_5_3_67509)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestArenaTeamQueryResponseV550Module(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildArenaTeamQueryResponse();
            var packet = NewPacket(bytes);

            V550BattlegroundHandler.HandleQueryArenaTeamResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
