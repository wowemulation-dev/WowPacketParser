using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1140AccountDataHandler = WowPacketParserModule.V1_14_0_40618.Parsers.AccountDataHandler;
using V1140CharacterHandler = WowPacketParserModule.V1_14_0_40618.Parsers.CharacterHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1140ModuleHandlersTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, int opcode, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestAccountDataTimes(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0L)); // ServerTime
            bytes.AddRange(new byte[10 * 8]); // ten account data times
            AssertParsed(build, bytes.ToArray(), 0x26FF, V1140AccountDataHandler.HandleAccountDataTimes);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestCharCustomizeSuccess(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CharGUID PackedGuid128
            bytes.Add(0); // SexID
            bytes.AddRange(BitConverter.GetBytes(1u)); // CustomizationsCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // OptionID
            bytes.AddRange(BitConverter.GetBytes(2u)); // ChoiceID
            bytes.Add(0x08); // 6-bit name length of 2
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x26D9, V1140CharacterHandler.HandleServerCharCustomize);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestCharacterUpgradeComplete(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CharacterGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.AddRange(BitConverter.GetBytes(4u)); // Value
            AssertParsed(build, bytes.ToArray(), 0x27B6, V1140CharacterHandler.HandleCharacterUpgradeComplete);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestCharacterUpgradeAborted(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x27B7, V1140CharacterHandler.HandleCharacterUpgradeAborted);
        }

        [TestCase(ClientVersionBuild.V1_14_0_40347)]
        [TestCase(ClientVersionBuild.V1_14_0_40441)]
        [TestCase(ClientVersionBuild.V1_14_0_40618)]
        public void TestRealmLookupInfo(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // Length 1
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            bytes.AddRange(BitConverter.GetBytes(1u)); // Length 2
            bytes.Add((byte)'c');
            AssertParsed(build, bytes.ToArray(), 0x27C3, V1140CharacterHandler.HandleRealmLookupInfo);
        }
    }
}
