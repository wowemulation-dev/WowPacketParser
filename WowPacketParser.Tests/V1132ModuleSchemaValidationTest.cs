using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1132CharacterHandler = WowPacketParserModule.V1_13_2_31446.Parsers.CharacterHandler;
using V1132GuildHandler = WowPacketParserModule.V1_13_2_31446.Parsers.GuildHandler;
using V1132HotfixHandler = WowPacketParserModule.V1_13_2_31446.Parsers.HotfixHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1132ModuleSchemaValidationTest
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

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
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
        public void TestCreateChar(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Response
            bytes.AddRange(new byte[2]); // GUID PackedGuid128
            AssertParsed(build, bytes.ToArray(), 0x2741, V1132CharacterHandler.HandleCreateChar);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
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
        public void TestCharacterRenameResult(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Result
            bytes.Add(0x84); // HasGUID bit + 6-bit name length of 2
            bytes.AddRange(new byte[2]); // GUID PackedGuid128
            bytes.AddRange(Encoding.ASCII.GetBytes("ab")); // New Name
            AssertParsed(build, bytes.ToArray(), 0x27AB, V1132CharacterHandler.HandleServerCharRename);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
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
        public void TestRealmLookupInfo(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // Length 1
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            bytes.AddRange(BitConverter.GetBytes(1u)); // Length 2
            bytes.Add((byte)'c');
            AssertParsed(build, bytes.ToArray(), 0x2812, V1132CharacterHandler.HandleRealmLookupInfo);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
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
        public void TestCharacterUpgradeComplete(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CharacterGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(2u)); // Count
            bytes.AddRange(BitConverter.GetBytes(1u)); // Value
            bytes.AddRange(BitConverter.GetBytes(2u)); // Value
            AssertParsed(build, bytes.ToArray(), 0x2804, V1132CharacterHandler.HandleCharacterUpgradeComplete);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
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
        public void TestCharacterUpgradeAborted(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x2805, V1132CharacterHandler.HandleCharacterUpgradeAborted);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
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
        public void TestGetVasTransferTargetRealmListResult(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Result
            bytes.AddRange(BitConverter.GetBytes(2u)); // Unk1
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.AddRange(BitConverter.GetBytes(3u)); // Unk2
            bytes.AddRange(BitConverter.GetBytes(4u)); // RealmAddress
            for (var i = 0; i < 5; ++i)
                bytes.AddRange(BitConverter.GetBytes((uint)(5 + i))); // five u32 fields
            bytes.Add(0x01); // 9-bit name length high byte
            bytes.Add(0x00); // 9-bit name length low bit
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            AssertParsed(build, bytes.ToArray(), 0x2831, V1132CharacterHandler.HandleGetVasTransferTargetRealmListResult);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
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
        public void TestQueryGuildInfoResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Guild Guid PackedGuid128
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(new byte[2]); // GuildGUID PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.AddRange(BitConverter.GetBytes(1u)); // RankCount
            bytes.AddRange(new byte[20]); // EmblemColor/Style, BorderColor/Style, BackgroundColor
            bytes.Add(0x04); // 7-bit guild name length of 2
            bytes.AddRange(BitConverter.GetBytes(7u)); // RankID
            bytes.AddRange(BitConverter.GetBytes(8u)); // RankOrder
            bytes.Add(0x04); // 7-bit rank name length of 2
            bytes.AddRange(Encoding.ASCII.GetBytes("ab")); // RankName
            bytes.AddRange(Encoding.ASCII.GetBytes("cd")); // GuildName
            AssertParsed(build, bytes.ToArray(), 0x29E5, V1132GuildHandler.HandleGuildQueryResponse);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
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
        public void TestHotfixMessage(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // HotfixCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // HotfixID + TableHash
            bytes.AddRange(BitConverter.GetBytes(0)); // RecordID
            bytes.Add(0); // Allow bit
            bytes.AddRange(BitConverter.GetBytes(0)); // Size
            AssertParsed(build, bytes.ToArray(), 0x25A2, V1132HotfixHandler.HandleHotixData);
        }
    }
}
