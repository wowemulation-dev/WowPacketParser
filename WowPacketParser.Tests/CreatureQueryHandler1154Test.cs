using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ClassicQueryHandler = WowPacketParserModule.V4_4_0_54481.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class CreatureQueryHandler1154Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildCreatureQueryResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(new byte[15]); // 118-bit header block, zero padded

            bytes.AddRange(BitConverter.GetBytes(0x11u)); // TypeFlags
            bytes.AddRange(BitConverter.GetBytes(0x22u)); // TypeFlags2
            bytes.AddRange(BitConverter.GetBytes(3)); // Type
            bytes.AddRange(BitConverter.GetBytes(4)); // Family
            bytes.AddRange(BitConverter.GetBytes(5)); // Rank
            bytes.AddRange(BitConverter.GetBytes(6u)); // PetSpellDataID
            bytes.AddRange(BitConverter.GetBytes(1u)); // KillCredits[0]
            bytes.AddRange(BitConverter.GetBytes(2u)); // KillCredits[1]
            bytes.AddRange(BitConverter.GetBytes(0u)); // DisplayIdCount
            bytes.AddRange(BitConverter.GetBytes(1.0f)); // TotalProbability
            bytes.AddRange(BitConverter.GetBytes(2.0f)); // HpMulti
            bytes.AddRange(BitConverter.GetBytes(3.0f)); // EnergyMulti
            bytes.AddRange(BitConverter.GetBytes(0u)); // QuestItems
            bytes.AddRange(BitConverter.GetBytes(0u)); // QuestCurrencies
            bytes.AddRange(new byte[8 * 4]); // MovementID through WidgetSetUnitConditionID
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_4_56738)]
        [TestCase(ClientVersionBuild.V1_15_4_57134)]
        [TestCase(ClientVersionBuild.V1_15_5_57638)]
        [TestCase(ClientVersionBuild.V1_15_5_58555)]
        [TestCase(ClientVersionBuild.V1_15_6_58797)]
        [TestCase(ClientVersionBuild.V1_15_6_59415)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestCreatureQueryResponse1154Layout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildCreatureQueryResponse();
            var packet = new Packet(bytes, 0x2914, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQueryHandler.HandleCreatureQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.QueryCreatureResponse.KillCredits.Count, Is.EqualTo(2));
            Assert.That(packet.Holder.QueryCreatureResponse.TypeFlags, Is.EqualTo(0x11u));
            Assert.That(packet.Holder.QueryCreatureResponse.TypeFlags2, Is.EqualTo(0x22u));
        }
    }
}
