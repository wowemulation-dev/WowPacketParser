using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using CataQueryHandler = WowPacketParserModule.V4_4_0_54481.Parsers.QueryHandler;
using ModernClassicQueryHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QueryPlayerNamesResponseTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildNamesResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.Add(0); // Result
            bytes.AddRange(new byte[2]); // Player packed GUID128 empty masks
            bytes.Add(0x80); // HasPlayerGuidLookupData=1, HasNameCacheUnused920=0
            bytes.AddRange(new byte[6]); // 42 zero bits: IsDeleted, nameLength, five declined counts
            bytes.AddRange(new byte[6]); // three packed GUID128 empty masks
            bytes.AddRange(BitConverter.GetBytes(0UL)); // GuildClubMemberID
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.AddRange(new byte[5]); // Race, Gender, Class, Level, Unused915
            bytes.AddRange(BitConverter.GetBytes(0)); // TimerunningSeasonID
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_3_55515)]
        [TestCase(ClientVersionBuild.V1_15_4_56738)]
        [TestCase(ClientVersionBuild.V1_15_4_57134)]
        [TestCase(ClientVersionBuild.V1_15_5_57638)]
        [TestCase(ClientVersionBuild.V1_15_5_58555)]
        [TestCase(ClientVersionBuild.V1_15_6_58797)]
        [TestCase(ClientVersionBuild.V1_15_6_59415)]
        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestQueryPlayerNamesResponseCataModule(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildNamesResponse();
            var packet = new Packet(bytes, 0x301D, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            CataQueryHandler.HandleNameQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.QueryPlayerNameResponse.Responses.Count, Is.EqualTo(1));
            Assert.That(packet.Holder.QueryPlayerNameResponse.Responses[0].HasData, Is.True);
        }

        [TestCase(ClientVersionBuild.V1_15_7_62797)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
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
        public void TestQueryPlayerNamesResponseModernClassicModule(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildNamesResponse();
            var packet = new Packet(bytes, 0x4F0026, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ModernClassicQueryHandler.HandleNameQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.QueryPlayerNameResponse.Responses.Count, Is.EqualTo(1));
            Assert.That(packet.Holder.QueryPlayerNameResponse.Responses[0].HasData, Is.True);
        }
    }
}
