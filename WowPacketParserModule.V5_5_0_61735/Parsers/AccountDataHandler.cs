using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V5_5_0_61735.Parsers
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

        public static void ItemCollectionItemData(Packet packet, params object[] idx)
        {
            packet.ReadInt32("ID", idx);
            packet.ReadByte("Type", idx);
            packet.ReadInt64("Unknown1110", idx);
            packet.ReadInt32("Flags", idx);
        }

        [Parser(Opcode.SMSG_ACCOUNT_NOTIFICATIONS_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_ACCOUNT_NOTIFICATIONS_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_ACCOUNT_NOTIFICATIONS_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleAccountNotificationsResponse(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadUInt64("UnkUInt64_1", i);
                packet.ReadUInt64("UnkUInt64_2", i);
            }
        }

        [Parser(Opcode.SMSG_CACHE_INFO)]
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

        [Parser(Opcode.SMSG_UPDATE_ACCOUNT_DATA)]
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

        [Parser(Opcode.SMSG_UPDATE_ACCOUNT_DATA_COMPLETE)]
        public static void HandleUpdateAccountDataComplete(Packet packet)
        {
            packet.ReadPackedGuid128("Player");
            packet.ReadInt32E<AccountDataType>("DataType");
            packet.ReadInt32("Result");
        }

        [Parser(Opcode.SMSG_ACCOUNT_DATA_TIMES)]
        public static void HandleAccountDataTimes(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadTime64("ServerTime");

            for (var i = 0; i < 17; ++i)
                packet.ReadTime64($"[{(AccountDataType)i}] Time", i);
        }

        [Parser(Opcode.SMSG_GET_ACCOUNT_CHARACTER_LIST_RESULT)]
        public static void HandleGetAccountCharacterListResult(Packet packet)
        {
            packet.ReadUInt32("Token");
            uint count = packet.ReadUInt32("CharactersCount");

            packet.ResetBitReader();

            packet.ReadBit("ConsoleCommand");

            for (var i = 0; i < count; ++i)
                ReadAccountCharacterData(packet, "Characters", i);
        }

        [Parser(Opcode.SMSG_ACCOUNT_ITEM_COLLECTION_DATA)]
        public static void HandleAccountItemCollectionData(Packet packet)
        {
            packet.ReadUInt32("Unknown1110_1");
            packet.ReadByte("Type");
            uint count = packet.ReadUInt32("ItemsCount");

            for (var i = 0; i < count; ++i)
                ItemCollectionItemData(packet, "Items", i);

            packet.ResetBitReader();
            packet.ReadBit("Unknown1110_2");
        }

        [Parser(Opcode.CMSG_REQUEST_ACCOUNT_DATA)]
        public static void HandleRequestAccountData(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadInt32E<AccountDataType>("DataType");
        }

        [Parser(Opcode.CMSG_UPDATE_ACCOUNT_DATA)]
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

        [Parser(Opcode.CMSG_ACCOUNT_NOTIFICATION_ACKNOWLEDGED)]
        public static void HandleAccountNotificationAckknowledged(Packet packet)
        {
            packet.ReadUInt64("InstanceID");
            packet.ReadUInt32("OpenSeconds");
            packet.ReadUInt32("ReadSeconds");
        }

        [Parser(Opcode.SMSG_LOGOUT_CANCEL_ACK)]
        public static void HandleAccountNull(Packet packet)
        {
        }

        [Parser(Opcode.SMSG_GET_REMAINING_GAME_TIME_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_GET_REMAINING_GAME_TIME_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_GET_REMAINING_GAME_TIME_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleGetRemainingGameTimeResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_GENERATE_SSO_TOKEN_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_GENERATE_SSO_TOKEN_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_GENERATE_SSO_TOKEN_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleGenerateSsoTokenResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt64("UnkUInt64_1");
            packet.ReadUInt64("UnkUInt64_2");
            var stringLength = packet.ReadBits("StringLength", 7);
            packet.ReadWoWString("String", stringLength);
        }

        [Parser(Opcode.SMSG_PLAYER_OPEN_SUBSCRIPTION_INTERSTITIAL, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_PLAYER_OPEN_SUBSCRIPTION_INTERSTITIAL, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_PLAYER_OPEN_SUBSCRIPTION_INTERSTITIAL, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandlePlayerOpenSubscriptionInterstitial(Packet packet)
        {
            packet.ReadBits("UnkBits", 2);
        }

        [Parser(Opcode.SMSG_LIVE_REGION_GET_ACCOUNT_CHARACTER_LIST_RESULT, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_LIVE_REGION_GET_ACCOUNT_CHARACTER_LIST_RESULT, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_LIVE_REGION_GET_ACCOUNT_CHARACTER_LIST_RESULT, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleLiveRegionGetAccountCharacterListResult(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            var count = packet.ReadUInt32("Count");
            packet.ReadBit("UnkBool_1");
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
                var stringLength1 = packet.ReadBits("StringLength_1", 6);
                var stringLength2 = packet.ReadBits("StringLength_2", 9);
                packet.ReadWoWString("String_1", stringLength1);
                packet.ReadWoWString("String_2", stringLength2);
            }
        }

        [Parser(Opcode.SMSG_ACCOUNT_CONVERSION_STATE_UPDATE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_ACCOUNT_CONVERSION_STATE_UPDATE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_ACCOUNT_CONVERSION_STATE_UPDATE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleAccountConversionStateUpdate(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32");
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_UPDATE_GAME_TIME_STATE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_UPDATE_GAME_TIME_STATE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_UPDATE_GAME_TIME_STATE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleUpdateGameTimeState(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt32("UnkUInt32_3");
            packet.ReadBit("UnkBool_1");
            packet.ReadBit("UnkBool_2");
            packet.ReadBit("UnkBool_3");
        }

        [Parser(Opcode.SMSG_ACCOUNT_EXPORT_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_ACCOUNT_EXPORT_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_ACCOUNT_EXPORT_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleAccountExportResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadByte("UnkByte");
            var length = packet.ReadUInt32("DataLength");
            packet.ReadBytes("Data", (int)length);
        }
    }
}
