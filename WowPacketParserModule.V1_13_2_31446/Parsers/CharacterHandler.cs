using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParser.Store;
using WowPacketParser.Store.Objects;

namespace WowPacketParserModule.V1_13_2_31446.Parsers
{
    public static class CharacterHandler
    {
        public static void ReadCharactersData(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);

            packet.ReadUInt64("GuildClubMemberID", idx);

            packet.ReadByte("ListPosition", idx);
            var race = packet.ReadByteE<Race>("RaceID", idx);
            var klass = packet.ReadByteE<Class>("ClassID", idx);
            packet.ReadByteE<Gender>("SexID", idx);
            packet.ReadByte("SkinID", idx);
            packet.ReadByte("FaceID", idx);
            packet.ReadByte("HairStyle", idx);
            packet.ReadByte("HairColor", idx);
            packet.ReadByte("FacialHairStyle", idx);

            for (uint j = 0; j < 3; ++j)
                packet.ReadByte("CustomDisplay", idx, j);

            packet.ReadByte("ExperienceLevel", idx);
            var zone = packet.ReadInt32<ZoneId>("ZoneID", idx);
            var mapId = packet.ReadInt32<MapId>("MapID", idx);

            var pos = packet.ReadVector3("PreloadPos", idx);

            packet.ReadPackedGuid128("GuildGUID", idx);

            packet.ReadUInt32("Flags", idx);
            packet.ReadUInt32("Flags2", idx);
            packet.ReadUInt32("Flags3", idx);
            packet.ReadUInt32("PetCreatureDisplayID", idx);
            packet.ReadUInt32("PetExperienceLevel", idx);
            packet.ReadUInt32("PetCreatureFamilyID", idx);

            for (uint j = 0; j < 2; ++j)
                packet.ReadInt32("ProfessionIDs", idx, j);

            for (uint j = 0; j < 23; ++j)
            {
                packet.ReadUInt32("InventoryItem DisplayID", idx, j);
                packet.ReadUInt32("InventoryItem DisplayEnchantID", idx, j);
                packet.ReadByteE<InventoryType>("InventoryItem InvType", idx, j);
            }

            packet.ReadTime("LastPlayedTime", idx);

            packet.ReadInt16("SpecID", idx);
            packet.ReadInt32("SaveVersion", idx);
            packet.ReadInt32("InterfaceVersion", idx);
            packet.ReadUInt32("RestrictionFlags", idx);

            if (ClientVersion.AddedInVersion(ClientVersionBuild.V1_13_7_38386))
                packet.ReadBool("ExpansionChosen", idx);

            packet.ResetBitReader();

            var nameLength = packet.ReadBits("Character Name Length", 6, idx);
            var firstLogin = packet.ReadBit("FirstLogin", idx);
            packet.ReadBit("BoostInProgress", idx);
            packet.ReadBits("CantLoginReason", 5, idx);

            packet.ReadWoWString("Character Name", nameLength, idx);

            if (firstLogin)
            {
                PlayerCreateInfo startPos = new PlayerCreateInfo { Race = race, Class = klass, Map = (uint)mapId, Zone = (uint)zone, Position = pos, Orientation = 0 };
                Storage.StartPositions.Add(startPos, packet.TimeSpan);
            }
        }

        [Parser(Opcode.SMSG_ENUM_CHARACTERS_RESULT)]
        public static void HandleEnumCharactersResult(Packet packet)
        {
            packet.ReadBit("Success");
            packet.ReadBit("IsDeletedCharacters");
            packet.ReadBit("IsTestDemonHunterCreationAllowed");
            packet.ReadBit("HasDemonHunterOnRealm");
            packet.ReadBit("IsDemonHunterCreationAllowed");

            var hasDisabledClassesMask = packet.ReadBit("HasDisabledClassesMask");
            packet.ReadBit("IsAlliedRacesCreationAllowed");

            var charsCount = packet.ReadUInt32("CharactersCount");
            packet.ReadInt32("MaxCharacterLevel");
            var raceUnlockCount = packet.ReadUInt32("RaceUnlockCount");

            if (hasDisabledClassesMask)
                packet.ReadUInt32("DisabledClassesMask");

            for (uint i = 0; i < charsCount; ++i)
                ReadCharactersData(packet, i, "CharactersData");

            for (var i = 0; i < raceUnlockCount; ++i)
                V7_0_3_22248.Parsers.CharacterHandler.ReadRaceUnlockData(packet, i, "RaceUnlockData");
        }

        [Parser(Opcode.SMSG_LEVEL_UP_INFO)]
        public static void HandleLevelUpInfo(Packet packet)
        {
            packet.ReadInt32("Level");
            packet.ReadInt32("HealthDelta");

            for (var i = 0; i < 6; i++)
                packet.ReadInt32("PowerDelta", (PowerType)i);

            for (var i = 0; i < 5; i++)
                packet.ReadInt32("StatDelta", (StatType)i);

            packet.ReadInt32("NumNewTalents");
            packet.ReadInt32("NumNewPvpTalentSlots");
        }

        [Parser(Opcode.CMSG_CREATE_CHARACTER)]
        public static void HandleClientCharCreate(Packet packet)
        {
            var nameLen = packet.ReadBits(6);
            var hasTemplateSet = packet.ReadBit();
            packet.ReadBit("IsTrialBoost");
            packet.ResetBitReader();

            packet.ReadByteE<Race>("RaceID");
            packet.ReadByteE<Class>("ClassID");
            packet.ReadByteE<Gender>("SexID");
            packet.ReadByte("SkinID");
            packet.ReadByte("FaceID");
            packet.ReadByte("HairStyleID");
            packet.ReadByte("HairColorID");
            packet.ReadByte("FacialHairStyleID");
            packet.ReadByte("OutfitID");

            for (var i = 0; i < 3; i++)
                packet.ReadByte("CustomDisplay", i);

            packet.ReadWoWString("Name", nameLen);

            if (hasTemplateSet)
                packet.ReadInt32("TemplateSetID");
        }

        // SMSG_CREATE_CHAR (0x2741) — binary-verified 2026-08-01.
        // Parser [addr] -> [handler]: u8 result, PackedGuid128.
        // Overrides the base parser (u8 Response only, missing the GUID).
        [Parser(Opcode.SMSG_CREATE_CHAR)]
        public static void HandleCreateChar(Packet packet)
        {
            packet.ReadByteE<ResponseCode>("Response");
            packet.ReadPackedGuid128("GUID");
        }

        // SMSG_CHARACTER_RENAME_RESULT (0x27AB) — binary-verified 2026-08-01.
        // Parser [addr] -> [handler]: u8 result, u8 flags (bit7 has
        // GUID), 6-bit name length + name, conditional PackedGuid128.
        // Overrides the base parser (GUID + CString).
        [Parser(Opcode.SMSG_CHARACTER_RENAME_RESULT)]
        public static void HandleServerCharRename(Packet packet)
        {
            packet.ReadByteE<ResponseCode>("Result");
            packet.ResetBitReader();
            var hasGuid = packet.ReadBit("HasGUID");
            var nameLen = packet.ReadBits(6);
            if (hasGuid)
                packet.ReadPackedGuid128("GUID");
            packet.ReadWoWString("New Name", nameLen);
        }

        // SMSG_REALM_LOOKUP_INFO (0x2812) — binary-verified 2026-08-01.
        // Parser [addr] -> [handler]: 2x (u32 size + bytes).
        [Parser(Opcode.SMSG_REALM_LOOKUP_INFO)]
        public static void HandleRealmLookupInfo(Packet packet)
        {
            var len1 = packet.ReadUInt32("Length 1");
            packet.ReadBytes("Data 1", (int)len1);
            var len2 = packet.ReadUInt32("Length 2");
            packet.ReadBytes("Data 2", (int)len2);
        }

        // SMSG_GET_VAS_TRANSFER_TARGET_REALM_LIST_RESULT (0x2831) — binary
        // verified header u32 result, u32 unk, u32 count, u32 unk. Each entry
        // reads RealmAddress, five u32 values, a 9-bit name length, and the
        // name bytes through [handler] / [handler].
        [Parser(Opcode.SMSG_GET_VAS_TRANSFER_TARGET_REALM_LIST_RESULT)]
        public static void HandleGetVasTransferTargetRealmListResult(Packet packet)
        {
            packet.ReadUInt32("Result");
            packet.ReadUInt32("Unk1");
            var count = packet.ReadUInt32("Count");
            packet.ReadUInt32("Unk2");
            for (var i = 0; i < count; ++i)
            {
                packet.ReadUInt32("RealmAddress", i);
                for (var j = 0; j < 5; ++j)
                    packet.ReadUInt32("Unk", i, j);
                packet.ResetBitReader();
                var nameLen = packet.ReadBits(9);
                packet.ReadWoWString("Name", nameLen, i);
            }
        }

        // Character Upgrade (boost) SMSGs — binary-verified 2026-08-01.
        // SMSG_CHARACTER_UPGRADE_STARTED is already correct via the V6_0_2
        // fallback (PackedGuid128); these 5 are not in the fallback chain.

        // SMSG_CHARACTER_UPGRADE_COMPLETE (0x2804): PackedGuid + u32 count +
        // count x u32 (granted values). Parser [addr] -> [handler].
        [Parser(Opcode.SMSG_CHARACTER_UPGRADE_COMPLETE)]
        public static void HandleCharacterUpgradeComplete(Packet packet)
        {
            packet.ReadPackedGuid128("CharacterGUID");
            var count = packet.ReadUInt32("Count");
            for (var i = 0; i < count; ++i)
                packet.ReadUInt32("Value", i);
        }

        // SMSG_CHARACTER_UPGRADE_ABORTED (0x2805): PackedGuid.
        // Parser [addr] -> [handler].
        [Parser(Opcode.SMSG_CHARACTER_UPGRADE_ABORTED)]
        public static void HandleCharacterUpgradeAborted(Packet packet)
        {
            packet.ReadPackedGuid128("CharacterGUID");
        }

        // SMSG_CHARACTER_CHECK_UPGRADE_RESULT (0x2806): u32 result (the
        // handler reads only the first u32 and fires frame-script event
        // 0x632f89fa2273f87f). Parser [addr] -> handler [addr].
        [Parser(Opcode.SMSG_CHARACTER_CHECK_UPGRADE_RESULT)]
        public static void HandleCharacterCheckUpgradeResult(Packet packet)
        {
            packet.ReadUInt32("Result");
        }

        // SMSG_SET_CHR_UPGRADE_TIER (0x25F5): u32 tier.
        // Parser [addr] -> handler [handler].
        [Parser(Opcode.SMSG_SET_CHR_UPGRADE_TIER)]
        public static void HandleSetChrUpgradeTier(Packet packet)
        {
            packet.ReadUInt32("Tier");
        }

        // SMSG_CHARACTER_UPGRADE_MANUAL_UNREVOKE_RESULT (0x2807): 4x u32.
        // Parser [addr] -> handler [handler].
        [Parser(Opcode.SMSG_CHARACTER_UPGRADE_MANUAL_UNREVOKE_RESULT)]
        public static void HandleCharacterUpgradeManualUnrevokeResult(Packet packet)
        {
            packet.ReadUInt32("Result");
            packet.ReadUInt32("Unk1");
            packet.ReadUInt32("Unk2");
            packet.ReadUInt32("Unk3");
        }
    }
}
