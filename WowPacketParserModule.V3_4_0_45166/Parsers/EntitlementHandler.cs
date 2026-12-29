using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    // SMSG_SYNC_WOW_ENTITLEMENTS / SMSG_WOW_ENTITLEMENT_NOTIFICATION (3.4.4/3.4.5).
    //
    // Wire structure decoded from the shipped 3.4.4.59817 client
    // (binary-verified):
    // SYNC parser [addr]: U32 smallCount + U32 bigCount + smallCount*entry_small + bigCount*entry_big
    // NOTIF parser [addr]: U8 + entry_small + entry_big
    // entry_small [addr]: U32 + U64 + U64 + U32 + U8 (stored >>7)
    // entry_big [addr]: 13*U32 + 3*U8 + sub-array + first string + conditional descriptor
    // descriptor [addr]: 5 flag bytes + 7-byte MSB-first bit machine + fixed tail + sub-array
    //
    // The descriptor's bit machine is a continuous MSB-first bit reader seeded at the
    // post-BITS5 state (offset 3, carry = bits5 << 3); it is bit-order-compatible with
    // Packet.ReadBits. Field/gate/stitch structure was cross-checked instruction-for-
    // instruction against the disassembly ([addr]/[addr]/[addr] flag
    // fields, [addr] sub-array count, [addr] main gate, [addr] per-element
    // gate, [addr] descriptor-present helper).
    //
    // CAVEAT: no .pkt capture of either opcode exists and the client cannot be executed
    // headlessly, so this is validated by deterministic round-trip tests (byte-exact
    // consumption + field self-consistency), not against live wire data.
    public static class EntitlementHandler
    {
        [Parser(Opcode.SMSG_SYNC_WOW_ENTITLEMENTS, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleSyncWowEntitlements(Packet packet)
        {
            uint smallCount = packet.ReadUInt32("SmallEntitlementCount");
            uint bigCount = packet.ReadUInt32("BigEntitlementCount");

            for (uint i = 0; i < smallCount; i++)
                ReadEntitlementSmall(packet, i);

            for (uint i = 0; i < bigCount; i++)
                ReadEntitlementBig(packet, i);
        }

        [Parser(Opcode.SMSG_WOW_ENTITLEMENT_NOTIFICATION, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleWowEntitlementNotification(Packet packet)
        {
            packet.ReadByte("NotificationType");
            ReadEntitlementSmall(packet, 0);
            ReadEntitlementBig(packet, 0);
        }

        // entry_small ([addr]): U32 + U64 + U64 + U32 + U8 (flag byte stored >>7).
        public static void ReadEntitlementSmall(Packet packet, params object[] idx)
        {
            packet.ReadUInt32("Id", idx);
            packet.ReadUInt64("ItemId", idx);
            packet.ReadUInt64("Grandfathered", idx);
            packet.ReadUInt32("Expansion", idx);
            byte flag = packet.ReadByte("Flag", idx);
            packet.AddValue("Enabled", (byte)(flag >> 7), idx);
        }

        // entry_big ([addr]).
        public static void ReadEntitlementBig(Packet packet, params object[] idx)
        {
            for (uint i = 0; i < 13; i++)
                packet.ReadUInt32("Field", i, idx);

            byte strLen = packet.ReadByte("StrLen");
            byte b2 = packet.ReadByte("B2");
            byte b3 = packet.ReadByte("B3");

            // b2 bit6 -> sticky [+0x124] gating a conditional U32 [+0x120].
            if ((b2 & 0x40) != 0)
                packet.ReadUInt32("B2StickyValue", idx);

            // Sub-array: count = ((b2 & 0x3f) << 1) | (b3 >> 7); per element 6*U32 + U8 +
            // conditional descriptor gated by the element U8's bit 5.
            int subCount = ((b2 & 0x3f) << 1) | (b3 >> 7);
            for (int i = 0; i < subCount; i++)
            {
                for (uint j = 0; j < 6; j++)
                    packet.ReadUInt32("SubField", j, i, idx);
                byte elemFlag = packet.ReadByte("SubFlag", i, idx);
                if ((elemFlag & 0x20) != 0)
                    ReadH846Descriptor(packet, i, idx);
            }

            // First string: strLen raw bytes.
            packet.ReadBytes("Name", strLen, idx);

            // Main descriptor gated by b3 bit 6.
            if ((b3 & 0x40) != 0)
                ReadH846Descriptor(packet, idx);
        }

        // The 0x5568-byte "JamBattlepayDisplayCard" descriptor ([addr]).
        public static void ReadH846Descriptor(Packet packet, params object[] idx)
        {
            // ---- prefix: 4 flag bytes + bits5 byte ----
            byte f1 = packet.ReadByte("Flag1", idx);
            byte f2 = packet.ReadByte("Flag2", idx);
            byte f3 = packet.ReadByte("Flag3", idx);
            byte f4 = packet.ReadByte("Flag4", idx);
            byte bits5 = packet.ReadByte("Bits5", idx);

            // Flag string-length fields (disasm-confirmed at [addr]/[addr]/[addr]).
            uint str10 = (uint)(((f1 & 0x3F) << 4) | (f2 >> 4));
            uint str211 = (uint)(((f2 & 0x0F) << 6) | (f3 >> 2));
            uint bits55 = (uint)(((bits5 >> 5) & 0x7) | ((f4 & 0x3) << 3));
            uint str412 = (uint)((((uint)(f3 & 0x3) << 11) | ((uint)f4 << 5)) | bits55);
            packet.AddValue("StrLen1", str10, idx);
            packet.AddValue("StrLen2", str211, idx);
            packet.AddValue("StrLen3", str412, idx);

            // Prefix sticky flags (from f1) gate two conditional U32s in the fixed tail.
            bool preSticky0 = (f1 & 0x80) != 0;
            bool preSticky1 = (f1 & 0x40) != 0;

            // ---- bit machine: 7 more bytes, continuous MSB-first, seeded post-BITS5 ----
            uint f1413, f2414, f3454, f4455;
            bool[] sticky = ReadH846BitMachine(packet, bits5, out f1413, out f2414, out f3454, out f4455);
            packet.AddValue("StrLen4", f1413, idx);
            packet.AddValue("StrLen5", f2414, idx);
            packet.AddValue("StrLen6", f3454, idx);
            packet.AddValue("StrLen7", f4455, idx);

            // ---- fixed tail ----
            uint subArrayCount = packet.ReadUInt32("SubArrayCount", idx);
            packet.ReadUInt32("Field3450", idx);
            packet.ReadUInt32("Field53f8", idx);
            packet.ReadUInt32("Field53fc", idx);

            if (preSticky0)
                packet.ReadUInt32("PrefixSticky0", idx);
            if (preSticky1)
                packet.ReadUInt32("PrefixSticky1", idx);

            packet.ReadBytes("String1", (int)str10, idx);
            packet.ReadBytes("String2", (int)str211, idx);
            packet.ReadBytes("String3", (int)str412, idx);
            packet.ReadBytes("String4", (int)f1413, idx);
            packet.ReadBytes("String5", (int)f2414, idx);

            if (sticky[0]) packet.ReadUInt32("Sticky0", idx);
            if (sticky[1]) packet.ReadUInt32("Sticky1", idx);
            if (sticky[2]) packet.ReadUInt32("Sticky2", idx);
            if (sticky[3]) packet.ReadUInt32("Sticky3", idx);

            packet.ReadBytes("String6", (int)f3454, idx);
            packet.ReadBytes("String7", (int)f4455, idx);

            // ---- sub-array: per element 2*U8 (10-bit field) + 3*U32 + string ----
            for (uint i = 0; i < subArrayCount; i++)
            {
                byte u8a = packet.ReadByte("SubU8A", i, idx);
                byte u8b = packet.ReadByte("SubU8B", i, idx);
                uint field10 = (uint)(((uint)((u8b >> 6) & 0x3)) | ((uint)u8a << 2));
                packet.ReadUInt32("SubField1", i, idx);
                packet.ReadUInt32("SubField2", i, idx);
                packet.ReadUInt32("SubField3", i, idx);
                packet.ReadBytes("SubString", (int)field10, i, idx);
            }
        }

        // The descriptor's 7-byte MSB-first bit machine. Seeded at the post-BITS5 state
        // (offset 3, carry = bits5 << 3). Transcribed from [addr]; equivalent to a
        // continuous Packet.ReadBits stream over the consumed bits.
        private static bool[] ReadH846BitMachine(Packet packet, byte bits5,
            out uint f1413, out uint f2414, out uint f3454, out uint f4455)
        {
            int off = 3;
            int carry = (bits5 << 3) & 0xFF;
            int work = (8 - off) & 0xFF;
            int sh = off;

            uint R() => packet.ReadByte();

            uint Block5()
            {
                uint cN = R();
                uint uVar4;
                if (off == 8)
                {
                    uVar4 = cN;
                    work = carry;
                }
                else
                {
                    uVar4 = ((((uint)carry >> (off & 0x1f)) << (off & 0x1f)) | (cN >> (sh & 0x1f))) & 0xFF;
                    work = (int)((cN << (sh & 0x1f)) & 0xFF);
                }

                uint uVar10;
                if (off < 4)
                {
                    uVar10 = (uint)((work >> 3) & 0x1F);
                    work = (work << 5) & 0xFF;
                    off = (off + 5) & 0xFF;
                }
                else
                {
                    uint c2 = R();
                    if (off == 8)
                    {
                        off = 5;
                        uVar10 = (c2 >> 3) & 0x1F;
                        work = (int)((c2 << 5) & 0xFF);
                    }
                    else
                    {
                        off = (off - 3) & 0xFF;
                        uVar10 = ((c2 >> ((8 - off) & 0x1f)) | (((uint)work >> (sh & 0x1f)) << (off & 0x1f))) & 0x1F;
                        work = (int)((c2 << (off & 0x1f)) & 0xFF);
                    }
                }

                sh = (8 - off) & 0xFF;
                return uVar10 | (uVar4 << 5);
            }

            f1413 = Block5();
            f2414 = Block5();

            // ---- sticky section: 4 flag bits from the carry stream ----
            int bVar3 = work;
            if (off == 8)
            {
                bVar3 = (int)R();
                off = 0;
            }

            int cVar7 = (off + 1) & 0xFF;
            int[] stickyVals = new int[4];
            stickyVals[0] = bVar3;
            for (int k = 0; k < 3; k++)
            {
                bVar3 = (bVar3 * 2) & 0xFF;
                if (cVar7 == 8)
                {
                    bVar3 = (int)R();
                    cVar7 = 0;
                }
                cVar7 = (cVar7 + 1) & 0xFF;
                stickyVals[k + 1] = bVar3;
            }

            off = (cVar7 + 1) & 0xFF;
            carry = (bVar3 * 2) & 0xFF;
            sh = off;

            f3454 = Block5();

            // ---- F4: 4-bit extraction ----
            uint cN4 = R();
            uint uVar44;
            if (off == 8)
            {
                uVar44 = cN4;
            }
            else
            {
                uVar44 = ((((uint)carry >> (off & 0x1f)) << (off & 0x1f)) | (cN4 >> ((8 - off) & 0x1f))) & 0xFF;
                carry = (int)((cN4 << (off & 0x1f)) & 0xFF);
            }

            uint uVar104;
            if (off < 5)
            {
                uVar104 = (uint)((carry >> 4) & 0xF);
            }
            else
            {
                uint c24 = R();
                if (off == 8)
                {
                    uVar104 = (c24 >> 4) & 0xF;
                }
                else
                {
                    int on = (off - 4) & 0xFF;
                    uVar104 = ((c24 >> ((8 - on) & 0x1f)) | ((uint)carry << (on & 0x1f) >> (off & 0x1f))) & 0xF;
                }
            }

            f4455 = uVar104 | (uVar44 << 4);

            return new[]
            {
                (stickyVals[0] & 0x80) != 0,
                (stickyVals[1] & 0x80) != 0,
                (stickyVals[2] & 0x80) != 0,
                (stickyVals[3] & 0x80) != 0,
            };
        }
    }
}