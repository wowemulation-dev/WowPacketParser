using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using TbcQueryHandler = WowPacketParserModule.V2_5_1_38835.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class CreatureQueryHandler252Test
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
            bytes.AddRange(new byte[15]); // 118-bit header bit block, zero padded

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
            bytes.AddRange(new byte[8 * 4]); // MovementID through WidgetSetUnitConditionID
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        [TestCase(ClientVersionBuild.V1_14_1_40962)]
        [TestCase(ClientVersionBuild.V1_14_1_42032)]
        [TestCase(ClientVersionBuild.V1_14_2_42214)]
        [TestCase(ClientVersionBuild.V1_14_2_42597)]
        [TestCase(ClientVersionBuild.V1_14_3_43154)]
        [TestCase(ClientVersionBuild.V1_14_3_49821)]
        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_2_41510)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_3_42598)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        [TestCase(ClientVersionBuild.V2_5_4_44833)]
        public void TestCreatureQueryResponseTbcBounds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildCreatureQueryResponse();
            var packet = new Packet(bytes, 0x2914, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            TbcQueryHandler.HandleCreatureQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
