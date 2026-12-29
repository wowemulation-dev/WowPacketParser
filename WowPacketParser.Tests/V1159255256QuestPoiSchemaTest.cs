using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550QuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159255256QuestPoiSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            foreach (var build in new[]
            {
                ClientVersionBuild.V2_5_5_65417,
                ClientVersionBuild.V2_5_5_65534,
                ClientVersionBuild.V2_5_5_65676,
                ClientVersionBuild.V2_5_5_65795,
                ClientVersionBuild.V2_5_5_65895,
                ClientVersionBuild.V2_5_5_66150,
                ClientVersionBuild.V2_5_5_66265,
                ClientVersionBuild.V2_5_5_66383,
                ClientVersionBuild.V2_5_5_66567,
                ClientVersionBuild.V2_5_5_66765,
                ClientVersionBuild.V2_5_5_67157,
                ClientVersionBuild.V2_5_5_67511,
                ClientVersionBuild.V2_5_5_67852,
                ClientVersionBuild.V2_5_5_68101,
                ClientVersionBuild.V2_5_6_68502,
                ClientVersionBuild.V2_5_6_68749,
                ClientVersionBuild.V2_5_6_68775,
                ClientVersionBuild.V2_5_6_68941,
                ClientVersionBuild.V2_5_6_69110,
                ClientVersionBuild.V2_5_6_69546,
                ClientVersionBuild.V2_5_6_69795,
                ClientVersionBuild.V2_5_6_70006
            })
                yield return new TestCaseData(build);
        }

        private static bool Is255(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V2_5_5_64796 && build <= ClientVersionBuild.V2_5_5_68101;
        }

        private static int Opcode4256(ClientVersionBuild build, int offset)
        {
            return (Is255(build) ? 0x610000 : 0x640000) + offset;
        }

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, int opcode, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestPoiQueryResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // NumPOIs
            bytes.AddRange(BitConverter.GetBytes(1u)); // QuestPOIData
            bytes.AddRange(BitConverter.GetBytes(2)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(1u)); // QuestPOIBlobData
            for (var i = 0; i < 12; ++i)
                bytes.AddRange(BitConverter.GetBytes(i + 1)); // BlobIndex .. SpawnTrackingID
            bytes.AddRange(BitConverter.GetBytes(1u)); // QuestPOIBlobPoint
            bytes.AddRange(BitConverter.GetBytes((short)1)); // X
            bytes.AddRange(BitConverter.GetBytes((short)2)); // Y
            bytes.AddRange(BitConverter.GetBytes((short)3)); // Z
            bytes.Add(0x80); // AlwaysAllowMergingBlobs
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x1D), V550QuestHandler.HandleQuestPoiQueryResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestPoiUpdateResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // SpawnTrackingCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // SpawnTrackingID
            bytes.AddRange(BitConverter.GetBytes(2)); // ObjectID
            bytes.AddRange(BitConverter.GetBytes(3)); // PhaseID
            bytes.AddRange(BitConverter.GetBytes(4)); // PhaseGroupID
            bytes.AddRange(BitConverter.GetBytes(5)); // PhaseUseFlags
            bytes.Add(0x80); // Visible
            AssertParsed(build, bytes.ToArray(), Opcode4256(build, 0x1F), V550QuestHandler.HandleQuestPOIUpdateResponse);
        }
    }
}
