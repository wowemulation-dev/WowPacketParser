using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V5_5_0_61735.Parsers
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

            packet.ReadByteE<ContactStatus>("Status", index);

            packet.ReadUInt32<AreaId>("AreaID", index);
            packet.ReadUInt32("Level", index);
            packet.ReadByteE<Class>("ClassID", index);

            packet.ResetBitReader();

            var notesLen = packet.ReadBits(10);
            packet.ReadWoWString("Notes", notesLen);
        }

        public static void ReadQualifiedGUID(Packet packet, params object[] indexes)
        {
            packet.ReadInt32("VirtualRealmAddress", indexes);
            packet.ReadPackedGuid128("Guid", indexes);
        }

        [Parser(Opcode.SMSG_CONTACT_LIST)]
        public static void HandleContactList(Packet packet)
        {
            packet.ReadInt32E<ContactListFlag>("List Flags");
            var contactInfoCount = packet.ReadBits("ContactInfoCount", 8);

            for (var i = 0; i < contactInfoCount; i++)
                ReadContactInfo(packet, i);
        }

        [Parser(Opcode.SMSG_FRIEND_STATUS)]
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

        [Parser(Opcode.CMSG_SEND_CONTACT_LIST)]
        public static void HandleSendContactList(Packet packet)
        {
            packet.ReadUInt32("Flags");
        }

        [Parser(Opcode.CMSG_ADD_FRIEND)]
        public static void HandleAddFriend(Packet packet)
        {
            var nameLength = packet.ReadBits(9);
            var notesLength = packet.ReadBits(10);

            packet.ReadWoWString("Name", nameLength);
            packet.ReadWoWString("Notes", notesLength);
        }

        [Parser(Opcode.CMSG_DEL_FRIEND)]
        [Parser(Opcode.CMSG_DEL_IGNORE)]
        public static void HandleDeleteFriendOrIgnoreOrMute(Packet packet)
        {
            ReadQualifiedGUID(packet, "QualifiedGUID");
        }

        [Parser(Opcode.CMSG_SET_CONTACT_NOTES)]
        public static void HandleSetContactNotes(Packet packet)
        {
            ReadQualifiedGUID(packet, "QualifiedGUID");
            var notesLength = packet.ReadBits(10);
            packet.ReadWoWString("Notes", notesLength);
        }

        [Parser(Opcode.CMSG_ADD_IGNORE)]
        public static void HandleAddIgnoreOrMute(Packet packet)
        {
            var nameLength = packet.ReadBits(9);
            packet.ReadPackedGuid128("AccountGUID");
            packet.ReadWoWString("Name", nameLength);
        }

        [Parser(Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleBatchPresenceSubscription(Packet packet)
        {
            var target = ProtocolStateChecks.IsTargetStateBuild();
            packet.ReadBit("UnkBool");
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
            {
                if (target)
                    packet.ReadUInt64("UnkUInt64", i);
                else
                    packet.ReadUInt32("UnkUInt32", i);
            }
        }

        private static void ReadClubFinderPostingEntry(Packet packet, int index)
        {
            packet.ResetBitReader();
            var stringLength1 = packet.ReadBits("StringLength_1", 7);
            var stringLength2 = packet.ReadBits("StringLength_2", 12);
            var stringLength3 = packet.ReadBits("StringLength_3", 6);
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

        [Parser(Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleClubFinderLookupClubPostingsList(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            packet.ReadBits("UnkBits", 3);
            packet.ReadBit("UnkBool");
            for (var i = 0u; i < count; ++i)
                ReadClubFinderPostingEntry(packet, (int)i);
        }

        [Parser(Opcode.SMSG_CLUB_FINDER_RESPONSE_CHARACTER_APPLICATION_LIST, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CLUB_FINDER_RESPONSE_CHARACTER_APPLICATION_LIST, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CLUB_FINDER_RESPONSE_CHARACTER_APPLICATION_LIST, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        [Parser(Opcode.SMSG_CLUB_FINDER_UPDATE_APPLICATIONS, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CLUB_FINDER_UPDATE_APPLICATIONS, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CLUB_FINDER_UPDATE_APPLICATIONS, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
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
                packet.ReadBits("UnkBits_2", 4);
            }
        }

        [Parser(Opcode.SMSG_CLUB_FINDER_ERROR_MESSAGE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CLUB_FINDER_ERROR_MESSAGE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CLUB_FINDER_ERROR_MESSAGE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleClubFinderErrorMessage(Packet packet)
        {
            packet.ReadBits("UnkBits_1", 3);
            packet.ReadBits("UnkBits_2", 4);
        }

        [Parser(Opcode.SMSG_CLUB_FINDER_WHISPER_APPLICANT_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CLUB_FINDER_WHISPER_APPLICANT_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CLUB_FINDER_WHISPER_APPLICANT_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleClubFinderWhisperApplicantResponse(Packet packet)
        {
            packet.ReadPackedGuid128("Guid_1");
            packet.ReadPackedGuid128("Guid_2");
        }

        [Parser(Opcode.SMSG_CLUB_FINDER_RESPONSE_POST_RECRUITMENT_MESSAGE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CLUB_FINDER_RESPONSE_POST_RECRUITMENT_MESSAGE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CLUB_FINDER_RESPONSE_POST_RECRUITMENT_MESSAGE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleClubFinderResponsePostRecruitmentMessage(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadBits("UnkBits_1", 3);
            packet.ReadBits("UnkBits_2", 3);
        }

        [Parser(Opcode.SMSG_CLUB_FINDER_GET_CLUB_POSTING_IDS_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CLUB_FINDER_GET_CLUB_POSTING_IDS_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CLUB_FINDER_GET_CLUB_POSTING_IDS_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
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

        [Parser(Opcode.SMSG_RETURN_RECRUITING_CLUBS, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_RETURN_RECRUITING_CLUBS, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_RETURN_RECRUITING_CLUBS, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleReturnRecruitingClubs(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
                packet.ReadUInt32("UnkUInt32", i);
            packet.ReadBits("UnkBits", 3);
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

        [Parser(Opcode.SMSG_RETURN_APPLICANT_LIST, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_RETURN_APPLICANT_LIST, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_RETURN_APPLICANT_LIST, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleReturnApplicantList(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            var count = packet.ReadUInt32("Count");
            packet.ResetBitReader();
            packet.ReadBits("UnkBits", 3);
            for (var i = 0u; i < count; ++i)
                ReadReturnApplicantListEntry(packet, (int)i);
        }
    }
}
