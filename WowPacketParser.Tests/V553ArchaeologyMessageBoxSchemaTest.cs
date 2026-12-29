using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550ArchaelogyHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ArchaelogyHandler;
using V550MiscHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MiscellaneousHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553ArchaeologyMessageBoxSchemaTest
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
        public void TestArchaeologySurveyCast(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550ArchaelogyHandler), "HandleArchaelogySurveryCast",
                Opcode.SMSG_ARCHAEOLOGY_SURVERY_CAST), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(12u)); // TotalFinds
            bytes.AddRange(BitConverter.GetBytes(5u)); // NumFindsCompleted
            bytes.AddRange(BitConverter.GetBytes(3)); // ResearchBranchID
            bytes.Add(0x80); // SuccessfulFind = bit7
            AssertParsed(build, 0x3A001D, bytes.ToArray(), V550ArchaelogyHandler.HandleArchaelogySurveryCast);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestMessageBox(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscHandler), "HandleMessageBox",
                Opcode.SMSG_MESSAGE_BOX), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(4u)); // Length
            bytes.AddRange(new byte[] { (byte)'t', (byte)'e', (byte)'s', (byte)'t' }); // Data
            AssertParsed(build, 0x3A000A, bytes.ToArray(), V550MiscHandler.HandleMessageBox);
        }
    }
}
