using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V440CharacterHandler = WowPacketParserModule.V4_4_0_54481.Parsers.CharacterHandler;
using V440CombatHandler = WowPacketParserModule.V4_4_0_54481.Parsers.CombatHandler;
using V440BattlegroundHandler = WowPacketParserModule.V4_4_0_54481.Parsers.BattlegroundHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V157158PvpSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_60141);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_63696);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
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

        private static int OpcodeFor(ClientVersionBuild build, int oldOpcode, int classic157Opcode, int classic158Opcode)
        {
            if (build == ClientVersionBuild.V1_15_7_60141 || build == ClientVersionBuild.V1_15_7_63696)
                return classic157Opcode;
            if (build == ClientVersionBuild.V1_15_8_63829 || build == ClientVersionBuild.V1_15_8_66564)
                return classic158Opcode;
            return oldOpcode;
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPlayerPositions(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V440BattlegroundHandler), "HandleBattlegroundPlayerPositions",
                Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.AddRange(new byte[2]); // Guid
            bytes.AddRange(BitConverter.GetBytes(1.5f)); // Pos.X
            bytes.AddRange(BitConverter.GetBytes(2.5f)); // Pos.Y
            bytes.Add(10); // IconID
            bytes.Add(20); // ArenaSlot
            AssertParsed(build, OpcodeFor(build, 0x2928, 0x420006, 0x400006), bytes.ToArray(), V440BattlegroundHandler.HandleBattlegroundPlayerPositions);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestInspectHonorStats(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V440CharacterHandler), "HandleInspectHonorStats",
                Opcode.SMSG_INSPECT_HONOR_STATS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PlayerGUID
            bytes.Add(5); // LifetimeMaxRank
            for (short value = 1; value <= 8; value++)
                bytes.AddRange(BitConverter.GetBytes(value));
            for (int value = 100; value < 106; value++)
                bytes.AddRange(BitConverter.GetBytes(value));
            bytes.Add(7); // RankProgress
            AssertParsed(build, OpcodeFor(build, 0x2933, 0x420011, 0x400011), bytes.ToArray(), V440CharacterHandler.HandleInspectHonorStats);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvPCredit(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V440CombatHandler), "HandlePvPCredit",
                Opcode.SMSG_PVP_CREDIT), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(100)); // OriginalHonor
            bytes.AddRange(BitConverter.GetBytes(50)); // Honor
            bytes.AddRange(new byte[2]); // Target GUID
            bytes.Add(3); // Rank
            bytes.Add(0x80); // ForceHonorable bit7
            AssertParsed(build, OpcodeFor(build, 0x294A, 0x420028, 0x400028), bytes.ToArray(), V440CombatHandler.HandlePvPCredit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPoints(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V440BattlegroundHandler), "HandleBattlegroundPoints",
                Opcode.SMSG_BATTLEGROUND_POINTS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes((short)123)); // Points
            bytes.Add(0x80); // Team bit7
            AssertParsed(build, OpcodeFor(build, 0x294E, 0x42002C, 0x40002C), bytes.ToArray(), V440BattlegroundHandler.HandleBattlegroundPoints);
        }
    }
}
