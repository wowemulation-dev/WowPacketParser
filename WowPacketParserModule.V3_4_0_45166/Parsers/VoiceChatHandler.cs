using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class VoiceChatHandler
    {
        [Parser(Opcode.SMSG_VOICE_CHANNEL_STT_TOKEN_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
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

        [Parser(Opcode.SMSG_VOICE_LOGIN_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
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

        [Parser(Opcode.SMSG_VOICE_CHANNEL_INFO_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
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
