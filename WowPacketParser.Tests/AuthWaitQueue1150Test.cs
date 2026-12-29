using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ClassicAuthHandler = WowPacketParserModule.V3_4_0_45166.Parsers.AuthenticationHandler;
using ClassicSessionHandler = WowPacketParserModule.V3_4_0_45166.Parsers.SessionHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class AuthWaitQueue1150Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildAuthQueued(int state)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // Result
            bytes.Add(0x40); // queued only bit (MSB order: Success, Queued)
            bytes.AddRange(BitConverter.GetBytes(10u)); // WaitCount
            bytes.AddRange(BitConverter.GetBytes(11u)); // WaitTime
            if (state >= 2)
                bytes.AddRange(BitConverter.GetBytes(12u)); // AllowedFactionGroupForCharacterCreate (u32)
            bytes.Add(state >= 3 ? (byte)0xC0 : (byte)0x80); // HasFCM (+ CanCreateOnlyIfExisting)
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_0_52146, 1)]
        [TestCase(ClientVersionBuild.V1_15_0_52186, 1)]
        [TestCase(ClientVersionBuild.V1_15_0_52212, 1)]
        [TestCase(ClientVersionBuild.V1_15_0_52302, 2)]
        [TestCase(ClientVersionBuild.V1_15_0_52409, 2)]
        [TestCase(ClientVersionBuild.V1_15_0_52610, 3)]
        [TestCase(ClientVersionBuild.V1_15_1_53181, 3)]
        [TestCase(ClientVersionBuild.V1_15_2_54262, 3)]
        public void TestClassicAuthResponseQueuedWaitInfo(ClientVersionBuild build, int state)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildAuthQueued(state);
            var packet = new Packet(bytes, 0x256D, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicAuthHandler.HandleAuthResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildWaitQueueUpdate(int state)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(10)); // WaitCount
            bytes.AddRange(BitConverter.GetBytes(11)); // WaitTime
            if (state >= 2)
                bytes.AddRange(BitConverter.GetBytes(12u)); // AllowedFactionGroupForCharacterCreate (u32)
            bytes.Add(state >= 3 ? (byte)0xC0 : (byte)0x80); // HasFCM (+ CanCreateOnlyIfExisting)
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_0_52146, 1)]
        [TestCase(ClientVersionBuild.V1_15_0_52186, 1)]
        [TestCase(ClientVersionBuild.V1_15_0_52212, 1)]
        [TestCase(ClientVersionBuild.V1_15_0_52302, 2)]
        [TestCase(ClientVersionBuild.V1_15_0_52409, 2)]
        [TestCase(ClientVersionBuild.V1_15_0_52610, 3)]
        [TestCase(ClientVersionBuild.V1_15_1_53181, 3)]
        [TestCase(ClientVersionBuild.V1_15_2_54262, 3)]
        public void TestClassicWaitQueueUpdate(ClientVersionBuild build, int state)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = BuildWaitQueueUpdate(state);
            var packet = new Packet(bytes, 0x256E, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            ClassicSessionHandler.HandleWaitQueueUpdate(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
