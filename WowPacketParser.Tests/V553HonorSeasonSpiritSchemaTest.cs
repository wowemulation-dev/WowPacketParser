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
    public class V553HonorSeasonSpiritSchemaTest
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
        public void TestInspectHonorStats(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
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
            AssertParsed(build, 0x400011, bytes.ToArray(), V550CharacterHandler.HandleInspectHonorStats);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSeasonInfo(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleSeasonInfo",
                Opcode.SMSG_SEASON_INFO), Is.True);

            var bytes = new List<byte>();
            for (int value = 1; value <= 7; value++)
                bytes.AddRange(BitConverter.GetBytes(value));
            bytes.Add(0xE0); // bit7 WeeklyRewardChestsEnabled, bit6 CurrentArenaSeasonUsesTeams, bit5 PreviousArenaSeasonUsesTeams
            AssertParsed(build, 0x3A005B, bytes.ToArray(), V550BattlegroundHandler.HandleSeasonInfo);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAreaSpiritHealerTime(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleAreaSpiritHealerTime",
                Opcode.SMSG_AREA_SPIRIT_HEALER_TIME), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // HealerGuid PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(60u)); // TimeLeft
            AssertParsed(build, 0x3A01E3, bytes.ToArray(), V550BattlegroundHandler.HandleAreaSpiritHealerTime);
        }
    }
}
