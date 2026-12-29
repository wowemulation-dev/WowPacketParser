using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class AuthenticationHandler
    {
        // Binary-verified 2026-08-11 (1.14.0.40618, builder [addr]): u32 Result,
        // bit7 Success / bit6 Queued, SuccessInfo with u64 Time + nested per-race
        // AvailableClasses, WaitInfo = u32 WaitCount + u32 WaitTime + bit HasFCM.
        [Parser(Opcode.SMSG_AUTH_RESPONSE)]
        public static void HandleAuthResponse(Packet packet)
        {
            packet.ReadUInt32E<BattlenetRpcErrorCode>("Result");

            var ok = packet.ReadBit("Success");
            var queued = packet.ReadBit("Queued");
            if (ok)
            {
                packet.ReadUInt32("VirtualRealmAddress");
                var realms = packet.ReadUInt32();
                packet.ReadUInt32("TimeRested");
                packet.ReadByte("ActiveExpansionLevel");
                packet.ReadByte("AccountExpansionLevel");
                packet.ReadUInt32("TimeSecondsUntilPCKick");
                var classes = packet.ReadUInt32("AvailableClasses");
                var templates = packet.ReadUInt32("Templates");
                packet.ReadUInt32("AccountCurrency");
                packet.ReadTime64("Time");

                for (var i = 0; i < classes; ++i)
                {
                    packet.ReadByte("RaceID", i);
                    var classCount = packet.ReadUInt32("ClassCount", i);
                    for (var j = 0; j < classCount; ++j)
                    {
                        packet.ReadByte("ClassID", i, j);
                        packet.ReadByte("ActiveExpansionLevel", i, j);
                        packet.ReadByte("AccountExpansionLevel", i, j);
                    }
                }

                packet.ResetBitReader();
                packet.ReadBit("IsExpansionTrial");
                packet.ReadBit("ForceCharacterTemplate");
                var horde = packet.ReadBit("HasNumPlayersHorde");
                var alliance = packet.ReadBit("HasNumPlayersAlliance");
                var expansionTrialExpiration = packet.ReadBit("HasExpansionTrialExpiration");
                packet.ResetBitReader();

                packet.ReadUInt32("BillingPlan");
                packet.ReadUInt32("TimeRemain");
                packet.ReadUInt32("Unknown735");
                packet.ReadBit("InGameRoom");
                packet.ReadBit("Unk Bit 6");
                packet.ReadBit("Unk Bit 5");

                if (horde)
                    packet.ReadUInt16("NumPlayersHorde");

                if (alliance)
                    packet.ReadUInt16("NumPlayersAlliance");

                if (expansionTrialExpiration)
                    packet.ReadInt64("ExpansionTrialExpiration"); // binary-verified u64 (2026-08-11); TC Classic Write uses u32

                for (var i = 0; i < realms; ++i)
                {
                    packet.ReadUInt32("RealmAddress", i);
                    packet.ResetBitReader();
                    packet.ReadBit("IsLocal", i);
                    packet.ReadBit("IsInternalRealm", i);
                    var realmNameLength = packet.ReadBits(8);
                    var realmNormalizedNameLength = packet.ReadBits(8);
                    packet.ReadWoWString("RealmName", realmNameLength, i);
                    packet.ReadWoWString("RealmNameNormalized", realmNormalizedNameLength, i);
                }

                for (var i = 0; i < templates; ++i)
                {
                    packet.ReadUInt32("TemplateSetId", i);
                    var classCount = packet.ReadUInt32("ClassCount", i);
                    for (var j = 0; j < classCount; ++j)
                    {
                        packet.ReadByte("ClassID", i, j);
                        packet.ReadByte("FactionGroup", i, j);
                    }
                    packet.ResetBitReader();
                    var nameLength = packet.ReadBits(7);
                    var descriptionLength = packet.ReadBits(10);
                    packet.ReadWoWString("Name", nameLength, i);
                    packet.ReadWoWString("Description", descriptionLength, i);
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
    }
}
