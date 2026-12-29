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
    public class V550GuildNewsValidationTest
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

        private static byte[] BuildGuildNews(int typeSize)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // NewsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // Id
            bytes.AddRange(BitConverter.GetBytes(0)); // CompletedDate
            bytes.AddRange(new byte[typeSize]); // Type (Int32 or Byte)
            bytes.AddRange(BitConverter.GetBytes(0)); // Flags
            bytes.AddRange(new byte[8]); // Data[2]
            bytes.AddRange(new byte[2]); // MemberGuid
            bytes.AddRange(BitConverter.GetBytes(0)); // MemberListCount
            bytes.Add(0); // HasItem bit
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735, 4)]
        [TestCase(ClientVersionBuild.V1_15_7_62797, 4)]
        [TestCase(ClientVersionBuild.V1_15_7_63696, 4)]
        [TestCase(ClientVersionBuild.V1_15_8_63829, 1)]
        [TestCase(ClientVersionBuild.V1_15_8_66564, 1)]
        [TestCase(ClientVersionBuild.V1_15_9_69722, 1)]
        [TestCase(ClientVersionBuild.V2_5_5_65417, 1)]
        [TestCase(ClientVersionBuild.V2_5_5_68101, 1)]
        [TestCase(ClientVersionBuild.V2_5_6_68502, 1)]
        [TestCase(ClientVersionBuild.V2_5_6_70006, 1)]
        [TestCase(ClientVersionBuild.V5_5_4_70032, 1)]
        public void TestGuildNewsTypeWidth(ClientVersionBuild build, int typeSize)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildGuildNews(typeSize);
            var packet = NewPacket(bytes, 0x520009);

            V550GuildHandler.HandleGuildNews(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
