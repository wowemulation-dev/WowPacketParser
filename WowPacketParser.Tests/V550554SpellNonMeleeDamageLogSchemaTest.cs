using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550CombatLogHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CombatLogHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550554SpellNonMeleeDamageLogSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63311);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static byte[] BuildPacket(ClientVersionBuild build, bool debugData = false)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[6]); // 3 zero PackedGuid128 masks
            for (var i = 0; i < 5; ++i)
                bytes.AddRange(BitConverter.GetBytes((uint)(10 + i)));
            bytes.Add(0x01); // SchoolMask
            bytes.AddRange(BitConverter.GetBytes(100)); // Absorbed
            bytes.AddRange(BitConverter.GetBytes(50)); // Resisted
            bytes.AddRange(BitConverter.GetBytes(25)); // ShieldBlock
            if (build == ClientVersionBuild.V5_5_4_70032)
                bytes.AddRange(BitConverter.GetBytes((uint)777)); // ReflectingSpellID
            bytes.AddRange(BitConverter.GetBytes(0x200)); // Flags
            bytes.Add(debugData ? (byte)0x40 : (byte)0x00); // Periodic, HasDebugData, HasLogData, HasContentTuning
            if (debugData)
            {
                for (var i = 0; i < 10; ++i)
                    bytes.AddRange(BitConverter.GetBytes((float)(i + 1)));
            }
            return bytes.ToArray();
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
        public void TestSpellNonMeleeDamageLogRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CombatLogHandler), "HandleSpellNonMeleeDmgLog",
                Opcode.SMSG_SPELL_NON_MELEE_DAMAGE_LOG), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellNonMeleeDamageLog(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPacket(build);
            var packet = new Packet(bytes, 0x660021, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550CombatLogHandler.HandleSpellNonMeleeDmgLog(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellNonMeleeDamageLogDebugData(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPacket(build, true);
            var packet = new Packet(bytes, 0x660021, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550CombatLogHandler.HandleSpellNonMeleeDmgLog(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
