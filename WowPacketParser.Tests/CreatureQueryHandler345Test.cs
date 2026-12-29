using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ClassicQueryHandler = WowPacketParserModule.V3_4_0_45166.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class CreatureQueryHandler345Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildCreatureQueryResponse(int typeFlagCount)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // Entry
            bytes.Add(0x80); // HasData bit (MSB), then align to next byte

            // Bit block: titleLen(11)=0, titleAltLen(11)=0, cursorNameLen(6)=0,
            // civilian(1)=0, leader(1)=0, 4 * (nameLen(11)=0, nameAltLen(11)=0)
            // Total 118 bits, zero-padded to 15 bytes.
            bytes.AddRange(new byte[15]);

            bytes.AddRange(BitConverter.GetBytes(0x11u)); // TypeFlags
            bytes.AddRange(BitConverter.GetBytes(0x22u)); // TypeFlags2
            if (typeFlagCount == 3)
                bytes.AddRange(BitConverter.GetBytes(0x33u)); // TypeFlags3 (3.4.5+)

            bytes.Add(3); // Type
            bytes.AddRange(BitConverter.GetBytes(4)); // Family
            bytes.Add(5); // Rank
            bytes.AddRange(BitConverter.GetBytes(6u)); // PetSpellDataID

            bytes.AddRange(BitConverter.GetBytes(1u)); // KillCredits[0]
            bytes.AddRange(BitConverter.GetBytes(2u)); // KillCredits[1]

            bytes.AddRange(BitConverter.GetBytes(0u)); // DisplayIdCount
            bytes.AddRange(BitConverter.GetBytes(1.0f)); // TotalProbability
            bytes.AddRange(BitConverter.GetBytes(2.0f)); // HealthModifier / HpMod
            bytes.AddRange(BitConverter.GetBytes(3.0f)); // ManaModifier / ManaMod
            bytes.AddRange(BitConverter.GetBytes(0u)); // QuestItems
            bytes.AddRange(BitConverter.GetBytes(0u)); // QuestCurrencies
            bytes.AddRange(BitConverter.GetBytes(6)); // MovementID
            bytes.AddRange(BitConverter.GetBytes(7)); // HealthScalingExpansion
            bytes.AddRange(BitConverter.GetBytes(8)); // RequiredExpansion
            bytes.AddRange(BitConverter.GetBytes(9)); // VignetteID
            bytes.AddRange(BitConverter.GetBytes(10)); // UnitClass
            bytes.AddRange(BitConverter.GetBytes(11)); // CreatureDifficultyID
            bytes.AddRange(BitConverter.GetBytes(12)); // WidgetSetID
            bytes.AddRange(BitConverter.GetBytes(13)); // WidgetSetUnitConditionID
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817, 2)]
        [TestCase(ClientVersionBuild.V3_4_4_61581, 2)]
        [TestCase(ClientVersionBuild.V3_4_5_61815, 3)]
        public void TestCreatureQueryResponseTypeFlagsLayout(ClientVersionBuild build, int typeFlagCount)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildCreatureQueryResponse(typeFlagCount);
            var packet = new Packet(bytes, 0x400006, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQueryHandler.HandleCreatureQueryResponse344(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            var response = packet.Holder.QueryCreatureResponse;
            Assert.That(response.HasData, Is.True);
            Assert.That(response.KillCredits.Count, Is.EqualTo(2));
            Assert.That(response.KillCredits[1], Is.EqualTo(2u));
            Assert.That(response.TypeFlags, Is.EqualTo(0x11u));
            Assert.That(response.TypeFlags2, Is.EqualTo(0x22u));
            Assert.That(response.HpMod, Is.EqualTo(2.0f));
            Assert.That(response.ManaMod, Is.EqualTo(3.0f));
            Assert.That(response.QuestItems, Is.Empty);
            Assert.That(response.QuestCurrencies, Is.Empty);
        }

        private static byte[] BuildCreatureQueryResponse343()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(new byte[15]); // 118-bit header block, zero padded
            bytes.AddRange(BitConverter.GetBytes(0x11u)); // TypeFlags
            bytes.AddRange(BitConverter.GetBytes(0x22u)); // TypeFlags2
            bytes.AddRange(BitConverter.GetBytes(3)); // Type (int32 in 3.4.3)
            bytes.AddRange(BitConverter.GetBytes(4)); // Family (int32)
            bytes.AddRange(BitConverter.GetBytes(5)); // Rank (int32)
            bytes.AddRange(BitConverter.GetBytes(6u)); // PetSpellDataID
            bytes.AddRange(BitConverter.GetBytes(1u)); // KillCredits[0]
            bytes.AddRange(BitConverter.GetBytes(2u)); // KillCredits[1]
            bytes.AddRange(BitConverter.GetBytes(0u)); // DisplayIdCount
            bytes.AddRange(BitConverter.GetBytes(1.0f)); // TotalProbability
            bytes.AddRange(BitConverter.GetBytes(2.0f)); // HpMulti
            bytes.AddRange(BitConverter.GetBytes(3.0f)); // EnergyMulti
            bytes.AddRange(BitConverter.GetBytes(0u)); // QuestItems
            bytes.AddRange(BitConverter.GetBytes(6)); // MovementID
            bytes.AddRange(BitConverter.GetBytes(7)); // HealthScalingExpansion
            bytes.AddRange(BitConverter.GetBytes(8)); // RequiredExpansion
            bytes.AddRange(BitConverter.GetBytes(9)); // VignetteID
            bytes.AddRange(BitConverter.GetBytes(10)); // UnitClass
            bytes.AddRange(BitConverter.GetBytes(11)); // CreatureDifficultyID
            bytes.AddRange(BitConverter.GetBytes(12)); // WidgetSetID
            bytes.AddRange(BitConverter.GetBytes(13)); // WidgetSetUnitConditionID
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_54261)]
        public void TestCreatureQueryResponse343LegacyLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildCreatureQueryResponse343();
            var packet = new Packet(bytes, 0x2914, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQueryHandler.HandleCreatureQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.QueryCreatureResponse.KillCredits.Count, Is.EqualTo(2));
        }
    }
}
