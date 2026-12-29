using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V251CharacterHandler = WowPacketParserModule.V2_5_1_38835.Parsers.CharacterHandler;
using V602BattlegroundHandler = WowPacketParserModule.V6_0_2_19033.Parsers.BattlegroundHandler;
using V703CombatHandler = WowPacketParserModule.V7_0_3_22248.Parsers.CombatHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V251253PvpSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V2_5_1_38644);
            yield return new TestCaseData(ClientVersionBuild.V2_5_1_39640);
            yield return new TestCaseData(ClientVersionBuild.V2_5_2_39926);
            yield return new TestCaseData(ClientVersionBuild.V2_5_2_41510);
            yield return new TestCaseData(ClientVersionBuild.V2_5_3_41812);
            yield return new TestCaseData(ClientVersionBuild.V2_5_3_42598);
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
        public void TestBattlegroundPlayerPositions(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V602BattlegroundHandler), "HandleBattlegroundPlayerPositions",
                Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.AddRange(new byte[2]); // Guid
            bytes.AddRange(BitConverter.GetBytes(1.5f)); // Pos.X
            bytes.AddRange(BitConverter.GetBytes(2.5f)); // Pos.Y
            bytes.Add(10); // IconID
            bytes.Add(20); // ArenaSlot
            AssertParsed(build, 0x2928, bytes.ToArray(), V602BattlegroundHandler.HandleBattlegroundPlayerPositions);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestInspectHonorStats(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V251CharacterHandler), "HandleInspectHonorStats",
                Opcode.SMSG_INSPECT_HONOR_STATS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PlayerGUID
            bytes.Add(5); // LifetimeMaxRank
            var small = build == ClientVersionBuild.V2_5_1_38644 || build == ClientVersionBuild.V2_5_1_39640 ||
                        build == ClientVersionBuild.V2_5_2_39926 || build == ClientVersionBuild.V2_5_2_41510;
            int int16Count = small ? 4 : 8;
            int int32Count = small ? 5 : 6;
            for (short value = 1; value <= int16Count; value++)
                bytes.AddRange(BitConverter.GetBytes(value));
            for (int value = 100; value < 100 + int32Count; value++)
                bytes.AddRange(BitConverter.GetBytes(value));
            bytes.Add(7); // RankProgress
            AssertParsed(build, 0x2932, bytes.ToArray(), V251CharacterHandler.HandleInspectHonorStats);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvPCredit(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V703CombatHandler), "HandlePvPCredit",
                Opcode.SMSG_PVP_CREDIT), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(100)); // OriginalHonor
            bytes.AddRange(BitConverter.GetBytes(50)); // Honor
            bytes.AddRange(new byte[2]); // Target GUID
            bytes.AddRange(BitConverter.GetBytes(3)); // Rank
            AssertParsed(build, 0x2948, bytes.ToArray(), V703CombatHandler.HandlePvPCredit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPoints(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V602BattlegroundHandler), "HandleBattlegroundPoints",
                Opcode.SMSG_BATTLEGROUND_POINTS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes((short)123)); // Points
            bytes.Add(0x80); // Team bit7
            AssertParsed(build, 0x294C, bytes.ToArray(), V602BattlegroundHandler.HandleBattlegroundPoints);
        }
    }
}
