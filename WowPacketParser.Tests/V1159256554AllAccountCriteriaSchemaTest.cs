using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550AchievementHandler = WowPacketParserModule.V5_5_0_61735.Parsers.AchievementHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159256554AllAccountCriteriaSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<ClientVersionBuild> Builds()
        {
            yield return ClientVersionBuild.V5_5_3_64802;
            yield return ClientVersionBuild.V1_15_8_66564;
            yield return ClientVersionBuild.V1_15_9_69722;
            yield return ClientVersionBuild.V2_5_6_68502;
            yield return ClientVersionBuild.V2_5_6_70006;
            yield return ClientVersionBuild.V5_5_4_70032;
        }

        private static bool HasRegisteredParser(Opcode opcode)
        {
            var method = typeof(V550AchievementHandler).GetMethod("HandleAllAchievementCriteriaDataAccount", BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        private static void AddCriteriaProgress(List<byte> bytes, bool hasDynamicId)
        {
            bytes.AddRange(BitConverter.GetBytes(42)); // CriteriaID
            bytes.AddRange(BitConverter.GetBytes(123456789UL)); // Quantity
            bytes.Add(0); // Guid low mask
            bytes.Add(0); // Guid high mask
            bytes.AddRange(BitConverter.GetBytes(7)); // Unused_10_1_5
            bytes.AddRange(BitConverter.GetBytes(9)); // Flags
            bytes.AddRange(BitConverter.GetBytes(1000)); // CurrentTime packed time
            bytes.AddRange(BitConverter.GetBytes(100L)); // ElapsedTime
            bytes.AddRange(BitConverter.GetBytes(200L)); // CreationTime
            bytes.Add((byte)(hasDynamicId ? 0x80 : 0x00)); // HasDynamicID bit7
            if (hasDynamicId)
                bytes.AddRange(BitConverter.GetBytes(999UL)); // DynamicID
        }

        private static byte[] BuildPacket()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // ProgressCount
            AddCriteriaProgress(bytes, false);
            AddCriteriaProgress(bytes, true);
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAllAccountCriteriaSchema(ClientVersionBuild build)
        {
            var bytes = BuildPacket();
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(Opcode.SMSG_ALL_ACCOUNT_CRITERIA), Is.True);

            var packet = new Packet(bytes, 0x460005, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550AchievementHandler.HandleAllAchievementCriteriaDataAccount(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
