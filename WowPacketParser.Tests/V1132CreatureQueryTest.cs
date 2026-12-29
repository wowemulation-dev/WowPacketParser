using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1132QueryHandler = WowPacketParserModule.V1_13_2_31446.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1132CreatureQueryTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildCreatureQueryResponse1132()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(new byte[15]); // 118-bit header bit block, all lengths and flags zero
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
            bytes.AddRange(new byte[5 * 4]); // MovementID, HealthScalingExpansion, RequiredExpansion, VignetteID, UnitClass
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        public void TestCreatureQueryResponse1132Schema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildCreatureQueryResponse1132();
            var packet = new Packet(bytes, 0x2702, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            V1132QueryHandler.HandleCreatureQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
