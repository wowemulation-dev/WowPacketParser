using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ClassicQueryCommunityHandler = WowPacketParserModule.V1_14_0_40618.Parsers.QueryCommunityHandler;
using CataQueryCommunityHandler = WowPacketParserModule.V4_4_0_54481.Parsers.QueryCommunityHandler;
using ModernCommunityHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryCommunityHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QueryCommunityHandlerTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildQueryPlayerNameByCommunityIdResponse(bool withTimerunning = false)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Result
            bytes.AddRange(new byte[2]); // PackedGuid128 empty masks
            bytes.AddRange(BitConverter.GetBytes(0UL)); // CommunityId
            bytes.Add(0); // Field0: flag=0, name length=0
            bytes.AddRange(new byte[5]); // five packed 7-bit declined-name lengths
            bytes.AddRange(new byte[6]); // three PackedGuid128 empty masks
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Unk64
            bytes.AddRange(BitConverter.GetBytes(0u)); // Unk32
            bytes.AddRange(new byte[5]); // Unk8
            if (withTimerunning)
                bytes.AddRange(BitConverter.GetBytes(0)); // TimerunningSeasonID
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_14_3_43154)]
        [TestCase(ClientVersionBuild.V1_14_3_49821)]
        public void TestQueryPlayerNameByCommunityIdResponse1143Schema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildQueryPlayerNameByCommunityIdResponse();
            var packet = new Packet(bytes, 0x3002, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQueryCommunityHandler.HandleQueryPlayerNameByCommunityIdResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_3_55515)]
        [TestCase(ClientVersionBuild.V1_15_4_56738)]
        [TestCase(ClientVersionBuild.V1_15_4_57134)]
        [TestCase(ClientVersionBuild.V1_15_5_57638)]
        [TestCase(ClientVersionBuild.V1_15_5_58555)]
        [TestCase(ClientVersionBuild.V1_15_6_58797)]
        [TestCase(ClientVersionBuild.V1_15_6_59415)]
        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        public void TestQueryPlayerNameByCommunityIdResponse1153PlusTimerunning(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildQueryPlayerNameByCommunityIdResponse(true);
            var packet = new Packet(bytes, 0x4E000A, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQueryCommunityHandler.HandleQueryPlayerNameByCommunityIdResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_3_55515)]
        [TestCase(ClientVersionBuild.V1_15_3_56626)]
        [TestCase(ClientVersionBuild.V1_15_4_56738)]
        [TestCase(ClientVersionBuild.V1_15_4_57134)]
        [TestCase(ClientVersionBuild.V1_15_5_57638)]
        [TestCase(ClientVersionBuild.V1_15_5_58555)]
        [TestCase(ClientVersionBuild.V1_15_6_58797)]
        [TestCase(ClientVersionBuild.V1_15_6_59415)]
        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V4_4_1_57294)]
        [TestCase(ClientVersionBuild.V4_4_1_59069)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestQueryPlayerNameByCommunityIdResponseCataModuleTimerunning(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildQueryPlayerNameByCommunityIdResponse(true);
            var packet = new Packet(bytes, 0x3002, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            CataQueryCommunityHandler.HandleQueryPlayerNameByCommunityIdResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V4_4_0_54481)]
        [TestCase(ClientVersionBuild.V4_4_0_57244)]
        public void TestQueryPlayerNameByCommunityIdResponse440NoTimerunning(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildQueryPlayerNameByCommunityIdResponse(false);
            var packet = new Packet(bytes, 0x3002, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            CataQueryCommunityHandler.HandleQueryPlayerNameByCommunityIdResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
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
        public void TestQueryPlayerNameByCommunityIdResponseModernModuleTimerunning(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildQueryPlayerNameByCommunityIdResponse(true);
            var packet = new Packet(bytes, 0x63000B, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ModernCommunityHandler.HandleQueryPlayerNameByCommunityIdResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
