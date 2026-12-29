using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParser.Proto;
using WowPacketParser.Store;
using WowPacketParser.Store.Objects;
using CoreParsers = WowPacketParser.Parsing.Parsers;

namespace WowPacketParserModule.V2_5_1_38707.Parsers
{
    public static class NpcHandler
    {
        private static GossipMessageOption ReadGossipOptionsData251(uint menuId, WowGuid npcGuid, Packet packet, params object[] idx)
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

            if (ClientVersion.AddedInVersion(ClientVersionBuild.V2_5_3_41812))
                gossipOption.Language = packet.ReadUInt32E<Language>("Language", idx);

            packet.ResetBitReader();
            var textLen = packet.ReadBits(12);
            var confirmLen = packet.ReadBits(12);
            packet.ReadBits("Status", 2, idx);
            var hasSpellId = packet.ReadBit();
            var rewardsCount = packet.ReadUInt32();
            for (var i = 0u; i < rewardsCount; ++i)
            {
                packet.ResetBitReader();
                packet.ReadBits("Type", 1, idx, "TreasureItem", i);
                packet.ReadInt32("ID", idx, "TreasureItem", i);
                packet.ReadInt32("Quantity", idx, "TreasureItem", i);
            }

            gossipOption.OptionText = gossipMessageOption.Text = packet.ReadWoWString("Text", textLen, idx);
            gossipMessageOption.BoxText = packet.ReadWoWString("Confirm", confirmLen, idx);

            if (!string.IsNullOrEmpty(gossipMessageOption.BoxText))
                gossipOption.BoxText = gossipMessageOption.BoxText;

            if (hasSpellId)
                gossipOption.SpellID = packet.ReadInt32("SpellID", idx);

            gossipOption.FillBroadcastTextIDs();

            if (Settings.TargetedDatabase < TargetedDatabase.Shadowlands)
                gossipOption.FillOptionType(npcGuid);

            Storage.GossipMenuOptions.Add((gossipOption.MenuID, gossipOption.OptionID), gossipOption, packet.TimeSpan);
            return gossipMessageOption;
        }

        public static GossipQuestOption ReadGossipQuestTextData251(Packet packet, params object[] idx)
        {
            var gossipQuest = new GossipQuestOption();
            gossipQuest.QuestId = (uint)packet.ReadInt32("QuestID", idx);
            packet.ReadInt32("ContentTuningID", idx);
            packet.ReadInt32("QuestType", idx);
            packet.ReadInt32("QuestLevel", idx);
            packet.ReadInt32("QuestMaxScalingLevel", idx);

            for (var j = 0; j < 2; ++j)
                packet.ReadInt32("QuestFlags", idx, j);

            packet.ResetBitReader();
            packet.ReadBit("Repeatable", idx);
            var questTitleLen = packet.ReadBits(9);
            gossipQuest.Title = packet.ReadWoWString("QuestTitle", questTitleLen, idx);
            return gossipQuest;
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
                packetGossip.Options.Add(ReadGossipOptionsData251(menuId, guid, packet, i, "GossipOptions"));

            for (var i = 0; i < questsCount; ++i)
                packetGossip.Quests.Add(ReadGossipQuestTextData251(packet, i, "GossipQuests"));

            Storage.Gossips.Add(gossip, packet.TimeSpan);
            CoreParsers.NpcHandler.AddCreatureTemplateGossip(guid, menuId, packet.TimeSpan);
            CoreParsers.NpcHandler.UpdateLastGossipOptionActionMessage(packet.TimeSpan, menuId);
            packet.AddSniffData(StoreNameType.Gossip, (int)menuId, guid.GetEntry().ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        [Parser(Opcode.SMSG_GOSSIP_QUEST_UPDATE)]
        public static void HandleGossipQuestUpdate(Packet packet)
        {
            packet.ReadPackedGuid128("GossipGUID");
            ReadGossipQuestTextData251(packet, "GossipQuest");
        }
    }
}
