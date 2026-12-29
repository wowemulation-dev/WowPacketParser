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
    public class QuestItemUsabilitySchemaTest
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
                ClientVersionBuild.V1_15_7_60277,
                ClientVersionBuild.V1_15_7_61124,
                ClientVersionBuild.V1_15_7_62797,
                ClientVersionBuild.V1_15_7_63696,
                ClientVersionBuild.V1_15_8_63829,
                ClientVersionBuild.V1_15_8_64057,
                ClientVersionBuild.V1_15_8_64130,
                ClientVersionBuild.V1_15_8_64858,
                ClientVersionBuild.V1_15_8_64907,
                ClientVersionBuild.V1_15_8_66129,
                ClientVersionBuild.V1_15_8_66564,
                ClientVersionBuild.V1_15_9_69722,
                ClientVersionBuild.V2_5_5_65417,
                ClientVersionBuild.V2_5_5_65795,
                ClientVersionBuild.V2_5_5_66567,
                ClientVersionBuild.V2_5_5_68101,
                ClientVersionBuild.V2_5_6_68502,
                ClientVersionBuild.V2_5_6_70006,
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
                ClientVersionBuild.V5_5_3_67509,
                ClientVersionBuild.V5_5_4_70032
            })
                yield return new TestCaseData(build);
        }

        private static bool UsesV550(ClientVersionBuild build)
        {
            return !(build >= ClientVersionBuild.V1_15_7_60141 && build <= ClientVersionBuild.V1_15_7_61582);
        }

        private static Type QuestHandlerType(ClientVersionBuild build)
        {
            return UsesV550(build) ? typeof(V550QuestHandler) : typeof(V440QuestHandler);
        }

        private static Action<Packet> Handler(ClientVersionBuild build)
        {
            return UsesV550(build)
                ? V550QuestHandler.HandleQuestItemUsabilityResponse
                : V440QuestHandler.HandleQuestItemUsabilityResponse;
        }

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, 0x640002, DateTime.UtcNow,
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
        public void TestQuestItemUsabilityRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(QuestHandlerType(build), "HandleQuestItemUsabilityResponse",
                Opcode.SMSG_QUEST_ITEM_USABILITY_RESPONSE), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestItemUsabilityResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // TargetGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1u)); // ItemGUIDCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // UsabilityCount
            bytes.AddRange(new byte[2]); // ItemGUID PackedGuid128
            bytes.Add(0x80); // Usable bit = true
            AssertParsed(build, bytes.ToArray(), Handler(build));
        }
    }
}
