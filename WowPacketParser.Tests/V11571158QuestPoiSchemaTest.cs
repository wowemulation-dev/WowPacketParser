using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V440QuestHandler = WowPacketParserModule.V4_4_0_54481.Parsers.QuestHandler;
using V550QuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V11571158QuestPoiSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_7_60141,
                ClientVersionBuild.V1_15_7_60191,
                ClientVersionBuild.V1_15_7_60277,
                ClientVersionBuild.V1_15_7_60663,
                ClientVersionBuild.V1_15_7_60932,
                ClientVersionBuild.V1_15_7_61124,
                ClientVersionBuild.V1_15_7_61186,
                ClientVersionBuild.V1_15_7_61257,
                ClientVersionBuild.V1_15_7_61582,
                ClientVersionBuild.V1_15_7_62797,
                ClientVersionBuild.V1_15_7_62915,
                ClientVersionBuild.V1_15_7_63306,
                ClientVersionBuild.V1_15_7_63696,
                ClientVersionBuild.V1_15_8_63829,
                ClientVersionBuild.V1_15_8_64057,
                ClientVersionBuild.V1_15_8_64130,
                ClientVersionBuild.V1_15_8_64858,
                ClientVersionBuild.V1_15_8_64907,
                ClientVersionBuild.V1_15_8_66129,
                ClientVersionBuild.V1_15_8_66564
            })
                yield return new TestCaseData(build);
        }

        private static bool Is1158(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V1_15_8_63829;
        }

        private static int OpcodeBase(ClientVersionBuild build)
        {
            return Is1158(build) ? 0x4F0000 : 0x500000;
        }

        private static Type QuestHandlerType(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V1_15_7_62797
                ? typeof(V550QuestHandler)
                : typeof(V440QuestHandler);
        }

        private static Action<Packet> QueryHandler(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V1_15_7_62797
                ? V550QuestHandler.HandleQuestPoiQueryResponse
                : V440QuestHandler.HandleQuestPoiQueryResponse;
        }

        private static Action<Packet> UpdateHandler(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V1_15_7_62797
                ? V550QuestHandler.HandleQuestPOIUpdateResponse
                : V440QuestHandler.HandleQuestPOIUpdateResponse;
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

        private static bool HasRegisteredParser(Type type, string methodName, Opcode opcode)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestPoiHandlerRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var type = QuestHandlerType(build);
            Assert.That(HasRegisteredParser(type, "HandleQuestPoiQueryResponse",
                Opcode.SMSG_QUEST_POI_QUERY_RESPONSE), Is.True);
            Assert.That(HasRegisteredParser(type, "HandleQuestPOIUpdateResponse",
                Opcode.SMSG_QUEST_POI_UPDATE_RESPONSE), Is.True);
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
            AssertParsed(build, bytes.ToArray(), OpcodeBase(build) + 0x1D, QueryHandler(build));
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
            AssertParsed(build, bytes.ToArray(), OpcodeBase(build) + 0x1F, UpdateHandler(build));
        }
    }
}
