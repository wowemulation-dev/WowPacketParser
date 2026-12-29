using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParser.Proto;
using WowPacketParser.Store;
using WowPacketParser.Store.Objects;
using CoreParsers = WowPacketParser.Parsing.Parsers;

namespace WowPacketParserModule.V1_13_2_31446.Parsers
{
    public static class NpcHandler
    {

        private static GossipMessageOption ReadGossipOptionsData132(uint menuId, WowGuid npcGuid, Packet packet, params object[] idx)
        {
            var gossipMessageOption = new GossipMessageOption();
            var gossipOption = new GossipMenuOption
            {
                MenuID = menuId
            };

            gossipOption.OptionID = gossipMessageOption.OptionIndex = (uint)packet.ReadInt32("OptionID", idx);
            gossipOption.OptionNpc = (GossipOptionNpc?)packet.ReadByte("OptionNPC", idx);
            gossipMessageOption.OptionNpc = (int)gossipOption.OptionNpc;
            gossipOption.BoxCoded = gossipMessageOption.BoxCoded = packet.ReadByte("OptionFlags", idx) != 0;
            gossipOption.BoxMoney = gossipMessageOption.BoxCost = packet.ReadUInt32("OptionCost", idx);

            packet.ResetBitReader();
            var textLen = packet.ReadBits(12);
            var confirmLen = packet.ReadBits(12);
            gossipOption.OptionText = gossipMessageOption.Text = packet.ReadWoWString("Text", textLen, idx);
            gossipMessageOption.BoxText = packet.ReadWoWString("Confirm", confirmLen, idx);

            if (!string.IsNullOrEmpty(gossipMessageOption.BoxText))
                gossipOption.BoxText = gossipMessageOption.BoxText;

            gossipOption.FillBroadcastTextIDs();

            if (Settings.TargetedDatabase < TargetedDatabase.Shadowlands)
                gossipOption.FillOptionType(npcGuid);

            Storage.GossipMenuOptions.Add((gossipOption.MenuID, gossipOption.OptionID), gossipOption, packet.TimeSpan);
            return gossipMessageOption;
        }

        [HasSniffData]
        [Parser(Opcode.SMSG_GOSSIP_MESSAGE)]
        public static void HandleNpcGossip(Packet packet)
        {
            var packetGossip = packet.Holder.GossipMessage = new();
            var gossip = new GossipMenu();

            var guid = packet.ReadPackedGuid128("GossipGUID");
            packetGossip.GossipSource = guid;
            gossip.ObjectType = guid.GetObjectType();
            gossip.ObjectEntry = guid.GetEntry();

            var menuId = packet.ReadUInt32("GossipID");
            gossip.MenuID = packetGossip.MenuId = menuId;

            var friendshipFactionID = packet.ReadInt32("FriendshipFactionID");
            CoreParsers.NpcHandler.AddGossipAddon(packetGossip.MenuId, friendshipFactionID, 0, guid, packet.TimeSpan);

            gossip.TextID = packetGossip.TextId = packet.ReadUInt32("TextID");

            var optionsCount = packet.ReadInt32("GossipOptionsCount");
            var questsCount = packet.ReadInt32("GossipQuestsCount");

            for (var i = 0; i < optionsCount; ++i)
                packetGossip.Options.Add(ReadGossipOptionsData132(menuId, guid, packet, i, "GossipOptions"));

            for (var i = 0; i < questsCount; ++i)
                packetGossip.Quests.Add(QuestHandler.ReadGossipQuestTextData132(packet, i, "GossipQuests"));

            Storage.Gossips.Add(gossip, packet.TimeSpan);
            CoreParsers.NpcHandler.AddCreatureTemplateGossip(guid, menuId, packet.TimeSpan);
            CoreParsers.NpcHandler.UpdateLastGossipOptionActionMessage(packet.TimeSpan, menuId);
            packet.AddSniffData(StoreNameType.Gossip, (int)menuId, guid.GetEntry().ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        [Parser(Opcode.SMSG_GOSSIP_QUEST_UPDATE)]
        public static void HandleGossipQuestUpdate(Packet packet)
        {
            packet.ReadPackedGuid128("GossipGUID");
            QuestHandler.ReadGossipQuestTextData132(packet, "GossipQuest");
        }

        [Parser(Opcode.SMSG_VENDOR_INVENTORY)]
        public static void HandleVendorInventory(Packet packet)
        {
            uint entry = packet.ReadPackedGuid128("VendorGUID").GetEntry();
            packet.ReadByte("Reason");
            int count = packet.ReadInt32("VendorItems");

            for (int i = 0; i < count; ++i)
            {
                NpcVendor vendor = new NpcVendor
                {
                    Entry = entry,
                    Slot = packet.ReadInt32("Muid", i),
                    Type = (uint)packet.ReadInt32("Type", i)
                };

                int maxCount = packet.ReadInt32("Quantity", i);
                packet.ReadInt64("Price", i);
                packet.ReadInt32("Durability", i);
                int buyCount = packet.ReadInt32("StackCount", i);
                vendor.ExtendedCost = packet.ReadUInt32("ExtendedCostID", i);
                vendor.PlayerConditionID = packet.ReadUInt32("PlayerConditionFailed", i);

                vendor.Item = Substructures.ItemHandler.ReadItemInstance(packet, i).ItemID;

                vendor.MaxCount = maxCount == -1 ? 0 : (uint)maxCount; // TDB
                if (vendor.Type == 2)
                    vendor.MaxCount = (uint)buyCount;

                Storage.NpcVendors.Add(vendor, packet.TimeSpan);
            }

            CoreParsers.NpcHandler.LastGossipOption.Reset();
            CoreParsers.NpcHandler.TempGossipOptionPOI.Reset();
        }
    }
}
