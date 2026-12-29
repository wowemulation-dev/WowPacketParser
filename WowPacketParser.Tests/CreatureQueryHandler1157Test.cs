using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ClassicQueryHandler = WowPacketParserModule.V4_4_0_54481.Parsers.QueryHandler;
using ModernClassicQueryHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class CreatureQueryHandler1157Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildCreatureQueryResponse(int typeFlagCount = 2)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(new byte[15]); // 118-bit header block, zero padded

            bytes.AddRange(BitConverter.GetBytes(0x11u)); // TypeFlags
            bytes.AddRange(BitConverter.GetBytes(0x22u)); // TypeFlags2
            if (typeFlagCount == 3)
                bytes.AddRange(BitConverter.GetBytes(0x33u)); // TypeFlags3 (1.15.8+)
            bytes.Add(3); // Type (byte)
            bytes.AddRange(BitConverter.GetBytes(4)); // Family (int32)
            bytes.Add(5); // Rank (byte)
            bytes.AddRange(BitConverter.GetBytes(6u)); // PetSpellDataID
            bytes.AddRange(BitConverter.GetBytes(1u)); // KillCredits[0]
            bytes.AddRange(BitConverter.GetBytes(2u)); // KillCredits[1]
            bytes.AddRange(BitConverter.GetBytes(0u)); // DisplayIdCount
            bytes.AddRange(BitConverter.GetBytes(1.0f)); // TotalProbability
            bytes.AddRange(BitConverter.GetBytes(2.0f)); // HpMulti
            bytes.AddRange(BitConverter.GetBytes(3.0f)); // EnergyMulti
            bytes.AddRange(BitConverter.GetBytes(0u)); // QuestItems
            bytes.AddRange(BitConverter.GetBytes(0u)); // QuestCurrencies
            bytes.AddRange(new byte[8 * 4]); // trailing scalar fields
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        public void TestCreatureQueryResponse1157EarlyModule(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildCreatureQueryResponse();
            var packet = new Packet(bytes, 0x3f0006, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQueryHandler.HandleCreatureQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.QueryCreatureResponse.KillCredits.Count, Is.EqualTo(2));
        }

        [TestCase(ClientVersionBuild.V1_15_7_62797)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestCreatureQueryResponse1157LateModule(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildCreatureQueryResponse();
            var packet = new Packet(bytes, 0x400006, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ModernClassicQueryHandler.HandleCreatureQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.QueryCreatureResponse.KillCredits.Count, Is.EqualTo(2));
        }

        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V5_5_0_62959)]
        [TestCase(ClientVersionBuild.V5_5_1_63311)]
        [TestCase(ClientVersionBuild.V5_5_1_63698)]
        [TestCase(ClientVersionBuild.V5_5_2_64068)]
        [TestCase(ClientVersionBuild.V5_5_2_64481)]
        [TestCase(ClientVersionBuild.V5_5_3_64802)]
        [TestCase(ClientVersionBuild.V5_5_3_67509)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestCreatureQueryResponse1158And1159TypeFlags3(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildCreatureQueryResponse(3);
            var packet = new Packet(bytes, 0x3e0006, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ModernClassicQueryHandler.HandleCreatureQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
