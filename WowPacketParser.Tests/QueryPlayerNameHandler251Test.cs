using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using TbcQueryHandler = WowPacketParserModule.V2_5_1_38835.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QueryPlayerNameHandler251Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347, 32)]
        [TestCase(ClientVersionBuild.V1_14_0_40618, 32)]
        [TestCase(ClientVersionBuild.V1_14_1_40962, 32)]
        [TestCase(ClientVersionBuild.V1_14_1_42032, 32)]
        [TestCase(ClientVersionBuild.V1_14_2_42214, 32)]
        [TestCase(ClientVersionBuild.V1_14_2_42597, 32)]
        [TestCase(ClientVersionBuild.V2_5_1_38644, 31)]
        [TestCase(ClientVersionBuild.V2_5_1_39640, 31)]
        [TestCase(ClientVersionBuild.V2_5_2_39926, 32)]
        [TestCase(ClientVersionBuild.V2_5_3_41812, 32)]
        [TestCase(ClientVersionBuild.V2_5_3_42598, 32)]
        [TestCase(ClientVersionBuild.V2_5_4_42800, 32)]
        [TestCase(ClientVersionBuild.V2_5_4_44833, 32)]
        public void TestQueryPlayerNameResponseTrailingBytesLayout(ClientVersionBuild build, int length)
        {
            ClientVersion.SetVersion(build);
            var bytes = new byte[length];
            var packet = new Packet(bytes, 0x3002, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            TbcQueryHandler.HandleQueryPlayerNameResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(length));
        }
    }
}
