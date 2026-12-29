using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1132CombatLogHandler = WowPacketParserModule.V1_13_2_31446.Parsers.CombatLogHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1132SpellNonMeleeLogTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestSpellNonMeleeDamageLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Me PackedGuid128
            bytes.AddRange(new byte[2]); // CasterGUID PackedGuid128
            bytes.AddRange(new byte[2]); // CastID PackedGuid128
            bytes.AddRange(new byte[20]); // SpellID, SpellXSpellVisualID, Damage, OriginalDamage, OverKill
            bytes.Add(0); // SchoolMask
            bytes.AddRange(new byte[12]); // Absorbed, Resisted, ShieldBlock
            bytes.Add(0); // Periodic bit + 7-bit Flags
            bytes.Add(0); // HasDebugData, HasLogData, HasContentTuning bits

            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes.ToArray(), 0x2C32, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            V1132CombatLogHandler.HandleSpellNonMeleeDmgLog(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
