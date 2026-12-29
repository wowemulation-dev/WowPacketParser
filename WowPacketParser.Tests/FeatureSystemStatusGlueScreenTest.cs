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
    public class FeatureSystemStatusGlueScreenTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static List<byte> AddScalars(List<byte> bytes, int preU32, bool extraBeforeU64,
            uint arrayCount, bool conditional, bool array)
        {
            for (var i = 0; i < preU32; i++)
                bytes.AddRange(BitConverter.GetBytes((uint)(10 + i)));
            if (extraBeforeU64)
                bytes.AddRange(BitConverter.GetBytes(11u));
            bytes.AddRange(BitConverter.GetBytes(12UL)); // TokenBalanceAmount
            bytes.AddRange(BitConverter.GetBytes(13)); // MaxCharactersPerRealm
            if (array)
                bytes.AddRange(BitConverter.GetBytes(arrayCount)); // UnkInt vector count
            for (var i = 0; i < 5; i++)
                bytes.AddRange(BitConverter.GetBytes((uint)(20 + i)));
            if (conditional)
                bytes.AddRange(BitConverter.GetBytes(30u));
            if (array)
                for (var i = 0; i < arrayCount; i++)
                    bytes.AddRange(BitConverter.GetBytes((uint)(40 + i)));
            return bytes;
        }

        private static void Run(ClientVersionBuild build, byte[] bytes)
        {
            ClientVersion.SetVersion(build);
            var writer = new StringBuilder();
            var packet = new Packet(bytes, 0x25D2, DateTime.UtcNow, Direction.ServerToClient, 0, writer, "test");
            MiscellaneousHandler.HandleFeatureSystemStatusGlueScreen(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestClassic1132FeatureGlue()
        {
            var bytes = new List<byte> { 0, 0, 0xC0 };
            AddScalars(bytes, 2, false, 0, true, false);
            Run(ClientVersionBuild.V1_13_2_31650, bytes.ToArray());
        }

        [Test]
        public void TestClassic1133FeatureGlue()
        {
            var bytes = new List<byte> { 0, 0, 0x40 };
            AddScalars(bytes, 2, true, 0, true, false);
            Run(ClientVersionBuild.V1_13_3_33526, bytes.ToArray());
        }

        [Test]
        public void TestClassic1136FeatureGlue()
        {
            var bytes = new List<byte> { 0, 0, 0x80 };
            AddScalars(bytes, 2, false, 2, true, true);
            Run(ClientVersionBuild.V1_13_6_37497, bytes.ToArray());
        }

        [Test]
        public void TestClassic1137FeatureGlue()
        {
            var bytes = new List<byte> { 0, 0, 0xF0 };
            AddScalars(bytes, 2, false, 2, true, true);
            Run(ClientVersionBuild.V1_13_7_39692, bytes.ToArray());
        }
    }
}
