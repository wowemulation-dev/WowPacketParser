using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParserModule.V1_14_0_40618.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class AuthenticationResponseTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140AuthResponseSuccessLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // result
            bytes.Add(0x80); // success only
            bytes.AddRange(BitConverter.GetBytes(1u)); // virtual realm address
            bytes.AddRange(BitConverter.GetBytes(1u)); // realm count
            bytes.AddRange(BitConverter.GetBytes(2u)); // time rested
            bytes.AddRange(new byte[] { 1, 2 }); // expansion levels
            bytes.AddRange(BitConverter.GetBytes(3u)); // time until kick
            bytes.AddRange(BitConverter.GetBytes(0u)); // class count
            bytes.AddRange(BitConverter.GetBytes(0u)); // template count
            bytes.AddRange(BitConverter.GetBytes(4u)); // account currency
            bytes.AddRange(BitConverter.GetBytes(5UL)); // time
            bytes.Add(0x00); // success flags byte
            bytes.AddRange(BitConverter.GetBytes(6u)); // billing plan
            bytes.AddRange(BitConverter.GetBytes(7u)); // time remaining
            bytes.AddRange(BitConverter.GetBytes(8u)); // unknown
            bytes.Add(0xE0); // three game-time bits
            bytes.AddRange(BitConverter.GetBytes(9u)); // realm address
            bytes.AddRange(new byte[] { 0x00, 0x80, 0x40 }); // two flags + two lengths
            bytes.AddRange(new byte[] { (byte)'a', (byte)'b', (byte)'c' }); // names

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x256D, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            AuthenticationHandler.HandleAuthResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestClassic1140AuthResponseQueuedLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // result
            bytes.Add(0x40); // queued only
            bytes.AddRange(BitConverter.GetBytes(10u)); // wait count
            bytes.AddRange(BitConverter.GetBytes(11u)); // wait time
            bytes.Add(0x80); // has FCM

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x256D, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            AuthenticationHandler.HandleAuthResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
