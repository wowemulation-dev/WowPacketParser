using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V440GuildHandler = WowPacketParserModule.V4_4_0_54481.Parsers.GuildHandler;
using V550QueryHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class PetitionResponseHandlerTest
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

        private static byte[] I32(int value) => BitConverter.GetBytes(value);
        private static byte[] U16(ushort value) => BitConverter.GetBytes(value);

        private static byte[] BuildPetitionResponse(bool staticTypeByte, int titleBits, int choiceBits)
        {
            var bytes = new List<byte>();
            bytes.AddRange(I32(0x11111111)); // outer PetitionID
            bytes.Add(0x80); // Allow bit

            bytes.AddRange(I32(0x22222222)); // PetitionInfo.PetitionID
            bytes.AddRange(new byte[2]); // empty PackedGuid128 Petitioner
            for (var i = 0; i < 7; ++i)
                bytes.AddRange(I32(0x3000 + i)); // Min/Max/Dead/Issue/Guild/Classes/Races
            bytes.AddRange(U16(1)); // AllowedGender
            bytes.AddRange(I32(2)); // AllowedMinLevel
            bytes.AddRange(I32(80)); // AllowedMaxLevel
            bytes.AddRange(I32(10)); // NumChoices
            if (staticTypeByte)
                bytes.Add(0x7F); // StaticType byte
            else
                bytes.AddRange(I32(0x7F)); // StaticType int32
            bytes.AddRange(I32(0x40404040)); // Muid

            var bitCount = titleBits + 12 + 10 * choiceBits;
            bytes.AddRange(new byte[(bitCount + 7) / 8]); // zero lengths for title/body/choices
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_3_55515)]
        [TestCase(ClientVersionBuild.V1_15_3_56626)]
        [TestCase(ClientVersionBuild.V4_4_0_54481)]
        [TestCase(ClientVersionBuild.V4_4_0_57244)]
        public void TestPetitionResponseOldLengthLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildPetitionResponse(false, 7, 6);
            var packet = NewPacket(bytes);

            V440GuildHandler.HandleQueryPetitionResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_4_56738)]
        [TestCase(ClientVersionBuild.V1_15_4_57134)]
        [TestCase(ClientVersionBuild.V1_15_5_57638)]
        [TestCase(ClientVersionBuild.V1_15_5_58555)]
        [TestCase(ClientVersionBuild.V1_15_6_58797)]
        [TestCase(ClientVersionBuild.V1_15_6_59415)]
        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_61582)]
        [TestCase(ClientVersionBuild.V4_4_1_57294)]
        [TestCase(ClientVersionBuild.V4_4_1_59069)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestPetitionResponseNewLengthLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildPetitionResponse(false, 8, 7);
            var packet = NewPacket(bytes);

            V440GuildHandler.HandleQueryPetitionResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_7_62797)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V5_5_0_62959)]
        [TestCase(ClientVersionBuild.V5_5_1_63311)]
        [TestCase(ClientVersionBuild.V5_5_1_63698)]
        [TestCase(ClientVersionBuild.V5_5_2_64068)]
        [TestCase(ClientVersionBuild.V5_5_2_64481)]
        public void TestPetitionResponseModernIntStaticType(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildPetitionResponse(false, 8, 7);
            var packet = NewPacket(bytes);

            V550QueryHandler.HandleQueryPetitionResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_3_64802)]
        [TestCase(ClientVersionBuild.V5_5_3_67509)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestPetitionResponseModernByteStaticType(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildPetitionResponse(true, 8, 7);
            var packet = NewPacket(bytes);

            V550QueryHandler.HandleQueryPetitionResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
