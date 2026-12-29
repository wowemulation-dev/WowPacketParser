using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550ChatHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ChatHandler;
using V550ChannelHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ChannelHandler;
using V550AchievementHandler = WowPacketParserModule.V5_5_0_61735.Parsers.AchievementHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550ChatChannelValidationTest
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

        [TestCaseSource(nameof(Builds))]
        public void TestChatPlayerAmbiguous(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x4B0004, V550ChatHandler.HandleChatPlayerAmbiguous);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChatRestricted(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x4B0007, V550ChatHandler.HandleChatRestricted);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDefenseMessage(ClientVersionBuild build)
        {
            // ZoneID plus a 12-bit length and zero-length string.
            AssertParsed(build, new byte[6], 0x4B000C, V550ChatHandler.HandleDefenseMessage);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChatPlayerNotFound(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x4B000D, V550ChatHandler.HandleChatPlayerNotFound);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUserListAdd(ClientVersionBuild build)
        {
            // Guid, byte, two UInt32, 7-bit length byte, zero-length string.
            AssertParsed(build, new byte[12], 0x4B000F, V550ChannelHandler.HandleChannelUserListAdd);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUserListRemove(ClientVersionBuild build)
        {
            // Guid, two UInt32, 7-bit length byte, zero-length string.
            AssertParsed(build, new byte[11], 0x4B0010, V550ChannelHandler.HandleChannelUserListRemove);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUserListUpdate(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[12], 0x4B0011, V550ChannelHandler.HandleChannelUserListUpdate);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBroadcastAchievement(ClientVersionBuild build)
        {
            // 7-bit length plus one bit share byte 0; Guid, UInt32, zero-length string follow.
            AssertParsed(build, new byte[7], 0x4B0012, V550AchievementHandler.HandleBroadcastAchievement);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChannelNotifyLeft(ClientVersionBuild build)
        {
            // 7-bit length plus Suspended bit share byte 0; Int32 and zero-length string follow.
            AssertParsed(build, new byte[5], 0x4B001A, V550ChannelHandler.HandleChannelNotifyLeft);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChannelListEmpty(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Display bit + 7-bit channel length = 0
            bytes.AddRange(BitConverter.GetBytes(0u)); // ChannelFlags
            bytes.AddRange(BitConverter.GetBytes(0)); // MembersCount = 0
            AssertParsed(build, bytes.ToArray(), 0x4B001B, V550ChannelHandler.HandleChannelSendList);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChannelListOneMember(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Display bit + 7-bit channel length = 0
            bytes.AddRange(BitConverter.GetBytes(0u)); // ChannelFlags
            bytes.AddRange(BitConverter.GetBytes(1)); // MembersCount = 1
            bytes.AddRange(new byte[2]); // Guid
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.Add(0); // Flags
            AssertParsed(build, bytes.ToArray(), 0x4B001B, V550ChannelHandler.HandleChannelSendList);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChatServerMessage(ClientVersionBuild build)
        {
            // Int32 MessageID plus 11-bit length and zero-length string.
            AssertParsed(build, new byte[6], 0x4B001C, V550ChatHandler.HandleServerMessage);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChatCanLocalWhisperTargetResponse(ClientVersionBuild build)
        {
            // PackedGuid128 + Int32 status.
            AssertParsed(build, new byte[6], 0x4B0022, V550ChatHandler.HandleChatCanLocalWhisperTargetResponse);
        }
    }
}
