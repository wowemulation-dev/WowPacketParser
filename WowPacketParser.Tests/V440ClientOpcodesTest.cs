using NUnit.Framework;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V440ClientOpcodesTest
    {
        [Test]
        public void TestV440StateRouting()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V4_4_0_54481,
                ClientVersionBuild.V4_4_0_54500,
                ClientVersionBuild.V4_4_0_54501,
                ClientVersionBuild.V4_4_0_54525
            })
            {
                Assert.That(Opcodes.GetOpcodeDefiningBuild(build),
                    Is.EqualTo(ClientVersionBuild.V4_4_0_54481));
            }

            foreach (var build in new[]
            {
                ClientVersionBuild.V4_4_0_54558,
                ClientVersionBuild.V4_4_0_54647,
                ClientVersionBuild.V4_4_0_54670,
                ClientVersionBuild.V4_4_0_54737,
                ClientVersionBuild.V4_4_0_54851,
                ClientVersionBuild.V4_4_0_55006,
                ClientVersionBuild.V4_4_0_55460,
                ClientVersionBuild.V4_4_0_57244
            })
            {
                Assert.That(Opcodes.GetOpcodeDefiningBuild(build),
                    Is.EqualTo(ClientVersionBuild.V4_4_0_54558));
            }
        }

        [Test]
        public void TestV440S0ClientOpcodeMapping()
        {
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V4_4_0_54481, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(688));

            // 54558 added CMSG_SET_PET_SLOT at 0x316D and shifted the
            // low-channel opcodes 0x316D-0x330E by +1.
            Assert.That(client.ContainsKey(Opcode.CMSG_SET_PET_SLOT), Is.False);
            Assert.That(client[Opcode.CMSG_SET_CURRENCY_FLAGS], Is.EqualTo(0x316D));
            Assert.That(client[Opcode.CMSG_BATTLEFIELD_LEAVE], Is.EqualTo(0x3176));
            Assert.That(client[Opcode.CMSG_QUERY_CREATURE], Is.EqualTo(0x3271));
            Assert.That(client[Opcode.CMSG_QUERY_GAME_OBJECT], Is.EqualTo(0x3272));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x329D));
            Assert.That(client[Opcode.CMSG_CLOSE_TRAIT_SYSTEM_INTERACTION], Is.EqualTo(0x330E));

            // High-channel opcodes are unchanged in S0.
            Assert.That(client[Opcode.CMSG_ACCEPT_GUILD_INVITE], Is.EqualTo(0x35FD));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3779));
        }

        [Test]
        public void TestV440S1ToS4ClientOpcodeMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V4_4_0_54558,
                ClientVersionBuild.V4_4_0_54670,
                ClientVersionBuild.V4_4_0_55006,
                ClientVersionBuild.V4_4_0_55460,
                ClientVersionBuild.V4_4_0_57244
            })
            {
                var client = Opcodes.GetOpcodeDictionary(build, Direction.ClientToServer);
                Assert.That(client.Count, Is.EqualTo(689));
                Assert.That(client[Opcode.CMSG_SET_PET_SLOT], Is.EqualTo(0x316D));
                Assert.That(client[Opcode.CMSG_SET_CURRENCY_FLAGS], Is.EqualTo(0x316E));
                Assert.That(client[Opcode.CMSG_BATTLEFIELD_LEAVE], Is.EqualTo(0x3177));
                Assert.That(client[Opcode.CMSG_QUERY_CREATURE], Is.EqualTo(0x3272));
                Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x329E));
                Assert.That(client[Opcode.CMSG_CLOSE_TRAIT_SYSTEM_INTERACTION], Is.EqualTo(0x330F));
                Assert.That(client[Opcode.CMSG_ACCEPT_GUILD_INVITE], Is.EqualTo(0x35FD));
            }
        }
    }
}
