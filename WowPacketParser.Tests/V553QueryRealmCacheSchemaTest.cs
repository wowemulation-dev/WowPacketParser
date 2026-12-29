using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550AccountDataHandler = WowPacketParserModule.V5_5_0_61735.Parsers.AccountDataHandler;
using V550SessionHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SessionHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553QueryRealmCacheSchemaTest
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
        public void TestRealmQueryResponseNonZeroState(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550SessionHandler), "HandleRealmQueryResponse",
                Opcode.SMSG_REALM_QUERY_RESPONSE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // VirtualRealmAddress
            bytes.Add(1); // LookupState != 0
            AssertParsed(build, 0x3E0005, bytes.ToArray(), V550SessionHandler.HandleRealmQueryResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRealmQueryResponseStateZero(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // VirtualRealmAddress
            bytes.Add(0); // LookupState == 0
            bytes.Add(0x80); // IsLocal=true, Unk=false, length1 high bits zero
            bytes.Add(0x40); // length1 low bits=1, length2 high bits zero
            bytes.Add(0x80); // length2 low bits=2
            bytes.Add((byte)'A'); // RealmNameActual
            bytes.Add((byte)'B'); // RealmNameNormalized[0]
            bytes.Add((byte)'C'); // RealmNameNormalized[1]
            AssertParsed(build, 0x3E0005, bytes.ToArray(), V550SessionHandler.HandleRealmQueryResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCacheInfoZeroEntries(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550AccountDataHandler), "HandleCacheInfo",
                Opcode.SMSG_CACHE_INFO), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // CacheInfoCount
            bytes.Add(0x04); // 6-bit signature length = 1
            bytes.Add((byte)'S'); // Signature
            AssertParsed(build, 0x3E000F, bytes.ToArray(), V550AccountDataHandler.HandleCacheInfo);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCacheInfoOneEntry(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // CacheInfoCount
            bytes.Add(0); // signature length = 0
            bytes.AddRange(new byte[2]); // 6-bit name length + 6-bit value length, both zero
            AssertParsed(build, 0x3E000F, bytes.ToArray(), V550AccountDataHandler.HandleCacheInfo);
        }
    }
}
