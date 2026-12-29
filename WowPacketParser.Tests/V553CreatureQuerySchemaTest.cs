using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550QueryHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553CreatureQuerySchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_67509);
        }

        private static void WriteBits(List<byte> bytes, ref byte current, ref int bitCount, uint value, int bits)
        {
            for (int i = bits - 1; i >= 0; i--)
            {
                current = (byte)(((int)current << 1) | (int)((value >> i) & 1));
                bitCount++;
                if (bitCount == 8)
                {
                    bytes.Add(current);
                    current = 0;
                    bitCount = 0;
                }
            }
        }

        private static byte[] BuildNoDataResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(5678u)); // Entry
            bytes.Add(0x00); // HasData = false
            return bytes.ToArray();
        }

        private static byte[] BuildDataResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1234u)); // Entry
            bytes.Add(0x80); // HasData = true

            byte current = 0;
            int bitCount = 0;
            WriteBits(bytes, ref current, ref bitCount, 13, 11); // Title length ("Dragon Title\0")
            WriteBits(bytes, ref current, ref bitCount, 17, 11); // TitleAlt length ("Dragon Title Alt\0")
            WriteBits(bytes, ref current, ref bitCount, 11, 6); // CursorName length ("CursorIcon\0")
            WriteBits(bytes, ref current, ref bitCount, 1, 1); // Civilian
            WriteBits(bytes, ref current, ref bitCount, 1, 1); // Leader
            WriteBits(bytes, ref current, ref bitCount, 7, 11); // Name[0] length ("Dragon\0")
            WriteBits(bytes, ref current, ref bitCount, 10, 11); // NameAlt[0] length ("Dragoness\0")
            WriteBits(bytes, ref current, ref bitCount, 6, 11); // Name[1] length ("Drake\0")
            WriteBits(bytes, ref current, ref bitCount, 0, 11); // NameAlt[1] length
            for (int i = 2; i < 4; i++)
            {
                WriteBits(bytes, ref current, ref bitCount, 0, 11);
                WriteBits(bytes, ref current, ref bitCount, 0, 11);
            }
            if (bitCount != 0)
                bytes.Add((byte)(current << (8 - bitCount)));

            bytes.AddRange(Encoding.ASCII.GetBytes("Dragon\0"));
            bytes.AddRange(Encoding.ASCII.GetBytes("Dragoness\0"));
            bytes.AddRange(Encoding.ASCII.GetBytes("Drake\0"));

            bytes.AddRange(BitConverter.GetBytes(1u)); // TypeFlags
            bytes.AddRange(BitConverter.GetBytes(2u)); // TypeFlags2
            bytes.AddRange(BitConverter.GetBytes(3u)); // TypeFlags3
            bytes.Add(4); // Type
            bytes.AddRange(BitConverter.GetBytes(5)); // Family
            bytes.Add(6); // Rank
            bytes.AddRange(BitConverter.GetBytes(7u)); // PetSpellDataID
            bytes.AddRange(BitConverter.GetBytes(8)); // KillCredits[0]
            bytes.AddRange(BitConverter.GetBytes(9)); // KillCredits[1]
            bytes.AddRange(BitConverter.GetBytes(2u)); // DisplayIdCount
            bytes.AddRange(BitConverter.GetBytes(1.0f)); // TotalProbability

            bytes.AddRange(BitConverter.GetBytes(100)); // CreatureDisplayID
            bytes.AddRange(BitConverter.GetBytes(1.5f)); // DisplayScale
            bytes.AddRange(BitConverter.GetBytes(0.75f)); // Probability
            bytes.AddRange(BitConverter.GetBytes(101)); // CreatureDisplayID
            bytes.AddRange(BitConverter.GetBytes(2.0f)); // DisplayScale
            bytes.AddRange(BitConverter.GetBytes(0.25f)); // Probability

            bytes.AddRange(BitConverter.GetBytes(1.2f)); // HpMulti
            bytes.AddRange(BitConverter.GetBytes(0.8f)); // EnergyMulti
            bytes.AddRange(BitConverter.GetBytes(1u)); // QuestItems count
            bytes.AddRange(BitConverter.GetBytes(1u)); // QuestCurrencies count
            for (uint value = 11; value <= 18; value++)
                bytes.AddRange(BitConverter.GetBytes(value)); // MovementID through WidgetSetUnitConditionID

            bytes.AddRange(Encoding.ASCII.GetBytes("Dragon Title\0"));
            bytes.AddRange(Encoding.ASCII.GetBytes("Dragon Title Alt\0"));
            bytes.AddRange(Encoding.ASCII.GetBytes("CursorIcon\0"));
            bytes.AddRange(BitConverter.GetBytes(200)); // QuestItem
            bytes.AddRange(BitConverter.GetBytes(300)); // QuestCurrency

            return bytes.ToArray();
        }

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, bool hasData)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            Assert.That(HasRegisteredParser("HandleCreatureQueryResponse",
                Opcode.SMSG_QUERY_CREATURE_RESPONSE), Is.True);

            var packet = new Packet(bytes, 0x3E0006, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550QueryHandler.HandleCreatureQueryResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.QueryCreatureResponse.HasData, Is.EqualTo(hasData));
            if (hasData)
            {
                Assert.That(packet.Holder.QueryCreatureResponse.Name, Is.EqualTo("Dragon"));
                Assert.That(packet.Holder.QueryCreatureResponse.NameAlt, Is.EqualTo("Dragoness"));
                Assert.That(packet.Holder.QueryCreatureResponse.Title, Is.EqualTo("Dragon Title"));
                Assert.That(packet.Holder.QueryCreatureResponse.TitleAlt, Is.EqualTo("Dragon Title Alt"));
                Assert.That(packet.Holder.QueryCreatureResponse.IconName, Is.EqualTo("CursorIcon"));
                Assert.That(packet.Holder.QueryCreatureResponse.TypeFlags, Is.EqualTo(1u));
                Assert.That(packet.Holder.QueryCreatureResponse.TypeFlags2, Is.EqualTo(2u));
                Assert.That(packet.Holder.QueryCreatureResponse.Models.Count, Is.EqualTo(2));
                Assert.That(packet.Holder.QueryCreatureResponse.QuestItems.Count, Is.EqualTo(1));
                Assert.That(packet.Holder.QueryCreatureResponse.QuestCurrencies.Count, Is.EqualTo(1));
            }
        }

        private static bool HasRegisteredParser(string methodName, Opcode opcode)
        {
            var method = typeof(V550QueryHandler).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCreatureQueryNoData(ClientVersionBuild build)
        {
            AssertParsed(build, BuildNoDataResponse(), false);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCreatureQueryData(ClientVersionBuild build)
        {
            AssertParsed(build, BuildDataResponse(), true);
        }
    }
}
