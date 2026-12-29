using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V440BattlePetHandler = WowPacketParserModule.V4_4_0_54481.Parsers.BattlePetHandler;
using V440BattlegroundHandler = WowPacketParserModule.V4_4_0_54481.Parsers.BattlegroundHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class EarlyQuerySchemaResponseTest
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

        private static byte[] BuildBattlePetNameResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // empty PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(123)); // CreatureID
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Timestamp
            bytes.Add(0x80); // Allow bit + name length high bits
            bytes.AddRange(new byte[5]); // remaining name length, HasDeclined, five 7-bit lengths
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_3_55515)]
        [TestCase(ClientVersionBuild.V1_15_3_56626)]
        [TestCase(ClientVersionBuild.V4_4_0_54481)]
        [TestCase(ClientVersionBuild.V4_4_0_57244)]
        [TestCase(ClientVersionBuild.V4_4_1_57294)]
        [TestCase(ClientVersionBuild.V4_4_1_59069)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60192)]
        public void TestBattlePetNameResponseEarlyClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildBattlePetNameResponse();
            var packet = NewPacket(bytes, 0x291A);

            V440BattlePetHandler.HandleBattlePetQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildArenaTeamResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1001u)); // outer TeamID
            bytes.Add(0x80); // Allow bit
            for (var i = 0; i < 7; ++i)
                bytes.AddRange(BitConverter.GetBytes((uint)(0x2000 + i))); // TeamID..EmblemBorderColor
            bytes.Add(0); // zero 7-bit Name length
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_3_55515)]
        [TestCase(ClientVersionBuild.V1_15_3_56626)]
        [TestCase(ClientVersionBuild.V4_4_0_54481)]
        [TestCase(ClientVersionBuild.V4_4_0_57244)]
        [TestCase(ClientVersionBuild.V4_4_1_57294)]
        [TestCase(ClientVersionBuild.V4_4_1_59069)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60192)]
        public void TestArenaTeamResponseEarlyClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildArenaTeamResponse();
            var packet = NewPacket(bytes, 0x2920);

            V440BattlegroundHandler.HandleQueryArenaTeamResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
