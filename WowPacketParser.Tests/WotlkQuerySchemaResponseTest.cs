using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WotlkBattlePetHandler = WowPacketParserModule.V3_4_0_45166.Parsers.BattlePetHandler;
using WotlkBattlegroundHandler = WowPacketParserModule.V3_4_0_45166.Parsers.BattlegroundHandler;
using WotlkCommunityHandler = WowPacketParserModule.V3_4_0_45166.Parsers.QueryCommunityHandler;
using WotlkItemHandler = WowPacketParserModule.V3_4_0_45166.Parsers.ItemHandler;
using WotlkQueryHandler = WowPacketParserModule.V3_4_0_45166.Parsers.QueryHandler;
using WotlkGuildHandler = WowPacketParserModule.V3_4_0_45166.Parsers.GuildHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class WotlkQuerySchemaResponseTest
    {
        private static readonly ClientVersionBuild[] WotlkBounds =
        {
            ClientVersionBuild.V3_4_0_45327,
            ClientVersionBuild.V3_4_0_47168,
            ClientVersionBuild.V3_4_1_47612,
            ClientVersionBuild.V3_4_1_49936,
            ClientVersionBuild.V3_4_2_50063,
            ClientVersionBuild.V3_4_2_50664,
            ClientVersionBuild.V3_4_3_51666,
            ClientVersionBuild.V3_4_3_53622,
            ClientVersionBuild.V3_4_3_58936,
            ClientVersionBuild.V3_4_4_59817,
            ClientVersionBuild.V3_4_4_61581,
            ClientVersionBuild.V3_4_5_61815,
            ClientVersionBuild.V3_4_5_63697
        };

        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet NewPacket(byte[] bytes, int opcode)
        {
            return new Packet(bytes, opcode, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static byte[] BuildBattlePetNameResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // empty PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(123)); // CreatureID
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Timestamp
            bytes.Add(0x80); // Allow bit + name length high bits
            bytes.AddRange(new byte[5]); // remaining name length, HasDeclined, five 7-bit lengths
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(WotlkBounds))]
        public void TestBattlePetNameResponseWotlk(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildBattlePetNameResponse();
            var packet = NewPacket(bytes, 0x291A);

            WotlkBattlePetHandler.HandleBattlePetQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildArenaTeamResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1001u)); // outer TeamID
            bytes.Add(0x80); // Allow bit
            for (var i = 0; i < 7; ++i)
                bytes.AddRange(BitConverter.GetBytes((uint)(0x2000 + i))); // TeamID..EmblemBorderColor
            bytes.Add(0); // zero 7-bit Name length
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(WotlkBounds))]
        public void TestArenaTeamResponseWotlk(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildArenaTeamResponse();
            var packet = NewPacket(bytes, 0x2920);

            WotlkBattlegroundHandler.HandleQueryArenaTeamResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildCommunityNameResponse()
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Result
            bytes.AddRange(new byte[2]); // empty PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0UL)); // CommunityId
            bytes.Add(0); // Field0
            bytes.AddRange(new byte[5]); // five packed 7-bit lengths
            bytes.AddRange(new byte[6]); // three empty PackedGuid128 values
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Unk64
            bytes.AddRange(BitConverter.GetBytes(0u)); // Unk32
            bytes.AddRange(new byte[5]); // Unk8
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(WotlkBounds))]
        public void TestCommunityPlayerNameResponseWotlk(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildCommunityNameResponse();
            var packet = NewPacket(bytes, 0x3002);

            WotlkCommunityHandler.HandleQueryPlayerNameByCommunityIdResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
        private static byte[] BuildItemTextResponse()
        {
            var bytes = new List<byte>();
            bytes.Add(0x80); // Valid bit
            bytes.AddRange(new byte[2]); // 13-bit text length, zero
            bytes.AddRange(new byte[2]); // empty PackedGuid128
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(WotlkBounds))]
        public void TestItemTextResponseWotlk(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildItemTextResponse();
            var packet = NewPacket(bytes, 0x291E);

            WotlkItemHandler.HandleQueryItemTextResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildNpcTextResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(54321u)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(BitConverter.GetBytes(64)); // Size
            bytes.AddRange(new byte[64]); // 8 probabilities + 8 broadcast text ids
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(WotlkBounds))]
        public void TestNpcTextResponseWotlk(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildNpcTextResponse();
            var packet = NewPacket(bytes, 0x2916);

            WotlkQueryHandler.HandleNpcTextUpdate(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.NpcText.Texts.Count, Is.EqualTo(8));
        }

        private static byte[] BuildPetitionResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42)); // outer PetitionID
            bytes.Add(0x80); // Allow bit

            bytes.AddRange(BitConverter.GetBytes(1234)); // PetitionInfo.PetitionID
            bytes.AddRange(new byte[2]); // empty PackedGuid128 Petitioner
            bytes.AddRange(BitConverter.GetBytes(1)); // MinSignatures
            bytes.AddRange(BitConverter.GetBytes(9)); // MaxSignatures
            bytes.AddRange(new byte[4]); // DeadLine
            bytes.AddRange(new byte[4]); // IssueDate
            bytes.AddRange(new byte[4]); // AllowedGuildID
            bytes.AddRange(new byte[4]); // AllowedClasses
            bytes.AddRange(new byte[4]); // AllowedRaces
            bytes.AddRange(new byte[2]); // AllowedGender
            bytes.AddRange(BitConverter.GetBytes(1)); // AllowedMinLevel
            bytes.AddRange(BitConverter.GetBytes(60)); // AllowedMaxLevel
            bytes.AddRange(new byte[4]); // NumChoices
            bytes.AddRange(new byte[4]); // StaticType
            bytes.AddRange(new byte[4]); // Muid

            // 7/12/6-bit lengths and 10 choices for pre-3.4.4:
            // 7 + 12 + 10*6 = 79 bits -> 10 bytes.
            // 8/12/7-bit lengths and 10 choices for 3.4.4+:
            // 8 + 12 + 10*7 = 90 bits -> 12 bytes.
            var packedBits = ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817) ? 12 : 10;
            bytes.AddRange(new byte[packedBits]);
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(WotlkBounds))]
        public void TestPetitionResponseWotlk(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPetitionResponse(build);
            var packet = NewPacket(bytes, 0x291B);

            WotlkGuildHandler.HandleQueryPetitionResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildPlayerNamesResponse(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.Add(0); // Result
            bytes.AddRange(new byte[2]); // empty PackedGuid128 Player
            bytes.Add(0x80); // HasPlayerGuidLookupData=true, HasNameCacheUnused920=false
            bytes.AddRange(new byte[6]); // IsDeleted + 6-bit name length + five 7-bit declined lengths
            bytes.AddRange(new byte[6]); // three empty PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0UL)); // GuildClubMemberID
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.AddRange(new byte[5]); // Race, Gender, Class, Level, PvpFaction
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                bytes.AddRange(BitConverter.GetBytes(0)); // TimerunningSeasonID
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_53622)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestPlayerNamesResponseWotlkOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPlayerNamesResponse(build);
            var packet = NewPacket(bytes, 0x301B);

            WotlkQueryHandler.HandleNameQueryResponseOld(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildGuildInfoResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // empty PackedGuid128 Guild Guid
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(new byte[2]); // empty PackedGuid128 GuildGUID
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.AddRange(BitConverter.GetBytes(1u)); // RankCount
            bytes.AddRange(new byte[20]); // five emblem fields
            bytes.Add(0); // 7-bit Guild Name length
            bytes.AddRange(BitConverter.GetBytes(1u)); // RankID
            bytes.AddRange(BitConverter.GetBytes(1u)); // RankOrder
            bytes.Add(0); // 7-bit Rank Name length
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_53622)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestGuildInfoResponseWotlkOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildGuildInfoResponse();
            var packet = NewPacket(bytes, 0x29E5);

            WotlkGuildHandler.HandleGuildQueryResponseOld(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

    }
}
