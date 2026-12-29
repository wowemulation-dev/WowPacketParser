using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V5_5_0_61735.Parsers
{
    public static class VoiceChatHandler
    {
        [Parser(Opcode.CMSG_VOICE_CHAT_JOIN_CHANNEL)]
        public static void HandleVoiceChatJoinChannel(Packet packet)
        {
            packet.ReadByte("ChannelID");
        }

        [Parser(Opcode.CMSG_VOICE_CHAT_LOGIN)]
        public static void HandleVoiceChatZero(Packet packet)
        {
        }

        [Parser(Opcode.SMSG_VOICE_CHANNEL_STT_TOKEN_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_VOICE_CHANNEL_STT_TOKEN_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_VOICE_CHANNEL_STT_TOKEN_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleVoiceChannelSttTokenResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32");
            var stringLength1 = packet.ReadBits("StringLength_1", 7);
            var stringLength2 = packet.ReadBits("StringLength_2", 9);
            if (stringLength1 > 1)
                packet.ReadBytes("String_1", (int)stringLength1);
            if (stringLength2 > 1)
                packet.ReadBytes("String_2", (int)stringLength2);
        }

        [Parser(Opcode.SMSG_VOICE_LOGIN_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_VOICE_LOGIN_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_VOICE_LOGIN_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleVoiceLoginResponse(Packet packet)
        {
            packet.ReadByte("UnkByte");
            packet.ReadUInt32("UnkUInt32");
            var stringLength1 = packet.ReadBits("StringLength_1", 7);
            var stringLength2 = packet.ReadBits("StringLength_2", 6);
            var stringLength3 = packet.ReadBits("StringLength_3", 9);
            if (stringLength1 > 1)
                packet.ReadBytes("String_1", (int)stringLength1);
            if (stringLength2 > 1)
                packet.ReadBytes("String_2", (int)stringLength2);
            if (stringLength3 > 1)
                packet.ReadBytes("String_3", (int)stringLength3);
        }

        [Parser(Opcode.SMSG_VOICE_CHANNEL_INFO_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_VOICE_CHANNEL_INFO_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_VOICE_CHANNEL_INFO_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleVoiceChannelInfoResponse(Packet packet)
        {
            packet.ReadByte("UnkByte_1");
            packet.ReadUInt32("UnkUInt32");
            packet.ReadByte("UnkByte_2");
            packet.ReadUInt64("UnkUInt64_1");
            packet.ReadUInt64("UnkUInt64_2");
            packet.ReadPackedGuid128("Guid");
            var stringLength1 = packet.ReadBits("StringLength_1", 7);
            var stringLength2 = packet.ReadBits("StringLength_2", 9);
            var stringLength3 = packet.ReadBits("StringLength_3", 7);
            if (stringLength1 > 1)
                packet.ReadBytes("String_1", (int)stringLength1);
            if (stringLength2 > 1)
                packet.ReadBytes("String_2", (int)stringLength2);
            if (stringLength3 > 1)
                packet.ReadBytes("String_3", (int)stringLength3);
        }
    }
}
