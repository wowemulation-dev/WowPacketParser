using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550AdventureMapHandler = WowPacketParserModule.V5_5_0_61735.Parsers.AdventureMapHandler;
using V550CharacterHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CharacterHandler;
using V550LfgHandler = WowPacketParserModule.V5_5_0_61735.Parsers.LfgHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553LfgPlayerChoiceSchemaTest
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

        private static byte[] RideTicketBytes(int totalLength)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(7)); // Id
            bytes.AddRange(BitConverter.GetBytes(1)); // Type
            bytes.AddRange(BitConverter.GetBytes(123456789L)); // Time
            bytes.Add(0x80); // Unknown925
            while (bytes.Count < totalLength)
                bytes.Add(0);
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(Builds))]
        public void TestLfgInstanceShutdownCountdown(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550LfgHandler), "HandleLfgInstanceShutdownCountdown",
                Opcode.SMSG_LFG_INSTANCE_SHUTDOWN_COUNTDOWN), Is.True);

            AssertParsed(build, 0x480009, RideTicketBytes(23), V550LfgHandler.HandleLfgInstanceShutdownCountdown);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestLfgListUpdateExpiration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550LfgHandler), "HandleLfgListUpdateExpiration",
                Opcode.SMSG_LFG_LIST_UPDATE_EXPIRATION), Is.True);

            AssertParsed(build, 0x48000B, RideTicketBytes(28), V550LfgHandler.HandleLfgListUpdateExpiration);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestLfgTeleportDenied(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550LfgHandler), "HandleLFGTeleportDenied",
                Opcode.SMSG_LFG_TELEPORT_DENIED), Is.True);

            AssertParsed(build, 0x480016, new byte[] { 0x80 }, V550LfgHandler.HandleLFGTeleportDenied);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRoleChosen(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550LfgHandler), "HandleRoleChosen",
                Opcode.SMSG_ROLE_CHOSEN), Is.True);

            AssertParsed(build, 0x48001D, new byte[] { 0, 0, 1, 0x80 }, V550LfgHandler.HandleRoleChosen);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPlayerIsAdventureMapPoiValid(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550AdventureMapHandler), "HandlePlayerIsAdventureMapPOIValid",
                Opcode.SMSG_PLAYER_IS_ADVENTURE_MAP_POI_VALID), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42)); // AdventureMapPoiID
            bytes.Add(0x80); // IsVisible
            AssertParsed(build, 0x4E0011, bytes.ToArray(), V550AdventureMapHandler.HandlePlayerIsAdventureMapPOIValid);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPlayerChoiceClear(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CharacterHandler), "HandlePlayerChoiceClear",
                Opcode.SMSG_PLAYER_CHOICE_CLEAR), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(99u)); // ChoiceID
            bytes.Add(0x80); // UnkBit
            AssertParsed(build, 0x4E0006, bytes.ToArray(), V550CharacterHandler.HandlePlayerChoiceClear);
        }
    }
}
