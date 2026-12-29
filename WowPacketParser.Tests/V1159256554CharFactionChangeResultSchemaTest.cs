using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550CharacterHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CharacterHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159256554CharFactionChangeResultSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<ClientVersionBuild> ModernBuilds()
        {
            yield return ClientVersionBuild.V1_15_8_63829;
            yield return ClientVersionBuild.V5_5_3_64802;
            yield return ClientVersionBuild.V1_15_9_69722;
            yield return ClientVersionBuild.V2_5_6_68502;
            yield return ClientVersionBuild.V2_5_6_70006;
            yield return ClientVersionBuild.V5_5_4_70032;
        }

        private static IEnumerable<ClientVersionBuild> OldBuilds()
        {
            yield return ClientVersionBuild.V5_5_2_64068;
        }

        private static bool HasRegisteredParser(Opcode opcode)
        {
            var method = typeof(V550CharacterHandler).GetMethod("HandleCharFactionChangeResult", BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        private static byte[] BuildPacket(bool modernResult, bool hasDisplay)
        {
            var bytes = new List<byte>();
            if (modernResult)
                bytes.AddRange(BitConverter.GetBytes(0x12345678u));
            else
                bytes.Add(7);

            bytes.Add(0); // Guid low mask
            bytes.Add(0); // Guid high mask

            if (!hasDisplay)
            {
                bytes.Add(0x00); // HasDisplayInfo bit7 clear
                return bytes.ToArray();
            }

            bytes.Add(0x80); // HasDisplayInfo bit7 set; lower bits discarded by ResetBitReader
            bytes.Add(4 << 2); // name length 4 in bits 7..2
            bytes.Add(1); // SexID
            bytes.Add(2); // RaceID
            bytes.AddRange(BitConverter.GetBytes(2u)); // CustomizationsCount
            bytes.AddRange(Encoding.ASCII.GetBytes("Test"));
            bytes.AddRange(BitConverter.GetBytes(100u));
            bytes.AddRange(BitConverter.GetBytes(200u));
            bytes.AddRange(BitConverter.GetBytes(101u));
            bytes.AddRange(BitConverter.GetBytes(201u));
            return bytes.ToArray();
        }

        private static void AssertParsed(ClientVersionBuild build, Opcode opcode, byte[] bytes)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(opcode), Is.True);
            var packet = new Packet(bytes, 0x460260, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550CharacterHandler.HandleCharFactionChangeResult(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(ModernBuilds))]
        public void TestModernResultWithDisplay(ClientVersionBuild build)
        {
            AssertParsed(build, Opcode.SMSG_CHAR_FACTION_CHANGE_RESULT, BuildPacket(true, true));
        }

        [TestCaseSource(nameof(ModernBuilds))]
        public void TestModernResultWithoutDisplay(ClientVersionBuild build)
        {
            AssertParsed(build, Opcode.SMSG_CHAR_FACTION_CHANGE_RESULT, BuildPacket(true, false));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestOldResultWithDisplay(ClientVersionBuild build)
        {
            AssertParsed(build, Opcode.SMSG_CHAR_FACTION_CHANGE_RESULT, BuildPacket(false, true));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestOldResultWithoutDisplay(ClientVersionBuild build)
        {
            AssertParsed(build, Opcode.SMSG_CHAR_FACTION_CHANGE_RESULT, BuildPacket(false, false));
        }
    }
}
