using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550SessionHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SessionHandler;
using V550MiscHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MiscellaneousHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553WaitQueueCemeterySchemaTest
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
        public void TestWaitQueueUpdate(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550SessionHandler), "HandleWaitQueueUpdate",
                Opcode.SMSG_WAIT_QUEUE_UPDATE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(5)); // WaitCount
            bytes.AddRange(BitConverter.GetBytes(30)); // WaitTime
            bytes.Add(2); // AllowedFactionGroupForCharacterCreate
            bytes.Add(0xC0); // HasFCM + CanCreateOnlyIfExisting bits
            AssertParsed(build, 0x3A0002, bytes.ToArray(), V550SessionHandler.HandleWaitQueueUpdate);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRequestCemeteryListResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscHandler), "HandleRequestCemeteryListResponse",
                Opcode.SMSG_REQUEST_CEMETERY_LIST_RESPONSE), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x80); // IsTriggered bit = true
            bytes.AddRange(BitConverter.GetBytes(2u)); // Count
            bytes.AddRange(BitConverter.GetBytes(10)); // CemeteryID 0
            bytes.AddRange(BitConverter.GetBytes(20)); // CemeteryID 1
            AssertParsed(build, 0x3A0026, bytes.ToArray(), V550MiscHandler.HandleRequestCemeteryListResponse);
        }
    }
}
