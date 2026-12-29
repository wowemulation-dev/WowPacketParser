using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using TbcQueryHandler = WowPacketParserModule.V2_5_1_38835.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QueryMiscHandlers251Test
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] U32(uint value) => BitConverter.GetBytes(value);
        private static byte[] I32(int value) => BitConverter.GetBytes(value);

        private static Packet NewPacket(byte[] bytes, int opcode)
        {
            return new Packet(bytes, opcode, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static byte[] BuildPageTextResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(U32(1)); // PageTextID
            bytes.Add(0x80); // Allow bit
            bytes.AddRange(I32(1)); // PagesCount
            bytes.AddRange(U32(1)); // ID
            bytes.AddRange(U32(2)); // NextPageID
            bytes.AddRange(I32(0)); // PlayerConditionID
            bytes.Add(0); // Flags
            bytes.AddRange(new byte[2]); // 12-bit text length, zero
            return bytes.ToArray();
        }

        private static byte[] BuildNpcTextResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(U32(54321)); // Entry
            bytes.Add(0x80); // HasData bit
            bytes.AddRange(I32(64)); // blob size
            bytes.AddRange(new byte[64]); // 8 probabilities + 8 broadcast text ids
            return bytes.ToArray();
        }

        private static byte[] BuildItemTextResponse()
        {
            var bytes = new List<byte>();
            bytes.Add(0x80); // Valid bit
            bytes.AddRange(new byte[2]); // 13-bit text length, zero
            bytes.AddRange(new byte[2]); // empty PackedGuid128
            return bytes.ToArray();
        }

        private static byte[] BuildBattlePetNameResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // empty PackedGuid128
            bytes.AddRange(I32(123)); // CreatureID
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Timestamp
            bytes.Add(0x80); // Allow bit + name length high bits
            bytes.AddRange(new byte[5]); // remaining name length, HasDeclined, five 7-bit lengths
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        public void TestTbcPageTextResponseModernLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPageTextResponse();
            var packet = NewPacket(bytes, 0x2917);

            TbcQueryHandler.HandlePageTextResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        public void TestTbcNpcTextResponseModernLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildNpcTextResponse();
            var packet = NewPacket(bytes, 0x2916);

            TbcQueryHandler.HandleNpcTextUpdate(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.NpcText.Texts.Count, Is.EqualTo(8));
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        public void TestTbcItemTextResponseModernLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = BuildItemTextResponse();
            var packet = NewPacket(bytes, 0x291E);

            TbcQueryHandler.HandleQueryItemTextResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        public void TestTbcBattlePetNameResponseModernLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = BuildBattlePetNameResponse();
            var packet = NewPacket(bytes, 0x291A);

            TbcQueryHandler.HandleBattlePetQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildPetitionInfo()
        {
            var bytes = new List<byte>();
            bytes.AddRange(I32(1234)); // PetitionID
            bytes.AddRange(new byte[2]); // empty PackedGuid128
            bytes.AddRange(I32(1)); // MinSignatures
            bytes.AddRange(I32(9)); // MaxSignatures
            bytes.AddRange(I32(0)); // DeadLine
            bytes.AddRange(I32(0)); // IssueDate
            bytes.AddRange(I32(0)); // AllowedGuildID
            bytes.AddRange(I32(0)); // AllowedClasses
            bytes.AddRange(I32(0)); // AllowedRaces
            bytes.AddRange(new byte[2]); // AllowedGender
            bytes.AddRange(I32(1)); // AllowedMinLevel
            bytes.AddRange(I32(60)); // AllowedMaxLevel
            bytes.AddRange(I32(0)); // NumChoices
            bytes.AddRange(I32(0)); // StaticType
            bytes.AddRange(I32(0)); // Muid
            bytes.AddRange(new byte[10]); // 7-bit title + 12-bit body + 10x6-bit choices, all zero
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        public void TestTbcPetitionResponseModernLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(I32(42)); // outer PetitionID
            bytes.Add(0x80); // Allow
            bytes.AddRange(BuildPetitionInfo());
            var packet = NewPacket(bytes.ToArray(), 0x291B);

            TbcQueryHandler.HandleQueryPetitionResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V2_5_1_38644)]
        [TestCase(ClientVersionBuild.V2_5_1_39640)]
        [TestCase(ClientVersionBuild.V2_5_2_39926)]
        [TestCase(ClientVersionBuild.V2_5_3_41812)]
        [TestCase(ClientVersionBuild.V2_5_4_42800)]
        public void TestTbcArenaTeamResponseModernLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(U32(7)); // outer TeamID
            bytes.Add(0x80); // Allow
            for (var i = 0; i < 7; i++)
                bytes.AddRange(U32(0)); // TeamID, TeamSize, five emblem fields
            bytes.Add(0x00); // 7-bit zero name length
            var packet = NewPacket(bytes.ToArray(), 0x2920);

            TbcQueryHandler.HandleQueryArenaTeamResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
