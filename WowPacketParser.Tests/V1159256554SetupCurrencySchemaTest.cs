using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550CurrencyHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CurrencyHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159256554SetupCurrencySchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<ClientVersionBuild> OldLayoutBuilds()
        {
            yield return ClientVersionBuild.V5_5_1_63698;
            yield return ClientVersionBuild.V5_5_2_64068;
            yield return ClientVersionBuild.V1_15_7_63696;
        }

        private static IEnumerable<ClientVersionBuild> NewLayoutBuilds()
        {
            yield return ClientVersionBuild.V5_5_3_64802;
            yield return ClientVersionBuild.V1_15_8_63829;
            yield return ClientVersionBuild.V1_15_8_66564;
            yield return ClientVersionBuild.V1_15_9_69722;
            yield return ClientVersionBuild.V2_5_6_68502;
            yield return ClientVersionBuild.V2_5_6_70006;
            yield return ClientVersionBuild.V5_5_4_70032;
        }

        private static bool HasRegisteredParser(Opcode opcode)
        {
            var method = typeof(V550CurrencyHandler).GetMethod("HandleSetupCurrency", BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        private static void AddRecord(List<byte> bytes, bool newLayout, bool allFlags)
        {
            bytes.AddRange(BitConverter.GetBytes(100u)); // Type
            bytes.AddRange(BitConverter.GetBytes(200u)); // Quantity

            var bits = (byte)(allFlags ? 0xFE : 0x00); // bits 7..1 are the seven presence flags
            if (newLayout)
            {
                bytes.Add(0x1F); // Flags byte
                bytes.Add(bits);
            }
            else
            {
                bytes.Add(bits); // bit0 is the high bit of the 5-bit Flags field
                bytes.Add(0x00); // remaining bits 7..4 of the 5-bit Flags field
            }

            if (!allFlags)
                return;

            bytes.AddRange(BitConverter.GetBytes(11u)); // WeeklyQuantity
            bytes.AddRange(BitConverter.GetBytes(12u)); // MaxWeeklyQuantity
            bytes.AddRange(BitConverter.GetBytes(13u)); // TrackedQuantity
            bytes.AddRange(BitConverter.GetBytes(14u)); // MaxQuantity
            bytes.AddRange(BitConverter.GetBytes(15)); // TotalEarned
            bytes.AddRange(BitConverter.GetBytes(16L)); // NextRechargeTime
            bytes.AddRange(BitConverter.GetBytes(17L)); // RechargeCyclicStartTime
        }

        private static byte[] BuildPacket(bool newLayout)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2));
            AddRecord(bytes, newLayout, false);
            AddRecord(bytes, newLayout, true);
            return bytes.ToArray();
        }

        private static void AssertParsed(ClientVersionBuild build, bool newLayout)
        {
            var bytes = BuildPacket(newLayout);
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(Opcode.SMSG_SETUP_CURRENCY), Is.True);

            var packet = new Packet(bytes, 0x460007, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550CurrencyHandler.HandleSetupCurrency(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(OldLayoutBuilds))]
        public void TestOldSetupCurrencyLayout(ClientVersionBuild build)
        {
            AssertParsed(build, false);
        }

        [TestCaseSource(nameof(NewLayoutBuilds))]
        public void TestNewSetupCurrencyLayout(ClientVersionBuild build)
        {
            AssertParsed(build, true);
        }
    }
}
