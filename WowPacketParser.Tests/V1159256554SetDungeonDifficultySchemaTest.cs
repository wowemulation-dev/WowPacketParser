using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550InstanceHandler = WowPacketParserModule.V5_5_0_61735.Parsers.InstanceHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159256554SetDungeonDifficultySchemaTest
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

        private static void AssertRegisteredFor(Opcode opcode)
        {
            var method = typeof(V550InstanceHandler).GetMethod("HandleSetDungeonDifficulty", BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            var opcodes = method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Select(attr => attr.Opcode)
                .ToList();
            Assert.That(opcodes, Does.Contain(opcode));
        }

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            var packet = new Packet(bytes, 0x460151, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(ModernBuilds))]
        public void TestModernDifficultyReadsUInt16(ClientVersionBuild build)
        {
            AssertRegisteredFor(Opcode.SMSG_SET_DUNGEON_DIFFICULTY);
            AssertRegisteredFor(Opcode.CMSG_SET_DUNGEON_DIFFICULTY);
            AssertParsed(build, BitConverter.GetBytes((ushort)2), V550InstanceHandler.HandleSetDungeonDifficulty);
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestOldDifficultyReadsInt32(ClientVersionBuild build)
        {
            AssertParsed(build, BitConverter.GetBytes(2), V550InstanceHandler.HandleSetDungeonDifficulty);
        }
    }
}
