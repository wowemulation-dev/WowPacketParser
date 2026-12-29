// SPDX-License-Identifier: AGPL-3.0-only

using System;
using System.Collections.Generic;
using System.Text;
using Google.Protobuf;
using NUnit.Framework;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    /// <summary>
    /// Round-trip tests for the Classic BGS frame decoder: builds real
    /// frames (2-byte BE header length + serialized bgs.protocol.Header +
    /// protobuf body) with the same generated types the decoder uses, and
    /// checks decode, request/response selection, and the fallbacks.
    /// </summary>
    [TestFixture]
    public class BgsFrameHandlerTests
    {
        private const uint ConnectionService = 0x65446991;
        private const uint AuthenticationServerV1 = 0x0DECFC01;
        private const uint AuthenticationListenerV1 = 0x71240E35;
        private const uint AuthenticationServiceV2 = 0xC02F8216;
        private const uint AccountServiceV2 = 0x22DC2464;
        private const uint SessionListenerV2 = 0xBCA72135;

        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.Zero);
        }

        private static byte[] BuildFrame(IMessage header, IMessage body)
        {
            var headerBytes = header.ToByteArray();
            var frame = new List<byte>();
            frame.Add((byte)(headerBytes.Length >> 8));
            frame.Add((byte)(headerBytes.Length & 0xFF));
            frame.AddRange(headerBytes);
            if (body != null)
                frame.AddRange(body.ToByteArray());
            return frame.ToArray();
        }

        private static Bgs.Protocol.Header MakeHeader(uint serviceHash, uint methodId, bool isResponse)
        {
            return new Bgs.Protocol.Header
            {
                ServiceId = 1,
                MethodId = methodId,
                Token = 7,
                ServiceHash = serviceHash,
                IsResponse = isResponse,
            };
        }

        private static Packet MakePacket(byte[] data, Direction direction, StringBuilder writer)
        {
            return new Packet(data, 0, DateTime.UtcNow, direction, 0, writer, "test");
        }

        [Test]
        public void TestConnectRequestDecodes()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            var data = BuildFrame(
                MakeHeader(ConnectionService, 1, false),
                new Bgs.Protocol.ConnectRequest());

            var writer = new StringBuilder();
            var packet = MakePacket(data, Direction.BNClientToServer, writer);

            BgsFrameHandler.ParseBgsFrame(packet);

            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.Success));
            Assert.That(packet.Position, Is.EqualTo(data.Length));
            Assert.That(writer.ToString(), Does.Contain("ConnectRequest"));
            Assert.That(writer.ToString(), Does.Contain("0x65446991"));
        }

        [Test]
        public void TestLogonRequestV1Decodes()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            var data = BuildFrame(
                MakeHeader(AuthenticationServerV1, 1, false),
                new Bgs.Protocol.LogonRequest { Program = "WoW" });

            var writer = new StringBuilder();
            var packet = MakePacket(data, Direction.BNClientToServer, writer);

            BgsFrameHandler.ParseBgsFrame(packet);

            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.Success));
            Assert.That(packet.Position, Is.EqualTo(data.Length));
            Assert.That(writer.ToString(), Does.Contain("LogonRequest"));
        }

        [Test]
        public void TestLogonRequestV2Decodes()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_15_9_69722);

            var data = BuildFrame(
                MakeHeader(AuthenticationServiceV2, 1, false),
                new Bgs.Protocol.LogonRequestV2 { TitleId = 1 });

            var writer = new StringBuilder();
            var packet = MakePacket(data, Direction.BNClientToServer, writer);

            BgsFrameHandler.ParseBgsFrame(packet);

            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.Success));
            Assert.That(packet.Position, Is.EqualTo(data.Length));
            Assert.That(writer.ToString(), Does.Contain("LogonRequestV2"));
        }

        [Test]
        public void TestResponseSelectedByIsResponseFlag()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_15_9_69722);

            // Request direction: method 101 on the v2 AccountService is
            // GetAccountInfoRequestV2.
            var requestData = BuildFrame(
                MakeHeader(AccountServiceV2, 101, false),
                new Bgs.Protocol.GetAccountInfoRequestV2());

            var requestWriter = new StringBuilder();
            var requestPacket = MakePacket(requestData, Direction.BNClientToServer, requestWriter);
            BgsFrameHandler.ParseBgsFrame(requestPacket);

            Assert.That(requestPacket.Status, Is.EqualTo(ParsedStatus.Success));
            Assert.That(requestWriter.ToString(), Does.Contain("GetAccountInfoRequestV2"));

            // Response direction on the same (service, method) key must pick
            // the response parser.
            var responseData = BuildFrame(
                MakeHeader(AccountServiceV2, 101, true),
                new Bgs.Protocol.GetAccountInfoResponseV2());

            var responseWriter = new StringBuilder();
            var responsePacket = MakePacket(responseData, Direction.BNServerToClient, responseWriter);
            BgsFrameHandler.ParseBgsFrame(responsePacket);

            Assert.That(responsePacket.Status, Is.EqualTo(ParsedStatus.Success));
            Assert.That(responseWriter.ToString(), Does.Contain("GetAccountInfoResponseV2"));
        }

        [Test]
        public void TestV1LogonResultListenerPush()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            var data = BuildFrame(
                MakeHeader(AuthenticationListenerV1, 5, false),
                new Bgs.Protocol.LogonResult { ErrorCode = 0 });

            var writer = new StringBuilder();
            var packet = MakePacket(data, Direction.BNServerToClient, writer);

            BgsFrameHandler.ParseBgsFrame(packet);

            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.Success));
            Assert.That(packet.Position, Is.EqualTo(data.Length));
            Assert.That(writer.ToString(), Does.Contain("LogonResult"));
        }

        [Test]
        public void TestSessionListenerPushDecodes()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_60_1_70245);

            var data = BuildFrame(
                MakeHeader(SessionListenerV2, 1, false),
                new Bgs.Protocol.SessionCreatedNotification());

            var writer = new StringBuilder();
            var packet = MakePacket(data, Direction.BNServerToClient, writer);

            BgsFrameHandler.ParseBgsFrame(packet);

            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.Success));
            Assert.That(packet.Position, Is.EqualTo(data.Length));
            Assert.That(writer.ToString(), Does.Contain("SessionCreatedNotification"));
        }

        [Test]
        public void TestUnknownServiceFallsBackToHex()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            var data = BuildFrame(
                MakeHeader(0xDEADBEEF, 99, false),
                new Bgs.Protocol.ConnectRequest());

            var writer = new StringBuilder();
            var packet = MakePacket(data, Direction.BNClientToServer, writer);

            BgsFrameHandler.ParseBgsFrame(packet);

            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.NotParsed));
            Assert.That(packet.Position, Is.EqualTo(data.Length));
            Assert.That(writer.ToString(), Does.Contain("no descriptor-verified message"));
        }

        [Test]
        public void TestWrongMessageTypeRejected()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            // A truncated body (field 1 varint tag with no value) must not
            // decode; the decoder reports NotParsed instead of throwing.
            var header = MakeHeader(ConnectionService, 1, false);
            var headerBytes = header.ToByteArray();
            var data = new List<byte>();
            data.Add((byte)(headerBytes.Length >> 8));
            data.Add((byte)(headerBytes.Length & 0xFF));
            data.AddRange(headerBytes);
            data.Add(0x08); // field 1 varint tag, no value — truncated

            var writer = new StringBuilder();
            var packet = MakePacket(data.ToArray(), Direction.BNClientToServer, writer);

            BgsFrameHandler.ParseBgsFrame(packet);

            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.NotParsed));
        }

        [Test]
        public void TestMalformedHeaderLengthRejected()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            // Header length 0.
            var writer = new StringBuilder();
            var packet = MakePacket(new byte[] { 0x00, 0x00 }, Direction.BNClientToServer, writer);
            BgsFrameHandler.ParseBgsFrame(packet);
            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.NotParsed));

            // Header length beyond the frame.
            var writer2 = new StringBuilder();
            var packet2 = MakePacket(new byte[] { 0xFF, 0xFF, 0x01 }, Direction.BNClientToServer, writer2);
            BgsFrameHandler.ParseBgsFrame(packet2);
            Assert.That(packet2.Status, Is.EqualTo(ParsedStatus.NotParsed));
        }

        [Test]
        public void TestEmptyBodyFrameSucceeds()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            // KeepAlive (method 5) with no body at all.
            var data = BuildFrame(MakeHeader(ConnectionService, 5, false), null);

            var writer = new StringBuilder();
            var packet = MakePacket(data, Direction.BNClientToServer, writer);

            BgsFrameHandler.ParseBgsFrame(packet);

            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.Success));
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [Test]
        public void TestParseBattlenetRoutesClassicBuildsToBgsDecoder()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            var data = BuildFrame(
                MakeHeader(ConnectionService, 1, false),
                new Bgs.Protocol.ConnectRequest());

            var writer = new StringBuilder();
            var packet = MakePacket(data, Direction.BNClientToServer, writer);

            BattlenetHandler.ParseBattlenet(packet);

            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.Success));
            Assert.That(writer.ToString(), Does.Contain("ConnectRequest"));
        }

        [Test]
        public void TestParseBattlenetRoutesForeverBuildsToBgsDecoder()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_60_1_70245);

            var data = BuildFrame(
                MakeHeader(AuthenticationServiceV2, 1, false),
                new Bgs.Protocol.LogonRequestV2 { TitleId = 1 });

            var writer = new StringBuilder();
            var packet = MakePacket(data, Direction.BNClientToServer, writer);

            BattlenetHandler.ParseBattlenet(packet);

            Assert.That(packet.Status, Is.EqualTo(ParsedStatus.Success));
            Assert.That(writer.ToString(), Does.Contain("LogonRequestV2"));
        }
    }
}
