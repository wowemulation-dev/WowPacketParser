using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class ContactHandler
    {
        public static void ReadContactInfo(Packet packet, params object[] index)
        {
            packet.ReadPackedGuid128("Guid", index);
            packet.ReadPackedGuid128("WowAccount", index);

            packet.ReadUInt32("VirtualRealmAddr", index);
            packet.ReadUInt32("NativeRealmAddr", index);
            packet.ReadUInt32("TypeFlags", index);

            packet.ReadByte("Status", index);

            packet.ReadUInt32<AreaId>("AreaID", index);
            packet.ReadUInt32("Level", index);
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                packet.ReadByteE<Class>("ClassID", index);
            else
                packet.ReadUInt32("ClassID", index);

            packet.ResetBitReader();

            var notesLen = packet.ReadBits(10);
            if (ClientVersion.RemovedInVersion(ClientVersionBuild.V3_4_4_59817))
                packet.ReadBit("Mobile");
            packet.ReadWoWString("Notes", notesLen);
        }

        public static void ReadQualifiedGUID(Packet packet, params object[] indexes)
        {
            packet.ReadInt32("VirtualRealmAddress", indexes);
            packet.ReadPackedGuid128("Guid", indexes);
        }

        [Parser(Opcode.SMSG_CONTACT_LIST, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleContactList(Packet packet)
        {
            packet.ReadInt32E<ContactListFlag>("List Flags");
            var contactInfoCount = packet.ReadBits("ContactInfoCount", 8);

            for (var i = 0; i < contactInfoCount; i++)
                ReadContactInfo(packet, i);
        }

        [Parser(Opcode.SMSG_FRIEND_STATUS, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleFriendStatus(Packet packet)
        {
            packet.ReadByte("FriendResult");

            packet.ReadPackedGuid128("Guid");
            packet.ReadPackedGuid128("WowAccount");

            packet.ReadInt32("VirtualRealmAddress");

            packet.ReadByteE<ContactStatus>("Status");

            packet.ReadInt32<AreaId>("AreaID");
            packet.ReadInt32("Level");
            packet.ReadByteE<Class>("ClassID");

            packet.ResetBitReader();

            var notesLen = packet.ReadBits(10);
            packet.ReadWoWString("Notes", notesLen);
        }

        [Parser(Opcode.CMSG_ADD_FRIEND, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAddFriend(Packet packet)
        {
            var nameLength = packet.ReadBits(9);
            var notesLength = packet.ReadBits(10);

            packet.ReadWoWString("Name", nameLength);
            packet.ReadWoWString("Notes", notesLength);
        }

        [Parser(Opcode.CMSG_ADD_IGNORE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAddIgnoreOrMute(Packet packet)
        {
            var nameLength = packet.ReadBits(9);
            packet.ReadPackedGuid128("AccountGUID");
            packet.ReadWoWString("Name", nameLength);
        }

        [Parser(Opcode.CMSG_DEL_FRIEND, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_DEL_IGNORE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleDeleteFriendOrIgnoreOrMute(Packet packet)
        {
            ReadQualifiedGUID(packet, "QualifiedGUID");
        }

        [Parser(Opcode.CMSG_DUEL_RESPONSE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleDuelResponse(Packet packet)
        {
            packet.ReadPackedGuid128("ArbiterGUID");
            packet.ReadBit("Accepted");
            packet.ReadBit("Forfeited");
        }

        [Parser(Opcode.CMSG_SEND_CONTACT_LIST, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleSendContactList(Packet packet)
        {
            packet.ReadUInt32("Flags");
        }

        [Parser(Opcode.CMSG_SET_CONTACT_NOTES, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleSetContactNotes(Packet packet)
        {
            ReadQualifiedGUID(packet, "QualifiedGUID");
            var notesLength = packet.ReadBits(10);
            packet.ReadWoWString("Notes", notesLength);
        }

        [Parser(Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleBatchPresenceSubscription(Packet packet)
        {
            packet.ReadBit("UnkBool");
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
                packet.ReadUInt32("UnkUInt32", i);
        }

        [Parser(Opcode.SMSG_RETURN_RECRUITING_CLUBS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleReturnRecruitingClubs(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
                packet.ReadUInt32("UnkUInt32", i);
            packet.ReadBits("UnkBits", 3);
        }

        private static void ReadReturnApplicantListEntryLegacy(Packet packet, int index)
        {
            packet.ReadPackedGuid128("Guid_1", index);
            packet.ReadPackedGuid128("Guid_2", index);
            packet.ReadUInt32("UnkUInt32_1", index);
            packet.ReadUInt32("UnkUInt32_2", index);
            packet.ReadUInt32("UnkUInt32_3", index);
            packet.ReadUInt32("UnkUInt32_4", index);
            packet.ReadUInt32("UnkUInt32_5", index);
            packet.ReadUInt64("UnkUInt64_1", index);
            packet.ReadUInt64("UnkUInt64_2", index);
            packet.ReadUInt32("UnkUInt32_6", index);

            packet.ResetBitReader();
            var stringLength1 = packet.ReadBits("StringLength_1", 6, index);
            var stringLength2 = packet.ReadBits("StringLength_2", 10, index);
            packet.ReadBits("UnkBits", 4, index);
            packet.ReadBit("UnkBool", index);
            packet.ReadWoWString("String_1", stringLength1, index);
            packet.ReadWoWString("String_2", stringLength2, index);
        }

        [Parser(Opcode.SMSG_RETURN_APPLICANT_LIST, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleReturnApplicantListLegacy(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            var count = packet.ReadUInt32("Count");
            packet.ReadBits("UnkBits", 3);
            for (var i = 0u; i < count; ++i)
                ReadReturnApplicantListEntryLegacy(packet, (int)i);
        }

        private static void ReadReturnApplicantListEntry(Packet packet, int index)
        {
            packet.ReadPackedGuid128("Guid_1", index);
            packet.ReadPackedGuid128("Guid_2", index);
            packet.ReadUInt32("UnkUInt32_1", index);
            packet.ReadByte("UnkByte_1", index);
            packet.ReadByte("UnkByte_2", index);
            packet.ReadUInt32("UnkUInt32_2", index);
            packet.ReadUInt32("UnkUInt32_3", index);
            packet.ReadUInt64("UnkUInt64_1", index);
            packet.ReadUInt64("UnkUInt64_2", index);
            packet.ReadByte("UnkByte_3", index);

            packet.ResetBitReader();
            var stringLength1 = packet.ReadBits("StringLength_1", 6, index);
            var stringLength2 = packet.ReadBits("StringLength_2", 10, index);
            packet.ReadBits("UnkBits", 4, index);
            packet.ReadBit("UnkBool", index);
            packet.ReadWoWString("String_1", stringLength1, index);
            packet.ReadWoWString("String_2", stringLength2, index);
        }

        [Parser(Opcode.SMSG_RETURN_APPLICANT_LIST, ClientBranch.WotLK, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleReturnApplicantList(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            var count = packet.ReadUInt32("Count");
            packet.ReadBits("UnkBits", 3);
            for (var i = 0u; i < count; ++i)
                ReadReturnApplicantListEntry(packet, (int)i);
        }

        private static void ReadClubFinderPostingEntry(Packet packet, int index)
        {
            packet.ResetBitReader();
            var stringLength1 = packet.ReadBits("StringLength_1", 7, index);
            var stringLength2 = packet.ReadBits("StringLength_2", 12, index);
            var stringLength3 = packet.ReadBits("StringLength_3", 6, index);

            packet.ReadPackedGuid128("Guid_1", index);
            packet.ReadUInt32("UnkUInt32_1", index);
            packet.ReadUInt64("UnkUInt64_1", index);
            packet.ReadUInt32("UnkUInt32_2", index);
            packet.ReadUInt32("UnkUInt32_3", index);
            packet.ReadUInt32("UnkUInt32_4", index);
            packet.ReadPackedGuid128("Guid_2", index);
            packet.ReadUInt64("UnkUInt64_2", index);
            packet.ReadUInt64("UnkUInt64_3", index);
            packet.ReadWoWString("String_1", stringLength1, index);
            packet.ReadWoWString("String_2", stringLength2, index);
            packet.ReadWoWString("String_3", stringLength3, index);
        }

        [Parser(Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleClubFinderLookupClubPostingsList(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            packet.ReadBits("UnkBits", 3);
            packet.ReadBit("UnkBool");
            for (var i = 0u; i < count; ++i)
                ReadClubFinderPostingEntry(packet, (int)i);
        }

        [Parser(Opcode.SMSG_CLUB_FINDER_RESPONSE_CHARACTER_APPLICATION_LIST, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        [Parser(Opcode.SMSG_CLUB_FINDER_UPDATE_APPLICATIONS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleClubFinderApplicationList(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            packet.ReadBits("UnkBits_1", 3);
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadPackedGuid128("Guid_1", i);
                packet.ReadPackedGuid128("Guid_2", i);
                packet.ReadUInt32("UnkUInt32", i);
                packet.ReadUInt64("UnkUInt64", i);
                packet.ResetBitReader();
                packet.ReadBits("UnkBits_2", 4, i);
            }
        }

        [Parser(Opcode.SMSG_CLUB_FINDER_RESPONSE_POST_RECRUITMENT_MESSAGE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleClubFinderResponsePostRecruitmentMessage(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadBits("UnkBits_1", 3);
            packet.ReadBits("UnkBits_2", 3);
        }

        [Parser(Opcode.SMSG_CLUB_FINDER_GET_CLUB_POSTING_IDS_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleClubFinderGetClubPostingIdsResponse(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadUInt64("UnkUInt64", i);
                packet.ReadUInt32("UnkUInt32_1", i);
                packet.ReadUInt32("UnkUInt32_2", i);
            }
        }

        [Parser(Opcode.SMSG_CLUB_FINDER_ERROR_MESSAGE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleClubFinderErrorMessage(Packet packet)
        {
            packet.ReadBits("UnkBits_1", 3);
            packet.ReadBits("UnkBits_2", 4);
        }
    }
}
