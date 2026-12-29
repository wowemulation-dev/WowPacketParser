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
    public class V550RealmGuildMasterInfoResponseTest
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

        private static byte[] BuildRealmGuildMasterResponse(uint outerCount, uint innerCount)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // UnkUInt32
            bytes.AddRange(BitConverter.GetBytes(outerCount)); // Count
            for (var i = 0; i < outerCount; ++i)
            {
                bytes.AddRange(new byte[2]); // empty PackedGuid128 UnkGuid
                bytes.AddRange(BitConverter.GetBytes(innerCount)); // InnerCount
                bytes.Add(0); // outer 7-bit UnkStringLength
                for (var j = 0; j < innerCount; ++j)
                {
                    bytes.AddRange(new byte[2]); // empty PackedGuid128 UnkInnerGuid
                    bytes.Add(0); // inner 6-bit UnkInnerStringLength
                }
            }
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735, 0u, 0u)]
        [TestCase(ClientVersionBuild.V5_5_0_61735, 1u, 0u)]
        [TestCase(ClientVersionBuild.V5_5_0_61735, 1u, 1u)]
        [TestCase(ClientVersionBuild.V1_15_9_69722, 1u, 1u)]
        [TestCase(ClientVersionBuild.V2_5_5_65417, 1u, 1u)]
        [TestCase(ClientVersionBuild.V2_5_5_68101, 1u, 1u)]
        [TestCase(ClientVersionBuild.V2_5_6_68502, 1u, 1u)]
        [TestCase(ClientVersionBuild.V2_5_6_70006, 1u, 1u)]
        [TestCase(ClientVersionBuild.V5_5_4_70032, 1u, 1u)]
        public void TestRealmGuildMasterResponse(ClientVersionBuild build, uint outerCount, uint innerCount)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildRealmGuildMasterResponse(outerCount, innerCount);
            var packet = NewPacket(bytes, 0x52002E);

            V550GuildHandler.HandleRealmGuildMasterInfoResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
