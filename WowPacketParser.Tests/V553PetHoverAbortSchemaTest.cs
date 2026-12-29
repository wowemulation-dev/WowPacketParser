using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550PetHandler = WowPacketParserModule.V5_5_0_61735.Parsers.PetHandler;
using V550MiscHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MiscellaneousHandler;
using V550MovementHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MovementHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553PetHoverAbortSchemaTest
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
        public void TestPetNewlyTamed(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetNewlyTamed",
                Opcode.SMSG_PET_NEWLY_TAMED), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.Add(0x80); // SuppressLevelUpAnim = true
            AssertParsed(build, 0x3A001E, bytes.ToArray(), V550PetHandler.HandlePetNewlyTamed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetMode(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetMode",
                Opcode.SMSG_PET_MODE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(new byte[3]); // CommandState, Flag, ReactState
            AssertParsed(build, 0x3A001F, bytes.ToArray(), V550PetHandler.HandlePetMode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetPlayHoverAnim(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscHandler), "HandlePlayHoverAnim",
                Opcode.SMSG_SET_PLAY_HOVER_ANIM), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.Add(0x80); // PlayHoverAnim = true
            AssertParsed(build, 0x3A0054, bytes.ToArray(), V550MiscHandler.HandlePlayHoverAnim);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAbortNewWorld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MovementHandler), "HandleMovementZero",
                Opcode.SMSG_ABORT_NEW_WORLD), Is.True);

            AssertParsed(build, 0x3A0031, Array.Empty<byte>(), V550MovementHandler.HandleMovementZero);
        }
    }
}
