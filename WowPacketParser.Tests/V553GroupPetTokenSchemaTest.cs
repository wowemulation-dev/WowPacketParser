using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550GroupHandler = WowPacketParserModule.V5_5_0_61735.Parsers.GroupHandler;
using V550PetHandler = WowPacketParserModule.V5_5_0_61735.Parsers.PetHandler;
using V550SessionHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SessionHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553GroupPetTokenSchemaTest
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
        public void TestRoleChangedInform(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GroupHandler), "HandleRoleChangedInform",
                Opcode.SMSG_ROLE_CHANGED_INFORM), Is.True);

            var bytes = new List<byte>();
            bytes.Add(1); // PartyIndex
            bytes.AddRange(new byte[4]); // From + ChangedUnit PackedGuid128 masks
            bytes.Add(0); // OldRole
            bytes.Add(0); // NewRole
            AssertParsed(build, 0x3A0021, bytes.ToArray(), V550GroupHandler.HandleRoleChangedInform);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRolePollInform(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GroupHandler), "HandleRolePollInform",
                Opcode.SMSG_ROLE_POLL_INFORM), Is.True);

            var bytes = new List<byte>();
            bytes.Add(1); // PartyIndex
            bytes.AddRange(new byte[2]); // From PackedGuid128 mask
            AssertParsed(build, 0x3A0022, bytes.ToArray(), V550GroupHandler.HandleRolePollInform);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetStableResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetStableResult",
                Opcode.SMSG_PET_STABLE_RESULT), Is.True);

            AssertParsed(build, 0x3A002B, BitConverter.GetBytes(2u), V550PetHandler.HandlePetStableResult);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSuspendResumeToken(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550SessionHandler), "HandleResumeTokenPacket",
                Opcode.SMSG_SUSPEND_TOKEN), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550SessionHandler), "HandleResumeTokenPacket",
                Opcode.SMSG_RESUME_TOKEN), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(5u)); // Sequence
            bytes.Add(0xC0); // Reason bits 11 in top two bits
            AssertParsed(build, 0x3A0041, bytes.ToArray(), V550SessionHandler.HandleResumeTokenPacket);
            AssertParsed(build, 0x3A0042, bytes.ToArray(), V550SessionHandler.HandleResumeTokenPacket);
        }
    }
}
