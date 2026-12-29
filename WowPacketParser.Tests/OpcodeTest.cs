using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Enums.Version.V6_0_3_19103;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class OpcodeTest
    {
        [Test]
        public void TestClassic1134OpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_13_4_33598),
                Is.EqualTo(ClientVersionBuild.V1_13_4_33598));

            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_13_4_33598, Direction.ServerToClient);

            Assert.That(server[Opcode.SMSG_ATTACK_SWING_ERROR], Is.EqualTo(0x2737));
            Assert.That(server[Opcode.SMSG_CHANGE_PLAYER_DIFFICULTY_RESULT], Is.EqualTo(0x2739));
            Assert.That(server[Opcode.SMSG_INSTANCE_GROUP_SIZE_CHANGED], Is.EqualTo(0x273A));
            Assert.That(server[Opcode.SMSG_GOD_MODE], Is.EqualTo(0x273C));
            Assert.That(server[Opcode.SMSG_BINDER_CONFIRM], Is.EqualTo(0x273D));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2741));
            Assert.That(server[Opcode.SMSG_CREATE_CHAR], Is.EqualTo(0x2742));
            Assert.That(server[Opcode.SMSG_DELETE_CHAR], Is.EqualTo(0x2743));
            Assert.That(server[Opcode.SMSG_UPDATE_OBJECT], Is.EqualTo(0x2812));
            Assert.That(server[Opcode.SMSG_REALM_LOOKUP_INFO], Is.EqualTo(0x2813));
            Assert.That(server[Opcode.SMSG_FRIEND_STATUS], Is.EqualTo(0x27D2));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_MOTD], Is.EqualTo(0x29EC));
        }

        [Test]
        public void TestClassic1134ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_13_4_33598),
                Is.EqualTo(ClientVersionBuild.V1_13_4_33598));

            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_13_4_33598, Direction.ClientToServer);

            Assert.That(client[Opcode.CMSG_BATTLEMASTER_JOIN], Is.EqualTo(0x3521));
            Assert.That(client[Opcode.CMSG_BATTLEMASTER_JOIN_ARENA], Is.EqualTo(0x3522));
            Assert.That(client[Opcode.CMSG_BATTLEMASTER_JOIN_SKIRMISH], Is.EqualTo(0x3523));
            Assert.That(client[Opcode.CMSG_BATTLEMASTER_JOIN_BRAWL], Is.EqualTo(0x3524));
            Assert.That(client[Opcode.CMSG_REPOP_REQUEST], Is.EqualTo(0x3527));
            Assert.That(client[Opcode.CMSG_SET_SELECTION], Is.EqualTo(0x3529));
            Assert.That(client[Opcode.CMSG_BLACK_MARKET_OPEN], Is.EqualTo(0x352C));
            Assert.That(client[Opcode.CMSG_MAIL_GET_LIST], Is.EqualTo(0x3537));
            Assert.That(client[Opcode.CMSG_MAIL_MARK_AS_READ], Is.EqualTo(0x353B));
            Assert.That(client[Opcode.CMSG_EMOTE], Is.EqualTo(0x3542));
            Assert.That(client[Opcode.CMSG_SET_ACTION_BUTTON], Is.EqualTo(0x355A));
            Assert.That(client[Opcode.CMSG_SET_AMMO], Is.EqualTo(0x355B));
        }

        [Test]
        public void TestClassicEra11401143ServerSpellMapping()
        {
            foreach (var build in new[] { ClientVersionBuild.V1_14_0_40347, ClientVersionBuild.V1_14_1_40962, ClientVersionBuild.V1_14_2_42214, ClientVersionBuild.V1_14_3_43154 })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
                Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C17));
                Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
                Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C1A));
                Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C20));
                Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C23));
                Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C30));
                Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C33));
                Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C34));
                Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C35));
                Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C38));
                Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3F));
                Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C53));
                Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C55));
                Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C57));
                Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C58));
                Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5F));
            }
        }

        [Test]
        public void TestClassicEra1143OpcodeMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_14_3_43154,
                ClientVersionBuild.V1_14_3_46575,
                ClientVersionBuild.V1_14_3_48611,
                ClientVersionBuild.V1_14_3_49229,
                ClientVersionBuild.V1_14_3_49821
            })
            {
                Assert.That(Opcodes.GetOpcodeDefiningBuild(build),
                    Is.EqualTo(ClientVersionBuild.V1_14_3_49821));
                Assert.That(ClientVersion.GetVersionDefiningBuild(build),
                    Is.EqualTo(ClientVersionBuild.V1_14_3_49821));
            }

            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_14_3_48611, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_AUCTION_CLOSED_NOTIFICATION], Is.EqualTo(0x26EC));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_WAIT_FOR_GROUPS], Is.EqualTo(0x2930));
            Assert.That(server[Opcode.SMSG_MOVE_SET_CAN_FLY], Is.EqualTo(0x2E07));
            Assert.That(server[Opcode.SMSG_SET_DUNGEON_DIFFICULTY], Is.EqualTo(0x269F));

            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_14_3_48611, Direction.ClientToServer);
            Assert.That(client[Opcode.CMSG_PET_SET_ACTION], Is.EqualTo(0x348A));
            Assert.That(client[Opcode.CMSG_GET_VAS_TRANSFER_TARGET_REALM_LIST], Is.EqualTo(0x36F6));
        }

        [Test]
        public void TestClassicEra1144OpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_14_4_51001),
                Is.EqualTo(ClientVersionBuild.V1_14_4_51146));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_14_4_51829),
                Is.EqualTo(ClientVersionBuild.V1_14_4_51829));
            Assert.That(ClientVersion.GetVersionDefiningBuild(ClientVersionBuild.V1_14_4_51001),
                Is.EqualTo(ClientVersionBuild.V3_4_0_45166));

            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_14_4_51001, Direction.ServerToClient);

            Assert.That(server.Count, Is.EqualTo(10));
            Assert.That(server[Opcode.SMSG_UPDATE_OBJECT], Is.EqualTo(0x27C8));
            Assert.That(server[Opcode.SMSG_EMOTE], Is.EqualTo(0x27CF));
            Assert.That(server[Opcode.SMSG_TEXT_EMOTE], Is.EqualTo(0x2677));
            Assert.That(server[Opcode.SMSG_ON_MONSTER_MOVE], Is.EqualTo(0x2DD4));
            Assert.That(server.ContainsKey(Opcode.SMSG_AUTH_RESPONSE), Is.False);
        }

        [Test]
        public void TestClassicEra1153ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_3_55515),
                Is.EqualTo(ClientVersionBuild.V1_15_3_55515));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_3_55515, Direction.ClientToServer);
            Assert.That(client[Opcode.CMSG_BUY_STABLE_SLOT], Is.EqualTo(0x3169));
            Assert.That(client[Opcode.CMSG_SET_PET_SLOT], Is.EqualTo(0x316A));
            Assert.That(client[Opcode.CMSG_SET_CURRENCY_FLAGS], Is.EqualTo(0x316B));
            Assert.That(client[Opcode.CMSG_GAME_EVENT_DEBUG_DISABLE], Is.EqualTo(0x31B0));
            Assert.That(client[Opcode.CMSG_GAME_EVENT_DEBUG_ENABLE], Is.EqualTo(0x31B1));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x31D6));
            Assert.That(client[Opcode.CMSG_LOW_LEVEL_RAID1], Is.EqualTo(0x3512));
            Assert.That(client[Opcode.CMSG_LOW_LEVEL_RAID2], Is.EqualTo(0x369D));
            Assert.That(client.ContainsKey(Opcode.CMSG_REMOVE_GLYPH), Is.False);
            Assert.That(client.ContainsKey(Opcode.CMSG_STABLE_PET), Is.False);
        }

        [Test]
        public void TestClassicEra1154ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_4_56738),
                Is.EqualTo(ClientVersionBuild.V1_15_4_56738));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_4_57134),
                Is.EqualTo(ClientVersionBuild.V1_15_4_56738));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_4_56738, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(679));
            Assert.That(client[Opcode.CMSG_BUY_STABLE_SLOT], Is.EqualTo(0x3169));
            Assert.That(client[Opcode.CMSG_SET_PET_SLOT], Is.EqualTo(0x316A));
            Assert.That(client[Opcode.CMSG_SET_CURRENCY_FLAGS], Is.EqualTo(0x316B));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x31D8));
            Assert.That(client[Opcode.CMSG_LOOT_UNIT], Is.EqualTo(0x3211));
            Assert.That(client[Opcode.CMSG_LOOT_MONEY], Is.EqualTo(0x3212));
            Assert.That(client[Opcode.CMSG_LOOT_ITEM], Is.EqualTo(0x3213));
            Assert.That(client[Opcode.CMSG_USE_ITEM], Is.EqualTo(0x32A2));
            Assert.That(client[Opcode.CMSG_ADD_TOY], Is.EqualTo(0x32A3));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x32A6));
            Assert.That(client[Opcode.CMSG_ADVENTURE_MAP_START_QUEST], Is.EqualTo(0x32E5));
            Assert.That(client[Opcode.CMSG_CLOSE_TRAIT_SYSTEM_INTERACTION], Is.EqualTo(0x331A));
            Assert.That(client[Opcode.CMSG_PARTY_UNINVITE], Is.EqualTo(0x3647));
            Assert.That(client[Opcode.CMSG_UPDATE_ACCOUNT_DATA], Is.EqualTo(0x3693));
            Assert.That(client[Opcode.CMSG_CHAR_DELETE], Is.EqualTo(0x369B));
            Assert.That(client[Opcode.CMSG_ACCEPT_GUILD_INVITE], Is.EqualTo(0x35FD));
            Assert.That(client[Opcode.CMSG_ARENA_TEAM_ROSTER], Is.EqualTo(0x36B6));
            Assert.That(client.ContainsKey(Opcode.CMSG_REQUEST_FORCED_REACTIONS), Is.False);
            Assert.That(client.ContainsKey(Opcode.CMSG_REPORT_FROZEN_WHILE_LOADING_MAP), Is.False);
            Assert.That(client.ContainsKey(Opcode.CMSG_REMOVE_GLYPH), Is.False);
            Assert.That(client.ContainsKey(Opcode.CMSG_STABLE_PET), Is.False);
        }

        [Test]
        public void TestClassicEra342ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V3_4_2_50063),
                Is.EqualTo(ClientVersionBuild.V3_4_2_50129));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V3_4_2_50664),
                Is.EqualTo(ClientVersionBuild.V3_4_2_50129));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V3_4_2_50063, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(558));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3765));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x3768));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x329A));
            Assert.That(client[Opcode.CMSG_USE_ITEM], Is.EqualTo(0x3296));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x31D7));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_SAY], Is.EqualTo(0x37E7));
        }

        [Test]
        public void TestClassicEra345ServerOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V3_4_5_61815),
                Is.EqualTo(ClientVersionBuild.V3_4_5_61815));
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V3_4_5_61815, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1120));
            Assert.That(server[Opcode.SMSG_QUERY_CREATURE_RESPONSE], Is.EqualTo(0x400006));
            Assert.That(server[Opcode.SMSG_QUERY_QUEST_INFO_RESPONSE], Is.EqualTo(0x500016));
            Assert.That(server[Opcode.SMSG_LOOT_RESPONSE], Is.EqualTo(0x3C00AF));
            Assert.That(server[Opcode.SMSG_LOOT_REMOVED], Is.EqualTo(0x3C00B0));
            Assert.That(server[Opcode.SMSG_LOOT_MONEY_NOTIFY], Is.EqualTo(0x3C00B7));
            Assert.That(server[Opcode.SMSG_AUTH_CHALLENGE], Is.EqualTo(0x430000));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x420010));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_SET_STATE], Is.EqualTo(0x420032));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_COMPLETE], Is.EqualTo(0x420033));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x520006));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x520005));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x520007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x52000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x520012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x52001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x520022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x520023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x520024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x520027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x52002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x520042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x520044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x520046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x520047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x52004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x52004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x520019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x52001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x52001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x52001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x520025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x520026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x52003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x52003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x52003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x52003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x52003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x520043));
            Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x3C001F));
            Assert.That(server[Opcode.SMSG_SEASON_INFO], Is.EqualTo(0x3C005B));
            Assert.That(server[Opcode.SMSG_UPDATE_TALENT_DATA], Is.EqualTo(0x3C0070));
            Assert.That(server[Opcode.SMSG_UPDATE_CLASSIC_TALENT_DATA], Is.EqualTo(0x3C0071));
            Assert.That(server[Opcode.SMSG_RESPEC_WIPE_CONFIRM], Is.EqualTo(0x3C00AD));
            Assert.That(server[Opcode.SMSG_SET_TIME_ZONE_INFORMATION], Is.EqualTo(0x3C0115));
            Assert.That(server[Opcode.SMSG_TEXT_EMOTE], Is.EqualTo(0x3C0118));
            Assert.That(server[Opcode.SMSG_GAME_SPEED_SET], Is.EqualTo(0x3C011F));
            Assert.That(server[Opcode.SMSG_CALENDAR_COMMAND_RESULT], Is.EqualTo(0x3C013C));
            Assert.That(server[Opcode.SMSG_SPECIAL_MOUNT_ANIM], Is.EqualTo(0x3C013D));
            Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x3C013E));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x3C013F));
            Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x3C0162));
            Assert.That(server[Opcode.SMSG_SELL_RESPONSE], Is.EqualTo(0x3C0163));
            Assert.That(server[Opcode.SMSG_UPDATE_ACCOUNT_DATA], Is.EqualTo(0x3C01A7));
            Assert.That(server[Opcode.SMSG_UPDATE_ACCOUNT_DATA_COMPLETE], Is.EqualTo(0x3C01A8));
            Assert.That(server[Opcode.SMSG_ACCOUNT_DATA_TIMES], Is.EqualTo(0x3C01A9));
            Assert.That(server[Opcode.SMSG_GAME_TIME_UPDATE], Is.EqualTo(0x3C01AA));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_PENDING_SALES_RESULT], Is.EqualTo(0x3C0193));
            Assert.That(server[Opcode.SMSG_AUCTION_OWNER_BID_NOTIFICATION], Is.EqualTo(0x3C0192));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_OWNER_ITEMS_RESULT], Is.EqualTo(0x3C0302));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_BIDDER_ITEMS_RESULT], Is.EqualTo(0x3C0303));
        }

        [Test]
        public void TestClassicEra344ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V3_4_4_59817, Direction.ServerToClient);
            // Count grew 1017 -> 1019: the 0x460021 and 0x460038 binary cases
            // (decoded this audit) were missing from the table; mappings added
            // with their handlers.
            Assert.That(server.Count, Is.EqualTo(1019));
            Assert.That(server[Opcode.SMSG_UPDATE_DAILY_MISSION_COUNTER], Is.EqualTo(0x460021));
            Assert.That(server[Opcode.SMSG_UPDATE_CRAFTING_NPC_RECIPES], Is.EqualTo(0x460038));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_GROUP_PROPOSAL_FAILED], Is.EqualTo(0x42000E));
            Assert.That(server[Opcode.SMSG_CAPTURE_POINT_REMOVED], Is.EqualTo(0x420008));
            Assert.That(server[Opcode.SMSG_UPDATE_CAPTURE_POINT], Is.EqualTo(0x420007));
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_PLAY_SPELL_VISUAL], Is.EqualTo(0x3D0004));
            Assert.That(server[Opcode.SMSG_MOVE_ADD_IMPULSE], Is.EqualTo(0x4D0062));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x420010));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_SET_STATE], Is.EqualTo(0x420032));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_COMPLETE], Is.EqualTo(0x420033));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x520006));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x520005));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x520007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x52000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x520012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x52001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x520022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x520023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x520024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x520027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x52002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x520042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x520044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x520046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x520047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x52004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x52004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x520019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x52001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x52001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x52001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x520025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x520026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x52003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x52003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x52003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x52003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x52003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x520043));
            Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x3C001F));
            Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x3C013E));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x3C013F));
            Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x3C0162));
            Assert.That(server[Opcode.SMSG_SEASON_INFO], Is.EqualTo(0x3C005B));
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_UPDATE_DECAL_PROPERTIES], Is.EqualTo(0x3D0005));
            Assert.That(server[Opcode.SMSG_MOVE_SET_CANNOT_SWIM], Is.EqualTo(0x4D0035));
            Assert.That(server[Opcode.SMSG_MOVE_UNSET_CANNOT_SWIM], Is.EqualTo(0x4D0036));
            Assert.That(server[Opcode.SMSG_MOVE_SET_CAN_ADV_FLY], Is.EqualTo(0x4D0064));
            Assert.That(server[Opcode.SMSG_MOVE_UNSET_CAN_ADV_FLY], Is.EqualTo(0x4D0065));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_AIR_FRICTION], Is.EqualTo(0x4D0066));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_MAX_VEL], Is.EqualTo(0x4D0067));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_LIFT_COEFFICIENT], Is.EqualTo(0x4D0068));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_DOUBLE_JUMP_VEL_MOD], Is.EqualTo(0x4D0069));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_GLIDE_START_MIN_HEIGHT], Is.EqualTo(0x4D006A));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_ADD_IMPULSE_MAX_SPEED], Is.EqualTo(0x4D006B));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_BANKING_RATE], Is.EqualTo(0x4D006C));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_PITCHING_RATE_DOWN], Is.EqualTo(0x4D006D));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_PITCHING_RATE_UP], Is.EqualTo(0x4D006E));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_TURN_VELOCITY_THRESHOLD], Is.EqualTo(0x4D006F));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_SURFACE_FRICTION], Is.EqualTo(0x4D0070));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_OVER_MAX_DECELERATION], Is.EqualTo(0x4D0071));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_LAUNCH_SPEED_COEFFICIENT], Is.EqualTo(0x4D0072));
            Assert.That(server[Opcode.SMSG_MOVE_ENABLE_FULL_SPEED_TURNING], Is.EqualTo(0x4D0074));
            Assert.That(server[Opcode.SMSG_MOVE_DISABLE_FULL_SPEED_TURNING], Is.EqualTo(0x4D0075));
            Assert.That(server[Opcode.SMSG_MOVE_SET_CAN_DRIVE], Is.EqualTo(0x4D0076));
            Assert.That(server[Opcode.SMSG_MOVE_UNSET_CAN_DRIVE], Is.EqualTo(0x4D0077));
            Assert.That(server.ContainsKey(Opcode.SMSG_PVP_SEASON), Is.False);
        }

        [Test]
        public void TestClassicEra345NonBaseServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V3_4_5_61815, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_DENIED], Is.EqualTo(0x3D0009));
            Assert.That(server[Opcode.SMSG_DB_REPLY], Is.EqualTo(0x400000));
            Assert.That(server[Opcode.SMSG_CHANNEL_NOTIFY], Is.EqualTo(0x410017));
            Assert.That(server[Opcode.SMSG_ATTACK_START], Is.EqualTo(0x42001B));
            Assert.That(server[Opcode.SMSG_AUTH_CHALLENGE], Is.EqualTo(0x430000));
            Assert.That(server[Opcode.SMSG_GARRISON_ADD_FOLLOWER_RESULT], Is.EqualTo(0x460016));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_QUERY_RESULTS], Is.EqualTo(0x480026));
            Assert.That(server[Opcode.SMSG_LFG_JOIN_RESULT], Is.EqualTo(0x4A0000));
            Assert.That(server[Opcode.SMSG_MOVE_ADD_IMPULSE], Is.EqualTo(0x4D0062));
            Assert.That(server[Opcode.SMSG_DISPLAY_PLAYER_CHOICE], Is.EqualTo(0x4F0004));
            Assert.That(server[Opcode.SMSG_GOSSIP_COMPLETE], Is.EqualTo(0x500017));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x520005));
            Assert.That(server[Opcode.SMSG_AURA_UPDATE], Is.EqualTo(0x520011));
            Assert.That(server[Opcode.SMSG_INVENTORY_CHANGE_FAILURE], Is.EqualTo(0x530005));
        }

        [Test]
        public void TestClassicEra345ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V3_4_5_61815),
                Is.EqualTo(ClientVersionBuild.V3_4_5_61815));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V3_4_5_61815, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(678));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3B0001));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x3B0004));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x35015A));
            Assert.That(client[Opcode.CMSG_USE_ITEM], Is.EqualTo(0x350156));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x350084));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_SAY], Is.EqualTo(0x310023));
        }

        [Test]
        public void TestClassicEra1159ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_9_69722),
                Is.EqualTo(ClientVersionBuild.V1_15_9_69722));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_9_69722, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(568));
            Assert.That(client[Opcode.CMSG_AUCTION_REPLICATE_ITEMS], Is.EqualTo(0x3F005A));
            Assert.That(client[Opcode.CMSG_AUCTION_PLACE_BID], Is.EqualTo(0x3F005D));
            Assert.That(client[Opcode.CMSG_RIDE_VEHICLE_INTERACT], Is.EqualTo(0x3E00F9));
            Assert.That(client[Opcode.CMSG_CHALLENGE_MODE_REQUEST_LEADERBOARD], Is.EqualTo(0x3E0200));
            Assert.That(client[Opcode.CMSG_CHAR_CREATE_FINALIZE_REINCARNATION], Is.EqualTo(0x440199));
            Assert.That(client[Opcode.CMSG_CLUB_PRESENCE_SUBSCRIBE], Is.EqualTo(0x440131));
            Assert.That(client[Opcode.CMSG_NEUTRAL_PLAYER_SELECT_FACTION], Is.EqualTo(0x3E0085));
            Assert.That(client[Opcode.CMSG_DESTROY_ITEM], Is.EqualTo(0x3E0157));
            Assert.That(client[Opcode.CMSG_VAS_CHECK_TRANSFER_OK], Is.EqualTo(0x440141));
            Assert.That(client[Opcode.CMSG_VOICE_CHANNEL_STT_TOKEN_REQUEST], Is.EqualTo(0x440147));
            Assert.That(client[Opcode.CMSG_GUILD_SET_RANK_PERMISSIONS], Is.EqualTo(0x310008));
            Assert.That(client[Opcode.CMSG_PET_BATTLE_INPUT], Is.EqualTo(0x44006D));
            Assert.That(client[Opcode.CMSG_CLUB_FINDER_GET_APPLICANTS_LIST], Is.EqualTo(0x440152));
            Assert.That(client[Opcode.CMSG_MOVE_FORCE_RUN_SPEED_CHANGE_ACK], Is.EqualTo(0x420029));
            Assert.That(client[Opcode.CMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID], Is.EqualTo(0x45000D));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x450001));
            Assert.That(client[Opcode.CMSG_CHAT_REPORT_IGNORED], Is.EqualTo(0x2F0003));
            Assert.That(client[Opcode.CMSG_GUILD_OFFICER_REMOVE_MEMBER], Is.EqualTo(0x310004));
            Assert.That(client[Opcode.CMSG_GUILD_QUERY_RECIPES], Is.EqualTo(0x31000B));
            Assert.That(client[Opcode.CMSG_MOUNT_CLEAR_FANFARE], Is.EqualTo(0x2D0003));
            Assert.That(client[Opcode.CMSG_TOY_CLEAR_FANFARE], Is.EqualTo(0x2D0004));
            Assert.That(client[Opcode.CMSG_CHAT_SEND_CAUTIONARY_CHANNEL_MESSAGE], Is.EqualTo(0x2F000B));
            Assert.That(client[Opcode.CMSG_REFORGE_ITEM], Is.EqualTo(0x3E0000));
            Assert.That(client[Opcode.CMSG_INITIATE_TRADE], Is.EqualTo(0x3E0001));
            Assert.That(client[Opcode.CMSG_BEGIN_TRADE], Is.EqualTo(0x3E0002));
            Assert.That(client[Opcode.CMSG_BUSY_TRADE], Is.EqualTo(0x3E0003));
            Assert.That(client[Opcode.CMSG_IGNORE_TRADE], Is.EqualTo(0x3E0004));
            Assert.That(client[Opcode.CMSG_ACCEPT_TRADE], Is.EqualTo(0x3E0005));
            Assert.That(client[Opcode.CMSG_UNACCEPT_TRADE], Is.EqualTo(0x3E0006));
            Assert.That(client[Opcode.CMSG_CANCEL_TRADE], Is.EqualTo(0x3E0007));
            Assert.That(client[Opcode.CMSG_SET_TRADE_ITEM], Is.EqualTo(0x3E0008));
            Assert.That(client[Opcode.CMSG_CLEAR_TRADE_ITEM], Is.EqualTo(0x3E0009));
            Assert.That(client[Opcode.CMSG_SET_TRADE_GOLD], Is.EqualTo(0x3E000A));
            Assert.That(client[Opcode.CMSG_SET_ASSISTANT_LEADER], Is.EqualTo(0x44007D));
            Assert.That(client[Opcode.CMSG_OVERRIDE_SCREEN_FLASH], Is.EqualTo(0x3F00BF));
            Assert.That(client[Opcode.CMSG_REPORT_PVP_PLAYER_AFK], Is.EqualTo(0x3F0095));
            Assert.That(client[Opcode.CMSG_LOOT_MONEY], Is.EqualTo(0x3E00C6));
            Assert.That(client[Opcode.CMSG_SET_SHEATHED], Is.EqualTo(0x3F0015));
            Assert.That(client[Opcode.CMSG_ARENA_TEAM_ROSTER], Is.EqualTo(0x4400E9));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_WHISPER], Is.EqualTo(0x2F0008));
            Assert.That(client[Opcode.CMSG_USE_EQUIPMENT_SET], Is.EqualTo(0x410001));
            Assert.That(client[Opcode.CMSG_MOVE_KNOCK_BACK_ACK], Is.EqualTo(0x420030));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_PARTY], Is.EqualTo(0x2F0026));
            Assert.That(client[Opcode.CMSG_GUILD_ADD_RANK], Is.EqualTo(0x310005));
            Assert.That(client[Opcode.CMSG_AUTH_CONTINUED_SESSION], Is.EqualTo(0x450003));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_PASSWORD], Is.EqualTo(0x2F0013));
            Assert.That(client[Opcode.CMSG_GUILD_SET_MEMBER_NOTE], Is.EqualTo(0x310013));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x3E0088));
            Assert.That(client[Opcode.CMSG_SEND_TEXT_EMOTE], Is.EqualTo(0x3F0014));
            Assert.That(client[Opcode.CMSG_REQUEST_STORE_FRONT_INFO_UPDATE], Is.EqualTo(0x2D0023));
            Assert.That(client[Opcode.CMSG_VAS_GET_QUEUE_MINUTES], Is.EqualTo(0x440140));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_SET_OWNER], Is.EqualTo(0x2F0014));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_MODERATOR], Is.EqualTo(0x2F0017));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_UNMODERATOR], Is.EqualTo(0x2F0018));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_INVITE], Is.EqualTo(0x2F001B));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_KICK], Is.EqualTo(0x2F001C));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_BAN], Is.EqualTo(0x2F001D));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_UNBAN], Is.EqualTo(0x2F001E));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_SILENCE_ALL], Is.EqualTo(0x2F0020));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_UNSILENCE_ALL], Is.EqualTo(0x2F0021));
            Assert.That(client[Opcode.CMSG_CHAT_JOIN_CHANNEL], Is.EqualTo(0x2F0000));
            Assert.That(client[Opcode.CMSG_GUILD_SET_FOCUSED_ACHIEVEMENT], Is.EqualTo(0x310011));
            Assert.That(client[Opcode.CMSG_GUILD_GET_ACHIEVEMENT_MEMBERS], Is.EqualTo(0x310012));
            Assert.That(client[Opcode.CMSG_PET_CANCEL_AURA], Is.EqualTo(0x3F001A));
            Assert.That(client[Opcode.CMSG_PET_SPELL_AUTOCAST], Is.EqualTo(0x3F001B));
            Assert.That(client[Opcode.CMSG_REQUEST_PET_INFO], Is.EqualTo(0x3F001C));
            Assert.That(client[Opcode.CMSG_PET_STOP_ATTACK], Is.EqualTo(0x3F0018));
            Assert.That(client[Opcode.CMSG_PET_ABANDON], Is.EqualTo(0x3F0019));
            Assert.That(client[Opcode.CMSG_REQUEST_STABLED_PETS], Is.EqualTo(0x3F001D));
            Assert.That(client[Opcode.CMSG_SPELL_CLICK], Is.EqualTo(0x3F0021));
            Assert.That(client[Opcode.CMSG_ASSIGN_EQUIPMENT_SET_SPEC], Is.EqualTo(0x3E00BE));
            Assert.That(client[Opcode.CMSG_AZERITE_ESSENCE_ACTIVATE_ESSENCE], Is.EqualTo(0x3E0017));
            Assert.That(client[Opcode.CMSG_LOBBY_MATCHMAKER_ENTER_QUEUE], Is.EqualTo(0x44017C));
            Assert.That(client[Opcode.CMSG_MAIL_CREATE_TEXT_ITEM], Is.EqualTo(0x3F00C5));
            Assert.That(client[Opcode.CMSG_OFFER_PETITION], Is.EqualTo(0x3E01C9));
            Assert.That(client[Opcode.CMSG_QUERY_COUNTDOWN_TIMER], Is.EqualTo(0x3E0202));
            Assert.That(client[Opcode.CMSG_CONSUMABLE_TOKEN_CAN_VETERAN_BUY], Is.EqualTo(0x440122));
        }

        [Test]
        public void TestClassicEra256ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V2_5_6_70006),
                Is.EqualTo(ClientVersionBuild.V2_5_6_68502));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V2_5_6_70006, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(568));
            Assert.That(client[Opcode.CMSG_AUCTION_REPLICATE_ITEMS], Is.EqualTo(0x3F005A));
            Assert.That(client[Opcode.CMSG_AUCTION_PLACE_BID], Is.EqualTo(0x3F005D));
            Assert.That(client[Opcode.CMSG_RIDE_VEHICLE_INTERACT], Is.EqualTo(0x3E00F9));
            Assert.That(client[Opcode.CMSG_CHALLENGE_MODE_REQUEST_LEADERBOARD], Is.EqualTo(0x3E0200));
            Assert.That(client[Opcode.CMSG_CHAR_CREATE_FINALIZE_REINCARNATION], Is.EqualTo(0x440199));
            Assert.That(client[Opcode.CMSG_CLUB_PRESENCE_SUBSCRIBE], Is.EqualTo(0x440131));
            Assert.That(client[Opcode.CMSG_NEUTRAL_PLAYER_SELECT_FACTION], Is.EqualTo(0x3E0085));
            Assert.That(client[Opcode.CMSG_DESTROY_ITEM], Is.EqualTo(0x3E0157));
            Assert.That(client[Opcode.CMSG_VAS_CHECK_TRANSFER_OK], Is.EqualTo(0x440141));
            Assert.That(client[Opcode.CMSG_VOICE_CHANNEL_STT_TOKEN_REQUEST], Is.EqualTo(0x440147));
            Assert.That(client[Opcode.CMSG_GUILD_SET_RANK_PERMISSIONS], Is.EqualTo(0x310008));
            Assert.That(client[Opcode.CMSG_PET_BATTLE_INPUT], Is.EqualTo(0x44006D));
            Assert.That(client[Opcode.CMSG_CLUB_FINDER_GET_APPLICANTS_LIST], Is.EqualTo(0x440152));
            Assert.That(client[Opcode.CMSG_MOVE_FORCE_RUN_SPEED_CHANGE_ACK], Is.EqualTo(0x420029));
            Assert.That(client[Opcode.CMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID], Is.EqualTo(0x45000D));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x450001));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_SAY], Is.EqualTo(0x2F0023));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x3E015F));
            Assert.That(client[Opcode.CMSG_USE_ITEM], Is.EqualTo(0x3E015B));
            Assert.That(client[Opcode.CMSG_ADD_TOY], Is.EqualTo(0x3E015C));
            Assert.That(client[Opcode.CMSG_PET_CAST_SPELL], Is.EqualTo(0x3E015E));
            Assert.That(client[Opcode.CMSG_UPDATE_SPELL_VISUAL], Is.EqualTo(0x3E0160));
            Assert.That(client[Opcode.CMSG_REFORGE_ITEM], Is.EqualTo(0x3E0000));
            Assert.That(client[Opcode.CMSG_INITIATE_TRADE], Is.EqualTo(0x3E0001));
            Assert.That(client[Opcode.CMSG_BEGIN_TRADE], Is.EqualTo(0x3E0002));
            Assert.That(client[Opcode.CMSG_BUSY_TRADE], Is.EqualTo(0x3E0003));
            Assert.That(client[Opcode.CMSG_IGNORE_TRADE], Is.EqualTo(0x3E0004));
            Assert.That(client[Opcode.CMSG_ACCEPT_TRADE], Is.EqualTo(0x3E0005));
            Assert.That(client[Opcode.CMSG_UNACCEPT_TRADE], Is.EqualTo(0x3E0006));
            Assert.That(client[Opcode.CMSG_CANCEL_TRADE], Is.EqualTo(0x3E0007));
            Assert.That(client[Opcode.CMSG_SET_TRADE_ITEM], Is.EqualTo(0x3E0008));
            Assert.That(client[Opcode.CMSG_CLEAR_TRADE_ITEM], Is.EqualTo(0x3E0009));
            Assert.That(client[Opcode.CMSG_SET_TRADE_GOLD], Is.EqualTo(0x3E000A));
            Assert.That(client[Opcode.CMSG_CHAT_REPORT_IGNORED], Is.EqualTo(0x2F0003));
            Assert.That(client[Opcode.CMSG_GUILD_OFFICER_REMOVE_MEMBER], Is.EqualTo(0x310004));
            Assert.That(client[Opcode.CMSG_SET_ASSISTANT_LEADER], Is.EqualTo(0x44007D));
            Assert.That(client[Opcode.CMSG_OVERRIDE_SCREEN_FLASH], Is.EqualTo(0x3F00BF));
            Assert.That(client[Opcode.CMSG_REPORT_PVP_PLAYER_AFK], Is.EqualTo(0x3F0095));
            Assert.That(client[Opcode.CMSG_LOOT_MONEY], Is.EqualTo(0x3E00C6));
            Assert.That(client[Opcode.CMSG_SET_SHEATHED], Is.EqualTo(0x3F0015));
            Assert.That(client[Opcode.CMSG_ARENA_TEAM_ROSTER], Is.EqualTo(0x4400E9));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_WHISPER], Is.EqualTo(0x2F0008));
            Assert.That(client[Opcode.CMSG_USE_EQUIPMENT_SET], Is.EqualTo(0x410001));
            Assert.That(client[Opcode.CMSG_MOVE_KNOCK_BACK_ACK], Is.EqualTo(0x420030));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_PARTY], Is.EqualTo(0x2F0026));
            Assert.That(client[Opcode.CMSG_GUILD_ADD_RANK], Is.EqualTo(0x310005));
            Assert.That(client[Opcode.CMSG_AUTH_CONTINUED_SESSION], Is.EqualTo(0x450003));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_PASSWORD], Is.EqualTo(0x2F0013));
            Assert.That(client[Opcode.CMSG_GUILD_SET_MEMBER_NOTE], Is.EqualTo(0x310013));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x3E0088));
            Assert.That(client[Opcode.CMSG_SEND_TEXT_EMOTE], Is.EqualTo(0x3F0014));
            Assert.That(client[Opcode.CMSG_REQUEST_STORE_FRONT_INFO_UPDATE], Is.EqualTo(0x2D0023));
            Assert.That(client[Opcode.CMSG_VAS_GET_QUEUE_MINUTES], Is.EqualTo(0x440140));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_SET_OWNER], Is.EqualTo(0x2F0014));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_MODERATOR], Is.EqualTo(0x2F0017));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_UNMODERATOR], Is.EqualTo(0x2F0018));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_INVITE], Is.EqualTo(0x2F001B));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_KICK], Is.EqualTo(0x2F001C));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_BAN], Is.EqualTo(0x2F001D));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_UNBAN], Is.EqualTo(0x2F001E));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_SILENCE_ALL], Is.EqualTo(0x2F0020));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_UNSILENCE_ALL], Is.EqualTo(0x2F0021));
            Assert.That(client[Opcode.CMSG_CHAT_JOIN_CHANNEL], Is.EqualTo(0x2F0000));
            Assert.That(client[Opcode.CMSG_GUILD_SET_FOCUSED_ACHIEVEMENT], Is.EqualTo(0x310011));
            Assert.That(client[Opcode.CMSG_GUILD_GET_ACHIEVEMENT_MEMBERS], Is.EqualTo(0x310012));
            Assert.That(client[Opcode.CMSG_PET_CANCEL_AURA], Is.EqualTo(0x3F001A));
            Assert.That(client[Opcode.CMSG_PET_SPELL_AUTOCAST], Is.EqualTo(0x3F001B));
            Assert.That(client[Opcode.CMSG_REQUEST_PET_INFO], Is.EqualTo(0x3F001C));
            Assert.That(client[Opcode.CMSG_PET_STOP_ATTACK], Is.EqualTo(0x3F0018));
            Assert.That(client[Opcode.CMSG_PET_ABANDON], Is.EqualTo(0x3F0019));
            Assert.That(client[Opcode.CMSG_REQUEST_STABLED_PETS], Is.EqualTo(0x3F001D));
            Assert.That(client[Opcode.CMSG_SPELL_CLICK], Is.EqualTo(0x3F0021));
            Assert.That(client[Opcode.CMSG_ASSIGN_EQUIPMENT_SET_SPEC], Is.EqualTo(0x3E00BE));
            Assert.That(client[Opcode.CMSG_AZERITE_ESSENCE_ACTIVATE_ESSENCE], Is.EqualTo(0x3E0017));
            Assert.That(client[Opcode.CMSG_LOBBY_MATCHMAKER_ENTER_QUEUE], Is.EqualTo(0x44017C));
            Assert.That(client[Opcode.CMSG_MAIL_CREATE_TEXT_ITEM], Is.EqualTo(0x3F00C5));
            Assert.That(client[Opcode.CMSG_OFFER_PETITION], Is.EqualTo(0x3E01C9));
            Assert.That(client[Opcode.CMSG_QUERY_COUNTDOWN_TIMER], Is.EqualTo(0x3E0202));
            Assert.That(client[Opcode.CMSG_CONSUMABLE_TOKEN_CAN_VETERAN_BUY], Is.EqualTo(0x440122));
        }

        [Test]
        public void TestClassicEra554ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V5_5_4_70032),
                Is.EqualTo(ClientVersionBuild.V5_5_4_70032));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_4_70032, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(568));
            Assert.That(client[Opcode.CMSG_RIDE_VEHICLE_INTERACT], Is.EqualTo(0x3E00F9));
            Assert.That(client[Opcode.CMSG_CHALLENGE_MODE_REQUEST_LEADERBOARD], Is.EqualTo(0x3E0200));
            Assert.That(client[Opcode.CMSG_CHAR_CREATE_FINALIZE_REINCARNATION], Is.EqualTo(0x440199));
            Assert.That(client[Opcode.CMSG_CLUB_PRESENCE_SUBSCRIBE], Is.EqualTo(0x440131));
            Assert.That(client[Opcode.CMSG_NEUTRAL_PLAYER_SELECT_FACTION], Is.EqualTo(0x3E0085));
            Assert.That(client[Opcode.CMSG_DESTROY_ITEM], Is.EqualTo(0x3E0157));
            Assert.That(client[Opcode.CMSG_VAS_CHECK_TRANSFER_OK], Is.EqualTo(0x440141));
            Assert.That(client[Opcode.CMSG_VOICE_CHANNEL_STT_TOKEN_REQUEST], Is.EqualTo(0x440147));
            Assert.That(client[Opcode.CMSG_GUILD_SET_RANK_PERMISSIONS], Is.EqualTo(0x310008));
            Assert.That(client[Opcode.CMSG_PET_BATTLE_INPUT], Is.EqualTo(0x44006D));
            Assert.That(client[Opcode.CMSG_CLUB_FINDER_GET_APPLICANTS_LIST], Is.EqualTo(0x440152));
            Assert.That(client[Opcode.CMSG_MOVE_FORCE_RUN_SPEED_CHANGE_ACK], Is.EqualTo(0x420029));
            Assert.That(client[Opcode.CMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID], Is.EqualTo(0x45000D));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x450001));
            Assert.That(client[Opcode.CMSG_AUCTION_REPLICATE_ITEMS], Is.EqualTo(0x3F0064));
            Assert.That(client[Opcode.CMSG_AUCTION_PLACE_BID], Is.EqualTo(0x3F0065));
            Assert.That(client[Opcode.CMSG_REFORGE_ITEM], Is.EqualTo(0x3E0000));
            Assert.That(client[Opcode.CMSG_INITIATE_TRADE], Is.EqualTo(0x3E0001));
            Assert.That(client[Opcode.CMSG_BEGIN_TRADE], Is.EqualTo(0x3E0002));
            Assert.That(client[Opcode.CMSG_BUSY_TRADE], Is.EqualTo(0x3E0003));
            Assert.That(client[Opcode.CMSG_IGNORE_TRADE], Is.EqualTo(0x3E0004));
            Assert.That(client[Opcode.CMSG_ACCEPT_TRADE], Is.EqualTo(0x3E0005));
            Assert.That(client[Opcode.CMSG_UNACCEPT_TRADE], Is.EqualTo(0x3E0006));
            Assert.That(client[Opcode.CMSG_CANCEL_TRADE], Is.EqualTo(0x3E0007));
            Assert.That(client[Opcode.CMSG_SET_TRADE_ITEM], Is.EqualTo(0x3E0008));
            Assert.That(client[Opcode.CMSG_CLEAR_TRADE_ITEM], Is.EqualTo(0x3E0009));
            Assert.That(client[Opcode.CMSG_SET_TRADE_GOLD], Is.EqualTo(0x3E000A));
            Assert.That(client[Opcode.CMSG_CHAT_REPORT_IGNORED], Is.EqualTo(0x2F0003));
            Assert.That(client[Opcode.CMSG_GUILD_OFFICER_REMOVE_MEMBER], Is.EqualTo(0x310004));
            Assert.That(client[Opcode.CMSG_SET_ASSISTANT_LEADER], Is.EqualTo(0x44007D));
            Assert.That(client[Opcode.CMSG_OVERRIDE_SCREEN_FLASH], Is.EqualTo(0x3F00BF));
            Assert.That(client[Opcode.CMSG_REPORT_PVP_PLAYER_AFK], Is.EqualTo(0x3F0095));
            Assert.That(client[Opcode.CMSG_LOOT_MONEY], Is.EqualTo(0x3E00C6));
            Assert.That(client[Opcode.CMSG_SET_SHEATHED], Is.EqualTo(0x3F0015));
            Assert.That(client[Opcode.CMSG_ARENA_TEAM_ROSTER], Is.EqualTo(0x4400E9));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_WHISPER], Is.EqualTo(0x2F0008));
            Assert.That(client[Opcode.CMSG_USE_EQUIPMENT_SET], Is.EqualTo(0x410001));
            Assert.That(client[Opcode.CMSG_MOVE_KNOCK_BACK_ACK], Is.EqualTo(0x420030));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_PARTY], Is.EqualTo(0x2F0026));
            Assert.That(client[Opcode.CMSG_GUILD_ADD_RANK], Is.EqualTo(0x310005));
            Assert.That(client[Opcode.CMSG_AUTH_CONTINUED_SESSION], Is.EqualTo(0x450003));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_PASSWORD], Is.EqualTo(0x2F0013));
            Assert.That(client[Opcode.CMSG_GUILD_SET_MEMBER_NOTE], Is.EqualTo(0x310013));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x3E0088));
            Assert.That(client[Opcode.CMSG_SEND_TEXT_EMOTE], Is.EqualTo(0x3F0014));
            Assert.That(client[Opcode.CMSG_REQUEST_STORE_FRONT_INFO_UPDATE], Is.EqualTo(0x2D0023));
            Assert.That(client[Opcode.CMSG_VAS_GET_QUEUE_MINUTES], Is.EqualTo(0x440140));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_SET_OWNER], Is.EqualTo(0x2F0014));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_MODERATOR], Is.EqualTo(0x2F0017));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_UNMODERATOR], Is.EqualTo(0x2F0018));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_INVITE], Is.EqualTo(0x2F001B));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_KICK], Is.EqualTo(0x2F001C));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_BAN], Is.EqualTo(0x2F001D));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_UNBAN], Is.EqualTo(0x2F001E));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_SILENCE_ALL], Is.EqualTo(0x2F0020));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_UNSILENCE_ALL], Is.EqualTo(0x2F0021));
            Assert.That(client[Opcode.CMSG_CHAT_JOIN_CHANNEL], Is.EqualTo(0x2F0000));
            Assert.That(client[Opcode.CMSG_GUILD_SET_FOCUSED_ACHIEVEMENT], Is.EqualTo(0x310011));
            Assert.That(client[Opcode.CMSG_GUILD_GET_ACHIEVEMENT_MEMBERS], Is.EqualTo(0x310012));
            Assert.That(client[Opcode.CMSG_PET_CANCEL_AURA], Is.EqualTo(0x3F001A));
            Assert.That(client[Opcode.CMSG_PET_SPELL_AUTOCAST], Is.EqualTo(0x3F001B));
            Assert.That(client[Opcode.CMSG_REQUEST_PET_INFO], Is.EqualTo(0x3F001C));
            Assert.That(client[Opcode.CMSG_PET_STOP_ATTACK], Is.EqualTo(0x3F0018));
            Assert.That(client[Opcode.CMSG_PET_ABANDON], Is.EqualTo(0x3F0019));
            Assert.That(client[Opcode.CMSG_REQUEST_STABLED_PETS], Is.EqualTo(0x3F001D));
            Assert.That(client[Opcode.CMSG_SPELL_CLICK], Is.EqualTo(0x3F0021));
            Assert.That(client[Opcode.CMSG_ASSIGN_EQUIPMENT_SET_SPEC], Is.EqualTo(0x3E00BE));
            Assert.That(client[Opcode.CMSG_AZERITE_ESSENCE_ACTIVATE_ESSENCE], Is.EqualTo(0x3E0017));
            Assert.That(client[Opcode.CMSG_LOBBY_MATCHMAKER_ENTER_QUEUE], Is.EqualTo(0x44017C));
            Assert.That(client[Opcode.CMSG_MAIL_CREATE_TEXT_ITEM], Is.EqualTo(0x3F00C5));
            Assert.That(client[Opcode.CMSG_OFFER_PETITION], Is.EqualTo(0x3E01C9));
            Assert.That(client[Opcode.CMSG_QUERY_COUNTDOWN_TIMER], Is.EqualTo(0x3E0202));
            Assert.That(client[Opcode.CMSG_CONSUMABLE_TOKEN_CAN_VETERAN_BUY], Is.EqualTo(0x440122));
        }

        [Test]
        public void TestClassicEra1159ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_9_69722, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(871));
            Assert.That(server[Opcode.SMSG_CALENDAR_RAID_LOCKOUT_ADDED], Is.EqualTo(0x460146));
            Assert.That(server[Opcode.SMSG_CALENDAR_RAID_LOCKOUT_REMOVED], Is.EqualTo(0x460147));
            Assert.That(server[Opcode.SMSG_CALENDAR_RAID_LOCKOUT_UPDATED], Is.EqualTo(0x460148));
            Assert.That(server[Opcode.SMSG_CHAR_FACTION_CHANGE_RESULT], Is.EqualTo(0x460260));
            Assert.That(server[Opcode.SMSG_UNLOAD_CHILD_MAP], Is.EqualTo(0x46000E));
            Assert.That(server[Opcode.SMSG_QUEUE_SUMMARY_UPDATE], Is.EqualTo(0x4602C6));
            Assert.That(server[Opcode.SMSG_ALL_ACCOUNT_CRITERIA], Is.EqualTo(0x460005));
            Assert.That(server[Opcode.SMSG_SETUP_CURRENCY], Is.EqualTo(0x460007));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST], Is.EqualTo(0x4602EF));
            Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_PARTY_INFO], Is.EqualTo(0x46032B));
            Assert.That(server[Opcode.SMSG_MESSAGE_BOX], Is.EqualTo(0x46000A));
            Assert.That(server[Opcode.SMSG_WARDEN3_DATA], Is.EqualTo(0x46000B));
            Assert.That(server[Opcode.SMSG_PHASE_SHIFT_CHANGE], Is.EqualTo(0x46000C));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_RESPONSE_CHARACTER_APPLICATION_LIST], Is.EqualTo(0x4602EC));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_UPDATE_APPLICATIONS], Is.EqualTo(0x4602ED));
            Assert.That(server[Opcode.SMSG_RETURN_APPLICANT_LIST], Is.EqualTo(0x4602EB));
            Assert.That(server[Opcode.SMSG_ACCOUNT_CHARACTER_CURRENCY_LISTS], Is.EqualTo(0x460353));
            Assert.That(server[Opcode.SMSG_NEW_DATA_BUILD], Is.EqualTo(0x460349));
            Assert.That(server[Opcode.SMSG_SPECTATE_END], Is.EqualTo(0x460348));
            Assert.That(server[Opcode.SMSG_SPECTATE_PLAYER], Is.EqualTo(0x460343));
            Assert.That(server[Opcode.SMSG_WOW_LABS_PARTY_ERROR], Is.EqualTo(0x46033E));
            Assert.That(server[Opcode.SMSG_ACCOUNT_EXPORT_RESPONSE], Is.EqualTo(0x460342));
            Assert.That(server[Opcode.SMSG_AUTH_RESPONSE], Is.EqualTo(0x460001));
            Assert.That(server[Opcode.SMSG_AUTH_FAILED], Is.EqualTo(0x460000));
            Assert.That(server[Opcode.SMSG_RESTART_GLOBAL_COOLDOWN], Is.EqualTo(0x660052));
            Assert.That(server[Opcode.SMSG_DAMAGE_CALC_LOG], Is.EqualTo(0x660053));
            Assert.That(server[Opcode.SMSG_PREPOPULATE_NAME_CACHE], Is.EqualTo(0x4602E7));
            Assert.That(server[Opcode.SMSG_CONFIRM_PARTY_INVITE], Is.EqualTo(0x4602C8));
            Assert.That(server[Opcode.SMSG_BATTLE_PAY_GET_DISTRIBUTION_LIST_RESPONSE], Is.EqualTo(0x460226));
            Assert.That(server[Opcode.SMSG_LOOT_RESPONSE], Is.EqualTo(0x4600BF));
            Assert.That(server[Opcode.SMSG_INSPECT_PVP], Is.EqualTo(0x4601D0));
            Assert.That(server[Opcode.SMSG_GM_PLAYER_INFO], Is.EqualTo(0x63000E));
            Assert.That(server[Opcode.SMSG_LATENCY_REPORT_PING], Is.EqualTo(0x460321));
            Assert.That(server[Opcode.SMSG_CALENDAR_INVITE_ALERT], Is.EqualTo(0x46013F));
            Assert.That(server[Opcode.SMSG_CANCEL_SCENE], Is.EqualTo(0x4600E2));
            Assert.That(server[Opcode.SMSG_GUILD_CHANGE_NAME_RESULT], Is.EqualTo(0x520025));
            Assert.That(server[Opcode.SMSG_UPDATE_CLASSIC_TALENT_DATA], Is.EqualTo(0x46007B));
            Assert.That(server[Opcode.SMSG_PLAY_ORPHAN_SPELL_VISUAL], Is.EqualTo(0x660038));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x46014E));
            Assert.That(server[Opcode.SMSG_CALENDAR_INVITE_NOTES], Is.EqualTo(0x460144));
            Assert.That(server[Opcode.SMSG_WORLD_SERVER_INFO], Is.EqualTo(0x460046));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_REQUEST_ITEMS], Is.EqualTo(0x640013));
            Assert.That(server[Opcode.SMSG_GOSSIP_OPTION_NPC_INTERACTION], Is.EqualTo(0x640028));
            Assert.That(server[Opcode.SMSG_QUEST_COMPLETION_NPC_RESPONSE], Is.EqualTo(0x640001));
            Assert.That(server[Opcode.SMSG_QUEST_ITEM_USABILITY_RESPONSE], Is.EqualTo(0x640002));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_QUEST_COMPLETE], Is.EqualTo(0x640003));
            Assert.That(server[Opcode.SMSG_IS_QUEST_COMPLETE_RESPONSE], Is.EqualTo(0x640004));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_INVALID_QUEST], Is.EqualTo(0x640005));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_COMPLETE], Is.EqualTo(0x640009));
            Assert.That(server[Opcode.SMSG_GOSSIP_MESSAGE], Is.EqualTo(0x640018));
            Assert.That(server[Opcode.SMSG_GOSSIP_QUEST_UPDATE], Is.EqualTo(0x640019));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_QUEST_LIST_MESSAGE], Is.EqualTo(0x64001A));
            Assert.That(server[Opcode.SMSG_QUEST_POI_QUERY_RESPONSE], Is.EqualTo(0x64001D));
            Assert.That(server[Opcode.SMSG_QUEST_POI_UPDATE_RESPONSE], Is.EqualTo(0x64001F));
            Assert.That(server[Opcode.SMSG_UI_MAP_QUEST_LINES_RESPONSE], Is.EqualTo(0x640023));
            Assert.That(server[Opcode.SMSG_COVENANT_CALLINGS_AVAILABILITY_RESPONSE], Is.EqualTo(0x640024));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_ADD_CREDIT], Is.EqualTo(0x64000C));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_ADD_CREDIT_SIMPLE], Is.EqualTo(0x64000D));
            Assert.That(server[Opcode.SMSG_QUEST_CONFIRM_ACCEPT], Is.EqualTo(0x64000F));
            Assert.That(server[Opcode.SMSG_QUEST_PUSH_RESULT], Is.EqualTo(0x640010));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_STATUS_MULTIPLE], Is.EqualTo(0x640011));
            Assert.That(server[Opcode.SMSG_GOSSIP_COMPLETE], Is.EqualTo(0x640017));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_STATUS], Is.EqualTo(0x64001B));
            Assert.That(server[Opcode.SMSG_CHAT_PLAYER_AMBIGUOUS], Is.EqualTo(0x4B0004));
            Assert.That(server[Opcode.SMSG_CHAT_RESTRICTED], Is.EqualTo(0x4B0007));
            Assert.That(server[Opcode.SMSG_DEFENSE_MESSAGE], Is.EqualTo(0x4B000C));
            Assert.That(server[Opcode.SMSG_CHAT_PLAYER_NOTFOUND], Is.EqualTo(0x4B000D));
            Assert.That(server[Opcode.SMSG_USERLIST_ADD], Is.EqualTo(0x4B000F));
            Assert.That(server[Opcode.SMSG_USERLIST_REMOVE], Is.EqualTo(0x4B0010));
            Assert.That(server[Opcode.SMSG_USERLIST_UPDATE], Is.EqualTo(0x4B0011));
            Assert.That(server[Opcode.SMSG_BROADCAST_ACHIEVEMENT], Is.EqualTo(0x4B0012));
            Assert.That(server[Opcode.SMSG_CHANNEL_NOTIFY_LEFT], Is.EqualTo(0x4B001A));
            Assert.That(server[Opcode.SMSG_CHANNEL_LIST], Is.EqualTo(0x4B001B));
            Assert.That(server[Opcode.SMSG_CHAT_SERVER_MESSAGE], Is.EqualTo(0x4B001C));
            Assert.That(server[Opcode.SMSG_CHAT_CAN_LOCAL_WHISPER_TARGET_RESPONSE], Is.EqualTo(0x4B0022));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_LIST], Is.EqualTo(0x4C0005));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x4C0006));
            Assert.That(server[Opcode.SMSG_RATED_PVP_INFO], Is.EqualTo(0x4C000F));
            Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x4C0011));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_NEED_CONFIRMATION], Is.EqualTo(0x4C0000));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_ACTIVE], Is.EqualTo(0x4C0001));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_QUEUED], Is.EqualTo(0x4C0002));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_FAILED], Is.EqualTo(0x4C0004));
            Assert.That(server[Opcode.SMSG_REQUEST_PVP_REWARDS_RESPONSE], Is.EqualTo(0x4C0017));
            Assert.That(server[Opcode.SMSG_REQUEST_SCHEDULED_PVP_INFO_RESPONSE], Is.EqualTo(0x4C0019));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_NONE], Is.EqualTo(0x4C0003));
            Assert.That(server[Opcode.SMSG_CAPTURE_POINT_REMOVED], Is.EqualTo(0x4C0008));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_JOINED], Is.EqualTo(0x4C0009));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_LEFT], Is.EqualTo(0x4C000A));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x4C0010));
            Assert.That(server[Opcode.SMSG_PVP_LOG_DATA], Is.EqualTo(0x4C0012));
            Assert.That(server[Opcode.SMSG_PVP_OPTIONS_ENABLED], Is.EqualTo(0x4C0016));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x4C002C));
            Assert.That(server[Opcode.SMSG_MAP_OBJECTIVES_INIT], Is.EqualTo(0x4C002E));
            Assert.That(server[Opcode.SMSG_BREAK_TARGET], Is.EqualTo(0x4C001A));
            Assert.That(server[Opcode.SMSG_COMBAT_EVENT_FAILED], Is.EqualTo(0x4C001D));
            Assert.That(server[Opcode.SMSG_DUEL_REQUESTED], Is.EqualTo(0x4C001E));
            Assert.That(server[Opcode.SMSG_DUEL_COMPLETE], Is.EqualTo(0x4C0023));
            Assert.That(server[Opcode.SMSG_DUEL_WINNER], Is.EqualTo(0x4C0024));
            Assert.That(server[Opcode.SMSG_CAN_DUEL_RESULT], Is.EqualTo(0x4C0025));
            Assert.That(server[Opcode.SMSG_CLEAR_TARGET], Is.EqualTo(0x4C0026));
            Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x4C0028));
            Assert.That(server[Opcode.SMSG_ATTACK_SWING_ERROR], Is.EqualTo(0x4C002A));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID_RESPONSE], Is.EqualTo(0x63000B));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAMES_RESPONSE], Is.EqualTo(0x630027));
            Assert.That(server[Opcode.SMSG_QUERY_GUILD_INFO_RESPONSE], Is.EqualTo(0x52002D));
            Assert.That(server[Opcode.SMSG_QUERY_REALM_GUILD_MASTER_INFO_RESPONSE], Is.EqualTo(0x52002E));
            Assert.That(server[Opcode.SMSG_QUERY_GUILD_FOLLOW_INFO_RESPONSE], Is.EqualTo(0x52002F));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_DELETED], Is.EqualTo(0x52000D));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_EARNED], Is.EqualTo(0x52000C));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_MEMBERS], Is.EqualTo(0x52000F));
            Assert.That(server[Opcode.SMSG_GUILD_SEND_RANK_CHANGE], Is.EqualTo(0x520001));
            Assert.That(server[Opcode.SMSG_GUILD_COMMAND_RESULT], Is.EqualTo(0x520002));
            Assert.That(server[Opcode.SMSG_GUILD_MEMBER_UPDATE_NOTE], Is.EqualTo(0x520011));
            Assert.That(server[Opcode.SMSG_GUILD_NAME_CHANGED], Is.EqualTo(0x520023));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_REMAINING_WITHDRAW_MONEY], Is.EqualTo(0x520028));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_TEXT_QUERY_RESULT], Is.EqualTo(0x52002B));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_MOTD], Is.EqualTo(0x520036));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_BANK_MONEY_CHANGED], Is.EqualTo(0x52003F));
            Assert.That(server[Opcode.SMSG_PLAYER_SAVE_GUILD_EMBLEM], Is.EqualTo(0x520041));
            Assert.That(server[Opcode.SMSG_GUILD_CRITERIA_DELETED], Is.EqualTo(0x52000E));
            Assert.That(server[Opcode.SMSG_GUILD_PARTY_STATE], Is.EqualTo(0x520013));
            Assert.That(server[Opcode.SMSG_GUILD_CHALLENGE_UPDATE], Is.EqualTo(0x52001A));
            Assert.That(server[Opcode.SMSG_GUILD_FLAGGED_FOR_RENAME], Is.EqualTo(0x520024));
            Assert.That(server[Opcode.SMSG_GUILD_PERMISSIONS_QUERY_RESULTS], Is.EqualTo(0x520029));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PLAYER_JOINED], Is.EqualTo(0x520032));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PRESENCE_CHANGE], Is.EqualTo(0x520037));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_STATUS_CHANGE], Is.EqualTo(0x520038));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_RANK_CHANGED], Is.EqualTo(0x52003A));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_TEXT_CHANGED], Is.EqualTo(0x52003E));
            Assert.That(server[Opcode.SMSG_GUILD_INVITE], Is.EqualTo(0x520012));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PLAYER_LEFT], Is.EqualTo(0x520033));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_NEW_LEADER], Is.EqualTo(0x520034));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_MODIFIED], Is.EqualTo(0x52003D));
            Assert.That(server[Opcode.SMSG_PETITION_RENAME_GUILD_RESPONSE], Is.EqualTo(0x520042));
            Assert.That(server[Opcode.SMSG_GUILD_RANKS], Is.EqualTo(0x520010));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_QUERY_RESULTS], Is.EqualTo(0x520026));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_LOG_QUERY_RESULTS], Is.EqualTo(0x520027));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_LOG_QUERY_RESULTS], Is.EqualTo(0x52002A));
            Assert.That(server[Opcode.SMSG_GUILD_MEMBER_DAILY_RESET], Is.EqualTo(0x52002C));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_DISBANDED], Is.EqualTo(0x520035));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_RANKS_UPDATED], Is.EqualTo(0x520039));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_ADDED], Is.EqualTo(0x52003B));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_BANK_CONTENTS_CHANGED], Is.EqualTo(0x520040));
            Assert.That(server[Opcode.SMSG_GUILD_REWARD_LIST], Is.EqualTo(0x520008));
            Assert.That(server[Opcode.SMSG_GUILD_NEWS], Is.EqualTo(0x520009));
            Assert.That(server[Opcode.SMSG_GUILD_CRITERIA_UPDATE], Is.EqualTo(0x52000B));
            Assert.That(server[Opcode.SMSG_QUERY_PAGE_TEXT_RESPONSE], Is.EqualTo(0x4A0009));
            Assert.That(server[Opcode.SMSG_QUERY_BATTLE_PET_NAME_RESPONSE], Is.EqualTo(0x4A000C));
            Assert.That(server[Opcode.SMSG_QUERY_PET_NAME_RESPONSE], Is.EqualTo(0x4A000B));
            Assert.That(server[Opcode.SMSG_QUERY_ITEM_TEXT_RESPONSE], Is.EqualTo(0x4A0010));
            Assert.That(server[Opcode.SMSG_QUERY_PETITION_RESPONSE], Is.EqualTo(0x4A000D));
            Assert.That(server[Opcode.SMSG_QUERY_ARENA_TEAM_RESPONSE], Is.EqualTo(0x4A0012));
            Assert.That(server[Opcode.SMSG_ALL_GUILD_ACHIEVEMENTS], Is.EqualTo(0x520000));
            Assert.That(server[Opcode.SMSG_GUILD_ROSTER], Is.EqualTo(0x520003));
            Assert.That(server[Opcode.SMSG_QUERY_CREATURE_RESPONSE], Is.EqualTo(0x4A0006));
            Assert.That(server[Opcode.SMSG_QUERY_QUEST_INFO_RESPONSE], Is.EqualTo(0x640016));
            Assert.That(server[Opcode.SMSG_GOSSIP_MESSAGE], Is.EqualTo(0x640018));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x660005));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x660006));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x660007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x66000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x660012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x66001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x660022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x660023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x660024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x660029));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x660030));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x660044));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x660046));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x660048));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x660049));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x660050));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x660051));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x660019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x66001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x66001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x66001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x660025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x660026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x66003D));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x66003E));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x66003F));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x660040));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x660041));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x660045));
            Assert.That(server[Opcode.SMSG_SPELL_PERIODIC_AURA_LOG], Is.EqualTo(0x660008));
            Assert.That(server[Opcode.SMSG_SPELL_ENERGIZE_LOG], Is.EqualTo(0x660009));
            Assert.That(server[Opcode.SMSG_SPELL_HEAL_LOG], Is.EqualTo(0x66000A));
            Assert.That(server[Opcode.SMSG_SPELL_ABSORB_LOG], Is.EqualTo(0x66000C));
            Assert.That(server[Opcode.SMSG_ENVIRONMENTAL_DAMAGE_LOG], Is.EqualTo(0x66000E));
            Assert.That(server[Opcode.SMSG_CLEAR_COOLDOWNS], Is.EqualTo(0x660015));
            Assert.That(server[Opcode.SMSG_CLEAR_ALL_SPELL_CHARGES], Is.EqualTo(0x660016));
            Assert.That(server[Opcode.SMSG_CLEAR_SPELL_CHARGES], Is.EqualTo(0x660017));
            Assert.That(server[Opcode.SMSG_SET_SPELL_CHARGES], Is.EqualTo(0x660018));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_CHARGES], Is.EqualTo(0x66001C));
            Assert.That(server[Opcode.SMSG_SPELL_OR_DAMAGE_IMMUNE], Is.EqualTo(0x66001E));
            Assert.That(server[Opcode.SMSG_SPELL_DAMAGE_SHIELD], Is.EqualTo(0x660020));
            Assert.That(server[Opcode.SMSG_LOOT_REMOVED], Is.EqualTo(0x4600C0));
            Assert.That(server[Opcode.SMSG_WHO_IS], Is.EqualTo(0x460152));
            Assert.That(server[Opcode.SMSG_TRAINER_LIST], Is.EqualTo(0x46018D));
            Assert.That(server[Opcode.SMSG_NOTIFY_DEST_LOC_SPELL_CAST], Is.EqualTo(0x660034));
            Assert.That(server[Opcode.SMSG_CRITERIA_UPDATE], Is.EqualTo(0x46018F));
            Assert.That(server[Opcode.SMSG_CHARACTER_RENAME_RESULT], Is.EqualTo(0x460215));
            Assert.That(server[Opcode.SMSG_ALL_ACHIEVEMENT_DATA], Is.EqualTo(0x460004));
            Assert.That(server[Opcode.SMSG_CONTACT_LIST], Is.EqualTo(0x460240));
            Assert.That(server[Opcode.SMSG_CHANNEL_NOTIFY], Is.EqualTo(0x4B0017));
            Assert.That(server[Opcode.SMSG_CALENDAR_MODERATOR_STATUS], Is.EqualTo(0x46013E));
            Assert.That(server[Opcode.SMSG_RESUME_CAST], Is.EqualTo(0x66002C));
            Assert.That(server[Opcode.SMSG_LOOT_ROLL], Is.EqualTo(0x4600C9));
            Assert.That(server[Opcode.SMSG_UPDATE_TALENT_DATA], Is.EqualTo(0x46007A));
            Assert.That(server[Opcode.SMSG_ENCOUNTER_END], Is.EqualTo(0x460231));
            Assert.That(server[Opcode.SMSG_CHALLENGE_MODE_REQUEST_LEADERBOARD_RESULT], Is.EqualTo(0x4600BA));
            Assert.That(server[Opcode.SMSG_VAS_GET_SERVICE_STATUS_RESPONSE], Is.EqualTo(0x4602CC));
            Assert.That(server[Opcode.SMSG_VAS_GET_QUEUE_MINUTES_RESPONSE], Is.EqualTo(0x4602CD));
            Assert.That(server[Opcode.SMSG_WOW_LABS_NOTIFY_PLAYERS_MATCH_END], Is.EqualTo(0x460332));
            Assert.That(server[Opcode.SMSG_WOW_LABS_SET_PREDICTION_CIRCLE], Is.EqualTo(0x460338));
            Assert.That(server[Opcode.SMSG_FEATURE_SYSTEM_STATUS], Is.EqualTo(0x460063));
            Assert.That(server[Opcode.SMSG_AUCTION_DISABLE_NEW_POSTINGS], Is.EqualTo(0x46033D));
            Assert.That(server[Opcode.SMSG_WOW_LABS_NOTIFY_PLAYERS_MATCH_STATE_CHANGED], Is.EqualTo(0x460333));
            Assert.That(server[Opcode.SMSG_WOW_LABS_SET_WOW_LABS_AREA_ID_RESPONSE], Is.EqualTo(0x460334));
            Assert.That(server[Opcode.SMSG_QUERY_SELECTED_WOW_LABS_AREA_RESPONSE], Is.EqualTo(0x460335));
            Assert.That(server[Opcode.SMSG_QUERY_WOW_LABS_AREA_INFO_RESPONSE], Is.EqualTo(0x460336));
            Assert.That(server[Opcode.SMSG_ENCOUNTER_START], Is.EqualTo(0x460230));
            Assert.That(server[Opcode.SMSG_MOVE_TELEPORT], Is.EqualTo(0x5E0034));
            Assert.That(server[Opcode.SMSG_LFG_ROLE_CHECK_UPDATE], Is.EqualTo(0x5A0005));
            Assert.That(server[Opcode.SMSG_PARTY_MEMBER_PARTIAL_STATE], Is.EqualTo(0x460206));
            Assert.That(server[Opcode.SMSG_SET_DUNGEON_DIFFICULTY], Is.EqualTo(0x460151));
            Assert.That(server[Opcode.SMSG_HARDCORE_DEATH_ALERT], Is.EqualTo(0x460352));
            Assert.That(server[Opcode.SMSG_BATTLE_PAY_DELIVERY_ENDED], Is.EqualTo(0x46022A));
            Assert.That(server[Opcode.SMSG_COMMENTATOR_MAP_INFO], Is.EqualTo(0x4601B5));
        }

        [Test]
        public void TestClassicEra1159_256_554_SharedServerMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_9_69722,
                ClientVersionBuild.V2_5_6_68502,
                ClientVersionBuild.V5_5_4_70032
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_ARCHAEOLOGY_SURVERY_CAST], Is.EqualTo(0x46001D));
                Assert.That(server[Opcode.SMSG_ACCOUNT_TOY_UPDATE], Is.EqualTo(0x460049));
                Assert.That(server[Opcode.SMSG_AURA_UPDATE], Is.EqualTo(0x660011));
                Assert.That(server[Opcode.SMSG_BAG_CLEANUP_FINISHED], Is.EqualTo(0x670007));
                Assert.That(server[Opcode.SMSG_AE_LOOT_TARGETS], Is.EqualTo(0x4600C3));
                Assert.That(server[Opcode.SMSG_BLACK_MARKET_BID_ON_ITEM_RESULT], Is.EqualTo(0x4600D3));
                Assert.That(server[Opcode.SMSG_SET_PET_SPECIALIZATION], Is.EqualTo(0x4600D0));
                Assert.That(server[Opcode.SMSG_CONSOLE_WRITE], Is.EqualTo(0x4600E0));
                Assert.That(server[Opcode.SMSG_BATTLEFIELD_PORT_DENIED], Is.EqualTo(0x4C000B));
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_INIT], Is.EqualTo(0x4C002D));
                Assert.That(server[Opcode.SMSG_DAILY_QUESTS_RESET], Is.EqualTo(0x640000));
                Assert.That(server[Opcode.SMSG_SHOW_QUEST_COMPLETION_TEXT], Is.EqualTo(0x640015));
                Assert.That(server[Opcode.SMSG_ABORT_NEW_WORLD], Is.EqualTo(0x460031));
                Assert.That(server[Opcode.SMSG_ADD_RUNE_POWER], Is.EqualTo(0x460166));
                Assert.That(server[Opcode.SMSG_CHARACTER_LOGIN_FAILED], Is.EqualTo(0x4601B3));
                Assert.That(server[Opcode.SMSG_CAUTIONARY_CHANNEL_MESSAGE], Is.EqualTo(0x4B0009));
                Assert.That(server[Opcode.SMSG_CALENDAR_SEND_NUM_PENDING], Is.EqualTo(0x460149));
                Assert.That(server[Opcode.SMSG_CALENDAR_CLEAR_PENDING_ACTION], Is.EqualTo(0x46014A));
                Assert.That(server[Opcode.SMSG_WHO], Is.EqualTo(0x4B0002));
                Assert.That(server[Opcode.SMSG_CHAT_AUTO_RESPONDED], Is.EqualTo(0x4B000E));
                Assert.That(server[Opcode.SMSG_SPELL_MISS_LOG], Is.EqualTo(0x660032));
            }
        }

        [Test]
        public void TestClassicEra255ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V2_5_5_68101, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(176));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_REQUEST_ITEMS], Is.EqualTo(0x610013));
            Assert.That(server[Opcode.SMSG_GOSSIP_OPTION_NPC_INTERACTION], Is.EqualTo(0x610028));
            Assert.That(server[Opcode.SMSG_QUEST_COMPLETION_NPC_RESPONSE], Is.EqualTo(0x610001));
            Assert.That(server[Opcode.SMSG_QUEST_ITEM_USABILITY_RESPONSE], Is.EqualTo(0x610002));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_QUEST_COMPLETE], Is.EqualTo(0x610003));
            Assert.That(server[Opcode.SMSG_IS_QUEST_COMPLETE_RESPONSE], Is.EqualTo(0x610004));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_INVALID_QUEST], Is.EqualTo(0x610005));
            Assert.That(server[Opcode.SMSG_GOSSIP_MESSAGE], Is.EqualTo(0x610018));
            Assert.That(server[Opcode.SMSG_GOSSIP_QUEST_UPDATE], Is.EqualTo(0x610019));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_QUEST_LIST_MESSAGE], Is.EqualTo(0x61001A));
            Assert.That(server[Opcode.SMSG_QUEST_POI_QUERY_RESPONSE], Is.EqualTo(0x61001D));
            Assert.That(server[Opcode.SMSG_QUEST_POI_UPDATE_RESPONSE], Is.EqualTo(0x61001F));
            Assert.That(server[Opcode.SMSG_UI_MAP_QUEST_LINES_RESPONSE], Is.EqualTo(0x610023));
            Assert.That(server[Opcode.SMSG_COVENANT_CALLINGS_AVAILABILITY_RESPONSE], Is.EqualTo(0x610024));
            Assert.That(server[Opcode.SMSG_GOSSIP_REFRESH_OPTIONS], Is.EqualTo(0x610027));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_ADD_CREDIT], Is.EqualTo(0x61000C));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_ADD_CREDIT_SIMPLE], Is.EqualTo(0x61000D));
            Assert.That(server[Opcode.SMSG_QUEST_CONFIRM_ACCEPT], Is.EqualTo(0x61000F));
            Assert.That(server[Opcode.SMSG_QUEST_PUSH_RESULT], Is.EqualTo(0x610010));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_STATUS_MULTIPLE], Is.EqualTo(0x610011));
            Assert.That(server[Opcode.SMSG_GOSSIP_COMPLETE], Is.EqualTo(0x610017));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_STATUS], Is.EqualTo(0x61001B));
            Assert.That(server[Opcode.SMSG_CHAT_PLAYER_AMBIGUOUS], Is.EqualTo(0x490004));
            Assert.That(server[Opcode.SMSG_CHAT_RESTRICTED], Is.EqualTo(0x490007));
            Assert.That(server[Opcode.SMSG_DEFENSE_MESSAGE], Is.EqualTo(0x49000C));
            Assert.That(server[Opcode.SMSG_CHAT_PLAYER_NOTFOUND], Is.EqualTo(0x49000D));
            Assert.That(server[Opcode.SMSG_USERLIST_ADD], Is.EqualTo(0x49000F));
            Assert.That(server[Opcode.SMSG_USERLIST_REMOVE], Is.EqualTo(0x490010));
            Assert.That(server[Opcode.SMSG_USERLIST_UPDATE], Is.EqualTo(0x490011));
            Assert.That(server[Opcode.SMSG_BROADCAST_ACHIEVEMENT], Is.EqualTo(0x490012));
            Assert.That(server[Opcode.SMSG_CHANNEL_NOTIFY_LEFT], Is.EqualTo(0x49001A));
            Assert.That(server[Opcode.SMSG_CHANNEL_LIST], Is.EqualTo(0x49001B));
            Assert.That(server[Opcode.SMSG_CHAT_SERVER_MESSAGE], Is.EqualTo(0x49001C));
            Assert.That(server[Opcode.SMSG_CHAT_CAN_LOCAL_WHISPER_TARGET_RESPONSE], Is.EqualTo(0x490022));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_LIST], Is.EqualTo(0x4A0005));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x4A0006));
            Assert.That(server[Opcode.SMSG_RATED_PVP_INFO], Is.EqualTo(0x4A000F));
            Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x4A0011));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_NEED_CONFIRMATION], Is.EqualTo(0x4A0000));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_ACTIVE], Is.EqualTo(0x4A0001));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_QUEUED], Is.EqualTo(0x4A0002));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_FAILED], Is.EqualTo(0x4A0004));
            Assert.That(server[Opcode.SMSG_REQUEST_PVP_REWARDS_RESPONSE], Is.EqualTo(0x4A0017));
            Assert.That(server[Opcode.SMSG_REQUEST_SCHEDULED_PVP_INFO_RESPONSE], Is.EqualTo(0x4A0019));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_NONE], Is.EqualTo(0x4A0003));
            Assert.That(server[Opcode.SMSG_CAPTURE_POINT_REMOVED], Is.EqualTo(0x4A0008));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_JOINED], Is.EqualTo(0x4A0009));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_LEFT], Is.EqualTo(0x4A000A));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x4A0010));
            Assert.That(server[Opcode.SMSG_PVP_LOG_DATA], Is.EqualTo(0x4A0012));
            Assert.That(server[Opcode.SMSG_PVP_OPTIONS_ENABLED], Is.EqualTo(0x4A0016));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x4A002C));
            Assert.That(server[Opcode.SMSG_MAP_OBJECTIVES_INIT], Is.EqualTo(0x4A002E));
            Assert.That(server[Opcode.SMSG_BREAK_TARGET], Is.EqualTo(0x4A001A));
            Assert.That(server[Opcode.SMSG_COMBAT_EVENT_FAILED], Is.EqualTo(0x4A001D));
            Assert.That(server[Opcode.SMSG_DUEL_REQUESTED], Is.EqualTo(0x4A001E));
            Assert.That(server[Opcode.SMSG_DUEL_COMPLETE], Is.EqualTo(0x4A0023));
            Assert.That(server[Opcode.SMSG_DUEL_WINNER], Is.EqualTo(0x4A0024));
            Assert.That(server[Opcode.SMSG_CAN_DUEL_RESULT], Is.EqualTo(0x4A0025));
            Assert.That(server[Opcode.SMSG_CLEAR_TARGET], Is.EqualTo(0x4A0026));
            Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x4A0028));
            Assert.That(server[Opcode.SMSG_ATTACK_SWING_ERROR], Is.EqualTo(0x4A002A));
            Assert.That(server[Opcode.SMSG_QUERY_GUILD_INFO_RESPONSE], Is.EqualTo(0x50002D));
            Assert.That(server[Opcode.SMSG_QUERY_REALM_GUILD_MASTER_INFO_RESPONSE], Is.EqualTo(0x50002E));
            Assert.That(server[Opcode.SMSG_QUERY_GUILD_FOLLOW_INFO_RESPONSE], Is.EqualTo(0x50002F));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_DELETED], Is.EqualTo(0x50000D));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_EARNED], Is.EqualTo(0x50000C));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_MEMBERS], Is.EqualTo(0x50000F));
            Assert.That(server[Opcode.SMSG_GUILD_SEND_RANK_CHANGE], Is.EqualTo(0x500001));
            Assert.That(server[Opcode.SMSG_GUILD_COMMAND_RESULT], Is.EqualTo(0x500002));
            Assert.That(server[Opcode.SMSG_GUILD_MEMBER_UPDATE_NOTE], Is.EqualTo(0x500011));
            Assert.That(server[Opcode.SMSG_GUILD_NAME_CHANGED], Is.EqualTo(0x500023));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_REMAINING_WITHDRAW_MONEY], Is.EqualTo(0x500028));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_TEXT_QUERY_RESULT], Is.EqualTo(0x50002B));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_MOTD], Is.EqualTo(0x500036));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_BANK_MONEY_CHANGED], Is.EqualTo(0x50003F));
            Assert.That(server[Opcode.SMSG_PLAYER_SAVE_GUILD_EMBLEM], Is.EqualTo(0x500041));
            Assert.That(server[Opcode.SMSG_GUILD_CRITERIA_DELETED], Is.EqualTo(0x50000E));
            Assert.That(server[Opcode.SMSG_GUILD_PARTY_STATE], Is.EqualTo(0x500013));
            Assert.That(server[Opcode.SMSG_GUILD_CHALLENGE_UPDATE], Is.EqualTo(0x50001A));
            Assert.That(server[Opcode.SMSG_GUILD_FLAGGED_FOR_RENAME], Is.EqualTo(0x500024));
            Assert.That(server[Opcode.SMSG_GUILD_PERMISSIONS_QUERY_RESULTS], Is.EqualTo(0x500029));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PLAYER_JOINED], Is.EqualTo(0x500032));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PRESENCE_CHANGE], Is.EqualTo(0x500037));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_STATUS_CHANGE], Is.EqualTo(0x500038));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_RANK_CHANGED], Is.EqualTo(0x50003A));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_TEXT_CHANGED], Is.EqualTo(0x50003E));
            Assert.That(server[Opcode.SMSG_GUILD_INVITE], Is.EqualTo(0x500012));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PLAYER_LEFT], Is.EqualTo(0x500033));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_NEW_LEADER], Is.EqualTo(0x500034));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_MODIFIED], Is.EqualTo(0x50003D));
            Assert.That(server[Opcode.SMSG_PETITION_RENAME_GUILD_RESPONSE], Is.EqualTo(0x500042));
            Assert.That(server[Opcode.SMSG_GUILD_RANKS], Is.EqualTo(0x500010));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_QUERY_RESULTS], Is.EqualTo(0x500026));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_LOG_QUERY_RESULTS], Is.EqualTo(0x500027));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_LOG_QUERY_RESULTS], Is.EqualTo(0x50002A));
            Assert.That(server[Opcode.SMSG_GUILD_MEMBER_DAILY_RESET], Is.EqualTo(0x50002C));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_DISBANDED], Is.EqualTo(0x500035));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_RANKS_UPDATED], Is.EqualTo(0x500039));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_ADDED], Is.EqualTo(0x50003B));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_BANK_CONTENTS_CHANGED], Is.EqualTo(0x500040));
            Assert.That(server[Opcode.SMSG_GUILD_REWARD_LIST], Is.EqualTo(0x500008));
            Assert.That(server[Opcode.SMSG_GUILD_NEWS], Is.EqualTo(0x500009));
            Assert.That(server[Opcode.SMSG_GUILD_CRITERIA_UPDATE], Is.EqualTo(0x50000B));
            Assert.That(server[Opcode.SMSG_QUERY_CREATURE_RESPONSE], Is.EqualTo(0x480006));
            Assert.That(server[Opcode.SMSG_QUERY_GAME_OBJECT_RESPONSE], Is.EqualTo(0x480007));
            Assert.That(server[Opcode.SMSG_QUERY_NPC_TEXT_RESPONSE], Is.EqualTo(0x480008));
            Assert.That(server[Opcode.SMSG_QUERY_QUEST_INFO_RESPONSE], Is.EqualTo(0x610016));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID_RESPONSE], Is.EqualTo(0x60000B));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAMES_RESPONSE], Is.EqualTo(0x600027));
            Assert.That(server[Opcode.SMSG_QUERY_PAGE_TEXT_RESPONSE], Is.EqualTo(0x480009));
            Assert.That(server[Opcode.SMSG_QUERY_BATTLE_PET_NAME_RESPONSE], Is.EqualTo(0x48000C));
            Assert.That(server[Opcode.SMSG_QUERY_PET_NAME_RESPONSE], Is.EqualTo(0x48000B));
            Assert.That(server[Opcode.SMSG_QUERY_ITEM_TEXT_RESPONSE], Is.EqualTo(0x480010));
            Assert.That(server[Opcode.SMSG_QUERY_PETITION_RESPONSE], Is.EqualTo(0x48000D));
            Assert.That(server[Opcode.SMSG_QUERY_ARENA_TEAM_RESPONSE], Is.EqualTo(0x480012));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x630005));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x630006));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x630007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x63000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x630012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x63001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x630022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x630023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x630024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x630027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x63002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x630042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x630044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x630046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x630047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x63004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x63004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x630019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x63001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x63001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x63001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x630025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x630026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x63003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x63003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x63003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x63003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x63003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x630043));
            Assert.That(server[Opcode.SMSG_SPELL_PERIODIC_AURA_LOG], Is.EqualTo(0x630008));
            Assert.That(server[Opcode.SMSG_SPELL_ENERGIZE_LOG], Is.EqualTo(0x630009));
            Assert.That(server[Opcode.SMSG_SPELL_HEAL_LOG], Is.EqualTo(0x63000A));
            Assert.That(server[Opcode.SMSG_SPELL_ABSORB_LOG], Is.EqualTo(0x63000C));
            Assert.That(server[Opcode.SMSG_ENVIRONMENTAL_DAMAGE_LOG], Is.EqualTo(0x63000E));
            Assert.That(server[Opcode.SMSG_CLEAR_COOLDOWNS], Is.EqualTo(0x630015));
            Assert.That(server[Opcode.SMSG_CLEAR_ALL_SPELL_CHARGES], Is.EqualTo(0x630016));
            Assert.That(server[Opcode.SMSG_CLEAR_SPELL_CHARGES], Is.EqualTo(0x630017));
            Assert.That(server[Opcode.SMSG_SET_SPELL_CHARGES], Is.EqualTo(0x630018));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_CHARGES], Is.EqualTo(0x63001C));
            Assert.That(server[Opcode.SMSG_SPELL_OR_DAMAGE_IMMUNE], Is.EqualTo(0x63001E));
            Assert.That(server[Opcode.SMSG_SPELL_DAMAGE_SHIELD], Is.EqualTo(0x630020));
            Assert.That(server[Opcode.SMSG_FEATURE_SYSTEM_STATUS], Is.EqualTo(0x44005D));
        }

        [Test]
        public void TestClassicEra256ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V2_5_6_70006, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(872));
            Assert.That(server[Opcode.SMSG_CALENDAR_RAID_LOCKOUT_ADDED], Is.EqualTo(0x460146));
            Assert.That(server[Opcode.SMSG_CALENDAR_RAID_LOCKOUT_REMOVED], Is.EqualTo(0x460147));
            Assert.That(server[Opcode.SMSG_CALENDAR_RAID_LOCKOUT_UPDATED], Is.EqualTo(0x460148));
            Assert.That(server[Opcode.SMSG_CHAR_FACTION_CHANGE_RESULT], Is.EqualTo(0x460260));
            Assert.That(server[Opcode.SMSG_UNLOAD_CHILD_MAP], Is.EqualTo(0x46000E));
            Assert.That(server[Opcode.SMSG_QUEUE_SUMMARY_UPDATE], Is.EqualTo(0x4602C6));
            Assert.That(server[Opcode.SMSG_ALL_ACCOUNT_CRITERIA], Is.EqualTo(0x460005));
            Assert.That(server[Opcode.SMSG_SETUP_CURRENCY], Is.EqualTo(0x460007));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST], Is.EqualTo(0x4602EF));
            Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_PARTY_INFO], Is.EqualTo(0x46032B));
            Assert.That(server[Opcode.SMSG_MESSAGE_BOX], Is.EqualTo(0x46000A));
            Assert.That(server[Opcode.SMSG_WARDEN3_DATA], Is.EqualTo(0x46000B));
            Assert.That(server[Opcode.SMSG_PHASE_SHIFT_CHANGE], Is.EqualTo(0x46000C));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_RESPONSE_CHARACTER_APPLICATION_LIST], Is.EqualTo(0x4602EC));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_UPDATE_APPLICATIONS], Is.EqualTo(0x4602ED));
            Assert.That(server[Opcode.SMSG_RETURN_APPLICANT_LIST], Is.EqualTo(0x4602EB));
            Assert.That(server[Opcode.SMSG_ACCOUNT_CHARACTER_CURRENCY_LISTS], Is.EqualTo(0x460353));
            Assert.That(server[Opcode.SMSG_NEW_DATA_BUILD], Is.EqualTo(0x460349));
            Assert.That(server[Opcode.SMSG_SPECTATE_END], Is.EqualTo(0x460348));
            Assert.That(server[Opcode.SMSG_SPECTATE_PLAYER], Is.EqualTo(0x460343));
            Assert.That(server[Opcode.SMSG_WOW_LABS_PARTY_ERROR], Is.EqualTo(0x46033E));
            Assert.That(server[Opcode.SMSG_ACCOUNT_EXPORT_RESPONSE], Is.EqualTo(0x460342));
            Assert.That(server[Opcode.SMSG_AUTH_RESPONSE], Is.EqualTo(0x460001));
            Assert.That(server[Opcode.SMSG_AUTH_FAILED], Is.EqualTo(0x460000));
            Assert.That(server[Opcode.SMSG_RESTART_GLOBAL_COOLDOWN], Is.EqualTo(0x660052));
            Assert.That(server[Opcode.SMSG_DAMAGE_CALC_LOG], Is.EqualTo(0x660053));
            Assert.That(server[Opcode.SMSG_PREPOPULATE_NAME_CACHE], Is.EqualTo(0x4602E7));
            Assert.That(server[Opcode.SMSG_CONFIRM_PARTY_INVITE], Is.EqualTo(0x4602C8));
            Assert.That(server[Opcode.SMSG_BATTLE_PAY_GET_DISTRIBUTION_LIST_RESPONSE], Is.EqualTo(0x460226));
            Assert.That(server[Opcode.SMSG_LOOT_RESPONSE], Is.EqualTo(0x4600BF));
            Assert.That(server[Opcode.SMSG_INSPECT_PVP], Is.EqualTo(0x4601D0));
            Assert.That(server[Opcode.SMSG_GM_PLAYER_INFO], Is.EqualTo(0x63000E));
            Assert.That(server[Opcode.SMSG_LATENCY_REPORT_PING], Is.EqualTo(0x460321));
            Assert.That(server[Opcode.SMSG_CALENDAR_INVITE_ALERT], Is.EqualTo(0x46013F));
            Assert.That(server[Opcode.SMSG_CANCEL_SCENE], Is.EqualTo(0x4600E2));
            Assert.That(server[Opcode.SMSG_GUILD_CHANGE_NAME_RESULT], Is.EqualTo(0x520025));
            Assert.That(server[Opcode.SMSG_UPDATE_CLASSIC_TALENT_DATA], Is.EqualTo(0x46007B));
            Assert.That(server[Opcode.SMSG_PLAY_ORPHAN_SPELL_VISUAL], Is.EqualTo(0x660038));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x46014E));
            Assert.That(server[Opcode.SMSG_CALENDAR_INVITE_NOTES], Is.EqualTo(0x460144));
            Assert.That(server[Opcode.SMSG_WORLD_SERVER_INFO], Is.EqualTo(0x460046));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_REQUEST_ITEMS], Is.EqualTo(0x640013));
            Assert.That(server[Opcode.SMSG_GOSSIP_OPTION_NPC_INTERACTION], Is.EqualTo(0x640028));
            Assert.That(server[Opcode.SMSG_QUEST_COMPLETION_NPC_RESPONSE], Is.EqualTo(0x640001));
            Assert.That(server[Opcode.SMSG_QUEST_ITEM_USABILITY_RESPONSE], Is.EqualTo(0x640002));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_QUEST_COMPLETE], Is.EqualTo(0x640003));
            Assert.That(server[Opcode.SMSG_IS_QUEST_COMPLETE_RESPONSE], Is.EqualTo(0x640004));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_INVALID_QUEST], Is.EqualTo(0x640005));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_COMPLETE], Is.EqualTo(0x640009));
            Assert.That(server[Opcode.SMSG_GOSSIP_MESSAGE], Is.EqualTo(0x640018));
            Assert.That(server[Opcode.SMSG_GOSSIP_QUEST_UPDATE], Is.EqualTo(0x640019));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_QUEST_LIST_MESSAGE], Is.EqualTo(0x64001A));
            Assert.That(server[Opcode.SMSG_QUEST_POI_QUERY_RESPONSE], Is.EqualTo(0x64001D));
            Assert.That(server[Opcode.SMSG_QUEST_POI_UPDATE_RESPONSE], Is.EqualTo(0x64001F));
            Assert.That(server[Opcode.SMSG_UI_MAP_QUEST_LINES_RESPONSE], Is.EqualTo(0x640023));
            Assert.That(server[Opcode.SMSG_COVENANT_CALLINGS_AVAILABILITY_RESPONSE], Is.EqualTo(0x640024));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_ADD_CREDIT], Is.EqualTo(0x64000C));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_ADD_CREDIT_SIMPLE], Is.EqualTo(0x64000D));
            Assert.That(server[Opcode.SMSG_QUEST_CONFIRM_ACCEPT], Is.EqualTo(0x64000F));
            Assert.That(server[Opcode.SMSG_QUEST_PUSH_RESULT], Is.EqualTo(0x640010));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_STATUS_MULTIPLE], Is.EqualTo(0x640011));
            Assert.That(server[Opcode.SMSG_GOSSIP_COMPLETE], Is.EqualTo(0x640017));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_STATUS], Is.EqualTo(0x64001B));
            Assert.That(server[Opcode.SMSG_CHAT_PLAYER_AMBIGUOUS], Is.EqualTo(0x4B0004));
            Assert.That(server[Opcode.SMSG_CHAT_RESTRICTED], Is.EqualTo(0x4B0007));
            Assert.That(server[Opcode.SMSG_DEFENSE_MESSAGE], Is.EqualTo(0x4B000C));
            Assert.That(server[Opcode.SMSG_CHAT_PLAYER_NOTFOUND], Is.EqualTo(0x4B000D));
            Assert.That(server[Opcode.SMSG_USERLIST_ADD], Is.EqualTo(0x4B000F));
            Assert.That(server[Opcode.SMSG_USERLIST_REMOVE], Is.EqualTo(0x4B0010));
            Assert.That(server[Opcode.SMSG_USERLIST_UPDATE], Is.EqualTo(0x4B0011));
            Assert.That(server[Opcode.SMSG_BROADCAST_ACHIEVEMENT], Is.EqualTo(0x4B0012));
            Assert.That(server[Opcode.SMSG_CHANNEL_NOTIFY_LEFT], Is.EqualTo(0x4B001A));
            Assert.That(server[Opcode.SMSG_CHANNEL_LIST], Is.EqualTo(0x4B001B));
            Assert.That(server[Opcode.SMSG_CHAT_SERVER_MESSAGE], Is.EqualTo(0x4B001C));
            Assert.That(server[Opcode.SMSG_CHAT_CAN_LOCAL_WHISPER_TARGET_RESPONSE], Is.EqualTo(0x4B0022));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_LIST], Is.EqualTo(0x4C0005));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x4C0006));
            Assert.That(server[Opcode.SMSG_RATED_PVP_INFO], Is.EqualTo(0x4C000F));
            Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x4C0011));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_NEED_CONFIRMATION], Is.EqualTo(0x4C0000));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_ACTIVE], Is.EqualTo(0x4C0001));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_QUEUED], Is.EqualTo(0x4C0002));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_FAILED], Is.EqualTo(0x4C0004));
            Assert.That(server[Opcode.SMSG_REQUEST_PVP_REWARDS_RESPONSE], Is.EqualTo(0x4C0017));
            Assert.That(server[Opcode.SMSG_REQUEST_SCHEDULED_PVP_INFO_RESPONSE], Is.EqualTo(0x4C0019));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_NONE], Is.EqualTo(0x4C0003));
            Assert.That(server[Opcode.SMSG_CAPTURE_POINT_REMOVED], Is.EqualTo(0x4C0008));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_JOINED], Is.EqualTo(0x4C0009));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_LEFT], Is.EqualTo(0x4C000A));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x4C0010));
            Assert.That(server[Opcode.SMSG_PVP_LOG_DATA], Is.EqualTo(0x4C0012));
            Assert.That(server[Opcode.SMSG_PVP_OPTIONS_ENABLED], Is.EqualTo(0x4C0016));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x4C002C));
            Assert.That(server[Opcode.SMSG_MAP_OBJECTIVES_INIT], Is.EqualTo(0x4C002E));
            Assert.That(server[Opcode.SMSG_BREAK_TARGET], Is.EqualTo(0x4C001A));
            Assert.That(server[Opcode.SMSG_COMBAT_EVENT_FAILED], Is.EqualTo(0x4C001D));
            Assert.That(server[Opcode.SMSG_DUEL_REQUESTED], Is.EqualTo(0x4C001E));
            Assert.That(server[Opcode.SMSG_DUEL_COMPLETE], Is.EqualTo(0x4C0023));
            Assert.That(server[Opcode.SMSG_DUEL_WINNER], Is.EqualTo(0x4C0024));
            Assert.That(server[Opcode.SMSG_CAN_DUEL_RESULT], Is.EqualTo(0x4C0025));
            Assert.That(server[Opcode.SMSG_CLEAR_TARGET], Is.EqualTo(0x4C0026));
            Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x4C0028));
            Assert.That(server[Opcode.SMSG_ATTACK_SWING_ERROR], Is.EqualTo(0x4C002A));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID_RESPONSE], Is.EqualTo(0x63000B));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAMES_RESPONSE], Is.EqualTo(0x630027));
            Assert.That(server[Opcode.SMSG_QUERY_GUILD_INFO_RESPONSE], Is.EqualTo(0x52002D));
            Assert.That(server[Opcode.SMSG_QUERY_REALM_GUILD_MASTER_INFO_RESPONSE], Is.EqualTo(0x52002E));
            Assert.That(server[Opcode.SMSG_QUERY_GUILD_FOLLOW_INFO_RESPONSE], Is.EqualTo(0x52002F));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_DELETED], Is.EqualTo(0x52000D));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_EARNED], Is.EqualTo(0x52000C));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_MEMBERS], Is.EqualTo(0x52000F));
            Assert.That(server[Opcode.SMSG_GUILD_SEND_RANK_CHANGE], Is.EqualTo(0x520001));
            Assert.That(server[Opcode.SMSG_GUILD_COMMAND_RESULT], Is.EqualTo(0x520002));
            Assert.That(server[Opcode.SMSG_GUILD_MEMBER_UPDATE_NOTE], Is.EqualTo(0x520011));
            Assert.That(server[Opcode.SMSG_GUILD_NAME_CHANGED], Is.EqualTo(0x520023));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_REMAINING_WITHDRAW_MONEY], Is.EqualTo(0x520028));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_TEXT_QUERY_RESULT], Is.EqualTo(0x52002B));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_MOTD], Is.EqualTo(0x520036));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_BANK_MONEY_CHANGED], Is.EqualTo(0x52003F));
            Assert.That(server[Opcode.SMSG_PLAYER_SAVE_GUILD_EMBLEM], Is.EqualTo(0x520041));
            Assert.That(server[Opcode.SMSG_GUILD_CRITERIA_DELETED], Is.EqualTo(0x52000E));
            Assert.That(server[Opcode.SMSG_GUILD_PARTY_STATE], Is.EqualTo(0x520013));
            Assert.That(server[Opcode.SMSG_GUILD_CHALLENGE_UPDATE], Is.EqualTo(0x52001A));
            Assert.That(server[Opcode.SMSG_GUILD_FLAGGED_FOR_RENAME], Is.EqualTo(0x520024));
            Assert.That(server[Opcode.SMSG_GUILD_PERMISSIONS_QUERY_RESULTS], Is.EqualTo(0x520029));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PLAYER_JOINED], Is.EqualTo(0x520032));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PRESENCE_CHANGE], Is.EqualTo(0x520037));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_STATUS_CHANGE], Is.EqualTo(0x520038));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_RANK_CHANGED], Is.EqualTo(0x52003A));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_TEXT_CHANGED], Is.EqualTo(0x52003E));
            Assert.That(server[Opcode.SMSG_GUILD_INVITE], Is.EqualTo(0x520012));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PLAYER_LEFT], Is.EqualTo(0x520033));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_NEW_LEADER], Is.EqualTo(0x520034));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_MODIFIED], Is.EqualTo(0x52003D));
            Assert.That(server[Opcode.SMSG_PETITION_RENAME_GUILD_RESPONSE], Is.EqualTo(0x520042));
            Assert.That(server[Opcode.SMSG_GUILD_RANKS], Is.EqualTo(0x520010));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_QUERY_RESULTS], Is.EqualTo(0x520026));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_LOG_QUERY_RESULTS], Is.EqualTo(0x520027));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_LOG_QUERY_RESULTS], Is.EqualTo(0x52002A));
            Assert.That(server[Opcode.SMSG_GUILD_MEMBER_DAILY_RESET], Is.EqualTo(0x52002C));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_DISBANDED], Is.EqualTo(0x520035));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_RANKS_UPDATED], Is.EqualTo(0x520039));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_ADDED], Is.EqualTo(0x52003B));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_BANK_CONTENTS_CHANGED], Is.EqualTo(0x520040));
            Assert.That(server[Opcode.SMSG_GUILD_REWARD_LIST], Is.EqualTo(0x520008));
            Assert.That(server[Opcode.SMSG_GUILD_NEWS], Is.EqualTo(0x520009));
            Assert.That(server[Opcode.SMSG_GUILD_CRITERIA_UPDATE], Is.EqualTo(0x52000B));
            Assert.That(server[Opcode.SMSG_QUERY_PAGE_TEXT_RESPONSE], Is.EqualTo(0x4A0009));
            Assert.That(server[Opcode.SMSG_QUERY_BATTLE_PET_NAME_RESPONSE], Is.EqualTo(0x4A000C));
            Assert.That(server[Opcode.SMSG_QUERY_PET_NAME_RESPONSE], Is.EqualTo(0x4A000B));
            Assert.That(server[Opcode.SMSG_QUERY_ITEM_TEXT_RESPONSE], Is.EqualTo(0x4A0010));
            Assert.That(server[Opcode.SMSG_QUERY_PETITION_RESPONSE], Is.EqualTo(0x4A000D));
            Assert.That(server[Opcode.SMSG_QUERY_ARENA_TEAM_RESPONSE], Is.EqualTo(0x4A0012));
            Assert.That(server[Opcode.SMSG_ALL_GUILD_ACHIEVEMENTS], Is.EqualTo(0x520000));
            Assert.That(server[Opcode.SMSG_GUILD_ROSTER], Is.EqualTo(0x520003));
            Assert.That(server[Opcode.SMSG_QUERY_CREATURE_RESPONSE], Is.EqualTo(0x4A0006));
            Assert.That(server[Opcode.SMSG_QUERY_QUEST_INFO_RESPONSE], Is.EqualTo(0x640016));
            Assert.That(server[Opcode.SMSG_GOSSIP_MESSAGE], Is.EqualTo(0x640018));
            Assert.That(server[Opcode.SMSG_UPDATE_OBJECT], Is.EqualTo(0x5C0000));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x660005));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x660006));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x660007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x66000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x660012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x66001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x660022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x660023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x660024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x660029));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x660030));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x660044));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x660046));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x660048));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x660049));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x660050));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x660051));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x660019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x66001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x66001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x66001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x660025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x660026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x66003D));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x66003E));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x66003F));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x660040));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x660041));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x660045));
            Assert.That(server[Opcode.SMSG_SPELL_PERIODIC_AURA_LOG], Is.EqualTo(0x660008));
            Assert.That(server[Opcode.SMSG_SPELL_ENERGIZE_LOG], Is.EqualTo(0x660009));
            Assert.That(server[Opcode.SMSG_SPELL_HEAL_LOG], Is.EqualTo(0x66000A));
            Assert.That(server[Opcode.SMSG_SPELL_ABSORB_LOG], Is.EqualTo(0x66000C));
            Assert.That(server[Opcode.SMSG_ENVIRONMENTAL_DAMAGE_LOG], Is.EqualTo(0x66000E));
            Assert.That(server[Opcode.SMSG_CLEAR_COOLDOWNS], Is.EqualTo(0x660015));
            Assert.That(server[Opcode.SMSG_CLEAR_ALL_SPELL_CHARGES], Is.EqualTo(0x660016));
            Assert.That(server[Opcode.SMSG_CLEAR_SPELL_CHARGES], Is.EqualTo(0x660017));
            Assert.That(server[Opcode.SMSG_SET_SPELL_CHARGES], Is.EqualTo(0x660018));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_CHARGES], Is.EqualTo(0x66001C));
            Assert.That(server[Opcode.SMSG_SPELL_OR_DAMAGE_IMMUNE], Is.EqualTo(0x66001E));
            Assert.That(server[Opcode.SMSG_SPELL_DAMAGE_SHIELD], Is.EqualTo(0x660020));
            Assert.That(server[Opcode.SMSG_LOOT_REMOVED], Is.EqualTo(0x4600C0));
            Assert.That(server[Opcode.SMSG_WHO_IS], Is.EqualTo(0x460152));
            Assert.That(server[Opcode.SMSG_TRAINER_LIST], Is.EqualTo(0x46018D));
            Assert.That(server[Opcode.SMSG_NOTIFY_DEST_LOC_SPELL_CAST], Is.EqualTo(0x660034));
            Assert.That(server[Opcode.SMSG_CRITERIA_UPDATE], Is.EqualTo(0x46018F));
            Assert.That(server[Opcode.SMSG_CHARACTER_RENAME_RESULT], Is.EqualTo(0x460215));
            Assert.That(server[Opcode.SMSG_ALL_ACHIEVEMENT_DATA], Is.EqualTo(0x460004));
            Assert.That(server[Opcode.SMSG_CONTACT_LIST], Is.EqualTo(0x460240));
            Assert.That(server[Opcode.SMSG_CHANNEL_NOTIFY], Is.EqualTo(0x4B0017));
            Assert.That(server[Opcode.SMSG_CALENDAR_MODERATOR_STATUS], Is.EqualTo(0x46013E));
            Assert.That(server[Opcode.SMSG_RESUME_CAST], Is.EqualTo(0x66002C));
            Assert.That(server[Opcode.SMSG_LOOT_ROLL], Is.EqualTo(0x4600C9));
            Assert.That(server[Opcode.SMSG_UPDATE_TALENT_DATA], Is.EqualTo(0x46007A));
            Assert.That(server[Opcode.SMSG_ENCOUNTER_END], Is.EqualTo(0x460231));
            Assert.That(server[Opcode.SMSG_CHALLENGE_MODE_REQUEST_LEADERBOARD_RESULT], Is.EqualTo(0x4600BA));
            Assert.That(server[Opcode.SMSG_VAS_GET_SERVICE_STATUS_RESPONSE], Is.EqualTo(0x4602CC));
            Assert.That(server[Opcode.SMSG_VAS_GET_QUEUE_MINUTES_RESPONSE], Is.EqualTo(0x4602CD));
            Assert.That(server[Opcode.SMSG_WOW_LABS_NOTIFY_PLAYERS_MATCH_END], Is.EqualTo(0x460332));
            Assert.That(server[Opcode.SMSG_WOW_LABS_SET_PREDICTION_CIRCLE], Is.EqualTo(0x460338));
            Assert.That(server[Opcode.SMSG_FEATURE_SYSTEM_STATUS], Is.EqualTo(0x460063));
            Assert.That(server[Opcode.SMSG_AUCTION_DISABLE_NEW_POSTINGS], Is.EqualTo(0x46033D));
            Assert.That(server[Opcode.SMSG_WOW_LABS_NOTIFY_PLAYERS_MATCH_STATE_CHANGED], Is.EqualTo(0x460333));
            Assert.That(server[Opcode.SMSG_WOW_LABS_SET_WOW_LABS_AREA_ID_RESPONSE], Is.EqualTo(0x460334));
            Assert.That(server[Opcode.SMSG_QUERY_SELECTED_WOW_LABS_AREA_RESPONSE], Is.EqualTo(0x460335));
            Assert.That(server[Opcode.SMSG_QUERY_WOW_LABS_AREA_INFO_RESPONSE], Is.EqualTo(0x460336));
            Assert.That(server[Opcode.SMSG_ENCOUNTER_START], Is.EqualTo(0x460230));
            Assert.That(server[Opcode.SMSG_MOVE_TELEPORT], Is.EqualTo(0x5E0034));
            Assert.That(server[Opcode.SMSG_LFG_ROLE_CHECK_UPDATE], Is.EqualTo(0x5A0005));
            Assert.That(server[Opcode.SMSG_PARTY_MEMBER_PARTIAL_STATE], Is.EqualTo(0x460206));
            Assert.That(server[Opcode.SMSG_SET_DUNGEON_DIFFICULTY], Is.EqualTo(0x460151));
            Assert.That(server[Opcode.SMSG_HARDCORE_DEATH_ALERT], Is.EqualTo(0x460352));
            Assert.That(server[Opcode.SMSG_BATTLE_PAY_DELIVERY_ENDED], Is.EqualTo(0x46022A));
            Assert.That(server[Opcode.SMSG_COMMENTATOR_MAP_INFO], Is.EqualTo(0x4601B5));
        }

        [Test]
        public void TestClassicEra554ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_4_70032, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(871));
            Assert.That(server[Opcode.SMSG_CALENDAR_RAID_LOCKOUT_ADDED], Is.EqualTo(0x460146));
            Assert.That(server[Opcode.SMSG_CALENDAR_RAID_LOCKOUT_REMOVED], Is.EqualTo(0x460147));
            Assert.That(server[Opcode.SMSG_CALENDAR_RAID_LOCKOUT_UPDATED], Is.EqualTo(0x460148));
            Assert.That(server[Opcode.SMSG_CHAR_FACTION_CHANGE_RESULT], Is.EqualTo(0x460260));
            Assert.That(server[Opcode.SMSG_UNLOAD_CHILD_MAP], Is.EqualTo(0x46000E));
            Assert.That(server[Opcode.SMSG_QUEUE_SUMMARY_UPDATE], Is.EqualTo(0x4602C6));
            Assert.That(server[Opcode.SMSG_ALL_ACCOUNT_CRITERIA], Is.EqualTo(0x460005));
            Assert.That(server[Opcode.SMSG_SETUP_CURRENCY], Is.EqualTo(0x460007));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST], Is.EqualTo(0x4602EF));
            Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_PARTY_INFO], Is.EqualTo(0x46032B));
            Assert.That(server[Opcode.SMSG_MESSAGE_BOX], Is.EqualTo(0x46000A));
            Assert.That(server[Opcode.SMSG_WARDEN3_DATA], Is.EqualTo(0x46000B));
            Assert.That(server[Opcode.SMSG_PHASE_SHIFT_CHANGE], Is.EqualTo(0x46000C));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_RESPONSE_CHARACTER_APPLICATION_LIST], Is.EqualTo(0x4602EC));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_UPDATE_APPLICATIONS], Is.EqualTo(0x4602ED));
            Assert.That(server[Opcode.SMSG_RETURN_APPLICANT_LIST], Is.EqualTo(0x4602EB));
            Assert.That(server[Opcode.SMSG_ACCOUNT_CHARACTER_CURRENCY_LISTS], Is.EqualTo(0x460353));
            Assert.That(server[Opcode.SMSG_NEW_DATA_BUILD], Is.EqualTo(0x460349));
            Assert.That(server[Opcode.SMSG_SPECTATE_END], Is.EqualTo(0x460348));
            Assert.That(server[Opcode.SMSG_SPECTATE_PLAYER], Is.EqualTo(0x460343));
            Assert.That(server[Opcode.SMSG_WOW_LABS_PARTY_ERROR], Is.EqualTo(0x46033E));
            Assert.That(server[Opcode.SMSG_ACCOUNT_EXPORT_RESPONSE], Is.EqualTo(0x460342));
            Assert.That(server[Opcode.SMSG_AUTH_RESPONSE], Is.EqualTo(0x460001));
            Assert.That(server[Opcode.SMSG_AUTH_FAILED], Is.EqualTo(0x460000));
            Assert.That(server[Opcode.SMSG_RESTART_GLOBAL_COOLDOWN], Is.EqualTo(0x660052));
            Assert.That(server[Opcode.SMSG_DAMAGE_CALC_LOG], Is.EqualTo(0x660053));
            Assert.That(server[Opcode.SMSG_PREPOPULATE_NAME_CACHE], Is.EqualTo(0x4602E7));
            Assert.That(server[Opcode.SMSG_CONFIRM_PARTY_INVITE], Is.EqualTo(0x4602C8));
            Assert.That(server[Opcode.SMSG_BATTLE_PAY_GET_DISTRIBUTION_LIST_RESPONSE], Is.EqualTo(0x460226));
            Assert.That(server[Opcode.SMSG_LOOT_RESPONSE], Is.EqualTo(0x4600BF));
            Assert.That(server[Opcode.SMSG_INSPECT_PVP], Is.EqualTo(0x4601D0));
            Assert.That(server[Opcode.SMSG_GM_PLAYER_INFO], Is.EqualTo(0x63000E));
            Assert.That(server[Opcode.SMSG_LATENCY_REPORT_PING], Is.EqualTo(0x460321));
            Assert.That(server[Opcode.SMSG_CALENDAR_INVITE_ALERT], Is.EqualTo(0x46013F));
            Assert.That(server[Opcode.SMSG_CANCEL_SCENE], Is.EqualTo(0x4600E2));
            Assert.That(server[Opcode.SMSG_GUILD_CHANGE_NAME_RESULT], Is.EqualTo(0x520025));
            Assert.That(server[Opcode.SMSG_UPDATE_CLASSIC_TALENT_DATA], Is.EqualTo(0x46007B));
            Assert.That(server[Opcode.SMSG_PLAY_ORPHAN_SPELL_VISUAL], Is.EqualTo(0x660038));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x46014E));
            Assert.That(server[Opcode.SMSG_CALENDAR_INVITE_NOTES], Is.EqualTo(0x460144));
            Assert.That(server[Opcode.SMSG_WORLD_SERVER_INFO], Is.EqualTo(0x460046));
            Assert.That(server[Opcode.SMSG_DAILY_QUESTS_RESET], Is.EqualTo(0x640000));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_REQUEST_ITEMS], Is.EqualTo(0x640013));
            Assert.That(server[Opcode.SMSG_GOSSIP_OPTION_NPC_INTERACTION], Is.EqualTo(0x640028));
            Assert.That(server[Opcode.SMSG_QUEST_COMPLETION_NPC_RESPONSE], Is.EqualTo(0x640001));
            Assert.That(server[Opcode.SMSG_QUEST_ITEM_USABILITY_RESPONSE], Is.EqualTo(0x640002));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_QUEST_COMPLETE], Is.EqualTo(0x640003));
            Assert.That(server[Opcode.SMSG_IS_QUEST_COMPLETE_RESPONSE], Is.EqualTo(0x640004));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_INVALID_QUEST], Is.EqualTo(0x640005));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_QUEST_FAILED], Is.EqualTo(0x640006));
            Assert.That(server[Opcode.SMSG_QUEST_LOG_FULL], Is.EqualTo(0x640007));
            Assert.That(server[Opcode.SMSG_QUEST_NON_LOG_UPDATE_COMPLETE], Is.EqualTo(0x640008));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_COMPLETE], Is.EqualTo(0x640009));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_FAILED], Is.EqualTo(0x64000A));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_FAILED_TIMER], Is.EqualTo(0x64000B));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_QUEST_DETAILS], Is.EqualTo(0x640012));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_OFFER_REWARD_MESSAGE], Is.EqualTo(0x640014));
            Assert.That(server[Opcode.SMSG_SHOW_QUEST_COMPLETION_TEXT], Is.EqualTo(0x640015));
            Assert.That(server[Opcode.SMSG_GOSSIP_MESSAGE], Is.EqualTo(0x640018));
            Assert.That(server[Opcode.SMSG_GOSSIP_QUEST_UPDATE], Is.EqualTo(0x640019));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_QUEST_LIST_MESSAGE], Is.EqualTo(0x64001A));
            Assert.That(server[Opcode.SMSG_QUEST_FORCE_REMOVED], Is.EqualTo(0x64001C));
            Assert.That(server[Opcode.SMSG_QUEST_POI_QUERY_RESPONSE], Is.EqualTo(0x64001D));
            Assert.That(server[Opcode.SMSG_DISPLAY_QUEST_POPUP], Is.EqualTo(0x64001E));
            Assert.That(server[Opcode.SMSG_QUEST_POI_UPDATE_RESPONSE], Is.EqualTo(0x64001F));
            Assert.That(server[Opcode.SMSG_RESET_QUEST_POI], Is.EqualTo(0x640020));
            Assert.That(server[Opcode.SMSG_UI_MAP_QUEST_LINES_RESPONSE], Is.EqualTo(0x640023));
            Assert.That(server[Opcode.SMSG_COVENANT_CALLINGS_AVAILABILITY_RESPONSE], Is.EqualTo(0x640024));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_ADD_CREDIT], Is.EqualTo(0x64000C));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_ADD_CREDIT_SIMPLE], Is.EqualTo(0x64000D));
            Assert.That(server[Opcode.SMSG_QUEST_UPDATE_ADD_PVP_CREDIT], Is.EqualTo(0x64000E));
            Assert.That(server[Opcode.SMSG_QUEST_CONFIRM_ACCEPT], Is.EqualTo(0x64000F));
            Assert.That(server[Opcode.SMSG_QUEST_PUSH_RESULT], Is.EqualTo(0x640010));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_STATUS_MULTIPLE], Is.EqualTo(0x640011));
            Assert.That(server[Opcode.SMSG_GOSSIP_COMPLETE], Is.EqualTo(0x640017));
            Assert.That(server[Opcode.SMSG_QUEST_GIVER_STATUS], Is.EqualTo(0x64001B));
            Assert.That(server[Opcode.SMSG_CHAT_PLAYER_AMBIGUOUS], Is.EqualTo(0x4B0004));
            Assert.That(server[Opcode.SMSG_CHAT_RESTRICTED], Is.EqualTo(0x4B0007));
            Assert.That(server[Opcode.SMSG_DEFENSE_MESSAGE], Is.EqualTo(0x4B000C));
            Assert.That(server[Opcode.SMSG_CHAT_PLAYER_NOTFOUND], Is.EqualTo(0x4B000D));
            Assert.That(server[Opcode.SMSG_USERLIST_ADD], Is.EqualTo(0x4B000F));
            Assert.That(server[Opcode.SMSG_USERLIST_REMOVE], Is.EqualTo(0x4B0010));
            Assert.That(server[Opcode.SMSG_USERLIST_UPDATE], Is.EqualTo(0x4B0011));
            Assert.That(server[Opcode.SMSG_BROADCAST_ACHIEVEMENT], Is.EqualTo(0x4B0012));
            Assert.That(server[Opcode.SMSG_CHANNEL_NOTIFY_LEFT], Is.EqualTo(0x4B001A));
            Assert.That(server[Opcode.SMSG_CHANNEL_LIST], Is.EqualTo(0x4B001B));
            Assert.That(server[Opcode.SMSG_CHAT_SERVER_MESSAGE], Is.EqualTo(0x4B001C));
            Assert.That(server[Opcode.SMSG_CHAT_CAN_LOCAL_WHISPER_TARGET_RESPONSE], Is.EqualTo(0x4B0022));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_LIST], Is.EqualTo(0x4C0005));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x4C0006));
            Assert.That(server[Opcode.SMSG_RATED_PVP_INFO], Is.EqualTo(0x4C000F));
            Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x4C0011));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_NEED_CONFIRMATION], Is.EqualTo(0x4C0000));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_ACTIVE], Is.EqualTo(0x4C0001));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_QUEUED], Is.EqualTo(0x4C0002));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_FAILED], Is.EqualTo(0x4C0004));
            Assert.That(server[Opcode.SMSG_REQUEST_PVP_REWARDS_RESPONSE], Is.EqualTo(0x4C0017));
            Assert.That(server[Opcode.SMSG_REQUEST_SCHEDULED_PVP_INFO_RESPONSE], Is.EqualTo(0x4C0019));
            Assert.That(server[Opcode.SMSG_BATTLEFIELD_STATUS_NONE], Is.EqualTo(0x4C0003));
            Assert.That(server[Opcode.SMSG_CAPTURE_POINT_REMOVED], Is.EqualTo(0x4C0008));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_JOINED], Is.EqualTo(0x4C0009));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_LEFT], Is.EqualTo(0x4C000A));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x4C0010));
            Assert.That(server[Opcode.SMSG_PVP_LOG_DATA], Is.EqualTo(0x4C0012));
            Assert.That(server[Opcode.SMSG_PVP_OPTIONS_ENABLED], Is.EqualTo(0x4C0016));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x4C002C));
            Assert.That(server[Opcode.SMSG_MAP_OBJECTIVES_INIT], Is.EqualTo(0x4C002E));
            Assert.That(server[Opcode.SMSG_BREAK_TARGET], Is.EqualTo(0x4C001A));
            Assert.That(server[Opcode.SMSG_COMBAT_EVENT_FAILED], Is.EqualTo(0x4C001D));
            Assert.That(server[Opcode.SMSG_DUEL_REQUESTED], Is.EqualTo(0x4C001E));
            Assert.That(server[Opcode.SMSG_DUEL_COMPLETE], Is.EqualTo(0x4C0023));
            Assert.That(server[Opcode.SMSG_DUEL_WINNER], Is.EqualTo(0x4C0024));
            Assert.That(server[Opcode.SMSG_CAN_DUEL_RESULT], Is.EqualTo(0x4C0025));
            Assert.That(server[Opcode.SMSG_CLEAR_TARGET], Is.EqualTo(0x4C0026));
            Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x4C0028));
            Assert.That(server[Opcode.SMSG_ATTACK_SWING_ERROR], Is.EqualTo(0x4C002A));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID_RESPONSE], Is.EqualTo(0x63000B));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAMES_RESPONSE], Is.EqualTo(0x630027));
            Assert.That(server[Opcode.SMSG_QUERY_GUILD_INFO_RESPONSE], Is.EqualTo(0x52002D));
            Assert.That(server[Opcode.SMSG_QUERY_REALM_GUILD_MASTER_INFO_RESPONSE], Is.EqualTo(0x52002E));
            Assert.That(server[Opcode.SMSG_QUERY_GUILD_FOLLOW_INFO_RESPONSE], Is.EqualTo(0x52002F));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_DELETED], Is.EqualTo(0x52000D));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_EARNED], Is.EqualTo(0x52000C));
            Assert.That(server[Opcode.SMSG_GUILD_ACHIEVEMENT_MEMBERS], Is.EqualTo(0x52000F));
            Assert.That(server[Opcode.SMSG_GUILD_SEND_RANK_CHANGE], Is.EqualTo(0x520001));
            Assert.That(server[Opcode.SMSG_GUILD_COMMAND_RESULT], Is.EqualTo(0x520002));
            Assert.That(server[Opcode.SMSG_GUILD_MEMBER_UPDATE_NOTE], Is.EqualTo(0x520011));
            Assert.That(server[Opcode.SMSG_GUILD_NAME_CHANGED], Is.EqualTo(0x520023));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_REMAINING_WITHDRAW_MONEY], Is.EqualTo(0x520028));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_TEXT_QUERY_RESULT], Is.EqualTo(0x52002B));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_MOTD], Is.EqualTo(0x520036));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_BANK_MONEY_CHANGED], Is.EqualTo(0x52003F));
            Assert.That(server[Opcode.SMSG_PLAYER_SAVE_GUILD_EMBLEM], Is.EqualTo(0x520041));
            Assert.That(server[Opcode.SMSG_GUILD_CRITERIA_DELETED], Is.EqualTo(0x52000E));
            Assert.That(server[Opcode.SMSG_GUILD_PARTY_STATE], Is.EqualTo(0x520013));
            Assert.That(server[Opcode.SMSG_GUILD_CHALLENGE_UPDATE], Is.EqualTo(0x52001A));
            Assert.That(server[Opcode.SMSG_GUILD_FLAGGED_FOR_RENAME], Is.EqualTo(0x520024));
            Assert.That(server[Opcode.SMSG_GUILD_PERMISSIONS_QUERY_RESULTS], Is.EqualTo(0x520029));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PLAYER_JOINED], Is.EqualTo(0x520032));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PRESENCE_CHANGE], Is.EqualTo(0x520037));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_STATUS_CHANGE], Is.EqualTo(0x520038));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_RANK_CHANGED], Is.EqualTo(0x52003A));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_TEXT_CHANGED], Is.EqualTo(0x52003E));
            Assert.That(server[Opcode.SMSG_GUILD_INVITE], Is.EqualTo(0x520012));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PLAYER_LEFT], Is.EqualTo(0x520033));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_NEW_LEADER], Is.EqualTo(0x520034));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_MODIFIED], Is.EqualTo(0x52003D));
            Assert.That(server[Opcode.SMSG_PETITION_RENAME_GUILD_RESPONSE], Is.EqualTo(0x520042));
            Assert.That(server[Opcode.SMSG_GUILD_RANKS], Is.EqualTo(0x520010));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_QUERY_RESULTS], Is.EqualTo(0x520026));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_LOG_QUERY_RESULTS], Is.EqualTo(0x520027));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_LOG_QUERY_RESULTS], Is.EqualTo(0x52002A));
            Assert.That(server[Opcode.SMSG_GUILD_MEMBER_DAILY_RESET], Is.EqualTo(0x52002C));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_DISBANDED], Is.EqualTo(0x520035));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_RANKS_UPDATED], Is.EqualTo(0x520039));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_TAB_ADDED], Is.EqualTo(0x52003B));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_BANK_CONTENTS_CHANGED], Is.EqualTo(0x520040));
            Assert.That(server[Opcode.SMSG_GUILD_REWARD_LIST], Is.EqualTo(0x520008));
            Assert.That(server[Opcode.SMSG_GUILD_NEWS], Is.EqualTo(0x520009));
            Assert.That(server[Opcode.SMSG_GUILD_CRITERIA_UPDATE], Is.EqualTo(0x52000B));
            Assert.That(server[Opcode.SMSG_QUERY_PAGE_TEXT_RESPONSE], Is.EqualTo(0x4A0009));
            Assert.That(server[Opcode.SMSG_QUERY_BATTLE_PET_NAME_RESPONSE], Is.EqualTo(0x4A000C));
            Assert.That(server[Opcode.SMSG_QUERY_PET_NAME_RESPONSE], Is.EqualTo(0x4A000B));
            Assert.That(server[Opcode.SMSG_QUERY_ITEM_TEXT_RESPONSE], Is.EqualTo(0x4A0010));
            Assert.That(server[Opcode.SMSG_QUERY_PETITION_RESPONSE], Is.EqualTo(0x4A000D));
            Assert.That(server[Opcode.SMSG_QUERY_ARENA_TEAM_RESPONSE], Is.EqualTo(0x4A0012));
            Assert.That(server[Opcode.SMSG_ALL_GUILD_ACHIEVEMENTS], Is.EqualTo(0x520000));
            Assert.That(server[Opcode.SMSG_GUILD_ROSTER], Is.EqualTo(0x520003));
            Assert.That(server[Opcode.SMSG_QUERY_CREATURE_RESPONSE], Is.EqualTo(0x4A0006));
            Assert.That(server[Opcode.SMSG_QUERY_QUEST_INFO_RESPONSE], Is.EqualTo(0x640016));
            Assert.That(server[Opcode.SMSG_GOSSIP_MESSAGE], Is.EqualTo(0x640018));
            Assert.That(server[Opcode.SMSG_PET_SPELLS_MESSAGE], Is.EqualTo(0x660014));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x660005));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x660006));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x660007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x66000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x660012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x66001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x660022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x660023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x660024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x660029));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x660030));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x660044));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x660046));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x660048));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x660049));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x660050));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x660051));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x660019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x66001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x66001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x66001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x660025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x660026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x66003D));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x66003E));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x66003F));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x660040));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x660041));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x660045));
            Assert.That(server[Opcode.SMSG_SPELL_PERIODIC_AURA_LOG], Is.EqualTo(0x660008));
            Assert.That(server[Opcode.SMSG_SPELL_ENERGIZE_LOG], Is.EqualTo(0x660009));
            Assert.That(server[Opcode.SMSG_SPELL_HEAL_LOG], Is.EqualTo(0x66000A));
            Assert.That(server[Opcode.SMSG_SPELL_ABSORB_LOG], Is.EqualTo(0x66000C));
            Assert.That(server[Opcode.SMSG_ENVIRONMENTAL_DAMAGE_LOG], Is.EqualTo(0x66000E));
            Assert.That(server[Opcode.SMSG_CLEAR_COOLDOWNS], Is.EqualTo(0x660015));
            Assert.That(server[Opcode.SMSG_CLEAR_ALL_SPELL_CHARGES], Is.EqualTo(0x660016));
            Assert.That(server[Opcode.SMSG_CLEAR_SPELL_CHARGES], Is.EqualTo(0x660017));
            Assert.That(server[Opcode.SMSG_SET_SPELL_CHARGES], Is.EqualTo(0x660018));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_CHARGES], Is.EqualTo(0x66001C));
            Assert.That(server[Opcode.SMSG_SPELL_OR_DAMAGE_IMMUNE], Is.EqualTo(0x66001E));
            Assert.That(server[Opcode.SMSG_SPELL_DAMAGE_SHIELD], Is.EqualTo(0x660020));
            Assert.That(server[Opcode.SMSG_LOOT_REMOVED], Is.EqualTo(0x4600C0));
            Assert.That(server[Opcode.SMSG_WHO_IS], Is.EqualTo(0x460152));
            Assert.That(server[Opcode.SMSG_TRAINER_LIST], Is.EqualTo(0x46018D));
            Assert.That(server[Opcode.SMSG_NOTIFY_DEST_LOC_SPELL_CAST], Is.EqualTo(0x660034));
            Assert.That(server[Opcode.SMSG_CRITERIA_UPDATE], Is.EqualTo(0x46018F));
            Assert.That(server[Opcode.SMSG_CHARACTER_RENAME_RESULT], Is.EqualTo(0x460215));
            Assert.That(server[Opcode.SMSG_ALL_ACHIEVEMENT_DATA], Is.EqualTo(0x460004));
            Assert.That(server[Opcode.SMSG_CONTACT_LIST], Is.EqualTo(0x460240));
            Assert.That(server[Opcode.SMSG_CHANNEL_NOTIFY], Is.EqualTo(0x4B0017));
            Assert.That(server[Opcode.SMSG_CALENDAR_MODERATOR_STATUS], Is.EqualTo(0x46013E));
            Assert.That(server[Opcode.SMSG_RESUME_CAST], Is.EqualTo(0x66002C));
            Assert.That(server[Opcode.SMSG_LOOT_ROLL], Is.EqualTo(0x4600C9));
            Assert.That(server[Opcode.SMSG_UPDATE_TALENT_DATA], Is.EqualTo(0x46007A));
            Assert.That(server[Opcode.SMSG_ENCOUNTER_END], Is.EqualTo(0x460231));
            Assert.That(server[Opcode.SMSG_CHALLENGE_MODE_REQUEST_LEADERBOARD_RESULT], Is.EqualTo(0x4600BA));
            Assert.That(server[Opcode.SMSG_VAS_GET_SERVICE_STATUS_RESPONSE], Is.EqualTo(0x4602CC));
            Assert.That(server[Opcode.SMSG_VAS_GET_QUEUE_MINUTES_RESPONSE], Is.EqualTo(0x4602CD));
            Assert.That(server[Opcode.SMSG_WOW_LABS_NOTIFY_PLAYERS_MATCH_END], Is.EqualTo(0x460332));
            Assert.That(server[Opcode.SMSG_WOW_LABS_SET_PREDICTION_CIRCLE], Is.EqualTo(0x460338));
            Assert.That(server[Opcode.SMSG_FEATURE_SYSTEM_STATUS], Is.EqualTo(0x460063));
            Assert.That(server[Opcode.SMSG_AUCTION_DISABLE_NEW_POSTINGS], Is.EqualTo(0x46033D));
            Assert.That(server[Opcode.SMSG_WOW_LABS_NOTIFY_PLAYERS_MATCH_STATE_CHANGED], Is.EqualTo(0x460333));
            Assert.That(server[Opcode.SMSG_WOW_LABS_SET_WOW_LABS_AREA_ID_RESPONSE], Is.EqualTo(0x460334));
            Assert.That(server[Opcode.SMSG_QUERY_SELECTED_WOW_LABS_AREA_RESPONSE], Is.EqualTo(0x460335));
            Assert.That(server[Opcode.SMSG_QUERY_WOW_LABS_AREA_INFO_RESPONSE], Is.EqualTo(0x460336));
            Assert.That(server[Opcode.SMSG_ENCOUNTER_START], Is.EqualTo(0x460230));
            Assert.That(server[Opcode.SMSG_MOVE_TELEPORT], Is.EqualTo(0x5E0034));
            Assert.That(server[Opcode.SMSG_LFG_ROLE_CHECK_UPDATE], Is.EqualTo(0x5A0005));
            Assert.That(server[Opcode.SMSG_PARTY_MEMBER_PARTIAL_STATE], Is.EqualTo(0x460206));
            Assert.That(server[Opcode.SMSG_SET_DUNGEON_DIFFICULTY], Is.EqualTo(0x460151));
            Assert.That(server[Opcode.SMSG_HARDCORE_DEATH_ALERT], Is.EqualTo(0x460352));
            Assert.That(server[Opcode.SMSG_BATTLE_PAY_DELIVERY_ENDED], Is.EqualTo(0x46022A));
            Assert.That(server[Opcode.SMSG_COMMENTATOR_MAP_INFO], Is.EqualTo(0x4601B5));
        }

        [Test]
        public void TestClassicEra340ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V3_4_0_45166, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1049));
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_PLAY_SPELL_VISUAL], Is.EqualTo(0x28FE));
            Assert.That(server[Opcode.SMSG_SEASON_INFO], Is.EqualTo(0x25BF));
            Assert.That(server[Opcode.SMSG_SOR_START_EXPERIENCE_INCOMPLETE], Is.EqualTo(0x25D9));
            Assert.That(server[Opcode.SMSG_ENABLE_BARBER_SHOP], Is.EqualTo(0x26B9));
            Assert.That(server[Opcode.SMSG_CONFIRM_BARBERS_CHOICE], Is.EqualTo(0x26BA));
            Assert.That(server[Opcode.SMSG_BARBER_SHOP_RESULT], Is.EqualTo(0x26BB));
            Assert.That(server[Opcode.SMSG_PROPOSE_LEVEL_GRANT], Is.EqualTo(0x26DA));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_PENDING_SALES_RESULT], Is.EqualTo(0x26F1));
            Assert.That(server[Opcode.SMSG_REFER_A_FRIEND_EXPIRED], Is.EqualTo(0x271F));
            Assert.That(server[Opcode.SMSG_GROUP_REQUEST_DECLINE], Is.EqualTo(0x2791));
            Assert.That(server[Opcode.SMSG_SUGGEST_INVITE_INFORM], Is.EqualTo(0x2796));
            Assert.That(server[Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION], Is.EqualTo(0x2847));
            Assert.That(server[Opcode.SMSG_MOVEMENT_ENFORCEMENT_ALERT], Is.EqualTo(0x2848));
            Assert.That(server[Opcode.SMSG_PREPOPULATE_NAME_CACHE], Is.EqualTo(0x284B));
            Assert.That(server[Opcode.SMSG_RETURN_RECRUITING_CLUBS], Is.EqualTo(0x284E));
            Assert.That(server[Opcode.SMSG_RETURN_APPLICANT_LIST], Is.EqualTo(0x284F));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_RESPONSE_CHARACTER_APPLICATION_LIST], Is.EqualTo(0x2850));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_UPDATE_APPLICATIONS], Is.EqualTo(0x2851));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_ERROR_MESSAGE], Is.EqualTo(0x2852));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST], Is.EqualTo(0x2853));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_RESPONSE_POST_RECRUITMENT_MESSAGE], Is.EqualTo(0x2854));
            Assert.That(server[Opcode.SMSG_CLUB_FINDER_GET_CLUB_POSTING_IDS_RESPONSE], Is.EqualTo(0x2855));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_RESULT], Is.EqualTo(0x285B));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_READY_CHECK], Is.EqualTo(0x285C));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_READY_CHECK_RESPONSE], Is.EqualTo(0x285D));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_OWNER_ITEMS_RESULT], Is.EqualTo(0x287E));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_BIDDER_ITEMS_RESULT], Is.EqualTo(0x287F));
            Assert.That(server[Opcode.SMSG_BATTLE_PAY_DISTRIBUTION_ASSIGN_VAS_RESPONSE], Is.EqualTo(0x288A));
            Assert.That(server[Opcode.SMSG_SOCIAL_CONTRACT_REQUEST_RESPONSE], Is.EqualTo(0x288C));
            Assert.That(server.ContainsKey(Opcode.SMSG_BROADCAST_SUMMON_CAST), Is.False);
            Assert.That(server.ContainsKey(Opcode.SMSG_BROADCAST_SUMMON_RESPONSE), Is.False);
            Assert.That(server.ContainsKey(Opcode.SMSG_AUCTION_LIST_OWNED_ITEMS_RESULT), Is.False);
            Assert.That(server.ContainsKey(Opcode.SMSG_AUCTION_LIST_BIDDED_ITEMS_RESULT), Is.False);
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x2932));
            Assert.That(server[Opcode.SMSG_PVP_LOG_DATA], Is.EqualTo(0x2934));
            Assert.That(server[Opcode.SMSG_REQUEST_PVP_BRAWL_INFO_RESPONSE], Is.EqualTo(0x2939));
            Assert.That(server[Opcode.SMSG_REQUEST_SCHEDULED_PVP_INFO_RESPONSE], Is.EqualTo(0x293A));
            Assert.That(server[Opcode.SMSG_LF_GUILD_POST], Is.EqualTo(0x29CD));
            Assert.That(server[Opcode.SMSG_LF_GUILD_BROWSE], Is.EqualTo(0x29CE));
            Assert.That(server[Opcode.SMSG_LF_GUILD_RECRUITS], Is.EqualTo(0x29CF));
            Assert.That(server[Opcode.SMSG_LF_GUILD_COMMAND_RESULT], Is.EqualTo(0x29D0));
            Assert.That(server[Opcode.SMSG_LF_GUILD_APPLICATIONS], Is.EqualTo(0x29D1));
            Assert.That(server[Opcode.SMSG_LF_GUILD_APPLICANT_LIST_CHANGED], Is.EqualTo(0x29D5));
            Assert.That(server[Opcode.SMSG_LF_GUILD_APPLICATIONS_LIST_CHANGED], Is.EqualTo(0x29D6));
            Assert.That(server[Opcode.SMSG_QUEST_ITEM_USABILITY_RESPONSE], Is.EqualTo(0x2A82));
            Assert.That(server[Opcode.SMSG_CHAT_REGIONAL_SERVICE_STATUS], Is.EqualTo(0x2BC5));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x2C60));
            Assert.That(server[Opcode.SMSG_PLAYER_BATTLEFIELD_AUTO_QUEUE], Is.EqualTo(0x301C));
            Assert.That(server[Opcode.SMSG_PLAYER_WORLD_PVP_QUEUE], Is.EqualTo(0x301D));
            Assert.That(server[Opcode.SMSG_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C1A));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C20));
            Assert.That(server[Opcode.SMSG_AURA_UPDATE], Is.EqualTo(0x2C22));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C23));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C30));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C33));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C34));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C35));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C38));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3F));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C53));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C55));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C57));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C58));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x2C4F));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x2C50));
            Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x269D));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x269E));
            Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x258C));
            Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26C1));
        }

        [Test]
        public void TestClassicEra341ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V3_4_1_47014, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1072));
            Assert.That(server[Opcode.SMSG_AURA_UPDATE], Is.EqualTo(0x2C22));
            Assert.That(server[Opcode.SMSG_AUTH_CHALLENGE], Is.EqualTo(0x3048));
            Assert.That(server[Opcode.SMSG_UPDATE_OBJECT], Is.EqualTo(0x27D1));
            Assert.That(server[Opcode.SMSG_BREAK_TARGET], Is.EqualTo(0x293B));
            Assert.That(server[Opcode.SMSG_COMBAT_EVENT_FAILED], Is.EqualTo(0x293E));
            Assert.That(server[Opcode.SMSG_DUEL_REQUESTED], Is.EqualTo(0x293F));
            Assert.That(server[Opcode.SMSG_DUEL_ARRANGED], Is.EqualTo(0x2940));
            Assert.That(server[Opcode.SMSG_DUEL_OUT_OF_BOUNDS], Is.EqualTo(0x2941));
            Assert.That(server[Opcode.SMSG_DUEL_IN_BOUNDS], Is.EqualTo(0x2942));
            Assert.That(server[Opcode.SMSG_DUEL_COUNTDOWN], Is.EqualTo(0x2943));
            Assert.That(server[Opcode.SMSG_DUEL_COMPLETE], Is.EqualTo(0x2944));
            Assert.That(server[Opcode.SMSG_DUEL_WINNER], Is.EqualTo(0x2945));
            Assert.That(server[Opcode.SMSG_CAN_DUEL_RESULT], Is.EqualTo(0x2946));
            Assert.That(server[Opcode.SMSG_CLEAR_TARGET], Is.EqualTo(0x2947));
            Assert.That(server[Opcode.SMSG_RESET_RANGED_COMBAT_TIMER], Is.EqualTo(0x2948));
            Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x2949));
            Assert.That(server[Opcode.SMSG_CANCEL_COMBAT], Is.EqualTo(0x294A));
            Assert.That(server[Opcode.SMSG_ATTACK_SWING_ERROR], Is.EqualTo(0x294B));
            Assert.That(server[Opcode.SMSG_ATTACK_SWING_LANDED_LOG], Is.EqualTo(0x294C));
            Assert.That(server[Opcode.SMSG_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C1A));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C20));
            Assert.That(server[Opcode.SMSG_AURA_UPDATE], Is.EqualTo(0x2C22));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C23));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C30));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C33));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C34));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C35));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C38));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3F));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C53));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C55));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C57));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C58));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x2C4C));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x2C4D));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x2C60));
            Assert.That(server[Opcode.SMSG_RESTART_GLOBAL_COOLDOWN], Is.EqualTo(0x2C61));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5F));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x2C4F));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x2C50));

            Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x258C));
            Assert.That(server[Opcode.SMSG_ARCHAEOLOGY_SURVERY_CAST], Is.EqualTo(0x2588));
            Assert.That(server[Opcode.SMSG_CHECK_CHARACTER_NAME_AVAILABILITY_RESULT], Is.EqualTo(0x2584));
            Assert.That(server.ContainsKey(Opcode.SMSG_TALENT_GROUP_ROLE_CHANGED), Is.False);

            Assert.That(server[Opcode.SMSG_SPECIAL_MOUNT_ANIM], Is.EqualTo(0x26A1));
            Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x26A2));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x26A3));
            Assert.That(server[Opcode.SMSG_GM_TICKET_SYSTEM_STATUS], Is.EqualTo(0x26A4));
            Assert.That(server[Opcode.SMSG_GM_TICKET_CASE_STATUS], Is.EqualTo(0x26A5));
            Assert.That(server[Opcode.SMSG_SET_DUNGEON_DIFFICULTY], Is.EqualTo(0x26A6));
            Assert.That(server[Opcode.SMSG_WHO_IS], Is.EqualTo(0x26A7));
            Assert.That(server[Opcode.SMSG_WEATHER], Is.EqualTo(0x26A8));
            Assert.That(server[Opcode.SMSG_COMPLAINT_RESULT], Is.EqualTo(0x26AD));

            Assert.That(server[Opcode.SMSG_CONTACT_LIST], Is.EqualTo(0x278E));
            Assert.That(server[Opcode.SMSG_FRIEND_STATUS], Is.EqualTo(0x278F));
            Assert.That(server[Opcode.SMSG_CHARACTER_OBJECT_TEST_RESPONSE], Is.EqualTo(0x2790));
            Assert.That(server[Opcode.SMSG_BATTLENET_CHALLENGE_START], Is.EqualTo(0x2791));
            Assert.That(server[Opcode.SMSG_BATTLENET_CHALLENGE_ABORT], Is.EqualTo(0x2792));
            Assert.That(server[Opcode.SMSG_UPDATE_TASK_PROGRESS], Is.EqualTo(0x2793));
            Assert.That(server[Opcode.SMSG_SET_ALL_TASK_PROGRESS], Is.EqualTo(0x2794));
            Assert.That(server[Opcode.SMSG_SET_TASK_COMPLETE], Is.EqualTo(0x2795));
            Assert.That(server[Opcode.SMSG_GROUP_DECLINE], Is.EqualTo(0x2796));
            Assert.That(server[Opcode.SMSG_GROUP_REQUEST_DECLINE], Is.EqualTo(0x2797));
            Assert.That(server[Opcode.SMSG_GROUP_UNINVITE], Is.EqualTo(0x2798));
            Assert.That(server[Opcode.SMSG_GROUP_DESTROYED], Is.EqualTo(0x2799));
            Assert.That(server[Opcode.SMSG_GROUP_AUTO_KICK], Is.EqualTo(0x279A));
            Assert.That(server[Opcode.SMSG_PARTY_COMMAND_RESULT], Is.EqualTo(0x279B));
            Assert.That(server[Opcode.SMSG_SUGGEST_INVITE_INFORM], Is.EqualTo(0x279C));
            Assert.That(server[Opcode.SMSG_GOSSIP_POI], Is.EqualTo(0x279D));
            Assert.That(server[Opcode.SMSG_OPEN_SHIPMENT_NPC_FROM_GOSSIP], Is.EqualTo(0x279F));
            Assert.That(server[Opcode.SMSG_GET_LANDING_PAGE_SHIPMENTS_RESPONSE], Is.EqualTo(0x27A5));
            Assert.That(server[Opcode.SMSG_READ_ITEM_RESULT_FAILED], Is.EqualTo(0x27AE));
            Assert.That(server[Opcode.SMSG_SCENARIO_VACATE], Is.EqualTo(0x27AF));
            Assert.That(server[Opcode.SMSG_SHOW_MAILBOX], Is.EqualTo(0x27B0));
            Assert.That(server[Opcode.SMSG_REPLACE_TROPHY_RESPONSE], Is.EqualTo(0x27CA));
            Assert.That(server[Opcode.SMSG_ITEM_COOLDOWN], Is.EqualTo(0x27CD));
            Assert.That(server[Opcode.SMSG_DAMAGE_CALC_LOG], Is.EqualTo(0x27CE));
            Assert.That(server[Opcode.SMSG_EMOTE], Is.EqualTo(0x27CF));
            Assert.That(server[Opcode.SMSG_TRIGGER_CINEMATIC], Is.EqualTo(0x27D0));
            Assert.That(server[Opcode.SMSG_SCENARIO_COMPLETED], Is.EqualTo(0x27F4));
            Assert.That(server[Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION], Is.EqualTo(0x284D));
            Assert.That(server[Opcode.SMSG_PREPOPULATE_NAME_CACHE], Is.EqualTo(0x2851));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_READY_CHECK_RESPONSE], Is.EqualTo(0x2863));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_ITEMS_RESULT], Is.EqualTo(0x286A));
            Assert.That(server[Opcode.SMSG_ACCOUNT_CRITERIA_UPDATE], Is.EqualTo(0x286F));
            Assert.That(server[Opcode.SMSG_SYNC_WOW_ENTITLEMENTS], Is.EqualTo(0x2872));
            Assert.That(server[Opcode.SMSG_LATENCY_REPORT_PING], Is.EqualTo(0x288C));
            Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_LOBBY_ACQUIRED_SERVER], Is.EqualTo(0x2895));
            Assert.That(server[Opcode.SMSG_SOCIAL_CONTRACT_REQUEST_RESPONSE], Is.EqualTo(0x2898));
            Assert.That(server.ContainsKey(Opcode.SMSG_NEW_DATA_BUILD), Is.False);
            Assert.That(server.ContainsKey(Opcode.SMSG_GET_REALM_HIDDEN_RESULT), Is.False);
            Assert.That(server[Opcode.SMSG_LOGOUT_COMPLETE], Is.EqualTo(0x2686));
            Assert.That(server[Opcode.SMSG_TEXT_EMOTE], Is.EqualTo(0x267C));
            Assert.That(server[Opcode.SMSG_SET_TIME_ZONE_INFORMATION], Is.EqualTo(0x2679));
            Assert.That(server[Opcode.SMSG_SHOW_BANK], Is.EqualTo(0x2681));
            Assert.That(server[Opcode.SMSG_UPDATE_TALENT_DATA], Is.EqualTo(0x25D8));
            Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26C6));
            Assert.That(server[Opcode.SMSG_PET_ADDED], Is.EqualTo(0x2597));
            Assert.That(server[Opcode.SMSG_PET_STABLE_LIST], Is.EqualTo(0x2598));
            Assert.That(server[Opcode.SMSG_PRELOAD_WORLD], Is.EqualTo(0x259B));
            Assert.That(server[Opcode.SMSG_CANCEL_PRELOAD_WORLD], Is.EqualTo(0x259C));
            Assert.That(server[Opcode.SMSG_SEASON_INFO], Is.EqualTo(0x25C2));
            Assert.That(server.ContainsKey(Opcode.SMSG_PVP_SEASON), Is.False);
            Assert.That(server.ContainsKey(Opcode.SMSG_ACCOUNT_MOUNT_REMOVED), Is.False);
        }

        [Test]
        public void TestClassicEra342ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V3_4_2_50129, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1160));
            Assert.That(server[Opcode.SMSG_AURA_UPDATE], Is.EqualTo(0x2C1F));
            Assert.That(server[Opcode.SMSG_AUTH_CHALLENGE], Is.EqualTo(0x3048));
            Assert.That(server[Opcode.SMSG_UPDATE_OBJECT], Is.EqualTo(0x27D1));
            Assert.That(server[Opcode.SMSG_BREAK_TARGET], Is.EqualTo(0x293B));
            Assert.That(server[Opcode.SMSG_COMBAT_EVENT_FAILED], Is.EqualTo(0x293E));
            Assert.That(server[Opcode.SMSG_DUEL_REQUESTED], Is.EqualTo(0x293F));
            Assert.That(server[Opcode.SMSG_DUEL_ARRANGED], Is.EqualTo(0x2940));
            Assert.That(server[Opcode.SMSG_DUEL_OUT_OF_BOUNDS], Is.EqualTo(0x2941));
            Assert.That(server[Opcode.SMSG_DUEL_IN_BOUNDS], Is.EqualTo(0x2942));
            Assert.That(server[Opcode.SMSG_DUEL_COUNTDOWN], Is.EqualTo(0x2943));
            Assert.That(server[Opcode.SMSG_DUEL_COMPLETE], Is.EqualTo(0x2944));
            Assert.That(server[Opcode.SMSG_DUEL_WINNER], Is.EqualTo(0x2945));
            Assert.That(server[Opcode.SMSG_CAN_DUEL_RESULT], Is.EqualTo(0x2946));
            Assert.That(server[Opcode.SMSG_CLEAR_TARGET], Is.EqualTo(0x2947));
            Assert.That(server[Opcode.SMSG_RESET_RANGED_COMBAT_TIMER], Is.EqualTo(0x2948));
            Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x2949));
            Assert.That(server[Opcode.SMSG_CANCEL_COMBAT], Is.EqualTo(0x294A));
            Assert.That(server[Opcode.SMSG_ATTACK_SWING_ERROR], Is.EqualTo(0x294B));
            Assert.That(server[Opcode.SMSG_ATTACK_SWING_LANDED_LOG], Is.EqualTo(0x294C));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C1D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C20));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C2D));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C30));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C31));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C32));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C35));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3C));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C50));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C52));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C54));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C55));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5C));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x2C5D));

            Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x258C));
            Assert.That(server[Opcode.SMSG_ARCHAEOLOGY_SURVERY_CAST], Is.EqualTo(0x2588));
            Assert.That(server[Opcode.SMSG_CHECK_CHARACTER_NAME_AVAILABILITY_RESULT], Is.EqualTo(0x2584));
            Assert.That(server.ContainsKey(Opcode.SMSG_TALENT_GROUP_ROLE_CHANGED), Is.False);

            Assert.That(server[Opcode.SMSG_SPECIAL_MOUNT_ANIM], Is.EqualTo(0x26A1));
            Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x26A2));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x26A3));
            Assert.That(server[Opcode.SMSG_GM_TICKET_SYSTEM_STATUS], Is.EqualTo(0x26A4));
            Assert.That(server[Opcode.SMSG_GM_TICKET_CASE_STATUS], Is.EqualTo(0x26A5));
            Assert.That(server[Opcode.SMSG_SET_DUNGEON_DIFFICULTY], Is.EqualTo(0x26A6));
            Assert.That(server[Opcode.SMSG_WHO_IS], Is.EqualTo(0x26A7));
            Assert.That(server[Opcode.SMSG_WEATHER], Is.EqualTo(0x26A8));
            Assert.That(server[Opcode.SMSG_COMPLAINT_RESULT], Is.EqualTo(0x26AD));

            Assert.That(server[Opcode.SMSG_CONTACT_LIST], Is.EqualTo(0x278E));
            Assert.That(server[Opcode.SMSG_FRIEND_STATUS], Is.EqualTo(0x278F));
            Assert.That(server[Opcode.SMSG_CHARACTER_OBJECT_TEST_RESPONSE], Is.EqualTo(0x2790));
            Assert.That(server[Opcode.SMSG_BATTLENET_CHALLENGE_START], Is.EqualTo(0x2791));
            Assert.That(server[Opcode.SMSG_BATTLENET_CHALLENGE_ABORT], Is.EqualTo(0x2792));
            Assert.That(server[Opcode.SMSG_UPDATE_TASK_PROGRESS], Is.EqualTo(0x2793));
            Assert.That(server[Opcode.SMSG_SET_ALL_TASK_PROGRESS], Is.EqualTo(0x2794));
            Assert.That(server[Opcode.SMSG_SET_TASK_COMPLETE], Is.EqualTo(0x2795));
            Assert.That(server[Opcode.SMSG_GROUP_DECLINE], Is.EqualTo(0x2796));
            Assert.That(server[Opcode.SMSG_GROUP_REQUEST_DECLINE], Is.EqualTo(0x2797));
            Assert.That(server[Opcode.SMSG_GROUP_UNINVITE], Is.EqualTo(0x2798));
            Assert.That(server[Opcode.SMSG_GROUP_DESTROYED], Is.EqualTo(0x2799));
            Assert.That(server[Opcode.SMSG_GROUP_AUTO_KICK], Is.EqualTo(0x279A));
            Assert.That(server[Opcode.SMSG_PARTY_COMMAND_RESULT], Is.EqualTo(0x279B));
            Assert.That(server[Opcode.SMSG_SUGGEST_INVITE_INFORM], Is.EqualTo(0x279C));
            Assert.That(server[Opcode.SMSG_GOSSIP_POI], Is.EqualTo(0x279D));
            Assert.That(server[Opcode.SMSG_OPEN_SHIPMENT_NPC_FROM_GOSSIP], Is.EqualTo(0x279F));
            Assert.That(server[Opcode.SMSG_GET_LANDING_PAGE_SHIPMENTS_RESPONSE], Is.EqualTo(0x27A5));
            Assert.That(server[Opcode.SMSG_READ_ITEM_RESULT_FAILED], Is.EqualTo(0x27AE));
            Assert.That(server[Opcode.SMSG_SCENARIO_VACATE], Is.EqualTo(0x27AF));
            Assert.That(server[Opcode.SMSG_SHOW_MAILBOX], Is.EqualTo(0x27B0));
            Assert.That(server[Opcode.SMSG_REPLACE_TROPHY_RESPONSE], Is.EqualTo(0x27CA));
            Assert.That(server[Opcode.SMSG_ITEM_COOLDOWN], Is.EqualTo(0x27CD));
            Assert.That(server[Opcode.SMSG_DAMAGE_CALC_LOG], Is.EqualTo(0x27CE));
            Assert.That(server[Opcode.SMSG_EMOTE], Is.EqualTo(0x27CF));
            Assert.That(server[Opcode.SMSG_TRIGGER_CINEMATIC], Is.EqualTo(0x27D0));
            Assert.That(server[Opcode.SMSG_SCENARIO_COMPLETED], Is.EqualTo(0x27F4));
            Assert.That(server[Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION], Is.EqualTo(0x284C));
            Assert.That(server[Opcode.SMSG_PREPOPULATE_NAME_CACHE], Is.EqualTo(0x2850));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_READY_CHECK_RESPONSE], Is.EqualTo(0x2862));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_ITEMS_RESULT], Is.EqualTo(0x2869));
            Assert.That(server[Opcode.SMSG_ACCOUNT_CRITERIA_UPDATE], Is.EqualTo(0x286E));
            Assert.That(server[Opcode.SMSG_SYNC_WOW_ENTITLEMENTS], Is.EqualTo(0x2871));
            Assert.That(server[Opcode.SMSG_LATENCY_REPORT_PING], Is.EqualTo(0x288A));
            Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_LOBBY_ACQUIRED_SERVER], Is.EqualTo(0x2893));
            Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_PARTY_INFO], Is.EqualTo(0x2894));
            Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_RECEIVE_INVITE], Is.EqualTo(0x2896));
            Assert.That(server[Opcode.SMSG_SOCIAL_CONTRACT_REQUEST_RESPONSE], Is.EqualTo(0x2898));
            Assert.That(server[Opcode.SMSG_ACCOUNT_EXPORT_RESPONSE], Is.EqualTo(0x28AD));
            Assert.That(server[Opcode.SMSG_SPECTATE_PLAYER], Is.EqualTo(0x28AF));
            Assert.That(server[Opcode.SMSG_SPECTATE_END], Is.EqualTo(0x28B0));
            Assert.That(server.ContainsKey(Opcode.SMSG_NEW_DATA_BUILD), Is.False);
            Assert.That(server.ContainsKey(Opcode.SMSG_GET_REALM_HIDDEN_RESULT), Is.False);
            Assert.That(server[Opcode.SMSG_LOGOUT_COMPLETE], Is.EqualTo(0x2686));
            Assert.That(server[Opcode.SMSG_TEXT_EMOTE], Is.EqualTo(0x267C));
            Assert.That(server[Opcode.SMSG_SET_TIME_ZONE_INFORMATION], Is.EqualTo(0x2679));
            Assert.That(server[Opcode.SMSG_SHOW_BANK], Is.EqualTo(0x2681));
            Assert.That(server[Opcode.SMSG_UPDATE_TALENT_DATA], Is.EqualTo(0x25D9));
            Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26C6));
            Assert.That(server[Opcode.SMSG_PET_ADDED], Is.EqualTo(0x2597));
            Assert.That(server[Opcode.SMSG_PET_STABLE_LIST], Is.EqualTo(0x2598));
            Assert.That(server[Opcode.SMSG_PRELOAD_WORLD], Is.EqualTo(0x259B));
            Assert.That(server[Opcode.SMSG_CANCEL_PRELOAD_WORLD], Is.EqualTo(0x259C));
            Assert.That(server[Opcode.SMSG_SEASON_INFO], Is.EqualTo(0x25C3));
            Assert.That(server[Opcode.SMSG_ACCOUNT_MOUNT_REMOVED], Is.EqualTo(0x25B2));
            Assert.That(server.ContainsKey(Opcode.SMSG_PVP_SEASON), Is.False);
        }

        [Test]
        public void TestClassicEra343ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V3_4_3_51666, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1158));
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_PLAY_SPELL_VISUAL], Is.EqualTo(0x28FE));
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_UPDATE_DECAL_PROPERTIES], Is.EqualTo(0x28FF));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x2932));
            Assert.That(server[Opcode.SMSG_REQUEST_PVP_BRAWL_INFO_RESPONSE], Is.EqualTo(0x293A));
            Assert.That(server[Opcode.SMSG_REQUEST_SCHEDULED_PVP_INFO_RESPONSE], Is.EqualTo(0x293B));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_SET_STATE], Is.EqualTo(0x2954));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_COMPLETE], Is.EqualTo(0x2955));
            Assert.That(server[Opcode.SMSG_GET_GARRISON_INFO_RESULT], Is.EqualTo(0x295E));
            Assert.That(server[Opcode.SMSG_GARRISON_AUTO_TROOP_MIN_LEVEL_UPDATE_RESULT], Is.EqualTo(0x29AF));
            Assert.That(server[Opcode.SMSG_QUERY_REALM_GUILD_MASTER_INFO_RESPONSE], Is.EqualTo(0x29E7));
            Assert.That(server[Opcode.SMSG_QUERY_GUILD_FOLLOW_INFO_RESPONSE], Is.EqualTo(0x29E8));
            Assert.That(server[Opcode.SMSG_RESET_QUEST_POI], Is.EqualTo(0x2AA0));
            Assert.That(server[Opcode.SMSG_COVENANT_CALLINGS_AVAILABILITY_RESPONSE], Is.EqualTo(0x2AA3));
            Assert.That(server[Opcode.SMSG_GOSSIP_REFRESH_OPTIONS], Is.EqualTo(0x2AA6));
            Assert.That(server[Opcode.SMSG_CHAT_REGIONAL_SERVICE_STATUS], Is.EqualTo(0x2BC6));
            Assert.That(server[Opcode.SMSG_CHAT_CAN_LOCAL_WHISPER_TARGET_RESPONSE], Is.EqualTo(0x2BCB));
            Assert.That(server[Opcode.SMSG_REMOVE_SPELL_FROM_ACTION_BAR], Is.EqualTo(0x2C4F));
            Assert.That(server[Opcode.SMSG_RESTART_GLOBAL_COOLDOWN], Is.EqualTo(0x2C5E));
            Assert.That(server[Opcode.SMSG_MOVE_ADD_IMPULSE], Is.EqualTo(0x2E32));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_LAUNCH_SPEED_COEFFICIENT], Is.EqualTo(0x2E42));
            Assert.That(server[Opcode.SMSG_PLAYER_CHOICE_DISPLAY_ERROR], Is.EqualTo(0x2FFD));
            Assert.That(server[Opcode.SMSG_PLAYER_TABARD_VENDOR_ACTIVATE], Is.EqualTo(0x3007));
            Assert.That(server[Opcode.SMSG_PLAYER_AZERITE_ITEM_GAINS], Is.EqualTo(0x3013));
            Assert.That(server[Opcode.SMSG_PLAYER_SHOW_PARTY_POSE_UI], Is.EqualTo(0x301F));
            Assert.That(server[Opcode.SMSG_CLEAR_RESURRECT], Is.EqualTo(0x257F));
            Assert.That(server[Opcode.SMSG_CHECK_CHARACTER_NAME_AVAILABILITY_RESULT], Is.EqualTo(0x2584));
            Assert.That(server[Opcode.SMSG_FORCE_RANDOM_TRANSMOG_TOAST], Is.EqualTo(0x25B2));
            Assert.That(server[Opcode.SMSG_ACCOUNT_TRANSMOG_UPDATE], Is.EqualTo(0x25B3));
            Assert.That(server[Opcode.SMSG_ACCOUNT_TRANSMOG_SET_FAVORITES_UPDATE], Is.EqualTo(0x25B4));
            Assert.That(server[Opcode.SMSG_SEASON_INFO], Is.EqualTo(0x25C1));
            Assert.That(server.ContainsKey(Opcode.SMSG_PVP_SEASON), Is.False);
            Assert.That(server[Opcode.SMSG_PET_BATTLE_REQUEST_FAILED], Is.EqualTo(0x25F9));
            Assert.That(server[Opcode.SMSG_PET_BATTLE_MAX_GAME_LENGTH_WARNING], Is.EqualTo(0x2603));
            Assert.That(server[Opcode.SMSG_SHOW_BANK], Is.EqualTo(0x267F));
            Assert.That(server[Opcode.SMSG_OPEN_SHIPMENT_NPC_FROM_GOSSIP], Is.EqualTo(0x279A));
            Assert.That(server[Opcode.SMSG_REPLACE_TROPHY_RESPONSE], Is.EqualTo(0x27C5));
            Assert.That(server[Opcode.SMSG_ADVENTURE_MAP_OPEN_NPC], Is.EqualTo(0x27F6));
            Assert.That(server[Opcode.SMSG_RUNEFORGE_LEGENDARY_CRAFTING_OPEN_NPC], Is.EqualTo(0x2800));
            Assert.That(server[Opcode.SMSG_RETURN_RECRUITING_CLUBS], Is.EqualTo(0x284D));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_RESULT], Is.EqualTo(0x285A));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_INFO_RESPONSE], Is.EqualTo(0x286D));
            Assert.That(server[Opcode.SMSG_WEEKLY_REWARDS_RESULT], Is.EqualTo(0x2874));
            Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_LOBBY_ACQUIRED_SERVER], Is.EqualTo(0x288D));
            Assert.That(server[Opcode.SMSG_SPECTATE_PLAYER], Is.EqualTo(0x28A9));
            Assert.That(server[Opcode.SMSG_SPECTATE_END], Is.EqualTo(0x28AA));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C1D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C20));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C2D));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C30));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C31));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C32));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C35));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3C));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C50));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C52));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C54));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C55));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5C));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x2C5D));
            Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x26A0));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x26A1));
            Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x2588));
            Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26C4));
        }

        [Test]
        public void TestClassicEra1153ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_3_55515, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C1D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C22));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C2F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C32));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C33));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C34));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C37));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C52));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C54));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C56));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C57));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x2C5F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x002C29));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x002C2A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x002C2B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x002C2D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x002C35));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x002C36));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x002C4B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x002C4C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x002C4D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x002C4E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x002C4F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x002C53));
        }

        [Test]
        public void TestClassicEra1154ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_4_56738, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAMES_RESPONSE], Is.EqualTo(0x301D));
            Assert.That(server.ContainsKey(Opcode.SMSG_PLAYER_WORLD_PVP_QUEUE), Is.False);
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID_RESPONSE], Is.EqualTo(0x3002));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x002C15));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x002C16));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x002C17));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x002C1D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x002C22));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x002C2F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x002C32));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x002C33));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x002C34));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x002C37));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x002C3E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x002C52));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x002C54));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x002C56));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x002C57));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x002C5E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x002C5F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x002C29));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x002C2A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x002C2B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x002C2D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x002C35));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x002C36));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x002C4B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x002C4C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x002C4D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x002C4E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x002C4F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x002C53));
        }

        [Test]
        public void TestClassicEra1155ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_5_57638, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1203));
            Assert.That(server[Opcode.SMSG_AUTH_CHALLENGE], Is.EqualTo(0x420000));
            Assert.That(server[Opcode.SMSG_AUTH_RESPONSE], Is.EqualTo(0x3B0001));
            Assert.That(server[Opcode.SMSG_LOOT_RESPONSE], Is.EqualTo(0x3B00B0));
            Assert.That(server[Opcode.SMSG_AURA_UPDATE], Is.EqualTo(0x510011));
            Assert.That(server[Opcode.SMSG_QUERY_CREATURE_RESPONSE], Is.EqualTo(0x3F0006));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAMES_RESPONSE], Is.EqualTo(0x4E0025));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x510005));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x510006));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x510007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x51000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x510012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x51001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x510022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x510023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x510024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x510027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x51002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x510042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x510044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x510046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x510047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x51004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x51004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x510019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x51001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x51001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x51001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x510025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x510026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x51003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x51003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x51003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x51003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x51003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x510043));
        }

        [Test]
        public void TestClassicEra1156ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_6_58797, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1210));
            Assert.That(server[Opcode.SMSG_AUTH_CHALLENGE], Is.EqualTo(0x420000));
            Assert.That(server[Opcode.SMSG_AUTH_RESPONSE], Is.EqualTo(0x3B0001));
            Assert.That(server[Opcode.SMSG_LOOT_RESPONSE], Is.EqualTo(0x3B00B0));
            Assert.That(server[Opcode.SMSG_AURA_UPDATE], Is.EqualTo(0x510011));
            Assert.That(server[Opcode.SMSG_QUERY_CREATURE_RESPONSE], Is.EqualTo(0x3F0006));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAMES_RESPONSE], Is.EqualTo(0x4E0025));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x510005));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x510006));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x510007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x51000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x510012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x51001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x510022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x510023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x510024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x510027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x51002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x510042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x510044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x510046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x510047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x51004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x51004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x510019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x51001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x51001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x51001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x510025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x510026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x51003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x51003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x51003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x51003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x51003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x510043));
        }

        [Test]
        public void TestClassicEra1157ServerOpcodeMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_7_60000, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1113));
            Assert.That(server[Opcode.SMSG_AUTH_CHALLENGE], Is.EqualTo(0x430000));
            Assert.That(server[Opcode.SMSG_AUTH_RESPONSE], Is.EqualTo(0x3C0001));
            Assert.That(server[Opcode.SMSG_LOOT_RESPONSE], Is.EqualTo(0x3C00AF));
            Assert.That(server[Opcode.SMSG_LOOT_REMOVED], Is.EqualTo(0x3C00B0));
            Assert.That(server[Opcode.SMSG_LOOT_MONEY_NOTIFY], Is.EqualTo(0x3C00B7));
            Assert.That(server[Opcode.SMSG_RESPEC_WIPE_CONFIRM], Is.EqualTo(0x3C00AD));
            Assert.That(server[Opcode.SMSG_RANDOM_ROLL], Is.EqualTo(0x3C00CB));
            Assert.That(server[Opcode.SMSG_INSPECT_RESULT], Is.EqualTo(0x3C00CC));
            Assert.That(server[Opcode.SMSG_SCENARIO_POIS], Is.EqualTo(0x3C00CE));
            Assert.That(server[Opcode.SMSG_INSTANCE_INFO], Is.EqualTo(0x3C00CF));
            Assert.That(server[Opcode.SMSG_CONSOLE_WRITE], Is.EqualTo(0x3C00D0));
            Assert.That(server[Opcode.SMSG_ADD_BATTLENET_FRIEND_RESPONSE], Is.EqualTo(0x3C00D8));
            Assert.That(server[Opcode.SMSG_ADDON_LIST_REQUEST], Is.EqualTo(0x3C00DD));
            Assert.That(server[Opcode.SMSG_ACHIEVEMENT_EARNED], Is.EqualTo(0x3C00DE));
            Assert.That(server[Opcode.SMSG_ACCOUNT_DATA_TIMES], Is.EqualTo(0x3C01A8));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_PENDING_SALES_RESULT], Is.EqualTo(0x3C0193));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_OWNER_ITEMS_RESULT], Is.EqualTo(0x3C0301));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_BIDDER_ITEMS_RESULT], Is.EqualTo(0x3C0302));
            Assert.That(server[Opcode.SMSG_SEASON_INFO], Is.EqualTo(0x3C005B));
            Assert.That(server[Opcode.SMSG_UPDATE_TALENT_DATA], Is.EqualTo(0x3C0070));
            Assert.That(server[Opcode.SMSG_UPDATE_CLASSIC_TALENT_DATA], Is.EqualTo(0x3C0071));
            Assert.That(server[Opcode.SMSG_ACCOUNT_CRITERIA_UPDATE], Is.EqualTo(0x3C02ED));
            Assert.That(server[Opcode.SMSG_ACCOUNT_CHARACTER_CURRENCY_LISTS], Is.EqualTo(0x3C0339));
            Assert.That(server[Opcode.SMSG_WOW_LABS_NOTIFY_PLAYERS_MATCH_STATE_CHANGED], Is.EqualTo(0x3C031B));
            Assert.That(server[Opcode.SMSG_CHARACTER_LOGIN_FAILED], Is.EqualTo(0x3C01A3));
            Assert.That(server[Opcode.SMSG_COMMENTATOR_MAP_INFO], Is.EqualTo(0x3C01A5));
            Assert.That(server.ContainsKey(Opcode.SMSG_UPDATE_ACCOUNT_DATA_COMPLETE), Is.False);
            Assert.That(server[Opcode.SMSG_AURA_UPDATE], Is.EqualTo(0x520011));
            Assert.That(server[Opcode.SMSG_QUERY_CREATURE_RESPONSE], Is.EqualTo(0x400006));
            Assert.That(server[Opcode.SMSG_QUERY_PLAYER_NAMES_RESPONSE], Is.EqualTo(0x4F0026));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x520005));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x520006));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x520007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x52000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x520012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x52001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x520022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x520023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x520024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x520027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x52002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x520042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x520044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x520046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x520047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x52004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x52004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x520019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x52001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x52001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x52001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x520025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x520026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x52003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x52003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x52003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x52003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x52003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x520043));

            Assert.That(server[Opcode.SMSG_SPECIAL_MOUNT_ANIM], Is.EqualTo(0x3C013D));
            Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x3C013E));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x3C013F));
            Assert.That(server[Opcode.SMSG_GM_TICKET_SYSTEM_STATUS], Is.EqualTo(0x3C0140));
            Assert.That(server[Opcode.SMSG_WHO_IS], Is.EqualTo(0x3C0143));
            Assert.That(server[Opcode.SMSG_COMPLAINT_RESULT], Is.EqualTo(0x3C0149));
        }

        [Test]
        public void TestClassicEra1157ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_7_60000),
                Is.EqualTo(ClientVersionBuild.V1_15_7_60000));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_7_60000, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(685));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3B0001));
            Assert.That(client[Opcode.CMSG_PLAYER_LOGIN], Is.EqualTo(0x3A0016));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x350156));
            Assert.That(client[Opcode.CMSG_USE_ITEM], Is.EqualTo(0x350152));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x350084));
            Assert.That(client[Opcode.CMSG_AUCTION_REMOVE_ITEM], Is.EqualTo(0x360057));
            Assert.That(client[Opcode.CMSG_ALTER_APPEARANCE], Is.EqualTo(0x360089));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_SAY], Is.EqualTo(0x31001F));
        }

        [Test]
        public void TestClassicEra1158ServerOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_8_63829),
                Is.EqualTo(ClientVersionBuild.V1_15_8_63829));
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_8_63829, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1058));
            Assert.That(server[Opcode.SMSG_UPDATE_OBJECT], Is.EqualTo(0x4A0000));
            Assert.That(server[Opcode.SMSG_AURA_UPDATE], Is.EqualTo(0x510011));
            Assert.That(server[Opcode.SMSG_SPELL_GO], Is.EqualTo(0x510028));
            Assert.That(server[Opcode.SMSG_TEXT_EMOTE], Is.EqualTo(0x3A011C));
            Assert.That(server[Opcode.SMSG_CHAT], Is.EqualTo(0x3F0001));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x510005));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x510006));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x510007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x51000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x510012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x51001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x510022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x510023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x510024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x510027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x51002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x510042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x510044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x510046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x510047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x51004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x51004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x510019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x51001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x51001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x51001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x510025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x510026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x51003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x51003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x51003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x51003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x51003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x510043));
            Assert.That(server[Opcode.SMSG_MYTHIC_PLUS_NEW_WEEK_RECORD], Is.EqualTo(0x3A00B1));
            Assert.That(server[Opcode.SMSG_SCENARIO_POIS], Is.EqualTo(0x3A00D3));
            Assert.That(server[Opcode.SMSG_INSTANCE_INFO], Is.EqualTo(0x3A00D4));
            Assert.That(server[Opcode.SMSG_CONSOLE_WRITE], Is.EqualTo(0x3A00D5));
            Assert.That(server[Opcode.SMSG_ADD_BATTLENET_FRIEND_RESPONSE], Is.EqualTo(0x3A00DD));
            Assert.That(server[Opcode.SMSG_ADDON_LIST_REQUEST], Is.EqualTo(0x3A00E2));
            Assert.That(server[Opcode.SMSG_ACHIEVEMENT_EARNED], Is.EqualTo(0x3A00E3));
            Assert.That(server[Opcode.SMSG_CALENDAR_COMMAND_RESULT], Is.EqualTo(0x3A0140));
            Assert.That(server[Opcode.SMSG_SPECIAL_MOUNT_ANIM], Is.EqualTo(0x3A0141));
            Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x3A0142));
            Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x3A0143));
        }

        [Test]
        public void TestClassicEra1158StateSplitOpcodeMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_8_63829,
                ClientVersionBuild.V1_15_8_64057,
                ClientVersionBuild.V1_15_8_64130,
                ClientVersionBuild.V1_15_8_64272
            })
            {
                Assert.That(Opcodes.GetOpcodeDefiningBuild(build),
                    Is.EqualTo(ClientVersionBuild.V1_15_8_63829));
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server.Count, Is.EqualTo(1058));
                Assert.That(server[Opcode.SMSG_WOW_LABS_SET_PREDICTION_CIRCLE], Is.EqualTo(0x3A0326));
                Assert.That(server[Opcode.SMSG_AUCTION_DISABLE_NEW_POSTINGS], Is.EqualTo(0x3A032B));
                Assert.That(server[Opcode.SMSG_WOW_LABS_PARTY_ERROR], Is.EqualTo(0x3A032C));
                Assert.That(server[Opcode.SMSG_SPECTATE_PLAYER], Is.EqualTo(0x3A0331));
                Assert.That(server[Opcode.SMSG_SCENARIO_POIS], Is.EqualTo(0x3A00D3));
                Assert.That(server[Opcode.SMSG_INSTANCE_INFO], Is.EqualTo(0x3A00D4));
                Assert.That(server[Opcode.SMSG_CONSOLE_WRITE], Is.EqualTo(0x3A00D5));
                Assert.That(server[Opcode.SMSG_ADD_BATTLENET_FRIEND_RESPONSE], Is.EqualTo(0x3A00DD));
                Assert.That(server[Opcode.SMSG_ADDON_LIST_REQUEST], Is.EqualTo(0x3A00E2));
                Assert.That(server[Opcode.SMSG_ACHIEVEMENT_EARNED], Is.EqualTo(0x3A00E3));
                Assert.That(server[Opcode.SMSG_SPECIAL_MOUNT_ANIM], Is.EqualTo(0x3A0141));
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x3A0142));
                Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x3A0143));
            }

            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_8_64344,
                ClientVersionBuild.V1_15_8_64858,
                ClientVersionBuild.V1_15_8_64907,
                ClientVersionBuild.V1_15_8_65300,
                ClientVersionBuild.V1_15_8_65888,
                ClientVersionBuild.V1_15_8_65989,
                ClientVersionBuild.V1_15_8_66129,
                ClientVersionBuild.V1_15_8_66564
            })
            {
                Assert.That(Opcodes.GetOpcodeDefiningBuild(build),
                    Is.EqualTo(ClientVersionBuild.V1_15_8_64344));
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server.Count, Is.EqualTo(1058));
                Assert.That(server[Opcode.SMSG_WOW_LABS_SET_PREDICTION_CIRCLE], Is.EqualTo(0x3A0327));
                Assert.That(server[Opcode.SMSG_AUCTION_DISABLE_NEW_POSTINGS], Is.EqualTo(0x3A032C));
                Assert.That(server[Opcode.SMSG_WOW_LABS_PARTY_ERROR], Is.EqualTo(0x3A032D));
                Assert.That(server[Opcode.SMSG_SPECTATE_PLAYER], Is.EqualTo(0x3A0332));
                Assert.That(server[Opcode.SMSG_MYTHIC_PLUS_NEW_WEEK_RECORD], Is.EqualTo(0x3A00B2));
                Assert.That(server[Opcode.SMSG_SCENARIO_POIS], Is.EqualTo(0x3A00D4));
                Assert.That(server[Opcode.SMSG_INSTANCE_INFO], Is.EqualTo(0x3A00D5));
                Assert.That(server[Opcode.SMSG_CONSOLE_WRITE], Is.EqualTo(0x3A00D6));
                Assert.That(server[Opcode.SMSG_ADD_BATTLENET_FRIEND_RESPONSE], Is.EqualTo(0x3A00DE));
                Assert.That(server[Opcode.SMSG_ADDON_LIST_REQUEST], Is.EqualTo(0x3A00E3));
                Assert.That(server[Opcode.SMSG_ACHIEVEMENT_EARNED], Is.EqualTo(0x3A00E4));
                Assert.That(server[Opcode.SMSG_SPECIAL_MOUNT_ANIM], Is.EqualTo(0x3A0142));
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x3A0143));
                Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x3A0144));
            }
        }

        [Test]
        public void TestClassicEra1158ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_8_63829),
                Is.EqualTo(ClientVersionBuild.V1_15_8_63829));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_8_66564),
                Is.EqualTo(ClientVersionBuild.V1_15_8_64344));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_8_63829, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(665));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x390001));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x390004));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x33015B));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_SAY], Is.EqualTo(0x2F0023));
            Assert.That(client[Opcode.CMSG_USE_ITEM], Is.EqualTo(0x330157));
        }

        [Test]
        public void TestClassicEra341ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V3_4_1_47612),
                Is.EqualTo(ClientVersionBuild.V3_4_1_47014));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V3_4_1_49936),
                Is.EqualTo(ClientVersionBuild.V3_4_1_47014));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V3_4_1_47612, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(584));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3765));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x3768));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x329C));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_SAY], Is.EqualTo(0x37E7));
            Assert.That(client[Opcode.CMSG_USE_ITEM], Is.EqualTo(0x3298));
            Assert.That(client[Opcode.CMSG_LOOT_UNIT], Is.EqualTo(0x320F));
        }

        [Test]
        public void TestClassicEra1155ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_5_57638),
                Is.EqualTo(ClientVersionBuild.V1_15_5_57638));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_5_58555),
                Is.EqualTo(ClientVersionBuild.V1_15_5_57638));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_5_57638, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(631));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3A0001));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x3A0004));
            Assert.That(client[Opcode.CMSG_USE_EQUIPMENT_SET], Is.EqualTo(0x360001));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x340155));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_SAY], Is.EqualTo(0x30001F));
            Assert.That(client[Opcode.CMSG_USE_ITEM], Is.EqualTo(0x340151));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x340082));
            Assert.That(client[Opcode.CMSG_SPAWN_TRACKING_UPDATE], Is.EqualTo(0x340147));
            Assert.That(client[Opcode.CMSG_TRAITS_COMMIT_CONFIG], Is.EqualTo(0x3401BC));
            Assert.That(client[Opcode.CMSG_SHOWING_HELM], Is.EqualTo(0x3500FF));
            Assert.That(client[Opcode.CMSG_SHOWING_CLOAK], Is.EqualTo(0x350100));
            Assert.That(client[Opcode.CMSG_QUEST_GIVER_STATUS_TRACKED_QUERY], Is.EqualTo(0x350102));
        }

        [Test]
        public void TestClassicEra1156ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_6_58797),
                Is.EqualTo(ClientVersionBuild.V1_15_6_58797));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_6_59415),
                Is.EqualTo(ClientVersionBuild.V1_15_6_58797));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_6_58797, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(685));
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3A0001));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x3A0004));
            Assert.That(client[Opcode.CMSG_USE_EQUIPMENT_SET], Is.EqualTo(0x360001));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x340155));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x340084));
            Assert.That(client[Opcode.CMSG_USE_ITEM], Is.EqualTo(0x340151));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_SAY], Is.EqualTo(0x30001F));
        }

        [Test]
        public void TestClassicEra550ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_0_61735, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x520006));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x520005));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x520007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x52000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x520012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x52001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x520022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x520023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x520024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x520027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x52002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x520042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x520044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x520046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x520047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x52004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x52004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x520019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x52001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x52001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x52001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x520025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x520026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x52003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x52003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x52003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x52003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x52003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x520043));
        }

        [Test]
        public void TestClassicEra551ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_1_63311, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_UI_MAP_QUEST_LINES_RESPONSE], Is.EqualTo(0x4F0023));
            Assert.That(server[Opcode.SMSG_COVENANT_CALLINGS_AVAILABILITY_RESPONSE], Is.EqualTo(0x4F0024));
            Assert.That(server[Opcode.SMSG_GOSSIP_REFRESH_OPTIONS], Is.EqualTo(0x4F0027));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x510006));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x510005));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x510007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x51000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x510012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x51001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x510022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x510023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x510024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x510027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x51002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x510042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x510044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x510046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x510047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x51004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x51004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x510019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x51001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x51001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x51001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x510025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x510026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x51003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x51003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x51003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x51003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x51003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x510043));
            Assert.That(server[Opcode.SMSG_RESTART_GLOBAL_COOLDOWN], Is.EqualTo(0x510050));
        }

        [Test]
        public void TestClassicEra552ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_2_64068, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_UI_MAP_QUEST_LINES_RESPONSE], Is.EqualTo(0x4F0023));
            Assert.That(server[Opcode.SMSG_COVENANT_CALLINGS_AVAILABILITY_RESPONSE], Is.EqualTo(0x4F0024));
            Assert.That(server[Opcode.SMSG_GOSSIP_REFRESH_OPTIONS], Is.EqualTo(0x4F0027));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x510006));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x510005));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x510007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x51000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x510012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x51001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x510022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x510023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x510024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x510027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x51002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x510042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x510044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x510046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x510047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x51004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x51004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x510019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x51001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x51001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x51001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x510025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x510026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x51003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x51003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x51003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x51003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x51003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x510043));
            Assert.That(server[Opcode.SMSG_RESTART_GLOBAL_COOLDOWN], Is.EqualTo(0x510050));
        }

        [Test]
        public void TestClassicEra551ServerPvpMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_1_63311, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x400006));
            Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x400011));
            Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x400028));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x40002C));
        }

        [Test]
        public void TestClassicEra550552PetMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V5_5_0_61735,
                ClientVersionBuild.V5_5_0_62959
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x3C013F));
                Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x3C001F));
                Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x52003E));
                Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x52003F));
                Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x3C0163));
            }
            foreach (var build in new[]
            {
                ClientVersionBuild.V5_5_1_63311,
                ClientVersionBuild.V5_5_1_63698
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x3A0142));
                Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x3A001F));
                Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x51003E));
                Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x51003F));
                Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x3A0166));
            }
            foreach (var build in new[]
            {
                ClientVersionBuild.V5_5_2_64068,
                ClientVersionBuild.V5_5_2_64481
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x3A0143));
                Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x3A001F));
                Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x51003E));
                Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x51003F));
                Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x3A0167));
            }
        }

        [Test]
        public void TestClassicEra552ServerPvpMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_2_64068, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x400006));
            Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x400011));
            Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x400028));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x40002C));
        }

        [Test]
        public void TestClassicEra553ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V5_5_3_64802),
                Is.EqualTo(ClientVersionBuild.V5_5_3_64802));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V5_5_3_67509),
                Is.EqualTo(ClientVersionBuild.V5_5_3_64802));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_3_64802, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(740));
            Assert.That(client.ContainsKey(Opcode.CMSG_WARDEN3_DATA), Is.False);
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x390001));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x390004));
            Assert.That(client[Opcode.CMSG_NEUTRAL_PLAYER_SELECT_FACTION], Is.EqualTo(0x330082));
            Assert.That(client[Opcode.CMSG_USE_ITEM], Is.EqualTo(0x330158));
            Assert.That(client[Opcode.CMSG_SEND_CONTACT_LIST], Is.EqualTo(0x380109));
            Assert.That(client[Opcode.CMSG_ADD_FRIEND], Is.EqualTo(0x38010A));
            Assert.That(client[Opcode.CMSG_BATTLE_PAY_DISTRIBUTION_ASSIGN_VAS], Is.EqualTo(0x380170));
            Assert.That(client[Opcode.CMSG_CHAT_CHANNEL_PASSWORD], Is.EqualTo(0x2F0013));
            Assert.That(client[Opcode.CMSG_GUILD_SET_MEMBER_NOTE], Is.EqualTo(0x310013));
            Assert.That(client[Opcode.CMSG_USE_EQUIPMENT_SET], Is.EqualTo(0x350001));
            Assert.That(client[Opcode.CMSG_COMPLAINT], Is.EqualTo(0x38009A));
            Assert.That(client[Opcode.CMSG_CALENDAR_INVITE], Is.EqualTo(0x3800A0));
        }

        [Test]
        public void TestClassicEra553ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_3_64802, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_WOW_LABS_SET_PREDICTION_CIRCLE], Is.EqualTo(0x3A0327));
            Assert.That(server[Opcode.SMSG_AUCTION_DISABLE_NEW_POSTINGS], Is.EqualTo(0x3A032C));
            Assert.That(server[Opcode.SMSG_WOW_LABS_PARTY_ERROR], Is.EqualTo(0x3A032D));
            Assert.That(server[Opcode.SMSG_SPECTATE_PLAYER], Is.EqualTo(0x3A0332));
            Assert.That(server[Opcode.SMSG_LOOT_ROLL], Is.EqualTo(0x3A00BF));
            Assert.That(server[Opcode.SMSG_SET_PET_SPECIALIZATION], Is.EqualTo(0x3A00C6));
            Assert.That(server[Opcode.SMSG_BLACK_MARKET_BID_ON_ITEM_RESULT], Is.EqualTo(0x3A00C9));
            Assert.That(server[Opcode.SMSG_CONSOLE_WRITE], Is.EqualTo(0x3A00D6));
            Assert.That(server[Opcode.SMSG_RESURRECT_REQUEST], Is.EqualTo(0x3A0012));
            Assert.That(server[Opcode.SMSG_WAIT_QUEUE_UPDATE], Is.EqualTo(0x3A0002));
            Assert.That(server[Opcode.SMSG_REQUEST_CEMETERY_LIST_RESPONSE], Is.EqualTo(0x3A0026));
            Assert.That(server[Opcode.SMSG_TRADE_STATUS], Is.EqualTo(0x3A0017));
            Assert.That(server[Opcode.SMSG_ROLE_CHANGED_INFORM], Is.EqualTo(0x3A0021));
            Assert.That(server[Opcode.SMSG_PET_NEWLY_TAMED], Is.EqualTo(0x3A001E));
            Assert.That(server[Opcode.SMSG_MOUNT_RESULT], Is.EqualTo(0x3A000F));
            Assert.That(server[Opcode.SMSG_MESSAGE_BOX], Is.EqualTo(0x3A000A));
            Assert.That(server[Opcode.SMSG_ARCHAEOLOGY_SURVERY_CAST], Is.EqualTo(0x3A001D));
            Assert.That(server[Opcode.SMSG_PLAYER_BOUND], Is.EqualTo(0x4E0000));
            Assert.That(server[Opcode.SMSG_PLAYER_SKINNED], Is.EqualTo(0x4E000E));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PLAYER_JOINED], Is.EqualTo(0x460032));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PLAYER_LEFT], Is.EqualTo(0x460033));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_NEW_LEADER], Is.EqualTo(0x460034));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_MOTD], Is.EqualTo(0x460036));
            Assert.That(server[Opcode.SMSG_CAPTURE_POINT_REMOVED], Is.EqualTo(0x400008));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_JOINED], Is.EqualTo(0x400009));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_LEFT], Is.EqualTo(0x40000A));
            Assert.That(server[Opcode.SMSG_BREAK_TARGET], Is.EqualTo(0x40001A));
            Assert.That(server[Opcode.SMSG_ATTACK_START], Is.EqualTo(0x40001B));
            Assert.That(server[Opcode.SMSG_ATTACK_STOP], Is.EqualTo(0x40001C));
            Assert.That(server[Opcode.SMSG_DUEL_REQUESTED], Is.EqualTo(0x40001E));
            Assert.That(server[Opcode.SMSG_DUEL_COMPLETE], Is.EqualTo(0x400023));
            Assert.That(server[Opcode.SMSG_DUEL_WINNER], Is.EqualTo(0x400024));
            Assert.That(server[Opcode.SMSG_CAN_DUEL_RESULT], Is.EqualTo(0x400025));
            Assert.That(server[Opcode.SMSG_CLEAR_TARGET], Is.EqualTo(0x400026));
            Assert.That(server[Opcode.SMSG_ATTACK_SWING_ERROR], Is.EqualTo(0x40002A));
            Assert.That(server[Opcode.SMSG_CHAT_PLAYER_AMBIGUOUS], Is.EqualTo(0x3F0004));
            Assert.That(server[Opcode.SMSG_CHAT_RESTRICTED], Is.EqualTo(0x3F0007));
            Assert.That(server[Opcode.SMSG_RAID_INSTANCE_MESSAGE], Is.EqualTo(0x3F000A));
            Assert.That(server[Opcode.SMSG_DEFENSE_MESSAGE], Is.EqualTo(0x3F000C));
            Assert.That(server[Opcode.SMSG_CHAT_PLAYER_NOTFOUND], Is.EqualTo(0x3F000D));
            Assert.That(server[Opcode.SMSG_CHAT_CAN_LOCAL_WHISPER_TARGET_RESPONSE], Is.EqualTo(0x3F0022));
            Assert.That(server[Opcode.SMSG_INVALIDATE_PLAYER], Is.EqualTo(0x4E0007));
            Assert.That(server[Opcode.SMSG_REPORT_PVP_PLAYER_AFK_RESULT], Is.EqualTo(0x4E0009));
            Assert.That(server[Opcode.SMSG_MOVE_ROOT], Is.EqualTo(0x4C0027));
            Assert.That(server[Opcode.SMSG_MOVE_UNROOT], Is.EqualTo(0x4C0028));
            Assert.That(server[Opcode.SMSG_MOVE_SET_WATER_WALK], Is.EqualTo(0x4C0029));
            Assert.That(server[Opcode.SMSG_MOVE_SET_LAND_WALK], Is.EqualTo(0x4C002C));
            Assert.That(server[Opcode.SMSG_MOVE_SET_HOVERING], Is.EqualTo(0x4C002F));
            Assert.That(server[Opcode.SMSG_MOVE_UNSET_HOVERING], Is.EqualTo(0x4C0030));
            Assert.That(server[Opcode.SMSG_MOVE_SET_CAN_FLY], Is.EqualTo(0x4C0033));
            Assert.That(server[Opcode.SMSG_MOVE_UNSET_CAN_FLY], Is.EqualTo(0x4C0034));
            Assert.That(server[Opcode.SMSG_MOVE_SET_VEHICLE_REC_ID], Is.EqualTo(0x4C0044));
            Assert.That(server[Opcode.SMSG_MOVE_SKIP_TIME], Is.EqualTo(0x4C0048));
            Assert.That(server[Opcode.SMSG_FLIGHT_SPLINE_SYNC], Is.EqualTo(0x4C005B));
            Assert.That(server[Opcode.SMSG_LFG_INSTANCE_SHUTDOWN_COUNTDOWN], Is.EqualTo(0x480009));
            Assert.That(server[Opcode.SMSG_LFG_LIST_UPDATE_EXPIRATION], Is.EqualTo(0x48000B));
            Assert.That(server[Opcode.SMSG_LFG_TELEPORT_DENIED], Is.EqualTo(0x480016));
            Assert.That(server[Opcode.SMSG_ROLE_CHOSEN], Is.EqualTo(0x48001D));
            Assert.That(server[Opcode.SMSG_PLAYER_CHOICE_CLEAR], Is.EqualTo(0x4E0006));
            Assert.That(server[Opcode.SMSG_PLAYER_IS_ADVENTURE_MAP_POI_VALID], Is.EqualTo(0x4E0011));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_PRESENCE_CHANGE], Is.EqualTo(0x460037));
            Assert.That(server[Opcode.SMSG_GUILD_EVENT_STATUS_CHANGE], Is.EqualTo(0x460038));
            Assert.That(server[Opcode.SMSG_LFG_LIST_UPDATE_BLACKLIST], Is.EqualTo(0x48000E));
            Assert.That(server[Opcode.SMSG_QUERY_PAGE_TEXT_RESPONSE], Is.EqualTo(0x3E0009));
            Assert.That(server[Opcode.SMSG_QUERY_ARENA_TEAM_RESPONSE], Is.EqualTo(0x3E0012));
            Assert.That(server[Opcode.SMSG_QUERY_PETITION_RESPONSE], Is.EqualTo(0x3E000D));
            Assert.That(server[Opcode.SMSG_QUERY_ITEM_TEXT_RESPONSE], Is.EqualTo(0x3E0010));
            Assert.That(server[Opcode.SMSG_QUERY_PET_NAME_RESPONSE], Is.EqualTo(0x3E000B));
            Assert.That(server[Opcode.SMSG_QUERY_BATTLE_PET_NAME_RESPONSE], Is.EqualTo(0x3E000C));
            Assert.That(server[Opcode.SMSG_REALM_QUERY_RESPONSE], Is.EqualTo(0x3E0005));
            Assert.That(server[Opcode.SMSG_CACHE_INFO], Is.EqualTo(0x3E000F));
            Assert.That(server[Opcode.SMSG_QUERY_CREATURE_RESPONSE], Is.EqualTo(0x3E0006));
            Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x400011));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x400006));
            Assert.That(server[Opcode.SMSG_UPDATE_CAPTURE_POINT], Is.EqualTo(0x400007));
            Assert.That(server[Opcode.SMSG_RATED_PVP_INFO], Is.EqualTo(0x40000F));
            Assert.That(server[Opcode.SMSG_GUILD_BANK_TEXT_QUERY_RESULT], Is.EqualTo(0x46002B));
            Assert.That(server[Opcode.SMSG_GUILD_COMMAND_RESULT], Is.EqualTo(0x460002));
            Assert.That(server[Opcode.SMSG_GUILD_CRITERIA_DELETED], Is.EqualTo(0x46000E));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x400010));
            Assert.That(server[Opcode.SMSG_PVP_LOG_DATA], Is.EqualTo(0x400012));
            Assert.That(server[Opcode.SMSG_SEASON_INFO], Is.EqualTo(0x3A005B));
            Assert.That(server[Opcode.SMSG_AREA_SPIRIT_HEALER_TIME], Is.EqualTo(0x3A01E3));
            Assert.That(server[Opcode.SMSG_CHANGE_PLAYER_DIFFICULTY_RESULT], Is.EqualTo(0x4E000C));
            Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x400028));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x40002C));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_INITIALIZE], Is.EqualTo(0x400034));
            Assert.That(server[Opcode.SMSG_DISMOUNT_RESULT], Is.EqualTo(0x3A0010));
            Assert.That(server[Opcode.SMSG_DISPLAY_GAME_ERROR], Is.EqualTo(0x3A0036));
            Assert.That(server[Opcode.SMSG_PETITION_ALREADY_SIGNED], Is.EqualTo(0x3A0038));
            Assert.That(server[Opcode.SMSG_ACCOUNT_MOUNT_UPDATE], Is.EqualTo(0x3A0047));
            Assert.That(server[Opcode.SMSG_ACCOUNT_TOY_UPDATE], Is.EqualTo(0x3A0049));
            Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x3A001F));
            Assert.That(server[Opcode.SMSG_ABORT_NEW_WORLD], Is.EqualTo(0x3A0031));
            Assert.That(server[Opcode.SMSG_SET_PLAY_HOVER_ANIM], Is.EqualTo(0x3A0054));
            Assert.That(server[Opcode.SMSG_ROLE_POLL_INFORM], Is.EqualTo(0x3A0022));
            Assert.That(server[Opcode.SMSG_PET_STABLE_RESULT], Is.EqualTo(0x3A002B));
            Assert.That(server[Opcode.SMSG_SUSPEND_TOKEN], Is.EqualTo(0x3A0041));
            Assert.That(server[Opcode.SMSG_RESUME_TOKEN], Is.EqualTo(0x3A0042));
            Assert.That(server[Opcode.SMSG_RAID_MARKERS_CHANGED], Is.EqualTo(0x3A0039));
            Assert.That(server[Opcode.SMSG_START_TIMER], Is.EqualTo(0x3A003E));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x510006));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x510005));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x510007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x51000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x510012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x51001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x510022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x510023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x510024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x510027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x51002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x510042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x510044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x510046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x510047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x51004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x51004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x510019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x51001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x51001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x51001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x510025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x510026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x51003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x51003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x51003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x51003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x51003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x510043));
            Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x3A0143));
        }

        [Test]
        public void TestClassicEra251ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V2_5_1_38644, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C1A));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C20));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C23));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C30));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C33));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C34));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C35));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C38));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3F));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C53));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C55));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C57));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C58));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5F));
        }

        [Test]
        public void TestClassicEra252ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V2_5_2_39926, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C1A));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C20));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C23));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C30));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C33));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C34));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C35));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C38));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3F));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C53));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C55));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C57));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C58));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5F));
        }

        [Test]
        public void TestClassicEra253ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V2_5_3_41812, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C1A));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C20));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C23));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C30));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C33));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C34));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C35));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C38));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3F));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C53));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C55));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C57));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C58));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5F));
        }

        [Test]
        public void TestClassicEra150ServerPvpMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_0_52146,
                ClientVersionBuild.V1_15_0_52610
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x2928));
                Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x2933));
                Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x294A));
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x294E));
            }
        }

        [Test]
        public void TestClassicEra150151PetMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_0_52146,
                ClientVersionBuild.V1_15_0_52610,
                ClientVersionBuild.V1_15_1_53181,
                ClientVersionBuild.V1_15_1_53623
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x26A0));
                Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x2C4E));
                Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x2C4F));
                Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x2588));
                Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26C4));
            }
        }

        [Test]
        public void TestClassicEra151152ServerPvpMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_1_53181,
                ClientVersionBuild.V1_15_1_53623,
                ClientVersionBuild.V1_15_2_54262,
                ClientVersionBuild.V1_15_2_55140
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x2928));
                Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x2933));
                Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x294A));
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x294E));
            }
        }

        [Test]
        public void TestClassicEra155156ServerPvpMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_5_57638,
                ClientVersionBuild.V1_15_5_58555,
                ClientVersionBuild.V1_15_6_58797,
                ClientVersionBuild.V1_15_6_59415
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x410006));
                Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x410011));
                Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x410028));
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x41002C));
            }
        }

        [Test]
        public void TestClassicEra153154ServerPvpMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_3_55515,
                ClientVersionBuild.V1_15_3_56626,
                ClientVersionBuild.V1_15_4_56738,
                ClientVersionBuild.V1_15_4_57134
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x2928));
                Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x2933));
                Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x294A));
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x294E));
            }
        }

        [Test]
        public void TestClassicEra157158ServerPvpMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_7_60141,
                ClientVersionBuild.V1_15_7_63696
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x420006));
                Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x420011));
                Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x420028));
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x42002C));
            }
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_8_63829,
                ClientVersionBuild.V1_15_8_66564
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x400006));
                Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x400011));
                Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x400028));
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x40002C));
            }
        }

        [Test]
        public void TestClassicEra251253ServerPvpMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V2_5_1_38644,
                ClientVersionBuild.V2_5_1_39640,
                ClientVersionBuild.V2_5_2_39926,
                ClientVersionBuild.V2_5_2_41510,
                ClientVersionBuild.V2_5_3_41812,
                ClientVersionBuild.V2_5_3_42598
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS], Is.EqualTo(0x2928));
                Assert.That(server[Opcode.SMSG_INSPECT_HONOR_STATS], Is.EqualTo(0x2932));
                Assert.That(server[Opcode.SMSG_PVP_CREDIT], Is.EqualTo(0x2948));
                Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x294C));
            }
        }

        [Test]
        public void TestTbc251254PetServerMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V2_5_1_38644,
                ClientVersionBuild.V2_5_1_39640
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x269B));
                Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x258C));
                Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x2C4F));
                Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x2C50));
                Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26BE));
            }
            foreach (var build in new[]
            {
                ClientVersionBuild.V2_5_2_39926,
                ClientVersionBuild.V2_5_2_41510
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x2697));
                Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x258C));
                Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x2C4F));
                Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x2C50));
                Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26BA));
            }
            foreach (var build in new[]
            {
                ClientVersionBuild.V2_5_3_41812,
                ClientVersionBuild.V2_5_3_42598
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x2699));
                Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x258C));
                Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x2C4F));
                Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x2C50));
                Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26BC));
            }
            foreach (var build in new[]
            {
                ClientVersionBuild.V2_5_4_42800,
                ClientVersionBuild.V2_5_4_44833
            })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x269B));
                Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x258C));
                Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x2C4F));
                Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x2C50));
                Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26BE));
            }
        }

        [Test]
        public void TestClassicEra254ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V2_5_4_42800, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C1A));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C20));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C23));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C30));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C33));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C34));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C35));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C38));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3F));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C53));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C55));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C57));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C58));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5F));
        }

        [Test]
        public void TestClassicEra550ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V5_5_0_61735),
                Is.EqualTo(ClientVersionBuild.V5_5_0_61735));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V5_5_0_62959),
                Is.EqualTo(ClientVersionBuild.V5_5_0_61735));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_0_61735, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(743));
            Assert.That(client.ContainsKey(Opcode.CMSG_WARDEN3_DATA), Is.False);
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3B0001));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x3B0004));
        }

        [Test]
        public void TestClassicEra551ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V5_5_1_63311),
                Is.EqualTo(ClientVersionBuild.V5_5_1_63311));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V5_5_1_63698),
                Is.EqualTo(ClientVersionBuild.V5_5_1_63311));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_1_63311, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(739));
            Assert.That(client.ContainsKey(Opcode.CMSG_WARDEN3_DATA), Is.False);
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x390001));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x390004));
        }

        [Test]
        public void TestClassicEra552ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V5_5_2_64068),
                Is.EqualTo(ClientVersionBuild.V5_5_2_64068));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V5_5_2_64481),
                Is.EqualTo(ClientVersionBuild.V5_5_2_64068));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V5_5_2_64068, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(740));
            Assert.That(client.ContainsKey(Opcode.CMSG_WARDEN3_DATA), Is.False);
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x390001));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x390004));
        }

        [Test]
        public void TestClassicEra442ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V4_4_2_59185),
                Is.EqualTo(ClientVersionBuild.V4_4_2_59185));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V4_4_2_60895),
                Is.EqualTo(ClientVersionBuild.V4_4_2_59185));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V4_4_2_59185, Direction.ClientToServer);
            Assert.That(client.Count, Is.EqualTo(703));
            Assert.That(client.ContainsKey(Opcode.CMSG_WARDEN3_DATA), Is.False);
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3A0001));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x3A0004));
            Assert.That(client[Opcode.CMSG_CAST_SPELL], Is.EqualTo(0x340155));
        }

        [Test]
        public void TestClassicEra442ServerOpcodeChannels()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V4_4_2_59185, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(988));
            Assert.That(server[Opcode.SMSG_ABORT_NEW_WORLD], Is.EqualTo(0x3B0031));
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_DENIED], Is.EqualTo(0x3C0009));
            Assert.That(server[Opcode.SMSG_AVAILABLE_HOTFIXES], Is.EqualTo(0x3F0001));
            Assert.That(server[Opcode.SMSG_BROADCAST_ACHIEVEMENT], Is.EqualTo(0x400010));
            Assert.That(server[Opcode.SMSG_ATTACKER_STATE_UPDATE], Is.EqualTo(0x410030));
            Assert.That(server[Opcode.SMSG_AUTH_CHALLENGE], Is.EqualTo(0x420000));
            Assert.That(server[Opcode.SMSG_ALL_GUILD_ACHIEVEMENTS], Is.EqualTo(0x470000));
            Assert.That(server[Opcode.SMSG_LFG_BOOT_PLAYER], Is.EqualTo(0x490019));
            Assert.That(server[Opcode.SMSG_FLIGHT_SPLINE_SYNC], Is.EqualTo(0x4C005B));
            Assert.That(server[Opcode.SMSG_AREA_POI_UPDATE_RESPONSE], Is.EqualTo(0x4E0018));
            Assert.That(server[Opcode.SMSG_COVENANT_CALLINGS_AVAILABILITY_RESPONSE], Is.EqualTo(0x4F0024));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x510043));
            Assert.That(server[Opcode.SMSG_BAG_CLEANUP_FINISHED], Is.EqualTo(0x520007));
            Assert.That(server[Opcode.SMSG_UPDATE_OBJECT], Is.EqualTo(0x4B0000));
            Assert.That(server[Opcode.SMSG_MULTIPLE_PACKETS], Is.EqualTo(0x420009));
            Assert.That(server[Opcode.SMSG_COMPRESSED_PACKET], Is.EqualTo(0x42000A));
            Assert.That(server.Values.Where(v => (v & 0xFF0000) == 0x430000 || (v & 0xFF0000) == 0x450000), Is.Empty);
        }

        [Test]
        public void TestClassicEra440ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V4_4_0_54481, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C1D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C22));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C2F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C32));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C33));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C34));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C37));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C52));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C54));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C56));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C57));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x2C5F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x002C29));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x002C2A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x002C2B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x002C2D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x002C35));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x002C36));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x002C4B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x002C4C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x002C4D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x002C4E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x002C4F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x002C53));
        }

        [Test]
        public void TestClassicEra441ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V4_4_1_57294, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C17));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C1D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C22));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C2F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C32));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C33));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C34));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C37));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C52));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C54));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C56));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C57));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x2C5F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x002C29));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x002C2A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x002C2B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x002C2D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x002C35));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x002C36));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x002C4B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x002C4C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x002C4D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x002C4E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x002C4F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x002C53));
        }

        [Test]
        public void TestClassicEra442ServerSpellMapping()
        {
            var server = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V4_4_2_59185, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x510006));
            Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x510005));
            Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x510007));
            Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x51000D));
            Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x510012));
            Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x51001F));
            Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x510022));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x510023));
            Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x510024));
            Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x510027));
            Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x51002E));
            Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x510042));
            Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x510044));
            Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x510046));
            Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x510047));
            Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x51004E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x51004F));
            Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x510019));
            Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x51001A));
            Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x51001B));
            Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x51001D));
            Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x510025));
            Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x510026));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x51003B));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x51003C));
            Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x51003D));
            Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x51003E));
            Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x51003F));
            Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x510043));
        }

        [Test]
        public void TestClassicEra1152ClientOpcodeMapping()
        {
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_2_54262),
                Is.EqualTo(ClientVersionBuild.V1_15_2_54262));
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_2_55140),
                Is.EqualTo(ClientVersionBuild.V1_15_2_54262));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_2_54262, Direction.ClientToServer);
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3779));
            Assert.That(client[Opcode.CMSG_PING], Is.EqualTo(0x377C));
            Assert.That(client[Opcode.CMSG_CHAT_MESSAGE_SAY], Is.EqualTo(0x37FB));
            Assert.That(client[Opcode.CMSG_CHAT_ADDON_MESSAGE_TARGETED], Is.EqualTo(0x3803));
        }

        [Test]
        public void TestClassicEra1152ServerOpcodeMapping()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_2_54029,
                ClientVersionBuild.V1_15_2_54067,
                ClientVersionBuild.V1_15_2_54092,
                ClientVersionBuild.V1_15_2_54262,
                ClientVersionBuild.V1_15_2_55140
            })
            {
                Assert.That(Opcodes.GetOpcodeDefiningBuild(build),
                    Is.EqualTo(ClientVersionBuild.V1_15_2_54262));
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server.Count, Is.EqualTo(950));
                Assert.That(server.ContainsKey(Opcode.SMSG_GUILD_HARDCORE_MEMBER_DEATH), Is.False);
                Assert.That(server[Opcode.SMSG_GUILD_MEMBER_RECIPES], Is.EqualTo(0x29BD));
                Assert.That(server[Opcode.SMSG_PET_MODE], Is.EqualTo(0x2588));
                Assert.That(server[Opcode.SMSG_PET_ACTION_SOUND], Is.EqualTo(0x26A2));
                Assert.That(server[Opcode.SMSG_PET_DISMISS_SOUND], Is.EqualTo(0x26A3));
                Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26C6));
                Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x2C4E));
                Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x2C4F));
                Assert.That(server[Opcode.SMSG_SET_TIME_ZONE_INFORMATION], Is.EqualTo(0x2679));
                Assert.That(server[Opcode.SMSG_TEXT_EMOTE], Is.EqualTo(0x267C));
                Assert.That(server[Opcode.SMSG_ACCOUNT_EXPORT_RESPONSE], Is.EqualTo(0x28AA));
                Assert.That(server[Opcode.SMSG_NEW_DATA_BUILD], Is.EqualTo(0x28AE));
                Assert.That(server[Opcode.SMSG_GUILD_KNOWN_RECIPES], Is.EqualTo(0x29BE));
                Assert.That(server[Opcode.SMSG_GUILD_REWARD_LIST], Is.EqualTo(0x29C0));
                Assert.That(server[Opcode.SMSG_PETITION_RENAME_GUILD_RESPONSE], Is.EqualTo(0x29F9));
            }
        }

        [Test]
        public void TestClassicEra11501152ServerSpellMapping()
        {
            foreach (var build in new[] { ClientVersionBuild.V1_15_0_52146, ClientVersionBuild.V1_15_1_53181, ClientVersionBuild.V1_15_2_54262 })
            {
                var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
                Assert.That(server[Opcode.SMSG_SPELL_COOLDOWN], Is.EqualTo(0x2C15));
                Assert.That(server[Opcode.SMSG_SPELL_CATEGORY_COOLDOWN], Is.EqualTo(0x2C16));
                Assert.That(server[Opcode.SMSG_SPELL_DISPELL_LOG], Is.EqualTo(0x2C17));
                Assert.That(server[Opcode.SMSG_SPELL_INTERRUPT_LOG], Is.EqualTo(0x2C1D));
                Assert.That(server[Opcode.SMSG_AURA_POINTS_DEPLETED], Is.EqualTo(0x2C22));
                Assert.That(server[Opcode.SMSG_DISPEL_FAILED], Is.EqualTo(0x2C2F));
                Assert.That(server[Opcode.SMSG_SPELL_INSTAKILL_LOG], Is.EqualTo(0x2C32));
                Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_START], Is.EqualTo(0x2C33));
                Assert.That(server[Opcode.SMSG_SPELL_CHANNEL_UPDATE], Is.EqualTo(0x2C34));
                Assert.That(server[Opcode.SMSG_SPELL_PREPARE], Is.EqualTo(0x2C37));
                Assert.That(server[Opcode.SMSG_SPELL_DELAYED], Is.EqualTo(0x2C3E));
                Assert.That(server[Opcode.SMSG_SPELL_FAILURE], Is.EqualTo(0x2C52));
                Assert.That(server[Opcode.SMSG_SPELL_FAILED_OTHER], Is.EqualTo(0x2C54));
                Assert.That(server[Opcode.SMSG_CAST_FAILED], Is.EqualTo(0x2C56));
                Assert.That(server[Opcode.SMSG_PET_CAST_FAILED], Is.EqualTo(0x2C57));
                Assert.That(server[Opcode.SMSG_RESYNC_RUNES], Is.EqualTo(0x2C5E));
                Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x2C5F));
                Assert.That(server[Opcode.SMSG_SEND_KNOWN_SPELLS], Is.EqualTo(0x2C29));
                Assert.That(server[Opcode.SMSG_SEND_SPELL_HISTORY], Is.EqualTo(0x2C2A));
                Assert.That(server[Opcode.SMSG_REFRESH_SPELL_HISTORY], Is.EqualTo(0x2C2B));
                Assert.That(server[Opcode.SMSG_SEND_UNLEARN_SPELLS], Is.EqualTo(0x2C2D));
                Assert.That(server[Opcode.SMSG_SET_FLAT_SPELL_MODIFIER], Is.EqualTo(0x2C35));
                Assert.That(server[Opcode.SMSG_SET_PCT_SPELL_MODIFIER], Is.EqualTo(0x2C36));
                Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS], Is.EqualTo(0x2C4B));
                Assert.That(server[Opcode.SMSG_LEARNED_SPELLS], Is.EqualTo(0x2C4C));
                Assert.That(server[Opcode.SMSG_UNLEARNED_SPELLS], Is.EqualTo(0x2C4D));
                Assert.That(server[Opcode.SMSG_PET_LEARNED_SPELLS], Is.EqualTo(0x2C4E));
                Assert.That(server[Opcode.SMSG_PET_UNLEARNED_SPELLS], Is.EqualTo(0x2C4F));
                Assert.That(server[Opcode.SMSG_ACTIVE_GLYPHS], Is.EqualTo(0x2C53));
            }
        }

        [Test]
        public void TestClassicEra1150ClientOpcodeMapping()
        {
            // The 1.15.1 binary client sender scan has 662 senders. The
            // 0x32C8/0x32C9/0x3300 entries copied from the WotLK table are
            // not present in either 1.15.0 or 1.15.1 sender scans.
            Assert.That(Opcodes.GetOpcodeDefiningBuild(ClientVersionBuild.V1_15_1_53623),
                Is.EqualTo(ClientVersionBuild.V1_15_0_52146));
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_15_1_53623, Direction.ClientToServer);
            Assert.That(client[Opcode.CMSG_AUTH_SESSION], Is.EqualTo(0x3765));
            Assert.That(client[Opcode.CMSG_QUERY_TIME], Is.EqualTo(0x34D5));
            Assert.That(client.ContainsKey(Opcode.CMSG_CHANGE_BAG_SLOT_FLAG), Is.False);
            Assert.That(client.ContainsKey(Opcode.CMSG_CHANGE_BANK_BAG_SLOT_FLAG), Is.False);
            Assert.That(client.ContainsKey(Opcode.CMSG_REMOVE_GLYPH), Is.False);
        }

        [Test]
        public void TestClassicEra1144ClientOpcodeMapping()
        {
            var client = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_14_4_51001, Direction.ClientToServer);

            Assert.That(client.Count, Is.EqualTo(591));
            Assert.That(client[Opcode.CMSG_CREATE_CHARACTER], Is.EqualTo(0x3644));
            Assert.That(client[Opcode.CMSG_AREA_TRIGGER], Is.EqualTo(0x31D6));
            Assert.That(client[Opcode.CMSG_CHAR_DELETE], Is.EqualTo(0x369C));
            Assert.That(client[Opcode.CMSG_LOOT_MONEY], Is.EqualTo(0x3210));
            Assert.That(client[Opcode.CMSG_GUILD_INVITE_BY_NAME], Is.EqualTo(0x3608));
            Assert.That(client[Opcode.CMSG_UPDATE_ACCOUNT_DATA], Is.EqualTo(0x3694));
            Assert.That(client[Opcode.CMSG_QUERY_QUEST_ITEM_USABILITY], Is.EqualTo(0x3178));
            Assert.That(client[Opcode.CMSG_SET_INSERT_ITEMS_LEFT_TO_RIGHT], Is.EqualTo(0x32C9));
            Assert.That(client[Opcode.CMSG_DO_READY_CHECK], Is.EqualTo(0x3634));
            Assert.That(client[Opcode.CMSG_READY_CHECK_RESPONSE], Is.EqualTo(0x3635));
            Assert.That(client[Opcode.CMSG_TOGGLE_DIFFICULTY], Is.EqualTo(0x3658));
            Assert.That(client[Opcode.CMSG_CHANGE_BAG_SLOT_FLAG], Is.EqualTo(0x32C7));
            Assert.That(client[Opcode.CMSG_CHANGE_BANK_BAG_SLOT_FLAG], Is.EqualTo(0x32C8));
            Assert.That(client.ContainsKey(Opcode.CMSG_QUERY_SCENARIO_POI), Is.False);
            Assert.That(client.ContainsKey(Opcode.CMSG_TWITTER_CONNECT), Is.False);
            Assert.That(client.ContainsKey(Opcode.CMSG_REQUEST_CATEGORY_COOLDOWNS), Is.False);

            var client51535 = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_14_4_51535, Direction.ClientToServer);
            Assert.That(client51535.Count, Is.EqualTo(591));
            Assert.That(client51535[Opcode.CMSG_CHANGE_BAG_SLOT_FLAG], Is.EqualTo(0x32C7));
            Assert.That(client51535[Opcode.CMSG_CHANGE_BANK_BAG_SLOT_FLAG], Is.EqualTo(0x32C8));

            var client51829 = Opcodes.GetOpcodeDictionary(ClientVersionBuild.V1_14_4_51829, Direction.ClientToServer);
            Assert.That(client51829.Count, Is.EqualTo(589));
            Assert.That(client51829.ContainsKey(Opcode.CMSG_CHANGE_BAG_SLOT_FLAG), Is.False);
            Assert.That(client51829.ContainsKey(Opcode.CMSG_CHANGE_BANK_BAG_SLOT_FLAG), Is.False);
            Assert.That(client51829[Opcode.CMSG_TOGGLE_DIFFICULTY], Is.EqualTo(0x3658));
            Assert.That(client51829[Opcode.CMSG_READY_CHECK_RESPONSE], Is.EqualTo(0x3635));
        }

        [Test, Ignore("Ignore TestHasHandler")]
        public void TestHasHandler()
        {
            var opcodes = Utilities.GetValues<Opcode>();
            var versions = Utilities.GetValues<ClientVersionBuild>();

            var usedOpcodes = opcodes.ToDictionary(opcode => opcode, opcode => false);
            usedOpcodes[Opcode.NULL_OPCODE] = true; // ignore

            foreach (var version in versions)
            {
                try
                {
                    var asm = Assembly.LoadFrom(string.Format(AppDomain.CurrentDomain.BaseDirectory + "/" + "WowPacketParserModule.{0}.dll", version));
                    var dict = Handler.LoadHandlers(asm, version);

                    foreach (var action in dict)
                    {
                        usedOpcodes[action.Key.Value] = true;
                    }
                }
                catch (FileNotFoundException)
                {
                    // do nothing, go to next possible assembly
                }
            }

            var defDict = Handler.LoadDefaultHandlers();
            foreach (var action in defDict)
            {
                usedOpcodes[action.Key.Value] = true;
            }

            var allUsed = usedOpcodes.All(pair => pair.Value);

            if (!allUsed)
            {
                foreach (var usedOpcode in usedOpcodes.Where(usedOpcode => !usedOpcode.Value))
                {
                    Console.WriteLine("Warning: {0} is not used in any handler.", usedOpcode.Key);
                }
            }

            Assert.That(allUsed, Is.True, "Found unused opcodes defined.");
        }

        [Test, Ignore("Ignore TestHasValue")]
        public void TestHasValue()
        {
            var opcodes = Utilities.GetValues<Opcode>();

            var usedOpcodes = opcodes.ToDictionary(opcode => opcode, opcode => false);
            usedOpcodes[Opcode.NULL_OPCODE] = true; // ignore

            var versions = Utilities.GetValues<ClientVersionBuild>();
            var directions = Utilities.GetValues<Direction>().ToList();

            foreach (var version in versions)
            {
                foreach (var direction in directions)
                {
                    var dict = Opcodes.GetOpcodeDictionary(version, direction);
                    foreach (var pair in dict)
                    {
                        usedOpcodes[pair.Key] = true;
                    }
                }
            }

            var allUsed = usedOpcodes.All(pair => pair.Value);

            if (!allUsed)
            {
                foreach (var usedOpcode in usedOpcodes.Where(usedOpcode => !usedOpcode.Value))
                {
                    Console.WriteLine("Warning: {0} does not have any id in any version.", usedOpcode.Key);
                }
            }

            Assert.That(allUsed, Is.True, "Found unused opcodes defined.");
        }


        [Test, Ignore("Ignore TestHasHandler6x")]
        public void TestHasHandler6x()
        {
            var clientOpcodes = Opcodes_6_0_3.Opcodes(Direction.ClientToServer).Select(pair => pair.Key);
            var serverOpcodes = Opcodes_6_0_3.Opcodes(Direction.ServerToClient).Select(pair => pair.Key);

            var assembly = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + "/" + "WowPacketParserModule.V6_0_2_19033.dll");
            Dictionary<KeyValuePair<ClientVersionBuild, Opcode>, Action<Packet>> handlerDictionary = Handler.LoadHandlers(assembly, ClientVersionBuild.V6_0_3_19342);

            var handledOpcodes = new HashSet<Opcode>(handlerDictionary.Select(pair => pair.Key.Value));
            handledOpcodes.UnionWith(Handler.LoadDefaultHandlers().Select(pair => pair.Key.Value));

            var unhandledOpcodes = new HashSet<Opcode>();

            foreach (Opcode opcode in clientOpcodes)
            {
                if (!handledOpcodes.Contains(opcode))
                    unhandledOpcodes.Add(opcode);
            }

            foreach (Opcode opcode in serverOpcodes)
            {
                if (!handledOpcodes.Contains(opcode))
                    unhandledOpcodes.Add(opcode);
            }

            var anyUnhandled = unhandledOpcodes.Count > 0;

            if (anyUnhandled)
            {
                foreach (var opc in unhandledOpcodes)
                {
                    Console.WriteLine("Warning: {0} does not have any handler in 6.0.2.", opc);
                }
            }

            Assert.That(!anyUnhandled, Is.True, "Found unhandled opcodes defined.");
        }
    }
}
