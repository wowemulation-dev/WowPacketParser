using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1142ChatHandler = WowPacketParserModule.V1_14_2_42597.Parsers.ChatHandler;
using V1142MiscHandler = WowPacketParserModule.V1_14_2_42597.Parsers.MiscellaneousHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1142ModuleHandlersTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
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

        [TestCase(ClientVersionBuild.V1_14_2_42214)]
        [TestCase(ClientVersionBuild.V1_14_2_42597)]
        public void TestEmote(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // Emote ID
            bytes.AddRange(BitConverter.GetBytes(1u)); // SpellVisualKitCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SequenceVariation
            bytes.AddRange(BitConverter.GetBytes(5u)); // SpellVisualKitID
            AssertParsed(build, bytes.ToArray(), 0x27C2, V1142ChatHandler.HandleEmote);
        }

        [TestCase(ClientVersionBuild.V1_14_2_42214)]
        [TestCase(ClientVersionBuild.V1_14_2_42597)]
        public void TestSpecialMountAnim(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1u)); // SpellVisualKitCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SequenceVariation
            bytes.AddRange(BitConverter.GetBytes(5)); // SpellVisualKitID
            AssertParsed(build, bytes.ToArray(), 0x2698, V1142MiscHandler.HandleSpecialMountAnim);
        }
    }
}
