using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class AccountDataHandler
    {
        public static void ReadAccountCharacterData(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("WowAccount", idx);
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadUInt32("VirtualRealmAddress", idx);
            packet.ReadByteE<Race>("RaceID", idx);
            packet.ReadByteE<Class>("ClassID", idx);
            packet.ReadByteE<Gender>("SexID", idx);
            packet.ReadByte("ExperienceLevel", idx);
            packet.ReadTime64("LastActiveTime", idx);
            packet.ReadInt32("ContentSetID", idx);

            packet.ResetBitReader();

            uint characterNameLength = packet.ReadBits(6);
            uint realmNameLength = packet.ReadBits(9);

            packet.ReadWoWString("CharacterName", characterNameLength, idx);
            packet.ReadWoWString("RealmName", realmNameLength, idx);
        }

        [Parser(Opcode.SMSG_GET_ACCOUNT_CHARACTER_LIST_RESULT, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleGetAccountCharacterListResult(Packet packet)
        {
            packet.ReadUInt32("Token");
            uint count = packet.ReadUInt32("CharactersCount");

            packet.ResetBitReader();

            packet.ReadBit("ConsoleCommand");

            for (var i = 0; i < count; ++i)
                ReadAccountCharacterData(packet, "Characters", i);
        }

        [Parser(Opcode.SMSG_CACHE_INFO, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleCacheInfo(Packet packet)
        {
            var cacheInfoCount = packet.ReadUInt32("CacheInfoCount");

            packet.ResetBitReader();

            var signatureLen = packet.ReadBits(6);

            for (var i = 0; i < cacheInfoCount; ++i)
            {
                packet.ResetBitReader();

                var variableNameLen = packet.ReadBits(6);
                var valueLen = packet.ReadBits(6);

                packet.WriteLine($"[{i.ToString()}] VariableName: \"{packet.ReadWoWString((int)variableNameLen)}\" Value: \"{packet.ReadWoWString((int)valueLen)}\"");
            }

            packet.ReadWoWString("Signature", signatureLen);
        }

        [Parser(Opcode.SMSG_ACCOUNT_DATA_TIMES, ClientVersionBuild.V3_4_3_51505)]
        public static void HandleAccountDataTimes(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadTime64("ServerTime");

            var count = ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817) ? 17 : 15;

            for (var i = 0; i < count; ++i)
                packet.ReadTime64($"[{(AccountDataType)i}] Time", i);
        }

        [Parser(Opcode.CMSG_REQUEST_ACCOUNT_DATA, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleRequestAccountData(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadInt32E<AccountDataType>("DataType");
        }

        [Parser(Opcode.SMSG_UPDATE_ACCOUNT_DATA, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleServerUpdateAccountData(Packet packet)
        {
            packet.ReadTime64("Time");
            var decompCount = packet.ReadInt32();
            packet.ReadPackedGuid128("Guid");
            packet.ReadInt32E<AccountDataType>("DataType");
            var compCount = packet.ReadInt32();

            var pkt = packet.Inflate(compCount, decompCount, false);
            var data = pkt.ReadWoWString(decompCount);

            packet.AddValue("Account Data", data);
        }

        [Parser(Opcode.CMSG_UPDATE_ACCOUNT_DATA, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleClientUpdateAccountData(Packet packet)
        {
            packet.ReadTime64("Time");

            var decompCount = packet.ReadInt32();
            packet.ReadPackedGuid128("Guid");
            packet.ReadInt32E<AccountDataType>("DataType");
            var compCount = packet.ReadInt32();

            var pkt = packet.Inflate(compCount, decompCount, false);
            var data = pkt.ReadWoWString(decompCount);

            packet.AddValue("CompressedData", data);
        }

        [Parser(Opcode.CMSG_ACCOUNT_NOTIFICATION_ACKNOWLEDGED, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAccountNotificationAckknowledged(Packet packet)
        {
            packet.ReadUInt64("InstanceID");
            packet.ReadUInt32("OpenSeconds");
            packet.ReadUInt32("ReadSeconds");
        }

        [Parser(Opcode.SMSG_LOGOUT_CANCEL_ACK, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAccountNull(Packet packet)
        {
        }

        [Parser(Opcode.SMSG_LIVE_REGION_ACCOUNT_RESTORE_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_5_61815)]
        [Parser(Opcode.SMSG_LIVE_REGION_CHARACTER_COPY_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_5_61815)]
        public static void HandleLiveRegionResultLegacy(Packet packet)
        {
            packet.ReadBit("UnkBool");
            packet.ReadUInt32("UnkUInt32");
        }

        [Parser(Opcode.SMSG_LIVE_REGION_ACCOUNT_RESTORE_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_5_61815)]
        [Parser(Opcode.SMSG_LIVE_REGION_CHARACTER_COPY_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_5_61815)]
        public static void HandleLiveRegionResult(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32");
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_LIVE_REGION_KEY_BINDINGS_COPY_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLiveRegionKeyBindingsCopyResult(Packet packet)
        {
            // Same shared parser as the account restore / character copy
            // results in 3.4.0-3.4.3 (parser [addr] at every bound):
            // one byte whose bit 7 is the result flag (client does `shr al, 7`),
            // then a UInt32. Absent from the 3.4.4/3.4.5 tables and binaries
            // (raw probes of 0x276F/0x2775/0x2773 find no case). No
            // TrinityCore struct exists (TC master: UNKNOWN_OPCODE).
            packet.ReadBit("UnkBool");
            packet.ReadUInt32("UnkUInt32");
        }

        [Parser(Opcode.SMSG_GET_REMAINING_GAME_TIME_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleGetRemainingGameTimeResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_GENERATE_SSO_TOKEN_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleGenerateSsoTokenResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt64("UnkUInt64_1");
            packet.ReadUInt64("UnkUInt64_2");
            var stringLength = packet.ReadBits("StringLength", 7);
            packet.ReadWoWString("String", stringLength);
        }

        [Parser(Opcode.SMSG_UPDATE_GAME_TIME_STATE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleUpdateGameTimeState(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt32("UnkUInt32_3");
            packet.ReadBit("UnkBool_1");
            packet.ReadBit("UnkBool_2");
            packet.ReadBit("UnkBool_3");
        }

        [Parser(Opcode.SMSG_ACCOUNT_NOTIFICATIONS_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleAccountNotificationsResponse(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadUInt64("UnkUInt64_1", i);
                packet.ReadUInt64("UnkUInt64_2", i);
            }
        }

        [Parser(Opcode.SMSG_LIVE_REGION_GET_ACCOUNT_CHARACTER_LIST_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleLiveRegionGetAccountCharacterListResult(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            var count = packet.ReadUInt32("Count");
            packet.ReadByte("UnkByteFlag");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadPackedGuid128("Guid_1", i);
                packet.ReadPackedGuid128("Guid_2", i);
                packet.ReadUInt32("UnkUInt32_2", i);
                packet.ReadByte("UnkByte_1", i);
                packet.ReadByte("UnkByte_2", i);
                packet.ReadByte("UnkByte_3", i);
                packet.ReadByte("UnkByte_4", i);
                packet.ReadUInt64("UnkUInt64", i);
                packet.ReadUInt32("UnkUInt32_3", i);
                packet.ResetBitReader();
                var stringLength1 = packet.ReadBits("StringLength_1", 6, i);
                var stringLength2 = packet.ReadBits("StringLength_2", 9, i);
                packet.ResetBitReader();
                packet.ReadWoWString("String_1", (int)stringLength1, i);
                packet.ReadWoWString("String_2", (int)stringLength2, i);
            }
        }
    }
}
