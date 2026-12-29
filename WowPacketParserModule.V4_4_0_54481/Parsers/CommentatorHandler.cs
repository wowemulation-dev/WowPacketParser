using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V4_4_0_54481.Parsers
{
    public static class CommentatorHandler
    {
        private static void ReadCommentatorPlayerNestedB(Packet packet, params object[] idx)
        {
            packet.ReadUInt32("Unk0", idx);
            packet.ReadUInt32("Unk1", idx);
            packet.ReadSingle("Unk2", idx);
            packet.ReadByte("Unk3", idx);
        }

        private static void ReadCommentatorPlayerNestedA(Packet packet, params object[] idx)
        {
            for (var i = 0; i < 5; ++i)
                packet.ReadUInt32("Unk", idx, i);
            packet.ReadSingle("UnkFloat", idx);

            packet.ResetBitReader();
            var flag0 = packet.ReadBit("Flag0", idx);
            var flag1 = packet.ReadBit("Flag1", idx);
            packet.ReadBit("Flag2", idx);

            if (flag0)
                packet.ReadUInt32("UnkFlag0", idx);
            if (flag1)
                packet.ReadUInt32("UnkFlag1", idx);
        }

        private static void ReadCommentatorPlayer(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadByte("UnkByte0", idx);
            packet.ReadUInt32("UnkUInt32_0", idx);
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V4_4_0_55006))
                packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt16("UnkUInt16_0", idx);
            packet.ReadUInt16("UnkUInt16_1", idx);
            for (var i = 0; i < 4; ++i)
                packet.ReadUInt32("UnkUInt32_2", idx, i);
            packet.ReadByte("UnkByte1", idx);
            packet.ReadByte("UnkByte2", idx);

            var countA = packet.ReadUInt32("VecACount", idx);
            var countB = packet.ReadUInt32("VecBCount", idx);
            var countC = packet.ReadUInt32("VecCCount", idx);

            for (var i = 0; i < countB; ++i)
                ReadCommentatorPlayerNestedB(packet, idx, i);
            for (var i = 0; i < countC; ++i)
            {
                packet.ReadUInt32("VecC0", idx, i);
                packet.ReadUInt32("VecC1", idx, i);
            }
            for (var i = 0; i < countA; ++i)
                ReadCommentatorPlayerNestedA(packet, idx, i);
        }

        [Parser(Opcode.SMSG_COMMENTATOR_PLAYER_INFO, ClientBranch.Cata)]
        public static void HandleCommentatorPlayerInfo(Packet packet)
        {
            packet.ReadUInt32("MapID");
            packet.ReadUInt32("InstanceKey0");
            packet.ReadUInt16("InstanceKey1");
            packet.ReadByte("InstanceKey2");
            packet.ReadUInt64("InstanceKey3");

            var playerCount = packet.ReadUInt32("PlayerCount");
            packet.ResetBitReader();
            packet.ReadBit("UnkBit");

            for (var i = 0; i < playerCount; ++i)
                ReadCommentatorPlayer(packet, i);
        }
    }
}
