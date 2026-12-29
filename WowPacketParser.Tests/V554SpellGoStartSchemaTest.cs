using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V554SpellGoStartSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static void AppendBitFields(List<byte> bytes, params (uint Value, int Bits)[] fields)
        {
            var current = 0;
            var count = 0;
            foreach (var (value, bits) in fields)
            {
                for (var i = bits - 1; i >= 0; --i)
                {
                    current = (current << 1) | (int)((value >> i) & 1);
                    if (++count == 8)
                    {
                        bytes.Add((byte)current);
                        current = 0;
                        count = 0;
                    }
                }
            }

            if (count != 0)
                bytes.Add((byte)(current << (8 - count)));
        }

        private static byte[] BuildCastData(bool spellGo)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[8]); // four zero PackedGuid128 masks
            bytes.AddRange(new byte[6 * 4]); // six UInt32 fields
            bytes.AddRange(new byte[2 * 4]); // TravelTime + Pitch
            bytes.Add(0); // DestLocSpellCastIndex
            bytes.AddRange(new byte[2 * 4]); // Immunities School/Value
            bytes.AddRange(new byte[2 * 4]); // Predict Points/Type
            bytes.AddRange(new byte[2]); // BeaconGUID packed mask
            var header = new List<byte>();
            AppendBitFields(header,
                (0u, 16), // HitTargetsCount
                (0u, 16), // MissTargetsCount
                (0u, 16), // MissStatusCount
                (0u, 9),  // RemainingPowerCount
                (0u, 1),  // HasRuneData
                (0u, 16), // TargetPointsCount
                (0u, 1),  // HasAmmoDisplayId
                (0u, 1)); // HasAmmoInventoryType
            Assert.That(header.Count, Is.EqualTo(10));
            bytes.AddRange(header);
            bytes.AddRange(new byte[4]); // TargetData Flags
            bytes.AddRange(new byte[4]); // Target Unit/Item packed masks
            bytes.AddRange(new byte[2]); // target bits: four flags + 7-bit name length, all zero
            if (spellGo)
                bytes.Add(0); // HasLogData bit
            return bytes.ToArray();
        }

        private static void AssertParsed(int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static bool HasRegisteredParser(string methodName, Opcode opcode)
        {
            var method = typeof(V550SpellHandler).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [Test]
        public void TestSpellGo()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleSpellGo", Opcode.SMSG_SPELL_GO), Is.True);
            AssertParsed(0x66002A, BuildCastData(true), V550SpellHandler.HandleSpellGo);
        }

        [Test]
        public void TestSpellStart()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleSpellStart", Opcode.SMSG_SPELL_START), Is.True);
            AssertParsed(0x66002B, BuildCastData(false), V550SpellHandler.HandleSpellStart);
        }
    }
}
