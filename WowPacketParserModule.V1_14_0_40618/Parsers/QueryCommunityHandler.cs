using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class QueryCommunityHandler
    {
        // SMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID_RESPONSE (0x3003) —
        // binary-verified 2026-10-11 (1.14.0.40618, builder [addr],
        // name block [addr]). No WPP parser exists in the chain; WPP's
        // ReadNameCacheLookupResult re-reads the Result byte and does not match
        // this layout.
        //
        // Outer: u8 Result, PackedGuid, u64 CommunityId.
        // If Result == 0, the name block (faithful translation of the client's
        // byte-level bit unpacker):
        //   u8 b0 (bit7 flag, bits 6..1 = Name0 length)
        //   5 packed 7-bit lengths, 5 names, 3 PackedGuids,
        //   u64, u32, u8 x5, Name0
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

            if (ClientVersion.AddedInVersion(ClientVersionBuild.V4_4_1_57294) ||
                ClientVersion.AddedInVersion(ClientBranch.Classic, ClientVersionBuild.V1_15_3_55515))
                packet.ReadInt32("TimerunningSeasonID");

            packet.ReadWoWString("Name0", name0Length);
        }
    }
}
