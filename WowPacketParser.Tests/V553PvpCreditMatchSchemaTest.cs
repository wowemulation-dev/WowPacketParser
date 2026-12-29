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
using V550CombatHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CombatHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553PvpCreditMatchSchemaTest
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
        public void TestPvPCredit(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CombatHandler), "HandlePvPCredit",
                Opcode.SMSG_PVP_CREDIT), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(100)); // OriginalHonor
            bytes.AddRange(BitConverter.GetBytes(50)); // Honor
            bytes.AddRange(new byte[2]); // Target PackedGuid128 zero mask
            bytes.Add(3); // Rank
            bytes.Add(0x80); // ForceHonorable = bit7
            AssertParsed(build, 0x400028, bytes.ToArray(), V550CombatHandler.HandlePvPCredit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPoints(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleBattlegroundPoints",
                Opcode.SMSG_BATTLEGROUND_POINTS), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes((short)123)); // Points
            bytes.Add(0x80); // Team = bit7
            AssertParsed(build, 0x40002C, bytes.ToArray(), V550BattlegroundHandler.HandleBattlegroundPoints);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvpMatchInitialize(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandlePvpMatchInitialize",
                Opcode.SMSG_PVP_MATCH_INITIALIZE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // MapID
            bytes.Add(1); // State
            bytes.AddRange(BitConverter.GetBytes(1000L)); // StartTime
            bytes.AddRange(BitConverter.GetBytes(2000L)); // Duration
            bytes.Add(2); // ArenaFaction
            bytes.AddRange(BitConverter.GetBytes(7u)); // BattlemasterListID
            bytes.Add(0xC0); // Registered=true, AffectsRating=true, HasDeserterPenalty=false
            AssertParsed(build, 0x400034, bytes.ToArray(), V550BattlegroundHandler.HandlePvpMatchInitialize);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvpMatchInitializeWithDeserterPenalty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandlePvpMatchInitialize",
                Opcode.SMSG_PVP_MATCH_INITIALIZE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // MapID
            bytes.Add(1); // State
            bytes.AddRange(BitConverter.GetBytes(1000L)); // StartTime
            bytes.AddRange(BitConverter.GetBytes(2000L)); // Duration
            bytes.Add(2); // ArenaFaction
            bytes.AddRange(BitConverter.GetBytes(7u)); // BattlemasterListID
            bytes.Add(0xE0); // Registered=true, AffectsRating=true, HasDeserterPenalty=true
            bytes.AddRange(BitConverter.GetBytes(-10)); // PersonalRatingChange
            bytes.AddRange(BitConverter.GetBytes(1234)); // QueuePenaltySpellID
            bytes.AddRange(BitConverter.GetBytes(600)); // QueuePenaltyDuration
            AssertParsed(build, 0x400034, bytes.ToArray(), V550BattlegroundHandler.HandlePvpMatchInitialize);
        }
    }
}
