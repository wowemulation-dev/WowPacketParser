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
using V550MiscHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MiscellaneousHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553ResurrectTimerSchemaTest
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

        private static void AssertParsed(ClientVersionBuild build, int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static bool HasRegisteredParser(Type type, string methodName, Opcode opcode)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestResurrectRequest(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandleResurrectRequest",
                Opcode.SMSG_RESURRECT_REQUEST), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(1u)); // VirtualRealmAddress
            bytes.AddRange(BitConverter.GetBytes(2u)); // PetNumber
            bytes.AddRange(BitConverter.GetBytes(3)); // SpellID
            AppendBitFields(bytes,
                (3u, 11), // Name length
                (0u, 1),  // UseTimer
                (0u, 1)); // Sickness
            bytes.AddRange(Encoding.ASCII.GetBytes("abc"));
            AssertParsed(build, 0x3A0012, bytes.ToArray(), V550SpellHandler.HandleResurrectRequest);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestStartTimer(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscHandler), "HandleStartTimer",
                Opcode.SMSG_START_TIMER), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1000L)); // TotalTime
            bytes.AddRange(BitConverter.GetBytes(2u)); // Type
            bytes.AddRange(BitConverter.GetBytes(500L)); // TimeLeft
            bytes.Add(0x80); // HasPlayerGUID = true
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            AssertParsed(build, 0x3A003E, bytes.ToArray(), V550MiscHandler.HandleStartTimer);
        }
    }
}
