using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550MiscellaneousHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MiscellaneousHandler;
using V550WardenHandler = WowPacketParserModule.V5_5_0_61735.Parsers.WardenHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159256554MessageBoxWardenSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<ClientVersionBuild> Builds()
        {
            yield return ClientVersionBuild.V5_5_3_64802;
            yield return ClientVersionBuild.V1_15_8_66564;
            yield return ClientVersionBuild.V1_15_9_69722;
            yield return ClientVersionBuild.V2_5_6_68502;
            yield return ClientVersionBuild.V2_5_6_70006;
            yield return ClientVersionBuild.V5_5_4_70032;
        }

        private static bool HasRegisteredParser(Type type, string methodName, Opcode opcode)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        private static byte[] BuildLengthPrefixedPacket()
        {
            var bytes = new List<byte>();
            var data = Encoding.ASCII.GetBytes("Test");
            bytes.AddRange(BitConverter.GetBytes((uint)data.Length));
            bytes.AddRange(data);
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(Builds))]
        public void TestMessageBoxSchema(ClientVersionBuild build)
        {
            var bytes = BuildLengthPrefixedPacket();
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscellaneousHandler), "HandleMessageBox", Opcode.SMSG_MESSAGE_BOX), Is.True);

            var packet = new Packet(bytes, 0x46000A, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscellaneousHandler.HandleMessageBox(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestWarden3DataSchema(ClientVersionBuild build)
        {
            var bytes = BuildLengthPrefixedPacket();
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550WardenHandler), "HandleWarden3Data", Opcode.SMSG_WARDEN3_DATA), Is.True);

            var packet = new Packet(bytes, 0x46000B, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550WardenHandler.HandleWarden3Data(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
