using System;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_13_2_31446.Parsers
{
    public static class SessionHandler
    {
        // SMSG_AUTH_RESPONSE (0x256C) — binary-verified 2026-08-01.
        //
        // Client parser chain: 0x14043e316 -> FUN_1404a90d0 ->
        // FUN_1404f7b10 (SuccessInfo) + FUN_140456ed0 (WaitInfo).
        //
        // Wire layout (byte-aligned CDataStore reads; bits are packed
        // MSB-first into bytes):
        //   u32 Result
        //   byte: bit7 SuccessInfo, bit6 WaitInfo
        //   if SuccessInfo:
        //     u32 VirtualRealmAddress
        //     u32 VirtualRealms.count
        //     u32 TimeRested
        //     u8  ActiveExpansionLevel
        //     u8  AccountExpansionLevel
        //     u32 TimeSecondsUntilPCKick
        //     u32 AvailableClasses.count
        //     u32 Templates.count
        //     u32 CurrencyID
        //     u32 Time
        //     AvailableClasses array (count x (u8 class, u8 expansion))
        //     byte flags: bit7 IsExpansionTrial, bit6 ForceCharacterTemplate,
        //       bit5 NumPlayersHorde, bit4 NumPlayersAlliance, bit3
        //       ExpansionTrialExpiration
        //     GameTimeInfo: u32 BillingPlan, u32 TimeRemain, u32 Unk,
        //       byte (3 bits InGameRoom)
        //     if NumPlayersHorde: u16
        //     if NumPlayersAlliance: u16
        //     if ExpansionTrialExpiration: u32
        //     VirtualRealms array (count x (u32 RealmAddress + name info))
        //     Templates array (count x (u32 TemplateSetId, u32 classes.count,
        //       (u8 class, u8 faction) pairs, bit-packed name + description))
        //   if WaitInfo: u32 WaitCount, u32 WaitTime, byte bit7 HasFCM
        //
        // Note: AvailableClasses is a FLAT (class, expansion) pair list in
        // 1.13.2, unlike TC 1.14.x's nested per-race layout. This replaces
        // the base retail parser (5.x bit-packed, AuthCode last) which does
        // not match the 1.13.2 client.
        [Parser(Opcode.SMSG_AUTH_RESPONSE)]
        public static void HandleAuthResponse(Packet packet)
        {
            packet.ReadUInt32E<BattlenetRpcErrorCode>("Result");

            var success = packet.ReadBit("HasSuccessInfo");
            var queued = packet.ReadBit("HasWaitInfo");

            if (success)
            {
                packet.ReadUInt32("VirtualRealmAddress");
                var realms = packet.ReadUInt32("VirtualRealms");
                packet.ReadUInt32("TimeRested");
                packet.ReadByte("ActiveExpansionLevel");
                packet.ReadByte("AccountExpansionLevel");
                packet.ReadUInt32("TimeSecondsUntilPCKick");
                var classes = packet.ReadUInt32("AvailableClasses");
                var templates = packet.ReadUInt32("Templates");
                packet.ReadUInt32("AccountCurrency");
                packet.ReadUInt32("Time");

                for (var i = 0; i < classes; ++i)
                {
                    packet.ReadByteE<Class>("Class", "AvailableClasses", i);
                    packet.ReadByteE<ClientType>("ExpansionLevel", "AvailableClasses", i);
                }

                packet.ResetBitReader();
                packet.ReadBit("IsExpansionTrial");
                packet.ReadBit("ForceCharacterTemplate");
                var horde = packet.ReadBit();
                var alliance = packet.ReadBit();
                var trialExpiration = packet.ReadBit();

                packet.ResetBitReader();
                packet.ReadUInt32("BillingPlan");
                packet.ReadUInt32("TimeRemain");
                packet.ReadUInt32("Unk_V7_3_5");
                packet.ResetBitReader();
                packet.ReadBit("InGameRoom");
                packet.ReadBit("InGameRoom");
                packet.ReadBit("InGameRoom");

                if (horde)
                    packet.ReadUInt16("NumPlayersHorde");

                if (alliance)
                    packet.ReadUInt16("NumPlayersAlliance");

                if (trialExpiration)
                    packet.ReadUInt32("ExpansionTrialExpiration");

                for (var i = 0; i < realms; ++i)
                {
                    packet.ReadUInt32("RealmAddress", "VirtualRealms", i);
                    packet.ResetBitReader();
                    packet.ReadBit("IsLocal", "VirtualRealms", i);
                    packet.ReadBit("IsInternalRealm", "VirtualRealms", i);

                    var nameLen1 = packet.ReadBits(8);
                    var nameLen2 = packet.ReadBits(8);
                    packet.ReadWoWString("RealmNameActual", nameLen1, "VirtualRealms", i);
                    packet.ReadWoWString("RealmNameNormalized", nameLen2, "VirtualRealms", i);
                }

                for (var i = 0; i < templates; ++i)
                {
                    packet.ReadUInt32("TemplateSetId", i);
                    var templateClasses = packet.ReadUInt32();
                    for (var j = 0; j < templateClasses; ++j)
                    {
                        packet.ReadByteE<Class>("Class", i, j);
                        packet.ReadByte("FactionGroup", i, j);
                    }

                    packet.ResetBitReader();
                    var nameLen = packet.ReadBits(7);
                    var descLen = packet.ReadBits(10);
                    packet.ReadWoWString("Name", nameLen, i);
                    packet.ReadWoWString("Description", descLen, i);
                }
            }

            if (queued)
            {
                packet.ReadUInt32("WaitCount");
                packet.ReadUInt32("WaitTime");
                packet.ResetBitReader();
                packet.ReadBit("HasFCM");
            }
        }

        // CMSG_AUTH_SESSION (0x3765) — binary-verified 2026-08-01.
        //
        // Client sender 0x14041c6e0: u16 opcode, u64 DosResponse, u32
        // RegionID, u32 BattlegroupID, u32 RealmID, 16-byte LocalChallenge,
        // 24-byte Digest, UseIPv6 bit, u32 RealmJoinTicket.size + bytes.
        //
        // This replaces the base retail parser (HandleAuthSession505,
        // SHA-1 + addons format) which does not match the 1.13.2 client.
        [Parser(Opcode.CMSG_AUTH_SESSION)]
        public static void HandleAuthSession(Packet packet)
        {
            packet.ReadUInt64("DosResponse");
            packet.ReadUInt32("RegionID");
            packet.ReadUInt32("BattlegroupID");
            packet.ReadUInt32("RealmID");
            packet.ReadBytes("LocalChallenge", 16);
            packet.ReadBytes("Digest", 24);
            packet.ReadBit("UseIPv6");

            var realmJoinTicketSize = packet.ReadInt32();
            packet.ReadBytes("RealmJoinTicket", realmJoinTicketSize);
        }
    }
}
