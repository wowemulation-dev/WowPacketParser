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
    public class V553MountDismountResultSchemaTest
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

        private static bool HasRegisteredParser(string methodName, Opcode opcode)
        {
            var method = typeof(V550SpellHandler).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestMountResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandleMountResult", Opcode.SMSG_MOUNT_RESULT), Is.True);
            AssertParsed(build, 0x3A000F, BitConverter.GetBytes(3), V550SpellHandler.HandleMountResult);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDismountResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandleDismountResult", Opcode.SMSG_DISMOUNT_RESULT), Is.True);
            AssertParsed(build, 0x3A0010, BitConverter.GetBytes(4u), V550SpellHandler.HandleDismountResult);
        }
    }
}
