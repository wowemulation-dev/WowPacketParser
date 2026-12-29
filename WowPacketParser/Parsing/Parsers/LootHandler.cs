using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    public static class LootHandler
    {
        private static void ReadItemData1140(Packet packet, int index)
        {
            packet.ReadUInt32("Unk UInt32 1", index);
            packet.ReadUInt32("Unk UInt32 2", index);
            packet.ReadUInt32("Unk UInt32 3", index);
            var flags = packet.ReadByte("Flags", index);
            var itemDataCount = packet.ReadByte("Item Data Count", index) >> 2;
            for (var i = 0; i < itemDataCount; ++i)
            {
                packet.ReadUInt32("Unk UInt32 4", index, i);
                packet.ReadByte("Unk Byte", index, i);
            }

            if ((flags & 0x80) != 0)
            {
                packet.ReadByte("Unk Byte 2", index);
                var extraCount = packet.ReadUInt32("Extra Count", index);
                for (var i = 0; i < extraCount; ++i)
                    packet.ReadUInt32("Extra Value", index, i);
            }
        }

        private static void ReadLootItem1140(Packet packet, int index)
        {
            packet.ReadByte("Packed Byte", index);
            ReadItemData1140(packet, index);
            packet.ReadUInt32("Unk UInt32 5", index);
            packet.ReadByte("Unk Byte 3", index);
            packet.ReadByte("Unk Byte 4", index);
        }

        [Parser(Opcode.SMSG_LOOT_MONEY_NOTIFY)]
        public static void HandleLootMoneyNotify(Packet packet)
        {
            if (ClientVersion.Build >= ClientVersionBuild.V1_14_0_39802 &&
                ClientVersion.Build < ClientVersionBuild.V1_14_1_40487)
            {
                packet.ReadUInt64("Unk UInt64 1");
                packet.ReadUInt64("Unk UInt64 2");
                packet.ReadBit("Solo Loot");
                return;
            }

            packet.ReadUInt32("Gold");

            if (ClientVersion.AddedInVersion(ClientType.WrathOfTheLichKing)) // no idea when this was added, doesn't exist in 2.4.1
                packet.ReadBool("Solo Loot"); // true = YOU_LOOT_MONEY, false = LOOT_MONEY_SPLIT

            if (ClientVersion.AddedInVersion(ClientVersionBuild.V4_0_6a_13623) && ClientVersion.RemovedInVersion(ClientVersionBuild.V4_3_0_15005)) // remove confirmed for 430
                packet.ReadUInt32("Guild Gold");
        }

        [Parser(Opcode.CMSG_LOOT_UNIT, ClientVersionBuild.Zero, ClientVersionBuild.V5_1_0_16309)]
        [Parser(Opcode.CMSG_LOOT_RELEASE, ClientVersionBuild.Zero, ClientVersionBuild.V5_1_0_16309)]
        public static void HandleLoot(Packet packet)
        {
            packet.ReadGuid("GUID");
        }

        [Parser(Opcode.CMSG_LOOT_UNIT, ClientVersionBuild.V5_1_0_16309)]
        public static void HandleLoot510(Packet packet)
        {
            var guid = packet.StartBitStream(1, 2, 7, 3, 6, 0, 4, 5);
            packet.ParseBitStream(guid, 1, 3, 5, 4, 0, 7, 6, 2);
            packet.WriteGuid("GUID", guid);
        }

        [Parser(Opcode.CMSG_LOOT_RELEASE, ClientVersionBuild.V5_1_0_16309)]
        public static void HandleLootRelease510(Packet packet)
        {
            var guid = packet.StartBitStream(4, 0, 6, 2, 3, 7, 1, 5);
            packet.ParseBitStream(guid, 0, 4, 1, 6, 7, 5, 3, 2);
            packet.WriteGuid("GUID", guid);
        }

        [Parser(Opcode.CMSG_LOOT_MASTER_GIVE)]
        public static void HandleLootMasterGive(Packet packet)
        {
            packet.ReadGuid("Loot GUID");
            packet.ReadByte("Slot");
            packet.ReadGuid("Player GUID");
        }

        [Parser(Opcode.CMSG_SET_LOOT_METHOD)]
        public static void HandleLootMethod(Packet packet)
        {
            packet.ReadUInt32E<LootMethod>("Loot Method");
            packet.ReadGuid("Master GUID");
            packet.ReadUInt32E<ItemQuality>("Loot Threshold");
        }

        [Parser(Opcode.CMSG_OPT_OUT_OF_LOOT)]
        public static void HandleOptOutOfLoot(Packet packet)
        {
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V4_3_4_15595))
                packet.ReadBool("Always Pass");
            else
                packet.ReadUInt32("Always Pass");
        }

        [Parser(Opcode.SMSG_LOOT_ALL_PASSED)]
        public static void HandleLootAllPassed(Packet packet)
        {
            packet.ReadGuid("GUID");
            packet.ReadUInt32("Slot");
            packet.ReadUInt32<ItemId>("Entry");
            packet.ReadInt32("Random Property Id");
            packet.ReadInt32("Random Suffix");
        }

        [Parser(Opcode.SMSG_LOOT_LIST)]
        public static void Handle(Packet packet)
        {
            if (ClientVersion.Build >= ClientVersionBuild.V1_14_0_39802 &&
                ClientVersion.Build < ClientVersionBuild.V1_14_1_40487)
            {
                packet.ReadPackedGuid128("Creature GUID");
                packet.ReadPackedGuid128("Master Loot GUID?");

                var hasGuid3 = packet.ReadBit();
                var hasGuid4 = packet.ReadBit();
                if (hasGuid3)
                    packet.ReadPackedGuid128("Guid 3");
                if (hasGuid4)
                    packet.ReadPackedGuid128("Guid 4");
                return;
            }

            packet.ReadGuid("Creature GUID");
            packet.ReadPackedGuid("Master Loot GUID?");
            packet.ReadPackedGuid("Looter GUID");
        }

        [Parser(Opcode.SMSG_LOOT_RELEASE)]
        public static void HandleLootReleaseResponse(Packet packet)
        {
            if (ClientVersion.Build >= ClientVersionBuild.V1_14_0_39802 &&
                ClientVersion.Build < ClientVersionBuild.V1_14_1_40487)
            {
                packet.ReadPackedGuid128("Guid 1");
                packet.ReadPackedGuid128("Guid 2");
                return;
            }

            packet.ReadGuid("GUID");
            packet.ReadBool("Unk Bool"); // true calls CGUnit_C::UpdateLootAnimKit and CGameUI::CloseLoot
        }

        [Parser(Opcode.SMSG_LOOT_REMOVED)]
        public static void HandleLootRemoved(Packet packet)
        {
            if (ClientVersion.Build >= ClientVersionBuild.V1_14_0_39802 &&
                ClientVersion.Build < ClientVersionBuild.V1_14_1_40487)
            {
                packet.ReadPackedGuid128("Guid 1");
                packet.ReadPackedGuid128("Guid 2");
            }

            packet.ReadByte("Slot");
        }

        [Parser(Opcode.SMSG_LOOT_RESPONSE)]
        public static void HandleLootResponse(Packet packet)
        {
            if (ClientVersion.Build >= ClientVersionBuild.V1_14_0_39802 &&
                ClientVersion.Build < ClientVersionBuild.V1_14_1_40487)
            {
                packet.ReadPackedGuid128("GUID 1");
                packet.ReadPackedGuid128("GUID 2");
                packet.ReadByte("Unk Byte 1");
                packet.ReadByte("Unk Byte 2");
                packet.ReadByte("Unk Byte 3");
                packet.ReadByte("Unk Byte 4");
                packet.ReadUInt32("Unk UInt32 1");
                var itemCount = packet.ReadUInt32("Item Count");
                var currencyCount = packet.ReadUInt32("Currency Count");
                packet.ReadByte("Flags");

                for (var i = 0; i < itemCount; ++i)
                    ReadLootItem1140(packet, i);

                for (var i = 0; i < currencyCount; ++i)
                {
                    packet.ReadUInt32("Currency ID", i);
                    packet.ReadUInt32("Quantity", i);
                    packet.ReadByte("Unk Byte 1", i);
                    packet.ReadByte("Unk Byte 2", i);
                }
                return;
            }

            packet.ReadGuid("GUID");
            var lootType = packet.ReadByteE<LootType>("AcquireReason");
            if (lootType == LootType.None)
            {
                packet.ReadByteE<LootError>("FailureReason");
                return;
            }

            packet.ReadUInt32("Coins");
            var itemsCount = packet.ReadByte("Drop Count");

            byte currenciesCount = 0;
            if (ClientVersion.AddedInVersion(ClientType.Cataclysm))
                currenciesCount = packet.ReadByte("Currency Count");

            for (var i = 0; i < itemsCount; ++i)
            {
                packet.ReadByte("LootListID", i);
                packet.ReadUInt32<ItemId>("ItemID", i);
                packet.ReadUInt32("Quantity", i);
                packet.ReadUInt32("DisplayID", i);
                packet.ReadInt32("RandomPropertiesSeed", i);
                packet.ReadInt32("RandomPropertiesID", i);
                packet.ReadByteE<LootSlotType>("UIType", i);
            }

            for (int i = 0; i < currenciesCount; ++i)
            {
                packet.ReadByte("LootListID", i);
                packet.ReadInt32("CurrencyID", i);
                packet.ReadInt32("Quantity", i);
            }
        }

        [Parser(Opcode.CMSG_LOOT_ROLL)]
        public static void HandleLootRoll(Packet packet)
        {
            packet.ReadGuid("GUID");
            packet.ReadUInt32("Slot");
            packet.ReadByteE<LootRollType>("Roll Type");
        }

        [Parser(Opcode.SMSG_LOOT_ROLL)]
        public static void HandleLootRollResponse(Packet packet)
        {
            if (ClientVersion.Build >= ClientVersionBuild.V1_14_0_39802 &&
                ClientVersion.Build < ClientVersionBuild.V1_14_1_40487)
            {
                packet.ReadPackedGuid128("GUID 1");
                packet.ReadPackedGuid128("GUID 2");
                packet.ReadUInt32("Slot");
                packet.ReadByte("Unk Byte");
                ReadLootItem1140(packet, 0);
                packet.ResetBitReader();
                packet.ReadBit("Auto Pass");
                return;
            }

            packet.ReadGuid("GUID");
            packet.ReadUInt32("Slot");
            packet.ReadGuid("Player GUID");
            packet.ReadUInt32<ItemId>("Entry");
            packet.ReadInt32("Random Property Id");
            packet.ReadInt32("Random Suffix");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V4_3_0_15005))
                packet.ReadInt32("Roll Number");
            else
                packet.ReadByte("Roll Number");
            packet.ReadByteE<LootRollType>("Roll Type");
            packet.ReadBool("Auto Pass");
        }

        [Parser(Opcode.SMSG_LOOT_ROLL_WON)]
        public static void HandleLootWon(Packet packet)
        {
            if (ClientVersion.Build >= ClientVersionBuild.V1_14_0_39802 &&
                ClientVersion.Build < ClientVersionBuild.V1_14_1_40487)
            {
                packet.ReadPackedGuid128("GUID 1");
                packet.ReadPackedGuid128("GUID 2");
                packet.ReadUInt32("Slot");
                packet.ReadByte("Unk Byte");
                ReadLootItem1140(packet, 0);
                packet.ResetBitReader();
                packet.ReadBit("Unk Bool");
                return;
            }

            packet.ReadGuid("GUID");
            packet.ReadUInt32("Slot");
            packet.ReadUInt32<ItemId>("Entry");
            packet.ReadInt32("Random Property Id");
            packet.ReadInt32("Random Suffix");
            packet.ReadGuid("Player GUID");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V4_3_0_15005))
                packet.ReadInt32("Roll Number");
            else
                packet.ReadByte("Roll Number");
            packet.ReadByteE<LootRollType>("Roll Type");
        }

        [Parser(Opcode.SMSG_LOOT_START_ROLL)]
        public static void HandleStartLoot(Packet packet)
        {
            packet.ReadGuid("GUID");
            packet.ReadInt32<MapId>("Map ID");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_3_3_11685)) // probably earlier
                packet.ReadUInt32("Slot");
            packet.ReadUInt32<ItemId>("Entry");
            packet.ReadInt32("Random Suffix");
            packet.ReadInt32("Random Property Id");
            packet.ReadUInt32("Count");
            packet.ReadUInt32("Roll time");
            packet.ReadByteE<LootVoteFlags>("Roll Vote Mask");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V4_2_0_14333))
                packet.ReadByte("unk"); //amount of players? need verification.
        }

        [Parser(Opcode.SMSG_LOOT_SLOT_CHANGED)]
        public static void HandleLootSlotChanged(Packet packet)
        {
            packet.ReadGuid("GUID");
            packet.ReadByte("Slot");
            packet.ReadUInt32<ItemId>("Entry");
            packet.ReadUInt32("Display ID");
            packet.ReadInt32("Unk UInt32 1");
            packet.ReadInt32("Unk UInt32 2"); // only seen 0
            packet.ReadUInt32("Count");
        }

        [Parser(Opcode.SMSG_LOOT_MASTER_LIST)]
        public static void HandleLootMasterList(Packet packet)
        {
            var count = packet.ReadByte("Count");
            for (var i = 0; i < count; i++)
                packet.ReadGuid("GUID", i);
        }

        [Parser(Opcode.SMSG_LOOT_CONTENTS)] //4.3.4
        public static void HandleLootContents(Packet packet)
        {
            var count1 = packet.ReadBits("Loot Items Count", 21);
            for (var i = 0; i < count1; i++)
            {
                packet.ReadUInt32("Display ID", i);
                packet.ReadInt32("Random Suffix Factor", i);
                packet.ReadInt32("Item Count", i);
                packet.ReadUInt32<ItemId>("Item Entry", i);
                packet.ReadInt32("Unk Int32", i); // possibly random property id or looted count
            }
        }

        [Parser(Opcode.CMSG_LOOT_CURRENCY)]
        [Parser(Opcode.SMSG_CURRENCY_LOOT_REMOVED)]
        public static void HandleLootCurrency(Packet packet)
        {
            packet.ReadByte("Slot");
        }

        [Parser(Opcode.SMSG_LOOT_CLEAR_MONEY)]
        [Parser(Opcode.CMSG_LOOT_MONEY)]
        public static void HandleNullLoot(Packet packet)
        {
        }
    }
}
