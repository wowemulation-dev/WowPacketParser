using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V440CommentatorHandler = WowPacketParserModule.V4_4_0_54481.Parsers.CommentatorHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V440CommentatorPlayerInfoTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildCommentatorPlayerInfo(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(7u)); // MapID
            bytes.AddRange(BitConverter.GetBytes(8u)); // InstanceKey0
            bytes.AddRange(BitConverter.GetBytes((ushort)9)); // InstanceKey1
            bytes.Add(10); // InstanceKey2
            bytes.AddRange(BitConverter.GetBytes(11UL)); // InstanceKey3
            bytes.AddRange(BitConverter.GetBytes(1u)); // PlayerCount
            bytes.Add(0); // UnkBit

            // Player
            bytes.AddRange(new byte[2]); // empty PackedGuid128
            bytes.Add(0); // UnkByte0
            bytes.AddRange(BitConverter.GetBytes(1u)); // UnkUInt32_0
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V4_4_0_55006))
                bytes.AddRange(BitConverter.GetBytes(2u)); // UnkUInt32_1
            bytes.AddRange(new byte[4]); // two UInt16
            bytes.AddRange(new byte[16]); // four UInt32
            bytes.Add(0); // UnkByte1
            bytes.Add(0); // UnkByte2

            bytes.AddRange(BitConverter.GetBytes(1u)); // VecACount
            bytes.AddRange(BitConverter.GetBytes(1u)); // VecBCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // VecCCount

            // VecB element: UInt32, UInt32, Single, Byte
            bytes.AddRange(new byte[13]);
            // VecC element: two UInt32
            bytes.AddRange(new byte[8]);
            // VecA element: five UInt32, Single, bit byte, two conditional UInt32
            bytes.AddRange(new byte[24]);
            bytes.Add(0xE0); // all three bits set
            bytes.AddRange(new byte[8]); // two conditional UInt32 values
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V4_4_0_54481)]
        [TestCase(ClientVersionBuild.V4_4_0_54525)]
        [TestCase(ClientVersionBuild.V4_4_0_54558)]
        [TestCase(ClientVersionBuild.V4_4_0_54647)]
        [TestCase(ClientVersionBuild.V4_4_0_54670)]
        [TestCase(ClientVersionBuild.V4_4_0_54851)]
        [TestCase(ClientVersionBuild.V4_4_0_55006)]
        [TestCase(ClientVersionBuild.V4_4_0_55460)]
        [TestCase(ClientVersionBuild.V4_4_0_57244)]
        [TestCase(ClientVersionBuild.V4_4_1_57294)]
        [TestCase(ClientVersionBuild.V4_4_1_59069)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60192)]
        public void TestCommentatorPlayerInfo440(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = BuildCommentatorPlayerInfo(build);
            var packet = new Packet(bytes, 0x270C, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");

            V440CommentatorHandler.HandleCommentatorPlayerInfo(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
