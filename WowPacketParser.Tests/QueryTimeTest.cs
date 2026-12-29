using NUnit.Framework;
using System;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QueryTimeTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_31650)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestClassic1132QueryTimeResponseConsumesFourBytes(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var packet = new Packet(new byte[] { 1, 2, 3, 4 }, 0x271F, DateTime.UtcNow,
                Direction.ServerToClient, 0, "test");

            QueryHandler.HandleTimeQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(4));
        }
    }
}
