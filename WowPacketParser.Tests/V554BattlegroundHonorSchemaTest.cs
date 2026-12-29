using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550BattlegroundHandler = WowPacketParserModule.V5_5_0_61735.Parsers.BattlegroundHandler;
using V550CharacterHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CharacterHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V554BattlegroundHonorSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static void AssertParsed(int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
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

        [Test]
        public void TestInspectHonorStats()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550CharacterHandler), "HandleInspectHonorStats",
                Opcode.SMSG_INSPECT_HONOR_STATS), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PlayerGUID PackedGuid128 zero mask
            bytes.Add(5); // LifetimeMaxRank
            for (short value = 1; value <= 8; value++)
                bytes.AddRange(BitConverter.GetBytes(value)); // SessionHK..ThisWeekDK
            for (int value = 100; value < 106; value++)
                bytes.AddRange(BitConverter.GetBytes(value)); // LifetimeHK..LastweekStanding
            bytes.Add(7); // RankProgress
            AssertParsed(0x4C0011, bytes.ToArray(), V550CharacterHandler.HandleInspectHonorStats);
        }

        [Test]
        public void TestBattlegroundPlayerPositions()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleBattlegroundPlayerPositions",
                Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2)); // Count
            for (byte i = 0; i < 2; i++)
            {
                bytes.AddRange(new byte[2]); // Guid
                bytes.AddRange(BitConverter.GetBytes(1.5f + i)); // Pos.X
                bytes.AddRange(BitConverter.GetBytes(2.5f + i)); // Pos.Y
                bytes.Add((byte)(10 + i)); // IconID
                bytes.Add((byte)(20 + i)); // ArenaSlot
            }
            AssertParsed(0x4C0006, bytes.ToArray(), V550BattlegroundHandler.HandleBattlegroundPlayerPositions);
        }

        [Test]
        public void TestBattlegroundPoints()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleBattlegroundPoints",
                Opcode.SMSG_BATTLEGROUND_POINTS), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes((short)123)); // Points
            bytes.Add(0x80); // Team = bit7
            AssertParsed(0x4C002C, bytes.ToArray(), V550BattlegroundHandler.HandleBattlegroundPoints);
        }

        [Test]
        public void TestMapObjectivesInit()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleMapObjectivesInit",
                Opcode.SMSG_MAP_OBJECTIVES_INIT), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2)); // CapturePointInfoCount
            bytes.AddRange(new byte[2]); // Guid
            bytes.AddRange(BitConverter.GetBytes(1.5f)); // Pos.X
            bytes.AddRange(BitConverter.GetBytes(2.5f)); // Pos.Y
            bytes.Add(1); // State 1: no capture time
            bytes.AddRange(new byte[2]); // Guid
            bytes.AddRange(BitConverter.GetBytes(3.5f)); // Pos.X
            bytes.AddRange(BitConverter.GetBytes(4.5f)); // Pos.Y
            bytes.Add(2); // State 2: capture time present
            bytes.AddRange(BitConverter.GetBytes(123456L)); // CaptureTime
            bytes.AddRange(BitConverter.GetBytes(30u)); // CaptureTotalDuration
            AssertParsed(0x4C002E, bytes.ToArray(), V550BattlegroundHandler.HandleMapObjectivesInit);
        }
    }
}
