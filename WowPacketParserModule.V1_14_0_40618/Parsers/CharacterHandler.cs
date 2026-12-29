using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class CharacterHandler
    {
        // SMSG_CHAR_CUSTOMIZE_SUCCESS (0x26D9) — binary-verified 2026-10-11
        // (1.14.0.40618, builder [addr]). The 1.14.x modernization: the
        // fixed appearance bytes of 1.13.2 are replaced by a counted
        // ChrCustomizationChoice (u32 option, u32 choice) array. The inherited
        // V7_0_3 fallback parser reads the old fixed layout and would desync.
        //
        // Client read sequence:
        //   PackedObjGuid, u8 SexID, u32 count,
        //   count x (u32 option, u32 choice), 6-bit name length, name
        [Parser(Opcode.SMSG_CHAR_CUSTOMIZE_SUCCESS)]
        public static void HandleServerCharCustomize(Packet packet)
        {
            packet.ReadPackedGuid128("CharGUID");
            packet.ReadByteE<Gender>("SexID");

            var count = packet.ReadUInt32("CustomizationsCount");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadUInt32("ChrCustomizationOptionID", i);
                packet.ReadUInt32("ChrCustomizationChoiceID", i);
            }

            packet.ResetBitReader();
            var nameLength = packet.ReadBits(6);
            packet.ReadWoWString("Name", nameLength);
        }

        // SMSG_CHARACTER_UPGRADE_COMPLETE (0x27B6) — binary-verified 2026-10-11
        // (builder [addr]): PackedObjGuid, u32 count, count x u32
        // (granted values). Not present in the inherited chain.
        [Parser(Opcode.SMSG_CHARACTER_UPGRADE_COMPLETE)]
        public static void HandleCharacterUpgradeComplete(Packet packet)
        {
            packet.ReadPackedGuid128("CharacterGUID");
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
                packet.ReadUInt32("Value", i);
        }

        // SMSG_CHARACTER_UPGRADE_ABORTED (0x27B7) — binary-verified
        // 2026-10-11: shares the builder at [addr] with UPGRADE_STARTED.
        // Reads only PackedObjGuid. Not present in the inherited chain.
        [Parser(Opcode.SMSG_CHARACTER_UPGRADE_ABORTED)]
        public static void HandleCharacterUpgradeAborted(Packet packet)
        {
            packet.ReadPackedGuid128("CharacterGUID");
        }

        // SMSG_CHARACTER_CHECK_UPGRADE_RESULT (0x27B8) — raw-wrap builder
        // (Generic_RawWrap_Builder [addr]); the consumer reads a single
        // u32 result. Structure carried over from the 1.13.2 binary-verified
        // parser (shapes identical; 1.14.0 builder is the shared raw-wrap).
        [Parser(Opcode.SMSG_CHARACTER_CHECK_UPGRADE_RESULT)]
        public static void HandleCharacterCheckUpgradeResult(Packet packet)
        {
            packet.ReadUInt32("Result");
        }

        // SMSG_SET_CHR_UPGRADE_TIER (0x25D7) — raw-wrap builder, u32 tier.
        // Carried over from the 1.13.2 binary-verified parser.
        [Parser(Opcode.SMSG_SET_CHR_UPGRADE_TIER)]
        public static void HandleSetChrUpgradeTier(Packet packet)
        {
            packet.ReadUInt32("Tier");
        }

        // SMSG_CHARACTER_UPGRADE_MANUAL_UNREVOKE_RESULT (0x27B9) — 4 x u32.
        // Carried over from the 1.13.2 binary-verified parser.
        [Parser(Opcode.SMSG_CHARACTER_UPGRADE_MANUAL_UNREVOKE_RESULT)]
        public static void HandleCharacterUpgradeManualUnrevokeResult(Packet packet)
        {
            packet.ReadUInt32("Result");
            packet.ReadUInt32("Unk1");
            packet.ReadUInt32("Unk2");
            packet.ReadUInt32("Unk3");
        }

        // SMSG_REALM_LOOKUP_INFO (0x27C3) — 2 x (u32 size + bytes). Not
        // present in the inherited chain. Carried over from the 1.13.2
        // binary-verified parser.
        [Parser(Opcode.SMSG_REALM_LOOKUP_INFO)]
        public static void HandleRealmLookupInfo(Packet packet)
        {
            var len1 = packet.ReadUInt32("Length 1");
            packet.ReadBytes("Data 1", (int)len1);
            var len2 = packet.ReadUInt32("Length 2");
            packet.ReadBytes("Data 2", (int)len2);
        }

        // SMSG_GET_VAS_TRANSFER_TARGET_REALM_LIST_RESULT (0x27EA) — binary
        // verified header u32 x4 with the fourth value as entry count. Each
        // entry reads RealmAddress, five u32 values, one byte, one u32, a
        // 9-bit name length, and the name bytes.
        [Parser(Opcode.SMSG_GET_VAS_TRANSFER_TARGET_REALM_LIST_RESULT)]
        public static void HandleGetVasTransferTargetRealmListResult(Packet packet)
        {
            packet.ReadUInt32("Result");
            packet.ReadUInt32("Unk1");
            packet.ReadUInt32("Unk2");
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadUInt32("RealmAddress", i);
                for (var j = 0; j < 5; ++j)
                    packet.ReadUInt32("Unk", i, j);
                packet.ReadByte("Unk Byte", i);
                packet.ReadUInt32("Unk UInt32", i);
                packet.ResetBitReader();
                var nameLen = packet.ReadBits(9);
                packet.ReadWoWString("Name", nameLen, i);
            }
        }
    }
}
