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
    public class GetVasTransferTargetRealmListResultTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestClassic1140VasRealmListLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // result
            bytes.AddRange(BitConverter.GetBytes(2u)); // unk 1
            bytes.AddRange(BitConverter.GetBytes(3u)); // unk 2
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(BitConverter.GetBytes(4u)); // realm address
            for (var i = 0; i < 5; ++i)
                bytes.AddRange(BitConverter.GetBytes((uint)(5 + i)));
            bytes.Add(9); // unk byte
            bytes.AddRange(BitConverter.GetBytes(10u)); // unk u32
            bytes.Add(0x01); // 9-bit name length high byte
            bytes.Add(0x00); // 9-bit name length low bit
            bytes.AddRange(new byte[] { (byte)'a', (byte)'b' });

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x27EA, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            CharacterHandler.HandleGetVasTransferTargetRealmListResult(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Name: ab"));
        }
    }
}

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class GetVasTransferTargetRealmListResultClassicTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1132VasRealmListLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // result
            bytes.AddRange(BitConverter.GetBytes(2u)); // unk 1
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.AddRange(BitConverter.GetBytes(3u)); // unk 2
            bytes.AddRange(BitConverter.GetBytes(4u)); // realm address
            for (var i = 0; i < 5; ++i)
                bytes.AddRange(BitConverter.GetBytes((uint)(5 + i)));
            bytes.Add(0x01); // 9-bit name length high byte
            bytes.Add(0x00); // 9-bit name length low bit
            bytes.AddRange(new byte[] { (byte)'a', (byte)'b' });

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x2831, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            WowPacketParserModule.V1_13_2_31446.Parsers.CharacterHandler.HandleGetVasTransferTargetRealmListResult(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Name: ab"));
        }
    }
}
