using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550IslandHandler = WowPacketParserModule.V5_5_0_61735.Parsers.IslandHandler;
using V550ScenarioHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ScenarioHandler;
using V550TraitHandler = WowPacketParserModule.V5_5_0_61735.Parsers.TraitHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159256554IslandScenarioTraitSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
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
        public void TestIslandAzeriteGainRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550IslandHandler), "HandleIslandAzeriteGain",
                Opcode.SMSG_ISLAND_AZERITE_GAIN), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestIslandAzeriteGain(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(25)); // Gain
            bytes.AddRange(new byte[2]); // PlayerGuid zero mask
            bytes.AddRange(new byte[2]); // SourceGuid zero mask
            bytes.AddRange(BitConverter.GetBytes(77u)); // SourceID
            var data = bytes.ToArray();
            var packet = new Packet(data, 0x46020A, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550IslandHandler.HandleIslandAzeriteGain(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestScenarioShowCriteriaRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550ScenarioHandler), "HandleScenarioShowCriteria",
                Opcode.SMSG_SCENARIO_SHOW_CRITERIA), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestScenarioShowCriteria(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var data = new byte[] { 0x80 };
            var packet = new Packet(data, 0x4602B6, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550ScenarioHandler.HandleScenarioShowCriteria(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestTraitConfigCommitFailedRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550TraitHandler), "ReadTraitsCommitConfigFailed",
                Opcode.SMSG_TRAIT_CONFIG_COMMIT_FAILED), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestTraitConfigCommitFailed(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(10)); // ConfigID
            bytes.AddRange(BitConverter.GetBytes(20u)); // SpellID
            bytes.Add(0x50); // Reason high nibble
            var data = bytes.ToArray();
            var packet = new Packet(data, 0x460075, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550TraitHandler.ReadTraitsCommitConfigFailed(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }
    }
}
