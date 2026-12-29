using NUnit.Framework;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class Tbc254ClientOpcodesTest
    {
        [Test]
        public void TestTbc254OpcodeRoutingUsesTbc254Table()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V2_5_4_42800,
                ClientVersionBuild.V2_5_4_44833
            })
            {
                Assert.That(Opcodes.GetOpcodeDefiningBuild(build),
                    Is.EqualTo(ClientVersionBuild.V2_5_4_42695));
            }

            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V2_5_4_42800, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_AUCTION_CLOSED_NOTIFICATION], Is.EqualTo(0x26ED));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_WAIT_FOR_GROUPS], Is.EqualTo(0x292F));
            Assert.That(server[Opcode.SMSG_WARDEN3_DISABLED], Is.EqualTo(0x281D));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x2928));
            Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x2933));
            Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x2949));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x294D));
        }

        [Test]
        public void TestTbc254ClientOpcodeMapping()
        {
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V2_5_4_42800, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(701));

            // Same-opcode senders whose 2.5.4 body matches 2.5.3 exactly.
            Assert.That(client[Opcode.CMSG_ACCEPT_GUILD_INVITE], Is.EqualTo(0x35FD));
            Assert.That(client[Opcode.CMSG_ACCEPT_WARGAME_INVITE], Is.EqualTo(0x35E1));
            Assert.That(client[Opcode.CMSG_DECLINE_GUILD_INVITES], Is.EqualTo(0x351D));

            // 2.5.4 inserted CMSG_OVERRIDE_SCREEN_FLASH at 0x351E, shifting
            // the following battlemaster/queue senders by one.
            Assert.That(client[Opcode.CMSG_OVERRIDE_SCREEN_FLASH], Is.EqualTo(0x351E));
            Assert.That(client[Opcode.CMSG_BATTLEMASTER_JOIN], Is.EqualTo(0x3520));
            Assert.That(client[Opcode.CMSG_BATTLEMASTER_JOIN_ARENA], Is.EqualTo(0x3521));
            Assert.That(client[Opcode.CMSG_BATTLEMASTER_JOIN_SKIRMISH], Is.EqualTo(0x3522));
            Assert.That(client[Opcode.CMSG_BATTLEMASTER_JOIN_BRAWL], Is.EqualTo(0x3523));
            Assert.That(client[Opcode.CMSG_BATTLEFIELD_PORT], Is.EqualTo(0x3525));

            // Earlier 2.5.4 insertions: REPORT_SERVER_LAG/OFFER_PETITION shift +2.
            Assert.That(client[Opcode.CMSG_REPORT_SERVER_LAG], Is.EqualTo(0x32F4));
            Assert.That(client[Opcode.CMSG_OFFER_PETITION], Is.EqualTo(0x32F6));

            // Query player name senders shifted down after QUERY_PLAYER_NAME removal.
            Assert.That(client.ContainsKey(Opcode.CMSG_QUERY_PLAYER_NAME), Is.False);
            Assert.That(client[Opcode.CMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID], Is.EqualTo(0x376F));
            Assert.That(client[Opcode.CMSG_QUERY_PLAYER_NAMES_FOR_COMMUNITY], Is.EqualTo(0x3770));
            Assert.That(client[Opcode.CMSG_LATENCY_REPORT], Is.EqualTo(0x3771));
            Assert.That(client[Opcode.CMSG_QUERY_PLAYER_NAMES], Is.EqualTo(0x3772));

            // Movement senders shifted +2 by new 0x39F4/0x39F5 senders.
            Assert.That(client[Opcode.CMSG_MOVE_TELEPORT_ACK], Is.EqualTo(0x39FA));
            Assert.That(client[Opcode.CMSG_MOVE_FALL_LAND], Is.EqualTo(0x39FB));
        }
    }
}
