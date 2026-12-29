using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V5_5_0_61735.Parsers
{
    public static class QueryCommunityHandler
    {
        // Binary-verified shared name-block layout across all V5_5_0-module
        // states: late 1.15.7, 1.15.8, 1.15.9, 2.5.5, 2.5.6, and 5.5.0-5.5.4.
        // All of those bodies include the U32 TimerunningSeasonID field.
        [Parser(Opcode.SMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID_RESPONSE)]
        public static void HandleQueryPlayerNameByCommunityIdResponse(Packet packet)
        {
            var result = packet.ReadByte("Result");
            packet.ReadPackedGuid128("Guid");
            packet.ReadUInt64("CommunityId");

            if (result != 0)
                return;

            var b0 = packet.ReadByte("Field0");
            _ = (b0 & 0x80) != 0; // bit7 Flag
            var name0Length = (b0 & 0x7f) >> 1;

            var uVar7 = (byte)(b0 << 7);
            var bVar5 = 7;
            var lengths = new uint[5];
            for (var i = 0; i < 5; i++)
            {
                uint uVar2;
                if (bVar5 < 2)
                {
                    uVar2 = (uint)(uVar7 >> 1);
                    uVar7 = (byte)(uVar7 << 7);
                    bVar5 += 7;
                }
                else if (bVar5 == 8)
                {
                    var b = packet.ReadByte("PackedByte", i);
                    bVar5 = 7;
                    uVar2 = (uint)(b >> 1);
                    uVar7 = (byte)(b << 7);
                }
                else
                {
                    var bVar1 = bVar5 & 0x1f;
                    var b = packet.ReadByte("PackedByte", i);
                    bVar5 -= 1;
                    uVar2 = (uint)((b >> (8 - bVar5)) | ((uVar7 >> bVar1) << bVar5));
                    uVar7 = (byte)(b << bVar5);
                }

                lengths[i] = uVar2;
            }

            for (var i = 0; i < 5; i++)
                packet.ReadWoWString("Name", (int)lengths[i], i);

            packet.ReadPackedGuid128("Guid1");
            packet.ReadPackedGuid128("Guid2");
            packet.ReadPackedGuid128("Guid3");
            packet.ReadUInt64("Unk64");
            packet.ReadUInt32("Unk32");
            for (var i = 0; i < 5; i++)
                packet.ReadByte("Unk8", i);

            packet.ReadInt32("TimerunningSeasonID");

            packet.ReadWoWString("Name0", name0Length);
        }
    }
}
