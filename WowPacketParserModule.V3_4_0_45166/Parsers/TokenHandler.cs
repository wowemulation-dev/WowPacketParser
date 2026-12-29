using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class TokenHandler
    {
        [Parser(Opcode.SMSG_COMMERCE_TOKEN_UPDATE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleCommerceTokenUpdate(Packet packet)
        {
            var count1 = packet.ReadInt32("DistributionCount1");
            var count2 = packet.ReadInt32("DistributionCount2");

            for (int i = 0; i < count1; i++)
                packet.ReadInt64("DistributionID", i);

            for (int i = 0; i < count2; i++)
                packet.ReadInt64("DistributionID", i);
        }

        [Parser(Opcode.SMSG_COMMERCE_TOKEN_GET_LOG_RESPONSE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleCommerceTokenGetLogResponse(Packet packet)
        {
            packet.ReadInt32("UnkInt");
            packet.ReadUInt32("Result");
            var count = packet.ReadUInt32("TokenCount");
            for (var i = 0; i < count; i++)
            {
                packet.ReadUInt64("DistributionID", i);
                packet.ReadTime64("DateCreated", i);
                packet.ReadUInt64("BuyoutPrice", i);
                packet.ReadUInt32("Owner", i);
                packet.ReadUInt32("EndTime", i);
            }
        }

        [Parser(Opcode.SMSG_COMMERCE_TOKEN_GET_MARKET_PRICE_RESPONSE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleCommerceTokenGetMarketPriceResponse(Packet packet)
        {
            packet.ReadUInt64("CurrentMarketPrice");
            packet.ReadUInt32("UnkInt");
            packet.ReadUInt32("Result");

            // check in sniff
            // packet.ReadUInt32("AuctionDuration");
        }

        [Parser(Opcode.CMSG_COMMERCE_TOKEN_GET_LOG, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleCommerceTokenGetLog(Packet packet)
        {
            packet.ReadUInt32("UnkInt");
        }

        [Parser(Opcode.CMSG_COMMERCE_TOKEN_GET_MARKET_PRICE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleCommerceTokenGetMarketPrice(Packet packet)
        {
            packet.ReadUInt32("UnkInt");
        }

        [Parser(Opcode.SMSG_CAN_REDEEM_TOKEN_FOR_BALANCE_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_5_61815)]
        public static void HandleCanRedeemTokenForBalanceResponseLegacy(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt64("UnkUInt64_1");
            packet.ReadUInt64("UnkUInt64_2");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_CAN_REDEEM_TOKEN_FOR_BALANCE_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_5_61815)]
        public static void HandleCanRedeemTokenForBalanceResponse(Packet packet)
        {
            packet.ReadUInt64("UnkUInt64_1");
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt64("UnkUInt64_2");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_COMMERCE_TOKEN_GET_COUNT_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleCommerceTokenGetCountResponse(Packet packet)
        {
            packet.ReadUInt32("UnkInt");
            packet.ReadUInt32("UnkInt2");
            var count1 = packet.ReadUInt32("DistributionCount1");
            var count2 = packet.ReadUInt32("DistributionCount2");
            for (var i = 0u; i < count1; ++i)
                packet.ReadUInt64("DistributionID", i);
            for (var i = 0u; i < count2; ++i)
                packet.ReadUInt64("DistributionID", i);
        }

        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_CONFIRM_REQUIRED, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleConsumableTokenRedeemConfirmRequired(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt32("UnkUInt32_3");
            packet.ReadUInt64("UnkUInt64_1");
            packet.ReadUInt64("UnkUInt64_2");
            packet.ReadUInt32("UnkUInt32_4");
            packet.ReadBit("UnkBool_1");
            packet.ReadBit("UnkBool_2");
        }

        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleConsumableTokenRedeemResponseLegacy(Packet packet)
        {
            packet.ReadToEnd();
        }

        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleConsumableTokenRedeemResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt32("UnkUInt32_3");
        }
    }
}
