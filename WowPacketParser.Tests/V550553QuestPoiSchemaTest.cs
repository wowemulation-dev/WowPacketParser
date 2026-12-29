using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550QuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550553QuestPoiSchemaTest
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
                ClientVersionBuild.V5_5_0_61735,
                ClientVersionBuild.V5_5_0_62044,
                ClientVersionBuild.V5_5_0_62232,
                ClientVersionBuild.V5_5_0_62959,
                ClientVersionBuild.V5_5_1_63311,
                ClientVersionBuild.V5_5_1_63698,
                ClientVersionBuild.V5_5_2_64068,
                ClientVersionBuild.V5_5_2_64481,
                ClientVersionBuild.V5_5_3_64802,
                ClientVersionBuild.V5_5_3_66128,
                ClientVersionBuild.V5_5_3_66509,
                ClientVersionBuild.V5_5_3_67509
            })
                yield return new TestCaseData(build);
        }

        private static int OpcodeBase(ClientVersionBuild build)
        {
            return build <= ClientVersionBuild.V5_5_0_62959 ? 0x500000 : 0x4F0000;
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
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), nameof(V550QuestHandler.HandleQuestPoiQueryResponse),
                Opcode.SMSG_QUEST_POI_QUERY_RESPONSE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), nameof(V550QuestHandler.HandleQuestPOIUpdateResponse),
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
            AssertParsed(build, bytes.ToArray(), OpcodeBase(build) + 0x1D, V550QuestHandler.HandleQuestPoiQueryResponse);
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
            AssertParsed(build, bytes.ToArray(), OpcodeBase(build) + 0x1F, V550QuestHandler.HandleQuestPOIUpdateResponse);
        }
    }
}
