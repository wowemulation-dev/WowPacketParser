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

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553BattlegroundStateRatingSchemaTest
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
            var method = typeof(V550BattlegroundHandler).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPlayerPositions(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandleBattlegroundPlayerPositions",
                Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2)); // Count
            for (byte i = 0; i < 2; i++)
            {
                bytes.AddRange(new byte[2]); // Guid PackedGuid128 zero mask
                bytes.AddRange(BitConverter.GetBytes(1.5f + i)); // Pos.X
                bytes.AddRange(BitConverter.GetBytes(2.5f + i)); // Pos.Y
                bytes.Add((byte)(10 + i)); // IconID
                bytes.Add((byte)(20 + i)); // ArenaSlot
            }
            AssertParsed(build, 0x400006, bytes.ToArray(), V550BattlegroundHandler.HandleBattlegroundPlayerPositions);
        }

        private static byte[] BuildCapturePoint(byte state)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Guid PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(3.5f)); // Pos.X
            bytes.AddRange(BitConverter.GetBytes(4.5f)); // Pos.Y
            bytes.Add(state); // State
            if (state == 2 || state == 3)
            {
                bytes.AddRange(BitConverter.GetBytes(123456L)); // CaptureTime
                bytes.AddRange(BitConverter.GetBytes(30u)); // CaptureTotalDuration
            }
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUpdateCapturePointNoTime(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandleUpdateCapturePoint",
                Opcode.SMSG_UPDATE_CAPTURE_POINT), Is.True);
            AssertParsed(build, 0x400007, BuildCapturePoint(1), V550BattlegroundHandler.HandleUpdateCapturePoint);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUpdateCapturePointWithTime(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandleUpdateCapturePoint",
                Opcode.SMSG_UPDATE_CAPTURE_POINT), Is.True);
            AssertParsed(build, 0x400007, BuildCapturePoint(2), V550BattlegroundHandler.HandleUpdateCapturePoint);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRatedPvpInfo(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandleRatedPvPInfo",
                Opcode.SMSG_RATED_PVP_INFO), Is.True);

            var bytes = new List<byte>();
            for (int bracket = 0; bracket < 9; bracket++)
            {
                for (int field = 0; field < 18; field++)
                    bytes.AddRange(BitConverter.GetBytes(bracket * 100 + field));
                bytes.Add((byte)bracket); // BestSeasonPvpTierEnum
                bytes.Add((byte)(bracket % 2 == 0 ? 0x80 : 0x00)); // Disqualified bit7
            }
            AssertParsed(build, 0x40000F, bytes.ToArray(), V550BattlegroundHandler.HandleRatedPvPInfo);
        }
    }
}
