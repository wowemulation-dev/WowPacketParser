using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V5_5_0_61735.Parsers
{
    public static class TokenHandler
    {
        [Parser(Opcode.SMSG_COMMERCE_TOKEN_GET_COUNT_RESPONSE)]
        public static void HandleTokenUpdateTokenCountResponse(Packet packet)
        {
            packet.ReadUInt32("UnkInt"); // send CMSG_UPDATE_WOW_TOKEN_COUNT

            packet.ReadUInt32("UnkInt2");

            var count1 = packet.ReadInt32("DistributionCount1");
            var count2 = packet.ReadInt32("DistributionCount2");

            for (int i = 0; i < count1; i++)
                packet.ReadInt64("DistributionID", i);

            for (int i = 0; i < count2; i++)
                packet.ReadInt64("DistributionID", i);
        }

        [Parser(Opcode.SMSG_COMMERCE_TOKEN_UPDATE)]
        public static void HandleCommerceTokenUpdate(Packet packet)
        {
            var count1 = packet.ReadInt32("DistributionCount1");
            var count2 = packet.ReadInt32("DistributionCount2");

            for (int i = 0; i < count1; i++)
                packet.ReadInt64("DistributionID", i);

            for (int i = 0; i < count2; i++)
                packet.ReadInt64("DistributionID", i);
        }

        [Parser(Opcode.SMSG_COMMERCE_TOKEN_GET_MARKET_PRICE_RESPONSE)]
        public static void HandleCommerceTokenGetMarketPriceResponse(Packet packet)
        {
            if (ProtocolStateChecks.UsesPost553PacketSchemas())
            {
                packet.ReadUInt32("UnkInt");
                packet.ReadUInt32("Result");
                packet.ReadUInt64("CurrentMarketPrice");
                packet.ReadUInt32("AuctionDuration");
            }
            else
            {
                packet.ReadUInt64("CurrentMarketPrice");
                packet.ReadUInt32("UnkInt");
                packet.ReadUInt32("Result");
                packet.ReadUInt32("AuctionDuration");
            }
        }

        [Parser(Opcode.SMSG_AUCTIONABLE_TOKEN_SELL_AT_MARKET_PRICE_RESPONSE)]
        public static void HandleAuctionableTokenSellAtMarketPriceResponse(Packet packet)
        {
            packet.ReadUInt32("UnkInt");
            packet.ReadUInt32("Result");
        }

        [Parser(Opcode.SMSG_COMMERCE_TOKEN_GET_LOG_RESPONSE)]
        public static void HandleCommerceTokenGetLogResponse(Packet packet)
        {
            packet.ReadInt32("UnkInt");
            packet.ReadUInt32("Result");
            var count = packet.ReadUInt32("TokenCount");
            for (var i = 0; i < count; i++)
            {
                packet.ReadUInt64("DistributionID", i);
                packet.ReadTime64("DateCreated", i);
                if (ProtocolStateChecks.UsesPost553PacketSchemas())
                {
                    packet.ReadUInt32("Owner", i);
                    packet.ReadUInt64("BuyoutPrice", i);
                }
                else
                {
                    packet.ReadUInt64("BuyoutPrice", i);
                    packet.ReadUInt32("Owner", i);
                }
                packet.ReadUInt32("EndTime", i);
            }
        }

        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleConsumableTokenRedeemResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt32("UnkUInt32_3");
        }

        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_BUY_AT_MARKET_PRICE_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_3_64802)]
        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_BUY_AT_MARKET_PRICE_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_BUY_AT_MARKET_PRICE_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleConsumableTokenBuyAtMarketPriceResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
        }

        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_CAN_VETERAN_BUY_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_3_64802)]
        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_CAN_VETERAN_BUY_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_CAN_VETERAN_BUY_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleConsumableTokenCanVeteranBuyResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt64("UnkUInt64");
        }

        [Parser(Opcode.SMSG_CAN_REDEEM_TOKEN_FOR_BALANCE_RESPONSE, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CAN_REDEEM_TOKEN_FOR_BALANCE_RESPONSE, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CAN_REDEEM_TOKEN_FOR_BALANCE_RESPONSE, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleCanRedeemTokenForBalanceResponse(Packet packet)
        {
            if (ProtocolStateChecks.UsesPost553PacketSchemas())
            {
                packet.ReadUInt32("UnkUInt32_1");
                packet.ReadUInt64("UnkUInt64_1");
                packet.ReadUInt64("UnkUInt64_2");
                packet.ReadUInt32("UnkUInt32_2");
            }
            else
            {
                packet.ReadUInt64("UnkUInt64_1");
                packet.ReadUInt32("UnkUInt32_1");
                packet.ReadUInt64("UnkUInt64_2");
                packet.ReadUInt32("UnkUInt32_2");
            }
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_CONFIRM_REQUIRED, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_CONFIRM_REQUIRED, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_CONFIRM_REQUIRED, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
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
    }
}
