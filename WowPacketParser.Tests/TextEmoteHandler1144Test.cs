using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ClassicChatHandler = WowPacketParserModule.V3_4_0_45166.Parsers.ChatHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class TextEmoteHandler1144Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1144TextEmoteLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_4_51001);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[] { 0x00, 0x00 }); // SourceGUID
            bytes.AddRange(new byte[] { 0x00, 0x00 }); // SourceAccountGUID
            bytes.AddRange(BitConverter.GetBytes(1u)); // EmoteID
            bytes.AddRange(BitConverter.GetBytes(2u)); // SoundIndex
            bytes.AddRange(new byte[] { 0x00, 0x00 }); // TargetGUID

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x2677, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            ClassicChatHandler.HandleTextEmoteServer(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
