using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1132CharacterHandler = WowPacketParserModule.V1_13_2_31446.Parsers.CharacterHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1132EnumCharactersTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]

        public void TestEnumCharactersHeaderAndRaceUnlock(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0x04); // seven header bits; HasDisabledClassesMask set
            bytes.AddRange(BitConverter.GetBytes(0u)); // CharactersCount
            bytes.AddRange(BitConverter.GetBytes(60)); // MaxCharacterLevel
            bytes.AddRange(BitConverter.GetBytes(1u)); // RaceUnlockCount
            bytes.AddRange(BitConverter.GetBytes(0x1234u)); // DisabledClassesMask
            bytes.AddRange(BitConverter.GetBytes(1)); // RaceID
            bytes.Add(0xE0); // HasExpansion/HasAchievement/HasHeritageArmor bits

            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes.ToArray(), 0x2582, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            V1132CharacterHandler.HandleEnumCharactersResult(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        private static byte[] BuildCharacterData1132(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0UL)); // GuildClubMemberID
            bytes.AddRange(new byte[9]); // ListPosition, Race, Class, Sex, Skin, Face, HairStyle, HairColor, FacialHairStyle
            bytes.AddRange(new byte[3]); // CustomDisplay
            bytes.Add(0); // ExperienceLevel
            bytes.AddRange(BitConverter.GetBytes(0)); // ZoneID
            bytes.AddRange(BitConverter.GetBytes(0)); // MapID
            bytes.AddRange(new byte[12]); // PreloadPos Vector3
            bytes.AddRange(new byte[2]); // GuildGUID PackedGuid128
            bytes.AddRange(new byte[24]); // Flags, Flags2, Flags3, PetCreatureDisplayID, PetExperienceLevel, PetCreatureFamilyID
            bytes.AddRange(new byte[8]); // two ProfessionIDs
            bytes.AddRange(new byte[23 * 9]); // 23 x (DisplayID, DisplayEnchantID, InvType)
            bytes.AddRange(BitConverter.GetBytes(0)); // LastPlayedTime
            bytes.AddRange(BitConverter.GetBytes((short)0)); // SpecID
            bytes.AddRange(BitConverter.GetBytes(0)); // SaveVersion
            bytes.AddRange(BitConverter.GetBytes(0)); // InterfaceVersion
            bytes.AddRange(BitConverter.GetBytes(0u)); // RestrictionFlags
            if (build >= ClientVersionBuild.V1_13_7_38386)
                bytes.Add(0); // ExpansionChosen
            bytes.AddRange(new byte[2]); // 6-bit name length, FirstLogin, BoostInProgress, 5-bit CantLoginReason
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]

        public void TestEnumCharactersCharacterEntry(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // seven header bits
            bytes.AddRange(BitConverter.GetBytes(1u)); // CharactersCount
            bytes.AddRange(BitConverter.GetBytes(60)); // MaxCharacterLevel
            bytes.AddRange(BitConverter.GetBytes(0u)); // RaceUnlockCount
            bytes.AddRange(BuildCharacterData1132(build));

            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes.ToArray(), 0x2582, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            V1132CharacterHandler.HandleEnumCharactersResult(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
