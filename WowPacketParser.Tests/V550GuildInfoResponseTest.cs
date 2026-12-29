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
    public class V550GuildInfoResponseTest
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

        private static byte[] BuildGuildInfoResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // empty PackedGuid128 Guild Guid
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(new byte[2]); // empty PackedGuid128 GuildGUID
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.AddRange(BitConverter.GetBytes(1u)); // RankCount
            bytes.AddRange(new byte[20]); // five emblem fields
            bytes.Add(0); // 7-bit Guild Name length
            bytes.AddRange(BitConverter.GetBytes(1u)); // RankID
            bytes.AddRange(BitConverter.GetBytes(1u)); // RankOrder
            bytes.Add(0); // 7-bit Rank Name length
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V5_5_0_62959)]
        [TestCase(ClientVersionBuild.V5_5_1_63311)]
        [TestCase(ClientVersionBuild.V5_5_1_63698)]
        [TestCase(ClientVersionBuild.V5_5_2_64068)]
        [TestCase(ClientVersionBuild.V5_5_2_64481)]
        [TestCase(ClientVersionBuild.V5_5_3_64802)]
        [TestCase(ClientVersionBuild.V5_5_3_67509)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildInfoResponseV550Module(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildGuildInfoResponse();
            var packet = NewPacket(bytes, 0x48002D);

            V550GuildHandler.HandleGuildQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
