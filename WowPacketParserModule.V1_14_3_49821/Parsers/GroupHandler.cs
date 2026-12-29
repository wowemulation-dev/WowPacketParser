using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_3_49821.Parsers
{
    public static class GroupHandler
    {
        private static void ReadPartyInviteSubBlockA(Packet packet, params object[] indexes)
        {
            var count1 = packet.ReadUInt32("Count 1", indexes);
            var count2 = packet.ReadUInt32("Count 2", indexes);
            var count3 = packet.ReadUInt32("Count 3", indexes);

            for (var i = 0; i < count1; ++i)
                packet.ReadUInt32("Value 1", indexes, i);
            for (var i = 0; i < count2; ++i)
                packet.ReadUInt32("Value 2", indexes, i);
            for (var i = 0; i < count3; ++i)
                packet.ReadUInt64("Value 3", indexes, i);
        }

        private static void ReadPartyInviteSubBlockB(Packet packet, params object[] indexes)
        {
            packet.ResetBitReader();
            var nameLength = packet.ReadBits(9);
            packet.ReadBit("Flag 1", indexes);
            packet.ReadBit("Flag 2", indexes);
            packet.ResetBitReader();

            packet.ReadPackedGuid128("Guid", indexes);
            packet.ReadUInt32("Value 1", indexes);
            packet.ReadUInt64("Value 2", indexes);
            packet.ReadByte("Value 3", indexes);
            packet.ReadWoWString("Name", nameLength, indexes);
        }

        [Parser(Opcode.SMSG_CONFIRM_PARTY_INVITE)]
        public static void HandleConfirmPartyInvite(Packet packet)
        {
            packet.ReadPackedGuid128("Guid 1");
            packet.ReadPackedGuid128("Guid 2");

            ReadPartyInviteSubBlockA(packet, "SubBlockA");

            packet.ReadUInt64("Unk UInt64");
            packet.ReadByte("Unk Byte");
            packet.ReadUInt32("Unk UInt32 1");
            packet.ReadUInt32("Unk UInt32 2");
            packet.ReadUInt32("Unk UInt32 3");

            packet.ResetBitReader();
            var nameLength = packet.ReadBits(9);
            packet.ReadBit("Flag 1");
            packet.ReadBit("Flag 2");
            packet.ReadBit("Flag 3");
            packet.ResetBitReader();

            ReadPartyInviteSubBlockB(packet, "SubBlockB");

            packet.ReadWoWString("Name", nameLength);
        }
    }
}
