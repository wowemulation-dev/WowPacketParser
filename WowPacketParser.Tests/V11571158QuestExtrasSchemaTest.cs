using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V440NpcHandler = WowPacketParserModule.V4_4_0_54481.Parsers.NpcHandler;
using V440QuestHandler = WowPacketParserModule.V4_4_0_54481.Parsers.QuestHandler;
using V550NpcHandler = WowPacketParserModule.V5_5_0_61735.Parsers.NpcHandler;
using V550QuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V11571158QuestExtrasSchemaTest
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

        private static bool UsesV550(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V1_15_7_62797;
        }

        private static int OpcodeBase(ClientVersionBuild build)
        {
            return Is1158(build) ? 0x4F0000 : 0x500000;
        }

        private static Type NpcHandlerType(ClientVersionBuild build)
        {
            return UsesV550(build) ? typeof(V550NpcHandler) : typeof(V440NpcHandler);
        }

        private static Type QuestHandlerType(ClientVersionBuild build)
        {
            return UsesV550(build) ? typeof(V550QuestHandler) : typeof(V440QuestHandler);
        }

        private static void AppendBitFields(List<byte> bytes, params (uint Value, int Bits)[] fields)
        {
            var current = 0;
            var count = 0;
            foreach (var (value, bits) in fields)
            {
                for (var i = bits - 1; i >= 0; --i)
                {
                    current = (current << 1) | (int)((value >> i) & 1);
                    if (++count == 8)
                    {
                        bytes.Add((byte)current);
                        current = 0;
                        count = 0;
                    }
                }
            }

            if (count != 0)
                bytes.Add((byte)(current << (8 - count)));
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
        public void TestQuestExtraHandlerRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(NpcHandlerType(build), "HandleGossipOptionNPCInteraction",
                Opcode.SMSG_GOSSIP_OPTION_NPC_INTERACTION), Is.True);
            string requestMethod = UsesV550(build) ? "HandleQuestGiverRequestItems" : "HandleQuestGiverRequestItems441";
            Assert.That(HasRegisteredParser(QuestHandlerType(build), requestMethod,
                Opcode.SMSG_QUEST_GIVER_REQUEST_ITEMS), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipOptionNpcInteraction(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GossipGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1)); // GossipNpcOptionID
            bytes.Add(0x00); // hasFriendshipFactionID = false
            AssertParsed(build, bytes.ToArray(), OpcodeBase(build) + 0x28,
                UsesV550(build) ? V550NpcHandler.HandleGossipOptionNPCInteraction : V440NpcHandler.HandleGossipOptionNPCInteraction);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverRequestItems(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // CollectCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // CurrencyCount
            bytes.AddRange(new byte[2]); // QuestGiverGUID PackedGuid128
            for (var i = 0; i < 3; ++i)
                bytes.AddRange(BitConverter.GetBytes(0)); // QuestFlags[0..2]
            if (Is1158(build))
                bytes.AddRange(BitConverter.GetBytes(0u)); // QuestFlags[3]
            bytes.AddRange(BitConverter.GetBytes(0)); // StatusFlags
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(0)); // EmoteDelay
            bytes.AddRange(BitConverter.GetBytes(0)); // EmoteType
            bytes.AddRange(BitConverter.GetBytes(0)); // SuggestedPartyMembers
            bytes.AddRange(BitConverter.GetBytes(0)); // MoneyToGet
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestInfoID
            bytes.Add(0x00); // AutoLaunched / ResetByScheduler bits
            bytes.AddRange(BitConverter.GetBytes(0)); // second QuestGiverCreatureID
            bytes.AddRange(BitConverter.GetBytes(0u)); // ConditionalCompletionTextCount
            AppendBitFields(bytes, (0u, 9), (0u, 12)); // QuestTitleLen, CompletionTextLen
            AssertParsed(build, bytes.ToArray(), OpcodeBase(build) + 0x13,
                UsesV550(build) ? V550QuestHandler.HandleQuestGiverRequestItems : V440QuestHandler.HandleQuestGiverRequestItems441);
        }
    }
}
