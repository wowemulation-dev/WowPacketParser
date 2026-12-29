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

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553DifficultyChangeSchemaTest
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

        private static void AssertDifficulty(ClientVersionBuild build, byte[] bytes)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GroupHandler), "HandleChangePlayerDifficultyResult",
                Opcode.SMSG_CHANGE_PLAYER_DIFFICULTY_RESULT), Is.True);
            AssertParsed(build, 0x4E000C, bytes, V550GroupHandler.HandleChangePlayerDifficultyResult);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDifficultyCooldown(ClientVersionBuild build)
        {
            var bytes = new byte[9];
            bytes[0] = 0x08; // Result = 0 (Cooldown), InCombat = true
            AssertDifficulty(build, bytes);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDifficultyLoadingScreenEnable(ClientVersionBuild build)
        {
            var bytes = new byte[9];
            bytes[0] = 0x60; // Result = 6 (LoadingScreenEnable), Unused = false
            AssertDifficulty(build, bytes);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDifficultyMapDifficultyConditionNotSatisfied(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0x80); // Result = 8
            bytes.AddRange(BitConverter.GetBytes(42));
            AssertDifficulty(build, bytes.ToArray());
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDifficultyPlayerAlreadyLocked(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0x90); // Result = 9
            bytes.AddRange(new byte[2]); // PlayerGUID PackedGuid128 zero mask
            AssertDifficulty(build, bytes.ToArray());
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDifficultySuccess(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0xC0); // Result = 12
            bytes.AddRange(BitConverter.GetBytes(1)); // MapID
            bytes.AddRange(BitConverter.GetBytes(2)); // DifficultyID
            AssertDifficulty(build, bytes.ToArray());
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDifficultyDefaultResult(ClientVersionBuild build)
        {
            AssertDifficulty(build, new byte[] { 0x10 }); // Result = 1, no trailing fields
        }
    }
}
