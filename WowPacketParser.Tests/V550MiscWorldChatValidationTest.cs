using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550ChatHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ChatHandler;
using V550SessionHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SessionHandler;
using V550WorldStateHandler = WowPacketParserModule.V5_5_0_61735.Parsers.WorldStateHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550MiscWorldChatValidationTest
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
        public void TestSetTimeZoneInformation(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[3], 0x460124, V550SessionHandler.HandleSetTimeZoneInformation);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestTextEmoteServer(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // SourceGUID
            bytes.AddRange(new byte[2]); // SourceAccountGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // EmoteID
            bytes.AddRange(BitConverter.GetBytes(0)); // SoundIndex
            bytes.AddRange(new byte[2]); // TargetGUID
            AssertParsed(build, bytes.ToArray(), 0x460127, V550ChatHandler.HandleTextEmoteServer);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestInitWorldStatesOneField(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // MapID
            bytes.AddRange(BitConverter.GetBytes(0)); // ZoneID
            bytes.AddRange(BitConverter.GetBytes(0)); // AreaID
            bytes.AddRange(BitConverter.GetBytes(1)); // Field Count
            bytes.AddRange(BitConverter.GetBytes(0)); // WorldStateID
            bytes.AddRange(BitConverter.GetBytes(0)); // Value
            AssertParsed(build, bytes.ToArray(), 0x4601F4, V550WorldStateHandler.HandleInitWorldStates);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUpdateWorldState(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // WorldStateID
            bytes.AddRange(BitConverter.GetBytes(0)); // Value
            bytes.Add(0x80); // Hidden bit
            AssertParsed(build, bytes.ToArray(), 0x4601F6, V550WorldStateHandler.HandleUpdateWorldState);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestEmote(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GUID
            bytes.AddRange(BitConverter.GetBytes(0)); // EmoteID
            bytes.AddRange(BitConverter.GetBytes(0u)); // SpellVisualKitCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SequenceVariation
            AssertParsed(build, bytes.ToArray(), 0x46027D, V550ChatHandler.HandleEmote);
        }
    }
}
