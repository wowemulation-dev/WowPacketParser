using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ClassicItemHandler = WowPacketParserModule.V4_4_0_54481.Parsers.ItemHandler;
using CataQueryHandler = WowPacketParserModule.V4_4_0_54481.Parsers.QueryHandler;
using ModernClassicQueryHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class QueryMiscHandlers115xTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildPageTextResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // PageTextID
            bytes.Add(0x80); // Allow bit
            bytes.AddRange(BitConverter.GetBytes(1)); // PagesCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // ID
            bytes.AddRange(BitConverter.GetBytes(2u)); // NextPageID
            bytes.AddRange(BitConverter.GetBytes(0)); // PlayerConditionID
            bytes.Add(0); // Flags
            bytes.AddRange(new byte[2]); // 12 text-length bits, length 0
            return bytes.ToArray();
        }

        private static byte[] BuildPetNameResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetID packed GUID128 empty masks
            bytes.Add(0x80); // HasData bit + 7 remaining bits of the 8-bit name length
            bytes.AddRange(new byte[5]); // remaining name-length bit, HasDeclined, and five 7-bit declined-name lengths
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Timestamp
            return bytes.ToArray();
        }

        private static byte[] BuildItemTextResponse()
        {
            var bytes = new List<byte>();
            bytes.Add(0x80); // Valid bit
            bytes.AddRange(new byte[2]); // 13 text-length bits, length 0
            bytes.AddRange(new byte[2]); // Id packed GUID128 empty masks
            return bytes.ToArray();
        }

        private static byte[] BuildBattlePetNameResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // BattlePetID packed GUID128 empty masks
            bytes.AddRange(BitConverter.GetBytes(123)); // CreatureID
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Timestamp
            bytes.Add(0x80); // Allow bit + name length bits
            bytes.AddRange(new byte[5]); // remaining name length, HasDeclined, five 7-bit lengths
            return bytes.ToArray();
        }

        private static Packet NewPacket(byte[] bytes, int opcode)
        {
            return new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        [TestCase(ClientVersionBuild.V1_15_3_55515)]
        [TestCase(ClientVersionBuild.V1_15_3_56626)]
        [TestCase(ClientVersionBuild.V1_15_4_56738)]
        [TestCase(ClientVersionBuild.V1_15_4_57134)]
        [TestCase(ClientVersionBuild.V1_15_5_57638)]
        [TestCase(ClientVersionBuild.V1_15_5_58555)]
        [TestCase(ClientVersionBuild.V1_15_6_58797)]
        [TestCase(ClientVersionBuild.V1_15_6_59415)]
        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V4_4_0_54481)]
        [TestCase(ClientVersionBuild.V4_4_0_57244)]
        [TestCase(ClientVersionBuild.V4_4_1_57294)]
        [TestCase(ClientVersionBuild.V4_4_1_59069)]
        public void TestPageTextResponseEarlyClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildPageTextResponse();
            var packet = NewPacket(bytes, 0x2917);

            CataQueryHandler.HandlePageTextResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestPageTextResponse442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildPageTextResponse();
            var packet = NewPacket(bytes, 0x3F0009);

            CataQueryHandler.HandlePageTextResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_7_62797)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestPageTextResponseModernClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildPageTextResponse();
            var packet = NewPacket(bytes, 0x400009);

            ModernClassicQueryHandler.HandlePageTextResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_4_56738)]
        [TestCase(ClientVersionBuild.V1_15_4_57134)]
        [TestCase(ClientVersionBuild.V1_15_5_57638)]
        [TestCase(ClientVersionBuild.V1_15_5_58555)]
        [TestCase(ClientVersionBuild.V1_15_6_58797)]
        [TestCase(ClientVersionBuild.V1_15_6_59415)]
        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestPetNameResponseEarlyClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildPetNameResponse();
            var packet = NewPacket(bytes, 0x2919);

            CataQueryHandler.HandlePetNameQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_7_62797)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestPetNameResponseModernClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildPetNameResponse();
            var packet = NewPacket(bytes, 0x40000B);

            ModernClassicQueryHandler.HandlePetNameQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_4_56738)]
        [TestCase(ClientVersionBuild.V1_15_4_57134)]
        [TestCase(ClientVersionBuild.V1_15_5_57638)]
        [TestCase(ClientVersionBuild.V1_15_5_58555)]
        [TestCase(ClientVersionBuild.V1_15_6_58797)]
        [TestCase(ClientVersionBuild.V1_15_6_59415)]
        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestItemTextResponseEarlyClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildItemTextResponse();
            var packet = NewPacket(bytes, 0x291E);

            ClassicItemHandler.HandleQueryItemTextResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_7_62797)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestItemTextResponseModernClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildItemTextResponse();
            var packet = NewPacket(bytes, 0x400010);

            ModernClassicQueryHandler.HandleQueryItemTextResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
        [TestCase(ClientVersionBuild.V1_15_7_62797)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V5_5_0_62959)]
        [TestCase(ClientVersionBuild.V5_5_1_63311)]
        [TestCase(ClientVersionBuild.V5_5_1_63698)]
        [TestCase(ClientVersionBuild.V5_5_2_64068)]
        [TestCase(ClientVersionBuild.V5_5_2_64481)]
        [TestCase(ClientVersionBuild.V5_5_3_64802)]
        [TestCase(ClientVersionBuild.V5_5_3_67509)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestBattlePetNameResponseModernClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildBattlePetNameResponse();
            var packet = NewPacket(bytes, 0x4A000C);

            ModernClassicQueryHandler.HandleBattlePetQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
