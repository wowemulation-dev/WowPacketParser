using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550QuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;
using V550NpcHandler = WowPacketParserModule.V5_5_0_61735.Parsers.NpcHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550QuestValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet NewPacket(byte[] bytes, int opcode)
        {
            return new Packet(bytes, opcode, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, int opcode, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = NewPacket(bytes, opcode);
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_65417);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_68101);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static IEnumerable<TestCaseData> WideBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_65417);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_68101);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        [TestCaseSource(nameof(WideBuilds))]
        public void TestQuestUpdateAddCreditWide(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // VictimGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(0)); // ObjectID
            bytes.AddRange(BitConverter.GetBytes((ushort)0)); // Count
            bytes.AddRange(BitConverter.GetBytes((ushort)0)); // Required
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectiveType (32-bit in these states)
            AssertParsed(build, bytes.ToArray(), 0x64000C, V550QuestHandler.HandleQuestUpdateAddCredit);
        }

        [Test]
        public void TestQuestUpdateAddCreditLegacy550()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]);
            bytes.AddRange(BitConverter.GetBytes(0));
            bytes.AddRange(BitConverter.GetBytes(0));
            bytes.AddRange(BitConverter.GetBytes((ushort)0));
            bytes.AddRange(BitConverter.GetBytes((ushort)0));
            bytes.Add(0);
            AssertParsed(ClientVersionBuild.V5_5_0_61735, bytes.ToArray(), 0x64000C, V550QuestHandler.HandleQuestUpdateAddCredit);
        }

        [TestCaseSource(nameof(WideBuilds))]
        public void TestQuestUpdateAddCreditSimpleWide(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(0)); // ObjectID
            bytes.AddRange(BitConverter.GetBytes(0u)); // ObjectiveType
            AssertParsed(build, bytes.ToArray(), 0x64000D, V550QuestHandler.HandleQuestUpdateAddCreditSimple);
        }

        [Test]
        public void TestQuestUpdateAddCreditSimpleLegacy550()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0));
            bytes.AddRange(BitConverter.GetBytes(0));
            bytes.Add(0);
            AssertParsed(ClientVersionBuild.V5_5_0_61735, bytes.ToArray(), 0x64000D, V550QuestHandler.HandleQuestUpdateAddCreditSimple);
        }

        [TestCaseSource(nameof(WideBuilds))]
        public void TestQuestPushResultWide(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // SenderGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // Result (32-bit)
            bytes.Add(0); // 9-bit QuestTitle length
            bytes.Add(0); // second byte for 9-bit length
            AssertParsed(build, bytes.ToArray(), 0x640010, V550QuestHandler.HandleQuestPushResult);
        }

        [Test]
        public void TestQuestPushResultLegacy550()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // SenderGUID
            bytes.Add(0); // Result (byte)
            bytes.Add(0); // 9-bit QuestTitle length
            bytes.Add(0); // second byte for 9-bit length
            AssertParsed(ClientVersionBuild.V5_5_0_61735, bytes.ToArray(), 0x640010, V550QuestHandler.HandleQuestPushResult);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestCompletionNpcResponseEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, BitConverter.GetBytes(0), 0x640001, V550QuestHandler.HandleQuestCompletionNPCResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestCompletionNpcResponseOneNoNpc(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestCount
            bytes.AddRange(BitConverter.GetBytes(0)); // QuestID
            bytes.AddRange(BitConverter.GetBytes(0)); // NpcCount = 0
            AssertParsed(build, bytes.ToArray(), 0x640001, V550QuestHandler.HandleQuestCompletionNPCResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverInvalidQuest(ClientVersionBuild build)
        {
            // Reason, ContributionRewardID, one bit plus 9-bit length in two bytes, zero-length string.
            AssertParsed(build, new byte[10], 0x640005, V550QuestHandler.HandleQuestGiverInvalidQuest);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipMessageEmpty(ClientVersionBuild build)
        {
            // Guid, five Int32 values, two flag bits, zero options/quests, zero text lengths.
            AssertParsed(build, new byte[23], 0x640018, V550NpcHandler.HandleNpcGossip);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverQuestListEmpty(ClientVersionBuild build)
        {
            // Guid, two UInt32 greeting fields, zero quest count, 11-bit greeting length.
            AssertParsed(build, new byte[16], 0x64001A, V550QuestHandler.HandleQuestgiverQuestList);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverRequestItems(ClientVersionBuild build)
        {
            // Main request struct plus second creature ID, conditional count, 9-bit and 12-bit string lengths.
            AssertParsed(build, new byte[70], 0x640013, V550QuestHandler.HandleQuestGiverRequestItems);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipOptionNpcInteraction(ClientVersionBuild build)
        {
            // PackedGuid128 + Int32 option ID + flag bit, with FriendshipFactionID omitted.
            AssertParsed(build, new byte[7], 0x640028, V550NpcHandler.HandleGossipOptionNPCInteraction);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestConfirmAccept(ClientVersionBuild build)
        {
            // Int32 QuestID, PackedGuid128 InitiatedBy, 10-bit title length (two bytes), zero-length string.
            AssertParsed(build, new byte[8], 0x64000F, V550QuestHandler.HandleQuestConfirmAccept);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverStatusMultipleEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, BitConverter.GetBytes(0), 0x640011, V550QuestHandler.HandleQuestgiverStatusMultiple);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverStatusMultipleOne(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // count
            bytes.AddRange(new byte[2]); // Guid
            bytes.AddRange(new byte[8]); // Status
            AssertParsed(build, bytes.ToArray(), 0x640011, V550QuestHandler.HandleQuestgiverStatusMultiple);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipComplete(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[1], 0x640017, V550NpcHandler.HandleGossipComplete);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQuestGiverStatus(ClientVersionBuild build)
        {
            // PackedGuid128 + UInt64 status.
            AssertParsed(build, new byte[10], 0x64001B, V550QuestHandler.HandleQuestgiverStatus);
        }
    }
}
