using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParserModule.V1_13_2_31446.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class ReportKeybindingExecutionCountsTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1133KeybindingLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_3_33526);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // KeyBindingsCount
            bytes.Add(0x14); // keyLen 5 (6 bits) + high actionLen bits
            bytes.Add(0x06); // actionLen 6 (10 bits)
            bytes.AddRange(Encoding.ASCII.GetBytes("SPACE"));
            bytes.AddRange(Encoding.ASCII.GetBytes("JUMP!!"));

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x3705, DateTime.UtcNow,
                Direction.ClientToServer, 0, writer, "test");

            MiscellaneousHandler.HandleReportKeybindingExecutionCounts(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Key: SPACE"));
            Assert.That(writer.ToString(), Does.Contain("Action: JUMP!!"));
        }

        [Test]
        public void TestClassic1132KeybindingLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            var bytes = new List<byte>();
            bytes.Add(0x00); // 10-bit count: high byte
            bytes.Add(0x40); // 10-bit count low bits = 1
            bytes.Add(0x14); // 6-bit keyLen = 5, 6-bit actionLen high bits
            bytes.Add(0x60); // 6-bit actionLen low bits = 6
            bytes.AddRange(BitConverter.GetBytes(7u)); // ExecutionCount
            bytes.AddRange(Encoding.ASCII.GetBytes("SPACE"));
            bytes.AddRange(Encoding.ASCII.GetBytes("JUMP!!"));

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x3705, DateTime.UtcNow,
                Direction.ClientToServer, 0, writer, "test");

            MiscellaneousHandler.HandleReportKeybindingExecutionCounts(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Key: SPACE"));
            Assert.That(writer.ToString(), Does.Contain("Action: JUMP!!"));
        }
    }
}
