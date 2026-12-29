using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550CalendarHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CalendarHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159256554CalendarLockoutSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<ClientVersionBuild> ModernBuilds()
        {
            yield return ClientVersionBuild.V1_15_9_69722;
            yield return ClientVersionBuild.V2_5_6_68502;
            yield return ClientVersionBuild.V2_5_6_70006;
            yield return ClientVersionBuild.V5_5_4_70032;
        }

        private static IEnumerable<ClientVersionBuild> OldBuilds()
        {
            yield return ClientVersionBuild.V1_15_8_66564;
            yield return ClientVersionBuild.V5_5_3_64802;
        }

        private static bool HasRegisteredParser(string methodName, Opcode opcode)
        {
            var method = typeof(V550CalendarHandler).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        private static void AssertParsed(ClientVersionBuild build, int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] ModernLockoutAdded()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1000u)); // ServerTime
            bytes.AddRange(BitConverter.GetBytes(7)); // MapID
            bytes.AddRange(BitConverter.GetBytes((short)2)); // DifficultyID
            bytes.AddRange(BitConverter.GetBytes(300)); // TimeRemaining
            bytes.AddRange(BitConverter.GetBytes(123456789UL)); // InstanceID
            return bytes.ToArray();
        }

        private static byte[] ModernLockoutRemoved()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(7)); // MapID
            bytes.AddRange(BitConverter.GetBytes((short)2)); // DifficultyID
            bytes.AddRange(BitConverter.GetBytes(123456789UL)); // InstanceID
            return bytes.ToArray();
        }

        private static byte[] ModernLockoutUpdated()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1000u)); // ServerTime
            bytes.AddRange(BitConverter.GetBytes(7)); // MapID
            bytes.AddRange(BitConverter.GetBytes((short)2)); // DifficultyID
            bytes.AddRange(BitConverter.GetBytes(300)); // NewTimeRemaining
            bytes.AddRange(BitConverter.GetBytes(200)); // OldTimeRemaining
            return bytes.ToArray();
        }

        private static byte[] OldLockoutAdded()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(123456789UL)); // InstanceID
            bytes.AddRange(BitConverter.GetBytes(1000u)); // ServerTime
            bytes.AddRange(BitConverter.GetBytes(7)); // MapID
            bytes.AddRange(BitConverter.GetBytes(2u)); // DifficultyID
            bytes.AddRange(BitConverter.GetBytes(300)); // TimeRemaining
            return bytes.ToArray();
        }

        private static byte[] OldLockoutRemoved()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(123456789UL)); // InstanceID
            bytes.AddRange(BitConverter.GetBytes(7)); // MapID
            bytes.AddRange(BitConverter.GetBytes(2u)); // DifficultyID
            return bytes.ToArray();
        }

        private static byte[] OldLockoutUpdated()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1000u)); // ServerTime
            bytes.AddRange(BitConverter.GetBytes(7)); // MapID
            bytes.AddRange(BitConverter.GetBytes(2u)); // DifficultyID
            bytes.AddRange(BitConverter.GetBytes(300)); // NewTimeRemaining
            bytes.AddRange(BitConverter.GetBytes(200)); // OldTimeRemaining
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(ModernBuilds))]
        public void TestModernLockoutAdded(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser("HandleRaidLockoutAdded", Opcode.SMSG_CALENDAR_RAID_LOCKOUT_ADDED), Is.True);
            AssertParsed(build, 0x460146, ModernLockoutAdded(), V550CalendarHandler.HandleRaidLockoutAdded);
        }

        [TestCaseSource(nameof(ModernBuilds))]
        public void TestModernLockoutRemoved(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser("HandleRaidLockoutRemoved", Opcode.SMSG_CALENDAR_RAID_LOCKOUT_REMOVED), Is.True);
            AssertParsed(build, 0x460147, ModernLockoutRemoved(), V550CalendarHandler.HandleRaidLockoutRemoved);
        }

        [TestCaseSource(nameof(ModernBuilds))]
        public void TestModernLockoutUpdated(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser("HandleCalendarRaidLockoutUpdated", Opcode.SMSG_CALENDAR_RAID_LOCKOUT_UPDATED), Is.True);
            AssertParsed(build, 0x460148, ModernLockoutUpdated(), V550CalendarHandler.HandleCalendarRaidLockoutUpdated);
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestOldLockoutAdded(ClientVersionBuild build)
        {
            AssertParsed(build, 0x3A013C, OldLockoutAdded(), V550CalendarHandler.HandleRaidLockoutAdded);
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestOldLockoutRemoved(ClientVersionBuild build)
        {
            AssertParsed(build, 0x3A013D, OldLockoutRemoved(), V550CalendarHandler.HandleRaidLockoutRemoved);
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestOldLockoutUpdated(ClientVersionBuild build)
        {
            AssertParsed(build, 0x3A013E, OldLockoutUpdated(), V550CalendarHandler.HandleCalendarRaidLockoutUpdated);
        }
    }
}
