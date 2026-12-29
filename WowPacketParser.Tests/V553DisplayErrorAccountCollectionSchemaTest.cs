using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550GuildHandler = WowPacketParserModule.V5_5_0_61735.Parsers.GuildHandler;
using V550MiscHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MiscellaneousHandler;
using V550ToyHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ToyHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553DisplayErrorAccountCollectionSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_67509);
        }

        private static void AssertParsed(ClientVersionBuild build, int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static bool HasRegisteredParser(Type type, string methodName, Opcode opcode)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetitionAlreadySigned(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GuildHandler), "HandlePetitionAlreadySigned",
                Opcode.SMSG_PETITION_ALREADY_SIGNED), Is.True);

            AssertParsed(build, 0x3A0038, new byte[2], V550GuildHandler.HandlePetitionAlreadySigned);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDisplayGameError(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscHandler), "HandleDisplayGameError",
                Opcode.SMSG_DISPLAY_GAME_ERROR), Is.True);

            var none = new List<byte>();
            none.AddRange(BitConverter.GetBytes(5u)); // Error
            none.Add(0); // HasArg=false, HasArg2=false
            AssertParsed(build, 0x3A0036, none.ToArray(), V550MiscHandler.HandleDisplayGameError);

            var both = new List<byte>();
            both.AddRange(BitConverter.GetBytes(5u)); // Error
            both.Add(0xC0); // HasArg=true, HasArg2=true
            both.AddRange(BitConverter.GetBytes(6u)); // Arg
            both.AddRange(BitConverter.GetBytes(7u)); // Arg2
            AssertParsed(build, 0x3A0036, both.ToArray(), V550MiscHandler.HandleDisplayGameError);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAccountMountUpdate(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscHandler), "HandleAccountMountUpdate",
                Opcode.SMSG_ACCOUNT_MOUNT_UPDATE), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x80); // IsFullUpdate = true
            bytes.AddRange(BitConverter.GetBytes(1)); // MountSpellIDsCount
            bytes.AddRange(BitConverter.GetBytes(10)); // MountSpellID
            bytes.Add(0xA0); // 4-bit Flags in top nibble
            AssertParsed(build, 0x3A0047, bytes.ToArray(), V550MiscHandler.HandleAccountMountUpdate);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAccountToyUpdate(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550ToyHandler), "HandleAccountToyUpdate",
                Opcode.SMSG_ACCOUNT_TOY_UPDATE), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x80); // IsFullUpdate = true
            bytes.AddRange(BitConverter.GetBytes(1u)); // ToyItemIDsCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // ToyIsFavoriteCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // FanfareCount
            bytes.AddRange(BitConverter.GetBytes(20)); // ToyItemID
            bytes.Add(0xC0); // ToyIsFavorite=true, HasFanfare=true
            AssertParsed(build, 0x3A0049, bytes.ToArray(), V550ToyHandler.HandleAccountToyUpdate);
        }
    }
}
