using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ClassicQueryHandler = WowPacketParserModule.V1_13_2_31446.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QuestQueryHandler132Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildQuestQueryResponse132()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(BitConverter.GetBytes(0)); // Quest ID
            bytes.AddRange(new byte[106 * 4]); // fixed fields through AreaGroupID (3 flags, 7 portrait fields)
            bytes.AddRange(BitConverter.GetBytes(0)); // TimeAllowed (int32 in 1.13.2)
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectiveCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // AllowableRaces
            bytes.AddRange(BitConverter.GetBytes(0)); // TreasurePickerID
            bytes.AddRange(BitConverter.GetBytes(0)); // Expansion
            bytes.AddRange(new byte[12]); // 89 length bits, no ResetByScheduler
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        public void TestQuestQueryResponse132Schema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse132();
            var packet = new Packet(bytes, 0x2a95, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicQueryHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
