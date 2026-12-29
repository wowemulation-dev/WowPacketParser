using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V5_5_0_61735.Parsers
{
    public static class CurrencyHandler
    {
        [Parser(Opcode.SMSG_SETUP_CURRENCY)]
        public static void HandleSetupCurrency(Packet packet)
        {
            var count = packet.ReadInt32("SetupCurrencyRecord");

            // ClientSetupCurrencyRecord
            for (var i = 0; i < count; ++i)
            {
                packet.ReadUInt32("Type", i);
                packet.ReadUInt32("Quantity", i);

                var hasFlagsByte = ClientVersion.AddedInVersion(ClientVersionBuild.V5_5_3_64802) ||
                    ClientVersion.AddedInVersion(ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829);
                if (hasFlagsByte)
                    packet.ReadByte("Flags", i);

                packet.ResetBitReader();

                var hasWeeklyQuantity = packet.ReadBit();
                var hasMaxWeeklyQuantity = packet.ReadBit();
                var hasTrackedQuantity = packet.ReadBit();
                var hasMaxQuantity = packet.ReadBit();
                var hasTotalEarned = packet.ReadBit("HasTotalEarned");
                var hasNextRechargeTime = packet.ReadBit("HasNextRechargeTime");
                var hasRechargeCyclicStartTime = packet.ReadBit("HasRechargeCyclicStartTime");

                if (!hasFlagsByte)
                    packet.ReadBits("Flags", 5, i);

                if (hasWeeklyQuantity)
                    packet.ReadUInt32("WeeklyQuantity", i);

                if (hasMaxWeeklyQuantity)
                    packet.ReadUInt32("MaxWeeklyQuantity", i);

                if (hasTrackedQuantity)
                    packet.ReadUInt32("TrackedQuantity", i);

                if (hasMaxQuantity)
                    packet.ReadUInt32("MaxQuantity", i);

                if (hasTotalEarned)
                    packet.ReadInt32("TotalEarned", i);

                if (hasNextRechargeTime)
                    packet.ReadTime64("NextRechargeTime", i);

                if (hasRechargeCyclicStartTime)
                    packet.ReadTime64("RechargeCyclicStartTime", i);
            }
        }

        [Parser(Opcode.SMSG_SET_CURRENCY)]
        public static void HandleSetCurrency(Packet packet)
        {
            packet.ReadInt32("Type");
            packet.ReadInt32("Quantity");
            packet.ReadUInt32("Flags");
            uint toastCount = packet.ReadUInt32("UiEventToastCount");
            for (var i = 0; i < toastCount; i++)
                ItemHandler.ReadUIEventToast(packet, "UiEventToast", i);

            var hasWeeklyQuantity = packet.ReadBit("HasWeeklyQuantity");
            var hasTrackedQuantity = packet.ReadBit("HasTrackedQuantity");
            var hasMaxQuantity = packet.ReadBit("HasMaxQuantity");
            var hasTotalEarned = packet.ReadBit("HasTotalEarned");
            packet.ReadBit("SuppressChatLog");
            var hasQuantityChange = packet.ReadBit("HasQuantityChange");
            var hasQuantityLostSource = packet.ReadBit("HasQuantityLostSource");
            var hasQuantityGainSource = packet.ReadBit("HasQuantityGainSource");

            var hasFirstCraftOperationID = packet.ReadBit("HasFirstCraftOperationID");
            var hasHasNextRechargeTime = packet.ReadBit("HasNextRechargeTime");
            var hasRechargeCycleStartTime = packet.ReadBit("HasRechargeCycleStartTime");
            var hasOverflownCurrencyID = packet.ReadBit("HasOverflownCurrencyID");

            if (hasWeeklyQuantity)
                packet.ReadInt32("WeeklyQuantity");

            if (hasTrackedQuantity)
                packet.ReadInt32("TrackedQuantity");

            if (hasMaxQuantity)
                packet.ReadInt32("MaxQuantity");

            if (hasTotalEarned)
                packet.ReadInt32("TotalEarned");

            if (hasQuantityChange)
                packet.ReadInt32("QuantityChange");

            if (hasQuantityLostSource)
                packet.ReadInt32("QuantityLostSource");

            if (hasQuantityGainSource)
                packet.ReadInt32("QuantityGainSource");

            if (hasFirstCraftOperationID)
                packet.ReadUInt32("FirstCraftOperationID");

            if (hasHasNextRechargeTime)
                packet.ReadTime64("NextRechargeTime");

            if (hasRechargeCycleStartTime)
                packet.ReadTime64("RechargeCycleStartTime");

            if (hasOverflownCurrencyID)
                packet.ReadInt32("OverflownCurrencyID");
        }

        [Parser(Opcode.SMSG_NOTIFY_MONEY)]
        public static void HandleNotifyMoney(Packet packet)
        {
            packet.ReadUInt64("Money");
        }

        [Parser(Opcode.SMSG_SET_MAX_WEEKLY_QUANTITY)]
        public static void HandleSetMaxWeeklyQuantity(Packet packet)
        {
            packet.ReadInt32("Type");
            packet.ReadInt32("MaxWeeklyQuantity");
        }

        [Parser(Opcode.SMSG_RESET_WEEKLY_CURRENCY)]
        public static void HandleCurrencyZero(Packet packet)
        {
        }

        [Parser(Opcode.SMSG_ACCOUNT_CHARACTER_CURRENCY_LISTS, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_ACCOUNT_CHARACTER_CURRENCY_LISTS, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_ACCOUNT_CHARACTER_CURRENCY_LISTS, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleAccountCharacterCurrencyLists(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadPackedGuid128("Guid", i);
                var currencyCount = packet.ReadUInt32("CurrencyCount", i);
                for (var j = 0u; j < currencyCount; ++j)
                {
                    packet.ReadUInt32("UnkUInt32_1", i, j);
                    packet.ReadUInt32("UnkUInt32_2", i, j);
                }
            }
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_CURRENCY_TRANSFER_LOG, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CURRENCY_TRANSFER_LOG, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CURRENCY_TRANSFER_LOG, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleCurrencyTransferLog(Packet packet)
        {
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadPackedGuid128("Guid_1", i);
                packet.ReadPackedGuid128("Guid_2", i);
                packet.ReadUInt32("UnkUInt32_1", i);
                packet.ReadUInt32("UnkUInt32_2", i);
                packet.ReadUInt32("UnkUInt32_3", i);
                packet.ReadUInt64("UnkUInt64", i);
            }
        }
    }
}
