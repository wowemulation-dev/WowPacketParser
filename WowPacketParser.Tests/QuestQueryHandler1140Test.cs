using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using TbcQueryHandler = WowPacketParserModule.V2_5_1_38835.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QuestQueryHandler1140Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildQuestQueryResponse1140()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(BitConverter.GetBytes(0)); // Quest ID
            bytes.AddRange(new byte[107 * 4]); // fixed fields including PortraitGiverModelSceneID
            bytes.AddRange(BitConverter.GetBytes(0)); // TimeAllowed (int32)
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectiveCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // AllowableRaces
            bytes.AddRange(BitConverter.GetBytes(0)); // TreasurePickerID
            bytes.AddRange(BitConverter.GetBytes(0)); // Expansion
            bytes.AddRange(new byte[12]); // 89 length bits, no ResetByScheduler
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        [TestCase(ClientVersionBuild.V1_14_1_40962)]
        [TestCase(ClientVersionBuild.V1_14_1_42032)]
        [TestCase(ClientVersionBuild.V1_14_2_42214)]
        [TestCase(ClientVersionBuild.V1_14_2_42597)]
        [TestCase(ClientVersionBuild.V1_14_3_43154)]
        [TestCase(ClientVersionBuild.V1_14_3_49821)]
        public void TestQuestQueryResponse1140Schema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildQuestQueryResponse1140();
            var packet = new Packet(bytes, 0x2a96, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            TbcQueryHandler.HandleQuestQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
