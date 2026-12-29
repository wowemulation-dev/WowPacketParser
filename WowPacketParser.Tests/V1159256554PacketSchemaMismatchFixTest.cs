using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550AccountDataHandler = WowPacketParserModule.V5_5_0_61735.Parsers.AccountDataHandler;
using V550AchievementHandler = WowPacketParserModule.V5_5_0_61735.Parsers.AchievementHandler;
using V550BattlegroundHandler = WowPacketParserModule.V5_5_0_61735.Parsers.BattlegroundHandler;
using V550BattlePetHandler = WowPacketParserModule.V5_5_0_61735.Parsers.BattlePetHandler;
using V550CalendarHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CalendarHandler;
using V550ChallengeModeHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ChallengeModeHandler;
using V550ChatHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ChatHandler;
using V550CombatHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CombatHandler;
using V550ContactHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ContactHandler;
using V550CurrencyHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CurrencyHandler;
using V550GameObjectHandler = WowPacketParserModule.V5_5_0_61735.Parsers.GameObjectHandler;
using V550GuildHandler = WowPacketParserModule.V5_5_0_61735.Parsers.GuildHandler;
using V550LfgHandler = WowPacketParserModule.V5_5_0_61735.Parsers.LfgHandler;
using V550CharacterHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CharacterHandler;
using V550GroupHandler = WowPacketParserModule.V5_5_0_61735.Parsers.GroupHandler;
using V550InstanceHandler = WowPacketParserModule.V5_5_0_61735.Parsers.InstanceHandler;
using V550ItemHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ItemHandler;
using V550MailHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MailHandler;
using V550MiscellaneousHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MiscellaneousHandler;
using V550QueryHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryHandler;
using V550QuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;
using V550ReputationHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ReputationHandler;
using V550SceneHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SceneHandler;
using V550ScenarioHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ScenarioHandler;
using V550SessionHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SessionHandler;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;
using V550TokenHandler = WowPacketParserModule.V5_5_0_61735.Parsers.TokenHandler;
using V550VoiceChatHandler = WowPacketParserModule.V5_5_0_61735.Parsers.VoiceChatHandler;
using V340AccountDataHandler = WowPacketParserModule.V3_4_0_45166.Parsers.AccountDataHandler;
using V340AchievementHandler = WowPacketParserModule.V3_4_0_45166.Parsers.AchievementHandler;
using V340AreaTriggerHandler = WowPacketParserModule.V3_4_0_45166.Parsers.AreaTriggerHandler;
using V340AuthenticationHandler = WowPacketParserModule.V3_4_0_45166.Parsers.AuthenticationHandler;
using V340BattlePayHandler = WowPacketParserModule.V3_4_0_45166.Parsers.BattlePayHandler;
using V340BattlegroundHandler = WowPacketParserModule.V3_4_0_45166.Parsers.BattlegroundHandler;
using V340BattlePetHandler = WowPacketParserModule.V3_4_0_45166.Parsers.BattlePetHandler;
using V340CombatHandler = WowPacketParserModule.V3_4_0_45166.Parsers.CombatHandler;
using V340EntitlementHandler = WowPacketParserModule.V3_4_0_45166.Parsers.EntitlementHandler;
using V340GameObjectHandler = WowPacketParserModule.V3_4_0_45166.Parsers.GameObjectHandler;
using V340GroupHandler = WowPacketParserModule.V3_4_0_45166.Parsers.GroupHandler;
using V340GuildHandler = WowPacketParserModule.V3_4_0_45166.Parsers.GuildHandler;
using V340HotfixHandler = WowPacketParserModule.V3_4_0_45166.Parsers.HotfixHandler;
using V340IslandHandler = WowPacketParserModule.V3_4_0_45166.Parsers.IslandHandler;
using V340LootHandler = WowPacketParserModule.V3_4_0_45166.Parsers.LootHandler;
using V340ScenarioHandler = WowPacketParserModule.V3_4_0_45166.Parsers.ScenarioHandler;
using V340SceneHandler = WowPacketParserModule.V3_4_0_45166.Parsers.SceneHandler;
using V340TokenHandler = WowPacketParserModule.V3_4_0_45166.Parsers.TokenHandler;
using V340WorldStateHandler = WowPacketParserModule.V3_4_0_45166.Parsers.WorldStateHandler;
using V340InstanceHandler = WowPacketParserModule.V3_4_0_45166.Parsers.InstanceHandler;
using V340ItemHandler = WowPacketParserModule.V3_4_0_45166.Parsers.ItemHandler;
using V340LfgHandler = WowPacketParserModule.V3_4_0_45166.Parsers.LfgHandler;
using V340SessionHandler = WowPacketParserModule.V3_4_0_45166.Parsers.SessionHandler;
using V340NpcHandler = WowPacketParserModule.V3_4_0_45166.Parsers.NpcHandler;
using V340ChatHandler = WowPacketParserModule.V3_4_0_45166.Parsers.ChatHandler;
using V340CharacterHandler = WowPacketParserModule.V3_4_0_45166.Parsers.CharacterHandler;
using V340CombatLogHandler = WowPacketParserModule.V3_4_0_45166.Parsers.CombatLogHandler;
using V340MiscellaneousHandler = WowPacketParserModule.V3_4_0_45166.Parsers.MiscellaneousHandler;
using V340MovementHandler = WowPacketParserModule.V3_4_0_45166.Parsers.MovementHandler;
using V340RafHandler = WowPacketParserModule.V3_4_0_45166.Parsers.RafHandler;
using V340AuctionHandler = WowPacketParserModule.V3_4_0_45166.Parsers.AuctionHandler;
using V340MailHandler = WowPacketParserModule.V3_4_0_45166.Parsers.MailHandler;
using V340GarrisonHandler = WowPacketParserModule.V3_4_0_45166.Parsers.GarrisonHandler;
using V340AdventureMapHandler = WowPacketParserModule.V3_4_0_45166.Parsers.AdventureMapHandler;
using V340ContactHandler = WowPacketParserModule.V3_4_0_45166.Parsers.ContactHandler;
using V340CurrencyHandler = WowPacketParserModule.V3_4_0_45166.Parsers.CurrencyHandler;
using V340QueryHandler = WowPacketParserModule.V3_4_0_45166.Parsers.QueryHandler;
using V340QuestHandler = WowPacketParserModule.V3_4_0_45166.Parsers.QuestHandler;
using V340ReputationHandler = WowPacketParserModule.V3_4_0_45166.Parsers.ReputationHandler;
using V340SpellHandler = WowPacketParserModule.V3_4_0_45166.Parsers.SpellHandler;
using V340TransmogrificationHandler = WowPacketParserModule.V3_4_0_45166.Parsers.TransmogrificationHandler;
using V340TutorialHandler = WowPacketParserModule.V3_4_0_45166.Parsers.TutorialHandler;
using V340VoiceChatHandler = WowPacketParserModule.V3_4_0_45166.Parsers.VoiceChatHandler;
using V340WeeklyRewardsHandler = WowPacketParserModule.V3_4_0_45166.Parsers.WeeklyRewardsHandler;
using V440GroupHandler = WowPacketParserModule.V4_4_0_54481.Parsers.GroupHandler;
using V440SessionHandler = WowPacketParserModule.V4_4_0_54481.Parsers.SessionHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159256554PacketSchemaMismatchFixTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> TargetBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static IEnumerable<TestCaseData> Post553Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static IEnumerable<TestCaseData> OldBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64481);
        }

        private static IEnumerable<TestCaseData> NonTargetBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
        }

        private static IEnumerable<TestCaseData> ExpandedTradeSkillBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static IEnumerable<TestCaseData> Post553NonTargetBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
        }

        private static IEnumerable<TestCaseData> UpdateFlagsGuidBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static Packet MakePacket(string fileName, byte[] bytes)
        {
            ClientLocale.SetLocale("enUS");
            return new Packet(bytes, 0, DateTime.UtcNow, Direction.ServerToClient, 0,
                new StringBuilder(), "test");
        }

        private static bool IsTargetStateBuildForTest(ClientVersionBuild build)
        {
            return build == ClientVersionBuild.V1_15_9_69722
                || build == ClientVersionBuild.V2_5_6_68502
                || build == ClientVersionBuild.V2_5_6_70006
                || build == ClientVersionBuild.V5_5_4_70032;
        }

        private static bool UsesPost553ForTest(ClientVersionBuild build)
        {
            return IsTargetStateBuildForTest(build)
                || build == ClientVersionBuild.V5_5_3_64802
                || build == ClientVersionBuild.V1_15_8_63829
                || build == ClientVersionBuild.V1_15_8_66564;
        }

        private static List<byte> AddU8(List<byte> b, byte v) { b.Add(v); return b; }
        private static List<byte> AddU16(List<byte> b, ushort v) { b.AddRange(BitConverter.GetBytes(v)); return b; }
        private static List<byte> AddU32(List<byte> b, uint v) { b.AddRange(BitConverter.GetBytes(v)); return b; }
        private static List<byte> AddU64(List<byte> b, ulong v) { b.AddRange(BitConverter.GetBytes(v)); return b; }
        private static List<byte> AddZeroGuid(List<byte> b) { b.AddRange(new byte[2]); return b; }
        private static void AppendBits(List<byte> bytes, params (uint Value, int Bits)[] fields)
        {
            var current = 0;
            var count = 0;
            foreach (var (value, bits) in fields)
            {
                for (var i = bits - 1; i >= 0; --i)
                {
                    current = (current << 1) | (int)((value >> i) & 1);
                    if (++count == 8)
                    {
                        bytes.Add((byte)current);
                        current = 0;
                        count = 0;
                    }
                }
            }
            if (count != 0)
                bytes.Add((byte)(current << (8 - count)));
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestCreateCharModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // CreateChar wire order is response first, then GUID mask.
            var data = new List<byte>(); AddU32(data, 1); AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550CharacterHandler.HandleCreateChar(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestCreateCharOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>(); AddU8(data, 1); AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550CharacterHandler.HandleCreateChar(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestDeleteCharModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>(); AddU32(data, 1);
            var packet = MakePacket("test", data.ToArray());
            V550CharacterHandler.HandleDeleteChar(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestDeleteCharOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>(); AddU8(data, 1);
            var packet = MakePacket("test", data.ToArray());
            V550CharacterHandler.HandleDeleteChar(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestCharCustomizeFailureModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>(); AddU32(data, 1); AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550CharacterHandler.HandleServerCharCustomizeResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestCharCustomizeFailureOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>(); AddU8(data, 1); AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550CharacterHandler.HandleServerCharCustomizeResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        private static byte[] CalendarInviteRemoved(bool modern)
        {
            var data = AddZeroGuid(new List<byte>());
            AddU64(data, 10);
            if (modern) AddU16(data, 1); else AddU32(data, 1);
            data.Add(0);
            return data.ToArray();
        }

        private static byte[] CalendarInviteStatus(bool modern)
        {
            var data = AddZeroGuid(new List<byte>());
            AddU64(data, 10);
            AddU32(data, 20); // Date
            if (modern) AddU16(data, 1); else AddU32(data, 1);
            data.Add(1); // Status
            AddU32(data, 30); // ResponseTime
            data.Add(0);
            return data.ToArray();
        }

        private static byte[] CalendarInviteAlert(bool modern)
        {
            var data = new List<byte>();
            AddU64(data, 10);
            AddU32(data, 20);
            if (modern) AddU16(data, 1); else AddU32(data, 1);
            data.Add(1);
            return data.ToArray();
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestCalendarInviteRemovedModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = CalendarInviteRemoved(true);
            var packet = MakePacket("test", data);
            V550CalendarHandler.HandleCalendarInviteRemoved(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestCalendarInviteRemovedOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = CalendarInviteRemoved(false);
            var packet = MakePacket("test", data);
            V550CalendarHandler.HandleCalendarInviteRemoved(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestCalendarInviteStatusModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = CalendarInviteStatus(true);
            var packet = MakePacket("test", data);
            V550CalendarHandler.HandleCalendarInviteStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestCalendarInviteStatusOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = CalendarInviteStatus(false);
            var packet = MakePacket("test", data);
            V550CalendarHandler.HandleCalendarInviteStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestCalendarInviteStatusAlertModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = CalendarInviteAlert(true);
            var packet = MakePacket("test", data);
            V550CalendarHandler.HandleCalendarInviteStatusAlert(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestCalendarInviteStatusAlertOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = CalendarInviteAlert(false);
            var packet = MakePacket("test", data);
            V550CalendarHandler.HandleCalendarInviteStatusAlert(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestCalendarInviteRemovedAlertModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = CalendarInviteAlert(true);
            var packet = MakePacket("test", data);
            V550CalendarHandler.HandleCalendarInviteRemovedAlert(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestCalendarInviteRemovedAlertOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = CalendarInviteAlert(false);
            var packet = MakePacket("test", data);
            V550CalendarHandler.HandleCalendarInviteRemovedAlert(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestMarketPriceResponseModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = AddU32(AddU32(AddU64(AddU32(new List<byte>(), 1), 123456), 2), 3);
            var packet = MakePacket("test", data.ToArray());
            V550TokenHandler.HandleCommerceTokenGetMarketPriceResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestMarketPriceResponseOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = AddU32(AddU32(AddU32(AddU64(new List<byte>(), 123456), 1), 2), 3);
            var packet = MakePacket("test", data.ToArray());
            V550TokenHandler.HandleCommerceTokenGetMarketPriceResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(TargetBuilds))]
        public void TestRaidDifficultySetTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = AddU16(AddU32(new List<byte>(), 1), 2);
            var packet = MakePacket("test", data.ToArray());
            V550InstanceHandler.HandleSetRaidDifficulty(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(NonTargetBuilds))]
        public void TestRaidDifficultySetNonTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = AddU32(AddU32(new List<byte>(), 1), 2);
            var packet = MakePacket("test", data.ToArray());
            V550InstanceHandler.HandleSetRaidDifficulty(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestCharacterRenameResultModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0);
            data.Add(0x08); // HasGuid clear, name length 4
            data.AddRange(Encoding.UTF8.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550CharacterHandler.HandleServerCharRename(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestCharacterRenameResultOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0);
            data.Add(0x08); // HasGuid clear, name length 4
            data.AddRange(Encoding.UTF8.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550CharacterHandler.HandleServerCharRename(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestCommerceTokenGetLogOrderModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            const uint owner = 0x11223344;
            const ulong buyout = 0x5566778899AABBCC;
            var data = new List<byte>();
            AddU32(data, 1); // UnkInt
            AddU32(data, 2); // Result
            AddU32(data, 1); // TokenCount
            AddU64(data, 3); // DistributionID
            AddU64(data, 4); // DateCreated
            AddU32(data, owner);
            AddU64(data, buyout);
            AddU32(data, 5); // EndTime
            var writer = new StringBuilder();
            var packet = new Packet(data.ToArray(), 0, DateTime.UtcNow, Direction.ServerToClient, 0,
                writer, "test");
            V550TokenHandler.HandleCommerceTokenGetLogResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
            var text = writer.ToString();
            Assert.That(text.IndexOf("Owner: " + owner, StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0));
            Assert.That(text.IndexOf("BuyoutPrice: " + buyout, StringComparison.Ordinal),
                Is.GreaterThan(text.IndexOf("Owner: " + owner, StringComparison.Ordinal)));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestCommerceTokenGetLogOrderOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1); // UnkInt
            AddU32(data, 2); // Result
            AddU32(data, 1); // TokenCount
            AddU64(data, 3); // DistributionID
            AddU64(data, 4); // DateCreated
            AddU64(data, 5); // BuyoutPrice
            AddU32(data, 6); // Owner
            AddU32(data, 7); // EndTime
            var packet = MakePacket("test", data.ToArray());
            V550TokenHandler.HandleCommerceTokenGetLogResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        private static byte[] PlaySpellVisualData(bool modern)
        {
            var data = new List<byte>();
            AddZeroGuid(data);
            AddZeroGuid(data);
            AddZeroGuid(data);
            data.AddRange(new byte[12]); // TargetPosition
            AddU32(data, 100); // SpellVisualID
            AddU32(data, 0); // TravelSpeed
            if (modern)
            {
                data.Add(1); // HitReason
                data.Add(2); // MissReason
                data.Add(3); // ReflectStatus
            }
            else
            {
                AddU16(data, 1);
                AddU16(data, 2);
                AddU16(data, 3);
            }
            AddU32(data, 0); // LaunchDelay
            AddU32(data, 0); // MinDuration
            data.Add(0x80); // SpeedAsTime bit
            return data.ToArray();
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestPlaySpellVisualModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = PlaySpellVisualData(true);
            var packet = MakePacket("test", data);
            V550SpellHandler.HandleCastVisual(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestPlaySpellVisualOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = PlaySpellVisualData(false);
            var packet = MakePacket("test", data);
            V550SpellHandler.HandleCastVisual(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        private static byte[] RaidInstanceMessageData(bool target)
        {
            var data = new List<byte>();
            AddU32(data, 1); // Type
            AddU32(data, 2); // MapID
            if (target)
                AddU16(data, 3); // DifficultyID
            else
                AddU32(data, 3); // DifficultyID
            AddU32(data, 4); // TimeLeft
            data.Add(4); // Message length
            data.Add(0); // Locked/Extended bits
            data.AddRange(Encoding.UTF8.GetBytes("Test"));
            return data.ToArray();
        }

        [TestCaseSource(nameof(TargetBuilds))]
        public void TestRaidInstanceMessageTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = RaidInstanceMessageData(true);
            var packet = MakePacket("test", data);
            V550InstanceHandler.HandleRaidInstanceMessage(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(NonTargetBuilds))]
        public void TestRaidInstanceMessageNonTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = RaidInstanceMessageData(false);
            var packet = MakePacket("test", data);
            V550InstanceHandler.HandleRaidInstanceMessage(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        private static byte[] WorldServerInfoData(bool target)
        {
            var data = new List<byte>();
            if (target)
            {
                AddU16(data, 1); // DifficultyID
                AddZeroGuid(data); // HouseGUID
                AddZeroGuid(data); // HouseOwnerAccountGUID
                AddZeroGuid(data); // HouseCosmeticOwnerGUID
                AddZeroGuid(data); // NeighborhoodGUID
            }
            else
            {
                AddU32(data, 1); // DifficultyID
            }
            data.Add(0xF8); // IsTournamentRealm/XRealmPvpAlert and all three restricted flags
            AddU32(data, 70); // RestrictedAccountMaxLevel
            AddU64(data, 100); // RestrictedAccountMaxMoney
            AddU32(data, 25); // InstanceGroupSize
            return data.ToArray();
        }

        [TestCaseSource(nameof(TargetBuilds))]
        public void TestWorldServerInfoTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = WorldServerInfoData(true);
            var packet = MakePacket("test", data);
            V550MiscellaneousHandler.HandleWorldServerInfo(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(NonTargetBuilds))]
        public void TestWorldServerInfoNonTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = WorldServerInfoData(false);
            var packet = MakePacket("test", data);
            V550MiscellaneousHandler.HandleWorldServerInfo(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(UpdateFlagsGuidBuilds))]
        public void TestUpdateCharacterFlagsWithGuid(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            data.Add(0xF0); // All four flags present
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU32(data, 4);
            var packet = MakePacket("test", data.ToArray());
            V550CharacterHandler.HandleUpdateCharacterFlags(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestUpdateCharacterFlagsWithoutGuid1157(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            data.Add(0xF0); // All four flags present
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU32(data, 4);
            var packet = MakePacket("test", data.ToArray());
            V550CharacterHandler.HandleUpdateCharacterFlags(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(ExpandedTradeSkillBuilds))]
        public void TestShowTradeSkillExpandedSchema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            int[] counts = { 2, 1, 1, 1, 1, 2, 3 };
            var data = new List<byte>();
            AddZeroGuid(data); // PlayerGUID
            AddU32(data, 100); // SpellID
            foreach (var count in counts)
                AddU32(data, (uint)count);
            for (int i = 0; i < counts[0]; i++) AddU32(data, (uint)(10 + i));
            for (int i = 0; i < counts[1]; i++) AddU32(data, (uint)(20 + i));
            for (int i = 0; i < counts[2]; i++) AddU32(data, (uint)(30 + i));
            for (int i = 0; i < counts[3]; i++) AddU32(data, (uint)(40 + i));
            for (int i = 0; i < counts[4]; i++) AddU32(data, (uint)(50 + i));
            for (int i = 0; i < counts[5]; i++) AddU16(data, (ushort)(60 + i));
            for (int i = 0; i < counts[6]; i++) AddU16(data, (ushort)(70 + i));
            var packet = MakePacket("test", data.ToArray());
            V550SpellHandler.HandleShowTradeSkillResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        private static byte[] InstanceInfoData(bool target)
        {
            var data = new List<byte>();
            AddU32(data, 1); // LocksCount
            if (target)
            {
                AddU32(data, 2); // MapID
                AddU16(data, 3); // DifficultyID
                AddU64(data, 4); // InstanceID
                AddU32(data, 5); // TimeRemaining
                AddU32(data, 6); // Completed_mask
            }
            else
            {
                AddU64(data, 4); // InstanceID
                AddU32(data, 2); // MapID
                AddU32(data, 3); // DifficultyID
                AddU32(data, 5); // TimeRemaining
                AddU32(data, 6); // Completed_mask
            }
            data.Add(0xC0); // Locked and Extended bits
            return data.ToArray();
        }

        [TestCaseSource(nameof(TargetBuilds))]
        public void TestInstanceInfoTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = InstanceInfoData(true);
            var packet = MakePacket("test", data);
            V550InstanceHandler.HandleInstanceInfo(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(NonTargetBuilds))]
        public void TestInstanceInfoNonTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = InstanceInfoData(false);
            var packet = MakePacket("test", data);
            V550InstanceHandler.HandleInstanceInfo(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestInspectResultClassic1157(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data); // InspecteeGUID
            AddU32(data, 1); // SpecializationID
            AddU32(data, 0); // itemCount
            AddU8(data, 0); // nameLen bits (6-bit, zero)
            AddU8(data, 0); // GenderID
            AddU8(data, 0); // Race
            AddU8(data, 0); // ClassID
            AddU32(data, 0); // customizationCount
            AddU32(data, 0); // PvpTalentsCount (old schema has no Glyphs/Talents counts)
            AddU32(data, 10); // ItemLevel
            AddU8(data, 1); // LifetimeMaxRank
            AddU16(data, 2); // TodayHK
            AddU16(data, 3); // YesterdayHK
            AddU32(data, 4); // LifetimeHK
            AddU32(data, 5); // HonorLevel
            AddU32(data, 6); // UnspentTalentPoints
            AddU8(data, 0); // ActiveSpecGroup
            AddU32(data, 0); // SpecCount
            AddU8(data, 0); // IsPetTalents
            AddU8(data, 0); // HasGuildData / HasAzeriteLevel bits
            for (var i = 0; i < 9; i++)
            {
                AddU8(data, (byte)i); // Bracket
                for (var j = 0; j < 17; j++)
                    AddU32(data, (uint)j); // old 17-Int32 bracket payload
                AddU8(data, 0); // Disqualified bit
            }
            AddU32(data, 1); // TraitInspectData Level
            AddU32(data, 2); // ChrSpecializationID
            AddU32(data, 3); // TraitConfig ID
            AddU32(data, 0); // Type
            AddU32(data, 0); // entries
            AddU8(data, 0); // 9-bit Name length continuation after prior bracket bit byte (old schema has no subtrees count)
            var bytes = data.ToArray();
            var packet = MakePacket("test", bytes);
            V550CharacterHandler.HandleInspectResult(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestInstanceInfoClassic1157(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1); // LocksCount
            AddU32(data, 2); // MapID
            AddU32(data, 3); // DifficultyID
            AddU64(data, 4); // InstanceID
            AddU32(data, 5); // TimeRemaining
            AddU32(data, 6); // Completed_mask
            AddU8(data, 0xC0); // Locked and Extended bits
            var bytes = data.ToArray();
            var packet = MakePacket("test", bytes);
            V550InstanceHandler.HandleInstanceInfo(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] MailQueryNextTimeData(bool modern)
        {
            var data = new List<byte>();
            AddU32(data, 0); // NextMailTime
            AddU32(data, 1); // NextCount
            AddZeroGuid(data); // SenderGUID
            AddU32(data, 0); // TimeLeft
            AddU32(data, 10); // AltSenderID
            if (modern)
                AddU32(data, 20); // AltSenderType
            else
                AddU8(data, 20); // AltSenderType
            AddU32(data, 30); // StationeryID
            return data.ToArray();
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestMailQueryNextTimeModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = MailQueryNextTimeData(true);
            var packet = MakePacket("test", data);
            V550MailHandler.HandleMailQueryNextTimeResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestMailQueryNextTimeOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = MailQueryNextTimeData(false);
            var packet = MakePacket("test", data);
            V550MailHandler.HandleMailQueryNextTimeResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        private static byte[] ItemRefundResultData(bool modern, bool withContents)
        {
            var data = new List<byte>();
            AddZeroGuid(data); // ItemGUID
            if (modern)
                AddU32(data, 1); // Result
            else
                AddU8(data, 1); // Result
            data.Add(withContents ? (byte)0x80 : (byte)0x00); // HasContents bit7
            if (!withContents)
                return data.ToArray();
            AddU64(data, 500); // Money
            for (int i = 0; i < 10; i++)
                AddU32(data, (uint)(100 + i)); // 5 refund items
            for (int i = 0; i < 10; i++)
                AddU32(data, (uint)(200 + i)); // 5 refund currencies
            return data.ToArray();
        }

        [TestCaseSource(nameof(Post553Builds))]
        public void TestItemPurchaseRefundResultModern(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = ItemRefundResultData(true, true);
            var packet = MakePacket("test", data);
            V550ItemHandler.HandleItemPurchaseRefundResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestItemPurchaseRefundResultOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = ItemRefundResultData(false, true);
            var packet = MakePacket("test", data);
            V550ItemHandler.HandleItemPurchaseRefundResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        private static byte[] CalendarSendCalendarData(bool target)
        {
            var data = new List<byte>();
            AddU32(data, 1); // ServerTime
            AddU32(data, 1); // InvitesCount
            AddU32(data, 1); // EventsCount
            AddU32(data, 1); // RaidLockoutsCount
            AddU32(data, 1); // RaidResetsCount

            // RaidLockoutInfo
            if (target)
            {
                AddU32(data, 2); // MapID
                AddU16(data, 3); // DifficultyID
                AddU32(data, 4); // ExpireTime
                AddU64(data, 5); // InstanceID
            }
            else
            {
                AddU64(data, 5); // InstanceID
                AddU32(data, 2); // MapID
                AddU32(data, 3); // DifficultyID
                AddU32(data, 4); // ExpireTime
            }

            // RaidResetInfo
            AddU32(data, 6); // MapID
            AddU32(data, 7); // Unk340_1
            AddU32(data, 8); // IntervalSeconds
            AddU32(data, 9); // OffsetSeconds
            if (target)
                AddU16(data, 10); // Difficulty
            else
                AddU32(data, 10); // Difficulty

            // InviteInfo
            AddU64(data, 11); // EventID
            AddU64(data, 12); // InviteID
            AddU8(data, 1); // Status
            AddU8(data, 2); // Moderator
            AddU8(data, 3); // InviteType
            AddZeroGuid(data); // InviterGUID
            data.Add(0x80); // IgnoreFriendAndGuildRestriction bit

            // EventInfo
            AddU64(data, 13); // EventID
            AddU8(data, 1); // EventType
            AddU32(data, 14); // Date
            AddU16(data, 15); // Flags
            AddU32(data, 16); // TextureID
            AddU64(data, 17); // EventClubID
            AddZeroGuid(data); // OwnerGUID
            data.Add(4); // EventName length
            data.AddRange(Encoding.UTF8.GetBytes("Test"));
            return data.ToArray();
        }

        [TestCaseSource(nameof(TargetBuilds))]
        public void TestCalendarSendCalendarTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = CalendarSendCalendarData(true);
            var packet = MakePacket("test", data);
            V550CalendarHandler.HandleCalendarSendCalendar(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(NonTargetBuilds))]
        public void TestCalendarSendCalendarNonTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = CalendarSendCalendarData(false);
            var packet = MakePacket("test", data);
            V550CalendarHandler.HandleCalendarSendCalendar(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        private static byte[] PartyMemberFullStateData(bool modernStatus, bool targetCtrOptions)
        {
            var data = new List<byte>();
            data.Add(0x80); // ForEnemy bit7
            AddU8(data, 1); AddU8(data, 2); // PartyType
            if (modernStatus)
                AddU32(data, 3); // Status
            else
                AddU16(data, 3); // Status
            AddU8(data, 4); // PowerType
            AddU16(data, 5); // PowerDisplayID
            AddU32(data, 6); // CurrentHealth
            AddU32(data, 7); // MaxHealth
            AddU16(data, 8); // CurrentPower
            AddU16(data, 9); // MaxPower
            AddU16(data, 10); // Level
            AddU16(data, 11); // SpecID
            AddU16(data, 12); // ZoneID
            AddU16(data, 13); // WmoGroupID
            AddU32(data, 14); // WmoDoodadPlacementID
            AddU16(data, 15); // PositionX
            AddU16(data, 16); // PositionY
            AddU16(data, 17); // PositionZ
            AddU32(data, 18); // VehicleSeat
            AddU32(data, 1); // AuraCount

            // ReadPhaseInfos
            AddU32(data, 19); // PhaseShiftFlags
            AddU32(data, 1); // PhaseCount
            AddZeroGuid(data); // PersonalGUID
            AddU32(data, 20); // PhaseFlags
            AddU16(data, 21); // Phase Id

            // ReadCtrOptions
            if (targetCtrOptions)
            {
                AddU32(data, 1); // ConditionalFlagsCount
                AddU8(data, 2); // FactionGroup
                AddU32(data, 3); // ChromieTimeExpansionMask
                AddU32(data, 4); // ConditionalFlags[0]
            }
            else
            {
                AddU32(data, 4); // ConditionalFlags
                AddU8(data, 2); // FactionGroup
                AddU32(data, 3); // ChromieTimeExpansionMask
            }

            // Aura
            AddU32(data, 22); // Aura
            AddU16(data, 23); // Flags
            AddU32(data, 24); // ActiveFlags
            AddU32(data, 1); // PointsCount
            AddU32(data, 0); // Points

            data.Add(0x80); // HasPet bit7
            AddZeroGuid(data); // PetGuid
            AddU32(data, 25); // ModelId
            AddU32(data, 26); // CurrentHealth
            AddU32(data, 27); // MaxHealth
            AddU32(data, 1); // PetAuraCount
            AddU32(data, 28); // PetAura
            AddU16(data, 29); // PetAura Flags
            AddU32(data, 30); // PetAura ActiveFlags
            AddU32(data, 1); // PetAura PointsCount
            AddU32(data, 0); // PetAura Points
            data.Add(4); // PetName length
            data.AddRange(Encoding.UTF8.GetBytes("Test"));
            AddZeroGuid(data); // MemberGuid
            return data.ToArray();
        }

        [TestCaseSource(nameof(TargetBuilds))]
        public void TestPartyMemberFullStateTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = PartyMemberFullStateData(true, true);
            var packet = MakePacket("test", data);
            V550GroupHandler.HandlePartyMemberFullState(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(Post553NonTargetBuilds))]
        public void TestPartyMemberFullStatePost553NonTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = PartyMemberFullStateData(true, false);
            var packet = MakePacket("test", data);
            V550GroupHandler.HandlePartyMemberFullState(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestPartyMemberFullStateOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = PartyMemberFullStateData(false, false);
            var packet = MakePacket("test", data);
            V550GroupHandler.HandlePartyMemberFullState(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        private static byte[] PartyMemberPartialStateData(bool modernFlags, bool targetCtrOptions)
        {
            var data = new List<byte>();
            data.Add(0x08); // flagsChanged bit3
            data.Add(0x00);
            data.Add(0x04); // ctrOptionsChanged bit2 of third byte
            AddZeroGuid(data); // AffectedGUID

            if (modernFlags)
                AddU32(data, 1); // Flags
            else
                AddU16(data, 1); // Flags

            if (targetCtrOptions)
            {
                AddU32(data, 1); // ConditionalFlagsCount
                AddU8(data, 2); // FactionGroup
                AddU32(data, 3); // ChromieTimeExpansionMask
                AddU32(data, 4); // ConditionalFlags[0]
            }
            else
            {
                AddU32(data, 4); // ConditionalFlags
                AddU8(data, 2); // FactionGroup
                AddU32(data, 3); // ChromieTimeExpansionMask
            }
            return data.ToArray();
        }

        [TestCaseSource(nameof(TargetBuilds))]
        public void TestPartyMemberPartialStateTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = PartyMemberPartialStateData(true, true);
            var packet = MakePacket("test", data);
            V550GroupHandler.HandlePartyMemberPartialState(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(Post553NonTargetBuilds))]
        public void TestPartyMemberPartialStatePost553NonTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = PartyMemberPartialStateData(true, false);
            var packet = MakePacket("test", data);
            V550GroupHandler.HandlePartyMemberPartialState(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(OldBuilds))]
        public void TestPartyMemberPartialStateOld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = PartyMemberPartialStateData(false, false);
            var packet = MakePacket("test", data);
            V550GroupHandler.HandlePartyMemberPartialState(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        private static IEnumerable<TestCaseData> GodModeBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        [TestCaseSource(nameof(GodModeBuilds))]
        public void TestGodMode(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new byte[] { 0x80 };
            var packet = MakePacket("test", data);
            V550MiscellaneousHandler.HandleGodMode(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(GodModeBuilds))]
        public void TestPetGodMode(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new byte[] { 0x80 };
            var packet = MakePacket("test", data);
            V550MiscellaneousHandler.HandlePetGodMode(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestGodModeNotRegisteredOnLegacy1157(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var attrs = typeof(V550MiscellaneousHandler).GetMethod("HandleGodMode")
                .GetCustomAttributes(typeof(WowPacketParser.Parsing.ParserAttribute), false)
                .Cast<WowPacketParser.Parsing.ParserAttribute>();
            Assert.That(attrs.Any(attr => attr.Opcode == Opcode.SMSG_GOD_MODE), Is.False);
        }

        [TestCaseSource(nameof(GodModeBuilds))]
        public void TestMovementEnforcementAlert(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // 12-bit big-endian length 4 in the high bits of two bytes, then "Test".
            var data = new byte[] { 0x00, 0x40, (byte)'T', (byte)'e', (byte)'s', (byte)'t' };
            var packet = MakePacket("test", data);
            WowPacketParserModule.V5_5_0_61735.Parsers.MovementHandler.HandleMovementEnforcementAlert(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(GodModeBuilds))]
        public void TestLobbyMatchmakerPartyInviteRejected(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // 6-bit length 4 in bits 7..2, then "Test".
            var data = new byte[] { 0x10, (byte)'T', (byte)'e', (byte)'s', (byte)'t' };
            var packet = MakePacket("test", data);
            V550MiscellaneousHandler.HandleLobbyMatchmakerPartyInviteRejected(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestMovementAndLobbyHandlersNotRegisteredOnLegacy1157(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var movementAttrs = typeof(WowPacketParserModule.V5_5_0_61735.Parsers.MovementHandler)
                .GetMethod("HandleMovementEnforcementAlert")
                .GetCustomAttributes(typeof(WowPacketParser.Parsing.ParserAttribute), false)
                .Cast<WowPacketParser.Parsing.ParserAttribute>();
            var lobbyAttrs = typeof(V550MiscellaneousHandler).GetMethod("HandleLobbyMatchmakerPartyInviteRejected")
                .GetCustomAttributes(typeof(WowPacketParser.Parsing.ParserAttribute), false)
                .Cast<WowPacketParser.Parsing.ParserAttribute>();
            Assert.That(movementAttrs.Any(attr => attr.Opcode == Opcode.SMSG_MOVEMENT_ENFORCEMENT_ALERT), Is.False);
            Assert.That(lobbyAttrs.Any(attr => attr.Opcode == Opcode.SMSG_LOBBY_MATCHMAKER_PARTY_INVITE_REJECTED), Is.False);
        }

        private static IEnumerable<TestCaseData> SimpleHandlerBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static IEnumerable<TestCaseData> LegacyAddonListBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63311);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_60141);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_63696);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
        }

        [TestCaseSource(nameof(TargetBuilds))]
        public void TestAddonListRequestTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU32(data, 2);
            AddU8(data, 3);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleAddonListRequest(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(LegacyAddonListBuilds))]
        public void TestAddonListRequestLegacyMoP(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertRegistered(typeof(V550MiscellaneousHandler), "HandleAddonListRequest", Opcode.SMSG_ADDON_LIST_REQUEST);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU16(data, 2);
            AddU8(data, 3);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleAddonListRequest(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestAddonListRequestNotRegisteredOnPreTargetBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var attrs = typeof(V550MiscellaneousHandler).GetMethod("HandleAddonListRequest")
                .GetCustomAttributes(typeof(WowPacketParser.Parsing.ParserAttribute), false)
                .Cast<WowPacketParser.Parsing.ParserAttribute>();
            Assert.That(attrs.Any(attr => attr.Opcode == Opcode.SMSG_ADDON_LIST_REQUEST), Is.False);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestQuestSessionReadyCheck(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550QuestHandler.HandleQuestSessionReadyCheck(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestQuestSessionResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 1);
            AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550QuestHandler.HandleQuestSessionResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestTalentGroupRoleChanged(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 1);
            AddU8(data, 2);
            var packet = MakePacket("test", data.ToArray());
            V550SpellHandler.HandleTalentGroupRoleChanged(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestSetFactionAtWarResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU16(data, 2);
            var packet = MakePacket("test", data.ToArray());
            V550ReputationHandler.HandleSetFactionAtWarResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestUiAction(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleUiAction(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestReattachResurrect(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleReattachResurrect(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestSetForgeMaster(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleSetForgeMaster(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestSocketGemsFailure(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550ItemHandler.HandleSocketGemsFailure(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestConsumableTokenRedeemResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            var packet = MakePacket("test", data.ToArray());
            V550TokenHandler.HandleConsumableTokenRedeemResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestSimpleHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550QuestHandler), "HandleQuestSessionReadyCheck", Opcode.SMSG_QUEST_SESSION_READY_CHECK);
            AssertNotRegistered(typeof(V550QuestHandler), "HandleQuestSessionResult", Opcode.SMSG_QUEST_SESSION_RESULT);
            AssertNotRegistered(typeof(V550SpellHandler), "HandleTalentGroupRoleChanged", Opcode.SMSG_TALENT_GROUP_ROLE_CHANGED);
            AssertNotRegistered(typeof(V550ReputationHandler), "HandleSetFactionAtWarResponse", Opcode.SMSG_SET_FACTION_AT_WAR);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleUiAction", Opcode.SMSG_UI_ACTION);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleReattachResurrect", Opcode.SMSG_REATTACH_RESURRECT);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleSetForgeMaster", Opcode.SMSG_SET_FORGE_MASTER);
            AssertNotRegistered(typeof(V550ItemHandler), "HandleSocketGemsFailure", Opcode.SMSG_SOCKET_GEMS_FAILURE);
            AssertNotRegistered(typeof(V550TokenHandler), "HandleConsumableTokenRedeemResponse", Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_RESPONSE);
        }

        private static void AssertNotRegistered(Type handlerType, string methodName, Opcode opcode)
        {
            var attrs = handlerType.GetMethod(methodName)
                .GetCustomAttributes(typeof(WowPacketParser.Parsing.ParserAttribute), false)
                .Cast<WowPacketParser.Parsing.ParserAttribute>();
            Assert.That(attrs.Any(attr => attr.Opcode == opcode), Is.False);
        }

        private static void AssertRegistered(Type handlerType, string methodName, Opcode opcode)
        {
            var attrs = handlerType.GetMethod(methodName)
                .GetCustomAttributes(typeof(WowPacketParser.Parsing.ParserAttribute), false)
                .Cast<WowPacketParser.Parsing.ParserAttribute>();
            Assert.That(attrs.Any(attr => attr.Opcode == opcode), Is.True);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestLobbyMatchmakerReceiveInvite(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            // 6-bit string length 4 in the high bits of one byte, then "Test".
            AddU8(data, 0x10);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleLobbyMatchmakerReceiveInvite(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestLobbyMatchmakerQueueResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0xA0);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleLobbyMatchmakerQueueResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestSceneObjectEvent(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU8(data, 4);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550SceneHandler.HandleSceneObjectEvent(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestFailedQuestTurnIn(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            // 9-bit string length 4: 000000100 split across two bytes.
            AddU8(data, 0x02);
            AddU8(data, 0x00);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550QuestHandler.HandleFailedQuestTurnIn(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestQuestSessionReadyCheckResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550QuestHandler.HandleQuestSessionReadyCheckResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestSpecInvoluntarilyChanged(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550SpellHandler.HandleSpecInvoluntarilyChanged(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestLiveRegionAccountRestoreResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleLiveRegionAccountRestoreResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestLiveRegionCharacterCopyResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleLiveRegionCharacterCopyResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestInventoryFixupComplete(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0xC0);
            var packet = MakePacket("test", data.ToArray());
            V550ItemHandler.HandleInventoryFixupComplete(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestConsumableTokenRedeemConfirmRequired(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU64(data, 4);
            AddU64(data, 5);
            AddU32(data, 6);
            AddU8(data, 0xC0);
            var packet = MakePacket("test", data.ToArray());
            V550TokenHandler.HandleConsumableTokenRedeemConfirmRequired(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestAccountNotificationsResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 2);
            AddU64(data, 1);
            AddU64(data, 2);
            AddU64(data, 3);
            AddU64(data, 4);
            var packet = MakePacket("test", data.ToArray());
            V550AccountDataHandler.HandleAccountNotificationsResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestStructuredHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleLobbyMatchmakerReceiveInvite", Opcode.SMSG_LOBBY_MATCHMAKER_RECEIVE_INVITE);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleLobbyMatchmakerQueueResult", Opcode.SMSG_LOBBY_MATCHMAKER_QUEUE_RESULT);
            AssertNotRegistered(typeof(V550SceneHandler), "HandleSceneObjectEvent", Opcode.SMSG_SCENE_OBJECT_EVENT);
            AssertNotRegistered(typeof(V550QuestHandler), "HandleFailedQuestTurnIn", Opcode.SMSG_FAILED_QUEST_TURN_IN);
            AssertNotRegistered(typeof(V550QuestHandler), "HandleQuestSessionReadyCheckResponse", Opcode.SMSG_QUEST_SESSION_READY_CHECK_RESPONSE);
            AssertNotRegistered(typeof(V550SpellHandler), "HandleSpecInvoluntarilyChanged", Opcode.SMSG_SPEC_INVOLUNTARILY_CHANGED);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleLiveRegionAccountRestoreResult", Opcode.SMSG_LIVE_REGION_ACCOUNT_RESTORE_RESULT);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleLiveRegionCharacterCopyResult", Opcode.SMSG_LIVE_REGION_CHARACTER_COPY_RESULT);
            AssertNotRegistered(typeof(V550ItemHandler), "HandleInventoryFixupComplete", Opcode.SMSG_INVENTORY_FIXUP_COMPLETE);
            AssertNotRegistered(typeof(V550TokenHandler), "HandleConsumableTokenRedeemConfirmRequired", Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_CONFIRM_REQUIRED);
            AssertNotRegistered(typeof(V550AccountDataHandler), "HandleAccountNotificationsResponse", Opcode.SMSG_ACCOUNT_NOTIFICATIONS_RESPONSE);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestClubFinderWhisperApplicantResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550ContactHandler.HandleClubFinderWhisperApplicantResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestClubFinderResponsePostRecruitmentMessage(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU8(data, 0xFC);
            var packet = MakePacket("test", data.ToArray());
            V550ContactHandler.HandleClubFinderResponsePostRecruitmentMessage(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestClubFinderGetClubPostingIdsResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 2);
            AddU64(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU64(data, 4);
            AddU32(data, 5);
            AddU32(data, 6);
            var packet = MakePacket("test", data.ToArray());
            V550ContactHandler.HandleClubFinderGetClubPostingIdsResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestReturnRecruitingClubs(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 2);
            AddU32(data, 1);
            AddU32(data, 2);
            AddU8(data, 0xA0);
            var packet = MakePacket("test", data.ToArray());
            V550ContactHandler.HandleReturnRecruitingClubs(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestCommentatorStateChanged(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550BattlegroundHandler.HandleCommentatorStateChanged(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestCheckWargameEntry(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU64(data, 1);
            AddU64(data, 2);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550BattlegroundHandler.HandleCheckWargameEntry(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestCameraEffect(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU32(data, 2);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleCameraEffect(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestGetRemainingGameTimeResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550AccountDataHandler.HandleGetRemainingGameTimeResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestGenerateSsoTokenResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU64(data, 3);
            AddU64(data, 4);
            // 7-bit string length 4 in bits 7..1, then "Test".
            AddU8(data, 0x08);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550AccountDataHandler.HandleGenerateSsoTokenResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestUpdateGameTimeState(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU8(data, 0xE0);
            var packet = MakePacket("test", data.ToArray());
            V550AccountDataHandler.HandleUpdateGameTimeState(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestScenarioUiUpdate(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU8(data, 0x80);
            AddU32(data, 4);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550ScenarioHandler.HandleScenarioUiUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestRuneRegenDebug(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU32(data, 2);
            AddU32(data, 2);
            AddU32(data, 4);
            AddU32(data, 5);
            AddU32(data, 6);
            AddU32(data, 7);
            var packet = MakePacket("test", data.ToArray());
            V550SpellHandler.HandleRuneRegenDebug(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestClubCommentatorHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleClubFinderWhisperApplicantResponse", Opcode.SMSG_CLUB_FINDER_WHISPER_APPLICANT_RESPONSE);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleClubFinderResponsePostRecruitmentMessage", Opcode.SMSG_CLUB_FINDER_RESPONSE_POST_RECRUITMENT_MESSAGE);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleClubFinderGetClubPostingIdsResponse", Opcode.SMSG_CLUB_FINDER_GET_CLUB_POSTING_IDS_RESPONSE);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleReturnRecruitingClubs", Opcode.SMSG_RETURN_RECRUITING_CLUBS);
            AssertNotRegistered(typeof(V550BattlegroundHandler), "HandleCommentatorStateChanged", Opcode.SMSG_COMMENTATOR_STATE_CHANGED);
            AssertNotRegistered(typeof(V550BattlegroundHandler), "HandleCheckWargameEntry", Opcode.SMSG_CHECK_WARGAME_ENTRY);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleCameraEffect", Opcode.SMSG_CAMERA_EFFECT);
            AssertNotRegistered(typeof(V550AccountDataHandler), "HandleGetRemainingGameTimeResponse", Opcode.SMSG_GET_REMAINING_GAME_TIME_RESPONSE);
            AssertNotRegistered(typeof(V550AccountDataHandler), "HandleGenerateSsoTokenResponse", Opcode.SMSG_GENERATE_SSO_TOKEN_RESPONSE);
            AssertNotRegistered(typeof(V550AccountDataHandler), "HandleUpdateGameTimeState", Opcode.SMSG_UPDATE_GAME_TIME_STATE);
            AssertNotRegistered(typeof(V550ScenarioHandler), "HandleScenarioUiUpdate", Opcode.SMSG_SCENARIO_UI_UPDATE);
            AssertNotRegistered(typeof(V550SpellHandler), "HandleRuneRegenDebug", Opcode.SMSG_RUNE_REGEN_DEBUG);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestNewDataBuild(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            for (var i = 0; i < 16; ++i)
            {
                AddU8(data, (byte)i);
                AddU8(data, (byte)(i + 16));
            }
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleNewDataBuild(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestPreloadWorld(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            for (uint i = 1; i <= 11; ++i)
                AddU32(data, i);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandlePreloadWorld(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestPetBattleDebugQueueDumpResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 2);
            AddU64(data, 1);
            for (var i = 0; i < 2; ++i)
            {
                AddZeroGuid(data);
                AddU32(data, 2);
                AddU32(data, 3);
                AddU64(data, 4);
                AddU8(data, 0x80);
            }
            var packet = MakePacket("test", data.ToArray());
            V550BattlePetHandler.HandlePetBattleDebugQueueDumpResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestAccountExportResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU8(data, 3);
            AddU32(data, 4);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550AccountDataHandler.HandleAccountExportResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestCheatIgnoreDiminishingReturns(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550CombatHandler.HandleCheatIgnoreDiminishingReturns(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestGuildChangeNameResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550GuildHandler.HandleGuildChangeNameResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestDuelArranged(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleDuelArranged(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestRestartGlobalCooldown(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            var packet = MakePacket("test", data.ToArray());
            V550SpellHandler.HandleRestartGlobalCooldown(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [Test]
        public void TestRestartGlobalCooldown551Boundary()
        {
            // 5.5.1 lower bound: opcode mapping added 2026-12-20 after binary proof
            // that dispatch slot 0x50 of the 0x510000 switch is this handler
            // (descriptor + packed-GUID field read + U32 read, structure identical
            // to the proven 5.5.3 case). 
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_1_63311);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            var packet = MakePacket("test", data.ToArray());
            V550SpellHandler.HandleRestartGlobalCooldown(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestWargameRequestOpponentResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550BattlegroundHandler.HandleWargameRequestOpponentResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestWargameRequestSuccessfullySentToOpponent(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            var packet = MakePacket("test", data.ToArray());
            V550BattlegroundHandler.HandleWargameRequestSuccessfullySentToOpponent(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestSetDfFastLaunchResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550LfgHandler.HandleSetDfFastLaunchResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestClubFinderErrorMessage(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0xF0);
            var packet = MakePacket("test", data.ToArray());
            V550ContactHandler.HandleClubFinderErrorMessage(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestNewBuildPreloadWargameHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleNewDataBuild", Opcode.SMSG_NEW_DATA_BUILD);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandlePreloadWorld", Opcode.SMSG_PRELOAD_WORLD);
            AssertNotRegistered(typeof(V550BattlePetHandler), "HandlePetBattleDebugQueueDumpResponse", Opcode.SMSG_PET_BATTLE_DEBUG_QUEUE_DUMP_RESPONSE);
            AssertNotRegistered(typeof(V550AccountDataHandler), "HandleAccountExportResponse", Opcode.SMSG_ACCOUNT_EXPORT_RESPONSE);
            AssertNotRegistered(typeof(V550CombatHandler), "HandleCheatIgnoreDiminishingReturns", Opcode.SMSG_CHEAT_IGNORE_DIMISHING_RETURNS);
            AssertNotRegistered(typeof(V550GuildHandler), "HandleGuildChangeNameResponse", Opcode.SMSG_GUILD_CHANGE_NAME_RESULT);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleDuelArranged", Opcode.SMSG_DUEL_ARRANGED);
            AssertNotRegistered(typeof(V550SpellHandler), "HandleRestartGlobalCooldown", Opcode.SMSG_RESTART_GLOBAL_COOLDOWN);
            AssertNotRegistered(typeof(V550BattlegroundHandler), "HandleWargameRequestOpponentResponse", Opcode.SMSG_WARGAME_REQUEST_OPPONENT_RESPONSE);
            AssertNotRegistered(typeof(V550BattlegroundHandler), "HandleWargameRequestSuccessfullySentToOpponent", Opcode.SMSG_WARGAME_REQUEST_SUCCESSFULLY_SENT_TO_OPPONENT);
            AssertNotRegistered(typeof(V550LfgHandler), "HandleSetDfFastLaunchResult", Opcode.SMSG_SET_DF_FAST_LAUNCH_RESULT);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleClubFinderErrorMessage", Opcode.SMSG_CLUB_FINDER_ERROR_MESSAGE);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestBatchPresenceSubscription(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x80);
            AddU32(data, 2);
            if (IsTargetStateBuildForTest(build))
            {
                AddU64(data, 1);
                AddU64(data, 2);
            }
            else
            {
                AddU32(data, 1);
                AddU32(data, 2);
            }
            var packet = MakePacket("test", data.ToArray());
            V550ContactHandler.HandleBatchPresenceSubscription(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestLobbyMatchmakerLobbyAcquiredServer(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            if (IsTargetStateBuildForTest(build))
                AddU32(data, 2);
            else
                AddU16(data, 2);
            AddU8(data, 3);
            AddU32(data, 4);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleLobbyMatchmakerLobbyAcquiredServer(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestSummonRaidMemberValidateFailed(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 2);
            for (var i = 0; i < 2; ++i)
            {
                AddZeroGuid(data);
                if (UsesPost553ForTest(build))
                    AddU8(data, 3);
                else
                    AddU32(data, 3);
            }
            var packet = MakePacket("test", data.ToArray());
            V550GroupHandler.HandleSummonRaidMemberValidateFailed(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestServerFirstAchievements(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 2);
            for (var i = 0; i < 2; ++i)
            {
                AddZeroGuid(data);
                AddU32(data, (uint)(i + 1));
            }
            AddU8(data, 0xC0);
            var packet = MakePacket("test", data.ToArray());
            V550AchievementHandler.HandleServerFirstAchievements(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestCanRedeemTokenForBalanceResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            if (UsesPost553ForTest(build))
            {
                AddU32(data, 1);
                AddU64(data, 2);
                AddU64(data, 3);
                AddU32(data, 4);
            }
            else
            {
                AddU64(data, 2);
                AddU32(data, 1);
                AddU64(data, 3);
                AddU32(data, 4);
            }
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550TokenHandler.HandleCanRedeemTokenForBalanceResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestLfgReadyCheckUpdate(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 1);
            AddU8(data, 2);
            AddU32(data, 2);
            AddU64(data, 3);
            AddU64(data, 4);
            AddU32(data, 2);
            AddU8(data, 0x80);
            for (var i = 0; i < 2; ++i)
            {
                AddZeroGuid(data);
                AddU8(data, 0xC0);
            }
            var packet = MakePacket("test", data.ToArray());
            V550LfgHandler.HandleLfgReadyCheckUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestLfgBatchTokenHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleBatchPresenceSubscription", Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleLobbyMatchmakerLobbyAcquiredServer", Opcode.SMSG_LOBBY_MATCHMAKER_LOBBY_ACQUIRED_SERVER);
            AssertNotRegistered(typeof(V550GroupHandler), "HandleSummonRaidMemberValidateFailed", Opcode.SMSG_SUMMON_RAID_MEMBER_VALIDATE_FAILED);
            AssertNotRegistered(typeof(V550AchievementHandler), "HandleServerFirstAchievements", Opcode.SMSG_SERVER_FIRST_ACHIEVEMENTS);
            AssertNotRegistered(typeof(V550TokenHandler), "HandleCanRedeemTokenForBalanceResponse", Opcode.SMSG_CAN_REDEEM_TOKEN_FOR_BALANCE_RESPONSE);
            AssertNotRegistered(typeof(V550LfgHandler), "HandleLfgReadyCheckUpdate", Opcode.SMSG_LFG_READY_CHECK_UPDATE);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestCurrencyTransferLog(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 2);
            for (var i = 0; i < 2; ++i)
            {
                AddZeroGuid(data);
                AddZeroGuid(data);
                AddU32(data, (uint)(i + 1));
                AddU32(data, (uint)(i + 2));
                AddU32(data, (uint)(i + 3));
                AddU64(data, (ulong)(i + 4));
            }
            var packet = MakePacket("test", data.ToArray());
            V550CurrencyHandler.HandleCurrencyTransferLog(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        private static List<byte> BuildClubFinderApplicationListData()
        {
            var data = new List<byte>();
            AddU32(data, 2);
            AddU8(data, 0xE0);
            for (var i = 0; i < 2; ++i)
            {
                AddZeroGuid(data);
                AddZeroGuid(data);
                AddU32(data, (uint)(i + 1));
                AddU64(data, (ulong)(i + 2));
                AddU8(data, 0xA0);
            }
            return data;
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestClubFinderResponseCharacterApplicationList(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = BuildClubFinderApplicationListData();
            var packet = MakePacket("test", data.ToArray());
            V550ContactHandler.HandleClubFinderApplicationList(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestClubFinderUpdateApplications(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = BuildClubFinderApplicationListData();
            var packet = MakePacket("test", data.ToArray());
            V550ContactHandler.HandleClubFinderApplicationList(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestLatencyReportPing(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            for (var i = 0; i < 2; ++i)
            {
                AddU32(data, (uint)(i + 1));
                if (IsTargetStateBuildForTest(build))
                    AddU32(data, (uint)(i + 2));
                else
                    AddU16(data, (ushort)(i + 2));
                AddU8(data, (byte)(i + 3));
                AddU64(data, (ulong)(i + 4));
                AddU32(data, (uint)(i + 5));
            }
            var packet = MakePacket("test", data.ToArray());
            V550SessionHandler.HandleLatencyReportPing(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestPastTimeEvents(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 2);
            if (IsTargetStateBuildForTest(build))
            {
                AddU16(data, 1);
                for (var i = 0; i < 2; ++i)
                {
                    AddZeroGuid(data);
                    AddU16(data, (ushort)(i + 2));
                }
            }
            else
            {
                AddU32(data, 1);
                AddU32(data, 2);
                AddU32(data, 3);
            }
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandlePastTimeEvents(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestWowLabsSetWowLabsAreaIdResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleWowLabsSetWowLabsAreaIdResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestCurrencyClubFinderLatencyPastTimeHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550CurrencyHandler), "HandleCurrencyTransferLog", Opcode.SMSG_CURRENCY_TRANSFER_LOG);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleClubFinderApplicationList", Opcode.SMSG_CLUB_FINDER_RESPONSE_CHARACTER_APPLICATION_LIST);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleClubFinderApplicationList", Opcode.SMSG_CLUB_FINDER_UPDATE_APPLICATIONS);
            AssertNotRegistered(typeof(V550SessionHandler), "HandleLatencyReportPing", Opcode.SMSG_LATENCY_REPORT_PING);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandlePastTimeEvents", Opcode.SMSG_PAST_TIME_EVENTS);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleWowLabsSetWowLabsAreaIdResponse", Opcode.SMSG_WOW_LABS_SET_WOW_LABS_AREA_ID_RESPONSE);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestConsumableTokenBuyAtMarketPriceResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            var packet = MakePacket("test", data.ToArray());
            V550TokenHandler.HandleConsumableTokenBuyAtMarketPriceResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestConsumableTokenCanVeteranBuyResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU64(data, 3);
            var packet = MakePacket("test", data.ToArray());
            V550TokenHandler.HandleConsumableTokenCanVeteranBuyResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestAccountConversionStateUpdate(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550AccountDataHandler.HandleAccountConversionStateUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestQueryWowLabsAreaInfoResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 2);
            for (var i = 0; i < 2; ++i)
            {
                AddU32(data, (uint)(i + 1));
                AddU32(data, (uint)(i + 2));
                AddU32(data, (uint)(i + 3));
                AddU32(data, (uint)(i + 4));
                AddU32(data, (uint)(i + 5));
            }
            var packet = MakePacket("test", data.ToArray());
            V550ScenarioHandler.HandleQueryWowLabsAreaInfoResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V5_5_2_64068)]
        public void TestTokenBuyHandlersNotRegisteredOnPre553MoP(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550TokenHandler), "HandleConsumableTokenBuyAtMarketPriceResponse", Opcode.SMSG_CONSUMABLE_TOKEN_BUY_AT_MARKET_PRICE_RESPONSE);
            AssertNotRegistered(typeof(V550TokenHandler), "HandleConsumableTokenCanVeteranBuyResponse", Opcode.SMSG_CONSUMABLE_TOKEN_CAN_VETERAN_BUY_RESPONSE);
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestTokenAccountConversionWowLabsHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550TokenHandler), "HandleConsumableTokenBuyAtMarketPriceResponse", Opcode.SMSG_CONSUMABLE_TOKEN_BUY_AT_MARKET_PRICE_RESPONSE);
            AssertNotRegistered(typeof(V550TokenHandler), "HandleConsumableTokenCanVeteranBuyResponse", Opcode.SMSG_CONSUMABLE_TOKEN_CAN_VETERAN_BUY_RESPONSE);
            AssertNotRegistered(typeof(V550AccountDataHandler), "HandleAccountConversionStateUpdate", Opcode.SMSG_ACCOUNT_CONVERSION_STATE_UPDATE);
            AssertNotRegistered(typeof(V550ScenarioHandler), "HandleQueryWowLabsAreaInfoResponse", Opcode.SMSG_QUERY_WOW_LABS_AREA_INFO_RESPONSE);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestAccountCharacterCurrencyLists(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 2);
            for (var i = 0; i < 2; ++i)
            {
                AddZeroGuid(data);
                AddU32(data, 2);
                AddU32(data, (uint)(i + 1));
                AddU32(data, (uint)(i + 2));
                AddU32(data, (uint)(i + 3));
                AddU32(data, (uint)(i + 4));
            }
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550CurrencyHandler.HandleAccountCharacterCurrencyLists(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestLiveRegionGetAccountCharacterListResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 1);
            AddU8(data, 0x80);
            AddZeroGuid(data);
            AddZeroGuid(data);
            AddU32(data, 2);
            AddU8(data, 3);
            AddU8(data, 4);
            AddU8(data, 5);
            AddU8(data, 6);
            AddU64(data, 7);
            AddU32(data, 8);
            AddU8(data, 0x10);
            AddU8(data, 0x08);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550AccountDataHandler.HandleLiveRegionGetAccountCharacterListResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestChallengeModeRequestLeaderboardResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU32(data, 1);
            AddU32(data, 4);
            AddU32(data, 5);
            AddU32(data, 6);
            AddU32(data, 7);
            AddU32(data, 8);
            AddU32(data, 1);
            AddU32(data, 9);
            AddU32(data, 10);
            AddZeroGuid(data);
            AddU32(data, 11);
            var packet = MakePacket("test", data.ToArray());
            V550ChallengeModeHandler.HandleChallengeModeRequestLeaderboardResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestCurrencyListsLiveRegionLeaderboardHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550CurrencyHandler), "HandleAccountCharacterCurrencyLists", Opcode.SMSG_ACCOUNT_CHARACTER_CURRENCY_LISTS);
            AssertNotRegistered(typeof(V550AccountDataHandler), "HandleLiveRegionGetAccountCharacterListResult", Opcode.SMSG_LIVE_REGION_GET_ACCOUNT_CHARACTER_LIST_RESULT);
            AssertNotRegistered(typeof(V550ChallengeModeHandler), "HandleChallengeModeRequestLeaderboardResult", Opcode.SMSG_CHALLENGE_MODE_REQUEST_LEADERBOARD_RESULT);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestBroadcastLevelup(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x10);
            AddU16(data, 0x1234);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleBroadcastLevelup(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestActivateSoulbindFailed(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x50);
            AddU32(data, 1);
            var packet = MakePacket("test", data.ToArray());
            V550SpellHandler.HandleActivateSoulbindFailed(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestGetRealmHiddenResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var withString = new List<byte>();
            AddU8(withString, 0x00);
            AddU8(withString, 0x80);
            withString.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", withString.ToArray());
            V550SessionHandler.HandleGetRealmHiddenResult(packet);
            Assert.That(packet.Position, Is.EqualTo(withString.Count));

            var shortString = new List<byte>();
            AddU8(shortString, 0x00);
            AddU8(shortString, 0x20);
            var packet2 = MakePacket("test", shortString.ToArray());
            V550SessionHandler.HandleGetRealmHiddenResult(packet2);
            Assert.That(packet2.Position, Is.EqualTo(shortString.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestSpectatePlayer(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            if (IsTargetStateBuildForTest(build))
            {
                AddU32(data, 1);
                AddU64(data, 1);
                AddZeroGuid(data);
                AddZeroGuid(data);
                AddU32(data, 2);
                AddU32(data, 3);
                AddU64(data, 4);
                AddU64(data, 5);
                AddU64(data, 6);
                AddU8(data, 0xC0);
            }
            else
            {
                AddZeroGuid(data);
            }
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleSpectatePlayer(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestBroadcastSoulbindRealmHiddenSpectateHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleBroadcastLevelup", Opcode.SMSG_BROADCAST_LEVELUP);
            AssertNotRegistered(typeof(V550SpellHandler), "HandleActivateSoulbindFailed", Opcode.SMSG_ACTIVATE_SOULBIND_FAILED);
            AssertNotRegistered(typeof(V550SessionHandler), "HandleGetRealmHiddenResult", Opcode.SMSG_GET_REALM_HIDDEN_RESULT);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleSpectatePlayer", Opcode.SMSG_SPECTATE_PLAYER);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestVoiceChannelSttTokenResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU8(data, 0x08);
            AddU8(data, 0x04);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550VoiceChatHandler.HandleVoiceChannelSttTokenResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestVoiceLoginResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 1);
            AddU32(data, 2);
            AddU8(data, 0x08);
            AddU8(data, 0x20);
            AddU8(data, 0x10);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550VoiceChatHandler.HandleVoiceLoginResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestSuggestInviteInform(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x02);
            AddU8(data, 0x01);
            AddU8(data, 0x00);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550GroupHandler.HandleSuggestInviteInform(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestConsoleWrite(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x00);
            AddU8(data, 0x10);
            AddU32(data, 1);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleConsoleWrite(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestConsoleWriteRegistrationAndSchemaOnClassic1157(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertRegistered(typeof(V550MiscellaneousHandler), "HandleConsoleWrite", Opcode.SMSG_CONSOLE_WRITE);
            AssertRegistered(typeof(WowPacketParserModule.V4_4_0_54481.Parsers.MiscellaneousHandler),
                "HandleConsoleWriteClassic1157", Opcode.SMSG_CONSOLE_WRITE);
            AssertRegistered(typeof(WowPacketParserModule.V4_4_0_54481.Parsers.MiscellaneousHandler),
                "HandleAddonListRequestClassic1157", Opcode.SMSG_ADDON_LIST_REQUEST);
            AssertRegistered(typeof(WowPacketParserModule.V4_4_0_54481.Parsers.MiscellaneousHandler),
                "HandleAddBattlenetFriendResponseClassic1157", Opcode.SMSG_ADD_BATTLENET_FRIEND_RESPONSE);

            var data = new List<byte>();
            AddU8(data, 0x00);
            AddU8(data, 0x10);
            AddU32(data, 1);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleConsoleWrite(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));

            var v440data = data.ToArray();
            var v440packet = MakePacket("test", v440data);
            WowPacketParserModule.V4_4_0_54481.Parsers.MiscellaneousHandler.HandleConsoleWriteClassic1157(v440packet);
            Assert.That(v440packet.Position, Is.EqualTo(v440data.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestVoiceSuggestHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550VoiceChatHandler), "HandleVoiceChannelSttTokenResponse", Opcode.SMSG_VOICE_CHANNEL_STT_TOKEN_RESPONSE);
            AssertNotRegistered(typeof(V550VoiceChatHandler), "HandleVoiceLoginResponse", Opcode.SMSG_VOICE_LOGIN_RESPONSE);
            AssertNotRegistered(typeof(V550GroupHandler), "HandleSuggestInviteInform", Opcode.SMSG_SUGGEST_INVITE_INFORM);
            if (build == ClientVersionBuild.V2_5_5_68101)
                AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleConsoleWrite", Opcode.SMSG_CONSOLE_WRITE);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestPlayerOpenSubscriptionInterstitial(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V550AccountDataHandler.HandlePlayerOpenSubscriptionInterstitial(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestCautionaryChannelMessage(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x00);
            AddU8(data, 0x80);
            AddU32(data, 1);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550ChatHandler.HandleCautionaryChannelMessage(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestChatAutoResponded(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x80);
            AddU8(data, 0x80);
            AddU32(data, 1);
            data.AddRange(Encoding.ASCII.GetBytes("TestTest"));
            var packet = MakePacket("test", data.ToArray());
            V550ChatHandler.HandleChatAutoResponded(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestSubscriptionCautionaryAutoRespondedHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550AccountDataHandler), "HandlePlayerOpenSubscriptionInterstitial", Opcode.SMSG_PLAYER_OPEN_SUBSCRIPTION_INTERSTITIAL);
            AssertNotRegistered(typeof(V550ChatHandler), "HandleCautionaryChannelMessage", Opcode.SMSG_CAUTIONARY_CHANNEL_MESSAGE);
            AssertNotRegistered(typeof(V550ChatHandler), "HandleChatAutoResponded", Opcode.SMSG_CHAT_AUTO_RESPONDED);
        }

        private static void AddLobbyMatchmakerPartyInfoEntry(List<byte> data)
        {
            AddU8(data, 0x10); // 6-bit string length 4
            AddZeroGuid(data);
            AddZeroGuid(data);
            AddU64(data, 1);
            AddU8(data, 2);
            AddU8(data, 3);
            AddU32(data, 1);
            for (uint i = 0; i < 19; ++i)
                AddU32(data, i);
            AddU32(data, 1);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            AddU32(data, 4);
            AddU32(data, 5);
            AddU32(data, 6);
            AddU32(data, 7);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestLobbyMatchmakerPartyInfo(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 1);
            AddZeroGuid(data);
            AddZeroGuid(data);
            AddU8(data, 0xF8);
            AddLobbyMatchmakerPartyInfoEntry(data);
            AddLobbyMatchmakerPartyInfoEntry(data);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleLobbyMatchmakerPartyInfo(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestHardcoreDeathAlert(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var withExtra = new List<byte>();
            AddU8(withExtra, 0x12);
            AddU32(withExtra, 1);
            AddU8(withExtra, 2);
            withExtra.AddRange(Encoding.ASCII.GetBytes("Test"));
            AddZeroGuid(withExtra);
            AddU32(withExtra, 3);
            AddU32(withExtra, 4);
            AddZeroGuid(withExtra);
            var packet = MakePacket("test", withExtra.ToArray());
            V550MiscellaneousHandler.HandleHardcoreDeathAlert(packet);
            Assert.That(packet.Position, Is.EqualTo(withExtra.Count));

            var withoutExtra = new List<byte>();
            AddU8(withoutExtra, 0x10);
            AddU32(withoutExtra, 1);
            AddU8(withoutExtra, 2);
            withoutExtra.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet2 = MakePacket("test", withoutExtra.ToArray());
            V550MiscellaneousHandler.HandleHardcoreDeathAlert(packet2);
            Assert.That(packet2.Position, Is.EqualTo(withoutExtra.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestLobbyPartyHardcoreHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleLobbyMatchmakerPartyInfo", Opcode.SMSG_LOBBY_MATCHMAKER_PARTY_INFO);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleHardcoreDeathAlert", Opcode.SMSG_HARDCORE_DEATH_ALERT);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestClubFinderLookupClubPostingsList(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU8(data, 0xF0);
            AddU8(data, 0x08);
            AddU8(data, 0x00);
            AddU8(data, 0x82);
            AddU8(data, 0x00);
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU64(data, 2);
            AddU32(data, 3);
            AddU32(data, 4);
            AddU32(data, 5);
            AddZeroGuid(data);
            AddU64(data, 6);
            AddU64(data, 7);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550ContactHandler.HandleClubFinderLookupClubPostingsList(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        private static void AssertRequestPvpBrawlInfoResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU8(data, 0x81);
            AddU8(data, 0x00);
            AddU8(data, 0x40);
            AddU8(data, 0x01);
            AddU8(data, 0x00);
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            var packet = MakePacket("test", data.ToArray());
            V550BattlegroundHandler.HandleRequestPvpBrawlInfoResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestRequestPvpBrawlInfoResponse(ClientVersionBuild build)
        {
            AssertRequestPvpBrawlInfoResponse(build);
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestRequestPvpBrawlInfoResponse1157(ClientVersionBuild build)
        {
            AssertRequestPvpBrawlInfoResponse(build);
            AssertRegistered(typeof(V550BattlegroundHandler), "HandleRequestPvpBrawlInfoResponse", Opcode.SMSG_REQUEST_PVP_BRAWL_INFO_RESPONSE);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleClubFinderLookupClubPostingsList", Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST);
        }

        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestLookupPostingsPvpBrawlHandlersNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleClubFinderLookupClubPostingsList", Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST);
            AssertNotRegistered(typeof(V550BattlegroundHandler), "HandleRequestPvpBrawlInfoResponse", Opcode.SMSG_REQUEST_PVP_BRAWL_INFO_RESPONSE);
        }

        private static void AssertActivateEssenceFailed(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var withExtra = new List<byte>();
            AddU8(withExtra, 0x58);
            AddU32(withExtra, 1);
            AddU32(withExtra, 2);
            AddU8(withExtra, 3);
            var packet = MakePacket("test", withExtra.ToArray());
            V550MiscellaneousHandler.HandleActivateEssenceFailed(packet);
            Assert.That(packet.Position, Is.EqualTo(withExtra.Count));

            var withoutExtra = new List<byte>();
            AddU8(withoutExtra, 0x50);
            AddU32(withoutExtra, 1);
            AddU32(withoutExtra, 2);
            var packet2 = MakePacket("test", withoutExtra.ToArray());
            V550MiscellaneousHandler.HandleActivateEssenceFailed(packet2);
            Assert.That(packet2.Position, Is.EqualTo(withoutExtra.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestActivateEssenceFailed(ClientVersionBuild build)
        {
            AssertActivateEssenceFailed(build);
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestActivateEssenceFailed1157(ClientVersionBuild build)
        {
            AssertActivateEssenceFailed(build);
            AssertRegistered(typeof(V550MiscellaneousHandler), "HandleActivateEssenceFailed", Opcode.SMSG_ACTIVATE_ESSENCE_FAILED);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestGameObjectBase(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var full = new List<byte>();
            AddZeroGuid(full);
            AddU8(full, 0x80);
            AddU8(full, 0x80);
            AddU8(full, 0x80);
            AddU32(full, 1);
            var packet = MakePacket("test", full.ToArray());
            V550GameObjectHandler.HandleGameObjectBase(packet);
            Assert.That(packet.Position, Is.EqualTo(full.Count));

            var innerFalse = new List<byte>();
            AddZeroGuid(innerFalse);
            AddU8(innerFalse, 0x80);
            AddU8(innerFalse, 0x00);
            var packet2 = MakePacket("test", innerFalse.ToArray());
            V550GameObjectHandler.HandleGameObjectBase(packet2);
            Assert.That(packet2.Position, Is.EqualTo(innerFalse.Count));

            var outerFalse = new List<byte>();
            AddZeroGuid(outerFalse);
            AddU8(outerFalse, 0x00);
            var packet3 = MakePacket("test", outerFalse.ToArray());
            V550GameObjectHandler.HandleGameObjectBase(packet3);
            Assert.That(packet3.Position, Is.EqualTo(outerFalse.Count));
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestPrepopulateNameCache(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU64(data, 1);
            AddU32(data, 1);
            // Bit fields: bool bit7; 6-bit length6=6; 7-bit lengths 1..5 = 1..5; 6 padding bits.
            AddU8(data, 0x8C);
            AddU8(data, 0x04);
            AddU8(data, 0x10);
            AddU8(data, 0x30);
            AddU8(data, 0x81);
            AddU8(data, 0x40);
            data.AddRange(Encoding.ASCII.GetBytes("A"));
            data.AddRange(Encoding.ASCII.GetBytes("AB"));
            data.AddRange(Encoding.ASCII.GetBytes("ABC"));
            data.AddRange(Encoding.ASCII.GetBytes("ABCD"));
            data.AddRange(Encoding.ASCII.GetBytes("ABCDE"));
            AddZeroGuid(data);
            AddZeroGuid(data);
            AddZeroGuid(data);
            AddU64(data, 2);
            AddU32(data, 3);
            AddU8(data, 4);
            AddU8(data, 5);
            AddU8(data, 6);
            AddU8(data, 7);
            AddU8(data, 8);
            AddU32(data, 9);
            data.AddRange(Encoding.ASCII.GetBytes("ABCDEF"));
            var packet = MakePacket("test", data.ToArray());
            V550QueryHandler.HandlePrepopulateNameCache(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        public void TestGameObjectBasePrepopulateNameCacheNotRegisteredOn1157(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550GameObjectHandler), "HandleGameObjectBase", Opcode.SMSG_GAME_OBJECT_BASE);
            AssertNotRegistered(typeof(V550QueryHandler), "HandlePrepopulateNameCache", Opcode.SMSG_PREPOPULATE_NAME_CACHE);
        }

        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestNewHandlersNotRegisteredOnLegacyTbc(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleActivateEssenceFailed", Opcode.SMSG_ACTIVATE_ESSENCE_FAILED);
            AssertNotRegistered(typeof(V550GameObjectHandler), "HandleGameObjectBase", Opcode.SMSG_GAME_OBJECT_BASE);
            AssertNotRegistered(typeof(V550QueryHandler), "HandlePrepopulateNameCache", Opcode.SMSG_PREPOPULATE_NAME_CACHE);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestAddBattlenetFriendResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var withExtra = new List<byte>();
            AddU64(withExtra, 1);
            AddU8(withExtra, 0x58);
            AddU32(withExtra, 2);
            var packet = MakePacket("test", withExtra.ToArray());
            V550MiscellaneousHandler.HandleAddBattlenetFriendResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(withExtra.Count));

            var withoutExtra = new List<byte>();
            AddU64(withoutExtra, 1);
            AddU8(withoutExtra, 0x50);
            var packet2 = MakePacket("test", withoutExtra.ToArray());
            V550MiscellaneousHandler.HandleAddBattlenetFriendResponse(packet2);
            Assert.That(packet2.Position, Is.EqualTo(withoutExtra.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        public void TestAddBattlenetFriendResponseRegisteredOnClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertRegistered(typeof(V550MiscellaneousHandler), "HandleAddBattlenetFriendResponse", Opcode.SMSG_ADD_BATTLENET_FRIEND_RESPONSE);
        }

        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestAddBattlenetFriendResponseNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleAddBattlenetFriendResponse", Opcode.SMSG_ADD_BATTLENET_FRIEND_RESPONSE);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestCommentatorMapInfo(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var target = IsTargetStateBuildForTest(build);
            var data = new List<byte>();
            AddU64(data, 1);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            if (target)
                AddU16(data, 4);
            else
                AddU32(data, 4);
            AddU32(data, 1);
            AddU32(data, 5);
            AddU32(data, 6);
            if (target)
                AddU32(data, 7);
            else
                AddU16(data, 7);
            AddU8(data, 8);
            AddU64(data, 9);
            AddU32(data, 10);
            AddZeroGuid(data);
            AddU32(data, 1);
            AddZeroGuid(data);
            AddU32(data, 11);
            if (target)
                AddU32(data, 12);
            else
                AddU16(data, 12);
            AddU8(data, 13);
            AddZeroGuid(data);
            AddU32(data, 0);
            var packet = MakePacket("test", data.ToArray());
            V550BattlegroundHandler.HandleCommentatorMapInfo(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestCommentatorMapInfoNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550BattlegroundHandler), "HandleCommentatorMapInfo", Opcode.SMSG_COMMENTATOR_MAP_INFO);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestReturnApplicantList(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU8(data, 0xA0);
            AddZeroGuid(data);
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU8(data, 2);
            AddU8(data, 3);
            AddU32(data, 4);
            AddU32(data, 5);
            AddU64(data, 6);
            AddU64(data, 7);
            AddU8(data, 8);
            // Bit fields: 6-bit length1=3, 10-bit length2=4, 4-bit value=5, bool=1.
            AddU8(data, 0x0C);
            AddU8(data, 0x04);
            AddU8(data, 0x58);
            data.AddRange(Encoding.ASCII.GetBytes("ABC"));
            data.AddRange(Encoding.ASCII.GetBytes("ABCD"));
            var packet = MakePacket("test", data.ToArray());
            V550ContactHandler.HandleReturnApplicantList(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestReturnApplicantListNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550ContactHandler), "HandleReturnApplicantList", Opcode.SMSG_RETURN_APPLICANT_LIST);
        }

        [TestCaseSource(nameof(SimpleHandlerBuilds))]
        public void TestVoiceChannelInfoResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 1);
            AddU32(data, 2);
            AddU8(data, 3);
            AddU64(data, 4);
            AddU64(data, 5);
            AddZeroGuid(data);
            // 7-bit length1=2, 9-bit length2=3, 7-bit length3=4 (low padding bit).
            AddU8(data, 0x04);
            AddU8(data, 0x03);
            AddU8(data, 0x08);
            data.AddRange(Encoding.ASCII.GetBytes("AB"));
            data.AddRange(Encoding.ASCII.GetBytes("CDE"));
            data.AddRange(Encoding.ASCII.GetBytes("DEFG"));
            var packet = MakePacket("test", data.ToArray());
            V550VoiceChatHandler.HandleVoiceChannelInfoResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));

            var shortStrings = new List<byte>();
            AddU8(shortStrings, 1);
            AddU32(shortStrings, 2);
            AddU8(shortStrings, 3);
            AddU64(shortStrings, 4);
            AddU64(shortStrings, 5);
            AddZeroGuid(shortStrings);
            // 7-bit length1=0, 9-bit length2=1, 7-bit length3=0.
            AddU8(shortStrings, 0x00);
            AddU8(shortStrings, 0x01);
            AddU8(shortStrings, 0x00);
            var packet2 = MakePacket("test", shortStrings.ToArray());
            V550VoiceChatHandler.HandleVoiceChannelInfoResponse(packet2);
            Assert.That(packet2.Position, Is.EqualTo(shortStrings.Count));
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestVoiceChannelInfoResponseNotRegisteredOnLegacyBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550VoiceChatHandler), "HandleVoiceChannelInfoResponse", Opcode.SMSG_VOICE_CHANNEL_INFO_RESPONSE);
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V5_5_1_63311)]
        [TestCase(ClientVersionBuild.V5_5_2_64068)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        public void TestWowLabsNotifyPlayersMatchStateChanged(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertRegistered(typeof(V550MiscellaneousHandler), "HandleWowLabsNotifyPlayersMatchStateChanged", Opcode.SMSG_WOW_LABS_NOTIFY_PLAYERS_MATCH_STATE_CHANGED);
            var data = new List<byte>();
            AddU32(data, 1);
            var packet = MakePacket("test", data.ToArray());
            V550MiscellaneousHandler.HandleWowLabsNotifyPlayersMatchStateChanged(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V5_5_3_64802)]
        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        [TestCase(ClientVersionBuild.V1_15_8_66564)]
        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        public void TestWowLabsNotifyPlayersMatchStateChangedNotRegisteredOnWrapperBuilds(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            AssertNotRegistered(typeof(V550MiscellaneousHandler), "HandleWowLabsNotifyPlayersMatchStateChanged", Opcode.SMSG_WOW_LABS_NOTIFY_PLAYERS_MATCH_STATE_CHANGED);
        }

        private static byte[] LogoutCompleteData(bool switchGameMode)
        {
            var data = new List<byte>();
            AddU8(data, switchGameMode ? (byte)0x80 : (byte)0x00);
            if (switchGameMode)
            {
                AddU8(data, 0x80); // IsFastLogin bit
                for (var i = 0; i < 2; i++)
                {
                    AddU32(data, 1); // Unknown_1107_0
                    AddZeroGuid(data); // Guid
                    AddU8(data, 2); // GameMode
                    AddU32(data, 3); // MapID
                    AddU8(data, 4); // Unknown_1107_1
                    AddU8(data, 5); // Unknown_1107_2
                    AddU8(data, 6); // Unknown_1107_3
                    AddU32(data, 0); // CustomizationsCount
                    AddU32(data, 0); // Unknown_1107_4_Count
                }
            }
            return data.ToArray();
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestLogoutCompleteWotlk(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            foreach (var switchGameMode in new[] { false, true })
            {
                var data = LogoutCompleteData(switchGameMode);
                var packet = MakePacket("test", data);
                V340SessionHandler.HandleLogoutComplete(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Length));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        public void TestLogoutCompleteFullSchema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            foreach (var switchGameMode in new[] { false, true })
            {
                var data = LogoutCompleteData(switchGameMode);
                var packet = MakePacket("test", data);
                if (ClientVersion.Branch == ClientBranch.WotLK)
                    V340SessionHandler.HandleLogoutComplete(packet);
                else if (ClientVersion.Branch == ClientBranch.Classic &&
                         build < ClientVersionBuild.V1_15_7_62797)
                    V440SessionHandler.HandleLogoutComplete(packet);
                else
                    V550SessionHandler.HandleLogoutComplete(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Length));
            }
        }

        [TestCase(ClientVersionBuild.V4_4_0_54481)]
        [TestCase(ClientVersionBuild.V4_4_1_57294)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestLogoutCompleteCataModule(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            foreach (var switchGameMode in new[] { false, true })
            {
                var data = switchGameMode ? LogoutCompleteData(true) : LogoutCompleteData(false);
                var packet = MakePacket("test", data);
                V440SessionHandler.HandleLogoutComplete(packet);
                if (build >= ClientVersionBuild.V4_4_2_59185)
                    Assert.That(packet.Position, Is.EqualTo(data.Length));
                else
                    Assert.That(packet.Position, Is.EqualTo(0));
            }
        }

        private static void AssertGroupUninviteExact(ClientVersionBuild build, Action<Packet> handler, int expectedBytes)
        {
            ClientVersion.SetVersion(build);
            var data = new byte[] { 7 };
            var packet = MakePacket("test", data);
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(expectedBytes));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestGroupUninviteWotlk(ClientVersionBuild build)
        {
            AssertGroupUninviteExact(build, V340GroupHandler.HandleGroupUninvite, 1);
        }

        [TestCase(ClientVersionBuild.V1_15_7_60141)]
        [TestCase(ClientVersionBuild.V1_15_7_62797)]
        [TestCase(ClientVersionBuild.V1_15_7_63696)]
        [TestCase(ClientVersionBuild.V1_15_8_63829)]
        public void TestGroupUninviteClassic(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new byte[] { 7 };
            var packet = MakePacket("test", data);
            if (build < ClientVersionBuild.V1_15_7_62797)
                V440GroupHandler.HandleGroupUninvite(packet);
            else if (build < ClientVersionBuild.V1_15_8_63829)
                WowPacketParserModule.V5_5_0_61735.Parsers.GroupHandler.HandleGroupUninvite(packet);
            else
                V550GroupHandler.HandleGroupUninvite(packet);
            Assert.That(packet.Position, Is.EqualTo(1));
        }

        [TestCase(ClientVersionBuild.V4_4_0_54481)]
        [TestCase(ClientVersionBuild.V4_4_1_57294)]
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestGroupUninviteCataEmpty(ClientVersionBuild build)
        {
            AssertGroupUninviteExact(build, V440GroupHandler.HandleGroupUninvite, 0);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327, 0x2681)]
        [TestCase(ClientVersionBuild.V3_4_1_47612, 0x2686)]
        [TestCase(ClientVersionBuild.V3_4_1_49936, 0x2686)]
        [TestCase(ClientVersionBuild.V3_4_2_50063, 0x2686)]
        [TestCase(ClientVersionBuild.V3_4_2_50664, 0x2686)]
        [TestCase(ClientVersionBuild.V3_4_3_51666, 0x2684)]
        public void TestLogoutCompleteLegacyEmptySchema(ClientVersionBuild build, int expectedOpcode)
        {
            ClientVersion.SetVersion(build);
            var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_LOGOUT_COMPLETE], Is.EqualTo(expectedOpcode));
            AssertNotRegistered(typeof(V340SessionHandler), "HandleLogoutComplete", Opcode.SMSG_LOGOUT_COMPLETE);
        }

        [TestCase(ClientVersionBuild.V3_4_1_47612, 1072)]
        [TestCase(ClientVersionBuild.V3_4_1_49936, 1072)]
        [TestCase(ClientVersionBuild.V3_4_2_50063, 1160)]
        [TestCase(ClientVersionBuild.V3_4_2_50664, 1160)]
        public void TestGroupBlockMapping341342(ClientVersionBuild build, int expectedCount)
        {
            ClientVersion.SetVersion(build);
            var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(expectedCount));
            Assert.That(server[Opcode.SMSG_CONTACT_LIST], Is.EqualTo(0x278E));
            Assert.That(server[Opcode.SMSG_FRIEND_STATUS], Is.EqualTo(0x278F));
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
            Assert.That(server[Opcode.SMSG_READ_ITEM_RESULT_OK], Is.EqualTo(0x27A6));
            Assert.That(server[Opcode.SMSG_READ_ITEM_RESULT_FAILED], Is.EqualTo(0x27AE));
            Assert.That(server[Opcode.SMSG_SCENARIO_VACATE], Is.EqualTo(0x27AF));
            Assert.That(server[Opcode.SMSG_SHOW_MAILBOX], Is.EqualTo(0x27B0));
            Assert.That(server[Opcode.SMSG_REPLACE_TROPHY_RESPONSE], Is.EqualTo(0x27CA));
            Assert.That(server[Opcode.SMSG_ITEM_COOLDOWN], Is.EqualTo(0x27CD));
            Assert.That(server[Opcode.SMSG_DAMAGE_CALC_LOG], Is.EqualTo(0x27CE));
            Assert.That(server[Opcode.SMSG_EMOTE], Is.EqualTo(0x27CF));
            Assert.That(server[Opcode.SMSG_TRIGGER_CINEMATIC], Is.EqualTo(0x27D0));
            Assert.That(server[Opcode.SMSG_SCENARIO_COMPLETED], Is.EqualTo(0x27F4));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_RESULT], Is.EqualTo(build >= ClientVersionBuild.V3_4_2_50063 ? 0x2860 : 0x2861));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_READY_CHECK], Is.EqualTo(build >= ClientVersionBuild.V3_4_2_50063 ? 0x2861 : 0x2862));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_READY_CHECK_RESPONSE], Is.EqualTo(build >= ClientVersionBuild.V3_4_2_50063 ? 0x2862 : 0x2863));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_ITEMS_RESULT], Is.EqualTo(build >= ClientVersionBuild.V3_4_2_50063 ? 0x2869 : 0x286A));
            Assert.That(server[Opcode.SMSG_ACCOUNT_CRITERIA_UPDATE], Is.EqualTo(build >= ClientVersionBuild.V3_4_2_50063 ? 0x286E : 0x286F));
            Assert.That(server[Opcode.SMSG_SYNC_WOW_ENTITLEMENTS], Is.EqualTo(build >= ClientVersionBuild.V3_4_2_50063 ? 0x2871 : 0x2872));
            Assert.That(server[Opcode.SMSG_LATENCY_REPORT_PING], Is.EqualTo(build >= ClientVersionBuild.V3_4_2_50063 ? 0x288A : 0x288C));
            Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_LOBBY_ACQUIRED_SERVER], Is.EqualTo(build >= ClientVersionBuild.V3_4_2_50063 ? 0x2893 : 0x2895));
            Assert.That(server[Opcode.SMSG_SOCIAL_CONTRACT_REQUEST_RESPONSE], Is.EqualTo(0x2898));
            Assert.That(server[Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION], Is.EqualTo(build >= ClientVersionBuild.V3_4_2_50063 ? 0x284C : 0x284D));
            Assert.That(server[Opcode.SMSG_PREPOPULATE_NAME_CACHE], Is.EqualTo(build >= ClientVersionBuild.V3_4_2_50063 ? 0x2850 : 0x2851));
            Assert.That(server.ContainsKey(Opcode.SMSG_NEW_DATA_BUILD), Is.False);
            Assert.That(server.ContainsKey(Opcode.SMSG_GET_REALM_HIDDEN_RESULT), Is.False);
            if (build >= ClientVersionBuild.V3_4_2_50063)
            {
                Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_PARTY_INFO], Is.EqualTo(0x2894));
                Assert.That(server[Opcode.SMSG_LOBBY_MATCHMAKER_RECEIVE_INVITE], Is.EqualTo(0x2896));
                Assert.That(server[Opcode.SMSG_ACCOUNT_EXPORT_RESPONSE], Is.EqualTo(0x28AD));
                Assert.That(server[Opcode.SMSG_SPECTATE_PLAYER], Is.EqualTo(0x28AF));
                Assert.That(server[Opcode.SMSG_SPECTATE_END], Is.EqualTo(0x28B0));
            }
            Assert.That(server[Opcode.SMSG_TEXT_EMOTE], Is.EqualTo(0x267C));
            Assert.That(server[Opcode.SMSG_LOGOUT_COMPLETE], Is.EqualTo(0x2686));
            Assert.That(server[Opcode.SMSG_SET_TIME_ZONE_INFORMATION], Is.EqualTo(0x2679));
            Assert.That(server[Opcode.SMSG_SHOW_BANK], Is.EqualTo(0x2681));
            Assert.That(server[Opcode.SMSG_PET_BATTLE_REQUEST_FAILED], Is.EqualTo(0x25FB));
            Assert.That(server[Opcode.SMSG_PET_NAME_INVALID], Is.EqualTo(0x26C6));
            Assert.That(server[Opcode.SMSG_UI_HEALING_RANGE_MODIFIED], Is.EqualTo(0x2746));
            Assert.That(server[Opcode.SMSG_PROPOSE_LEVEL_GRANT], Is.EqualTo(0x26DF));
            Assert.That(server[Opcode.SMSG_PET_ADDED], Is.EqualTo(0x2597));
            Assert.That(server[Opcode.SMSG_PET_STABLE_LIST], Is.EqualTo(0x2598));
            Assert.That(server[Opcode.SMSG_PRELOAD_WORLD], Is.EqualTo(0x259B));
            Assert.That(server[Opcode.SMSG_CANCEL_PRELOAD_WORLD], Is.EqualTo(0x259C));
            Assert.That(server[Opcode.SMSG_ACCOUNT_MOUNT_UPDATE], Is.EqualTo(0x25B1));
            Assert.That(server.ContainsKey(Opcode.SMSG_PVP_SEASON), Is.False);
            if (build >= ClientVersionBuild.V3_4_2_50063)
            {
                Assert.That(server[Opcode.SMSG_UPDATE_TALENT_DATA], Is.EqualTo(0x25D9));
                Assert.That(server[Opcode.SMSG_SEASON_INFO], Is.EqualTo(0x25C3));
                Assert.That(server[Opcode.SMSG_ACCOUNT_MOUNT_REMOVED], Is.EqualTo(0x25B2));
                Assert.That(server[Opcode.SMSG_ACCOUNT_TOY_UPDATE], Is.EqualTo(0x25B3));
                Assert.That(server.ContainsKey(Opcode.SMSG_BATTLE_PET_LICENSE_CHANGED), Is.False);
            }
            else
            {
                Assert.That(server[Opcode.SMSG_UPDATE_TALENT_DATA], Is.EqualTo(0x25D8));
                Assert.That(server[Opcode.SMSG_SEASON_INFO], Is.EqualTo(0x25C2));
                Assert.That(server.ContainsKey(Opcode.SMSG_ACCOUNT_MOUNT_REMOVED), Is.False);
                Assert.That(server[Opcode.SMSG_ACCOUNT_TOY_UPDATE], Is.EqualTo(0x25B2));
                Assert.That(server[Opcode.SMSG_BATTLE_PET_LICENSE_CHANGED], Is.EqualTo(0x25F5));
            }
            AssertNotRegistered(typeof(V340GroupHandler), "HandleGroupUninvite", Opcode.SMSG_GROUP_UNINVITE);
        }

        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        public void TestHighRangeMapping341342(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_PLAY_SPELL_VISUAL], Is.EqualTo(0x28FE));
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_FORCE_SET_POSITION_AND_FACING],
                Is.EqualTo(build < ClientVersionBuild.V3_4_2_50063 ? 0x28FF : 0x2900));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x2932));
            Assert.That(server[Opcode.SMSG_PVP_OPTIONS_ENABLED], Is.EqualTo(0x2937));
            Assert.That(server[Opcode.SMSG_REQUEST_PVP_REWARDS_RESPONSE], Is.EqualTo(0x2938));
            Assert.That(server[Opcode.SMSG_REQUEST_PVP_BRAWL_INFO_RESPONSE], Is.EqualTo(0x2939));
            Assert.That(server[Opcode.SMSG_REQUEST_SCHEDULED_PVP_INFO_RESPONSE], Is.EqualTo(0x293A));
            Assert.That(server[Opcode.SMSG_BREAK_TARGET], Is.EqualTo(0x293B));
            Assert.That(server[Opcode.SMSG_BATTLEGROUND_POINTS], Is.EqualTo(0x294D));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_COMPLETE], Is.EqualTo(0x2953));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_INITIALIZE], Is.EqualTo(0x2954));
            Assert.That(server[Opcode.SMSG_GUILD_MEMBER_RECIPES],
                Is.EqualTo(build < ClientVersionBuild.V3_4_2_50063 ? 0x29BD : 0x29BE));
            Assert.That(server[Opcode.SMSG_LF_GUILD_POST],
                Is.EqualTo(build < ClientVersionBuild.V3_4_2_50063 ? 0x29CD : 0x29CE));
            Assert.That(server[Opcode.SMSG_GOSSIP_OPTION_NPC_INTERACTION], Is.EqualTo(0x2AA7));
            Assert.That(server[Opcode.SMSG_RESET_QUEST_POI], Is.EqualTo(0x2AA0));
            Assert.That(server[Opcode.SMSG_SUPERCEDED_SPELLS],
                Is.EqualTo(build < ClientVersionBuild.V3_4_2_50063 ? 0x2C4C : 0x2C49));
            Assert.That(server[Opcode.SMSG_LEARNED_SPELLS],
                Is.EqualTo(build < ClientVersionBuild.V3_4_2_50063 ? 0x2C4D : 0x2C4A));
            Assert.That(server[Opcode.SMSG_REMOVE_SPELL_FROM_ACTION_BAR],
                Is.EqualTo(build < ClientVersionBuild.V3_4_2_50063 ? 0x2C52 : 0x2C4F));
            Assert.That(server[Opcode.SMSG_RESTART_GLOBAL_COOLDOWN],
                Is.EqualTo(build < ClientVersionBuild.V3_4_2_50063 ? 0x2C61 : 0x2C5E));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE],
                Is.EqualTo(build < ClientVersionBuild.V3_4_2_50063 ? 0x2C60 : 0x2C5D));
            Assert.That(server[Opcode.SMSG_CHAT_REGIONAL_SERVICE_STATUS],
                Is.EqualTo(build < ClientVersionBuild.V3_4_2_50063 ? 0x2BC5 : 0x2BC6));
            if (build >= ClientVersionBuild.V3_4_2_50063)
                Assert.That(server[Opcode.SMSG_CHAT_CAN_LOCAL_WHISPER_TARGET_RESPONSE], Is.EqualTo(0x2BCB));
            Assert.That(server[Opcode.SMSG_PLAYER_CHOICE_DISPLAY_ERROR], Is.EqualTo(0x2FFD));
            Assert.That(server[Opcode.SMSG_ACTIVATE_ESSENCE_FAILED], Is.EqualTo(0x3015));
            Assert.That(server[Opcode.SMSG_MOVE_ADD_IMPULSE], Is.EqualTo(0x2E32));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_AIR_FRICTION], Is.EqualTo(0x2E36));
            Assert.That(server[Opcode.SMSG_MOVE_SET_ADV_FLYING_LAUNCH_SPEED_COEFFICIENT], Is.EqualTo(0x2E42));
            if (build >= ClientVersionBuild.V3_4_2_50063)
            {
                Assert.That(server[Opcode.SMSG_AREA_TRIGGER_UPDATE_DECAL_PROPERTIES], Is.EqualTo(0x28FF));
                Assert.That(server[Opcode.SMSG_GET_GARRISON_INFO_RESULT], Is.EqualTo(0x295E));
                Assert.That(server[Opcode.SMSG_GARRISON_AUTO_TROOP_MIN_LEVEL_UPDATE_RESULT], Is.EqualTo(0x29AF));
                Assert.That(server[Opcode.SMSG_QUERY_REALM_GUILD_MASTER_INFO_RESPONSE], Is.EqualTo(0x29E7));
                Assert.That(server[Opcode.SMSG_QUERY_GUILD_FOLLOW_INFO_RESPONSE], Is.EqualTo(0x29E8));
                Assert.That(server[Opcode.SMSG_PLAYER_SHOW_PARTY_POSE_UI], Is.EqualTo(0x301F));
                Assert.That(server[Opcode.SMSG_PLAYER_SHOW_ARROW_CALLOUT], Is.EqualTo(0x3020));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        public void TestHighRangeMapping340(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1049));
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_PLAY_SPELL_VISUAL], Is.EqualTo(0x28FE));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x2932));
            Assert.That(server[Opcode.SMSG_PVP_LOG_DATA], Is.EqualTo(0x2934));
            Assert.That(server[Opcode.SMSG_REQUEST_PVP_BRAWL_INFO_RESPONSE], Is.EqualTo(0x2939));
            Assert.That(server[Opcode.SMSG_REQUEST_SCHEDULED_PVP_INFO_RESPONSE], Is.EqualTo(0x293A));
            Assert.That(server[Opcode.SMSG_LF_GUILD_POST], Is.EqualTo(0x29CD));
            Assert.That(server[Opcode.SMSG_LF_GUILD_COMMAND_RESULT], Is.EqualTo(0x29D0));
            Assert.That(server[Opcode.SMSG_LF_GUILD_APPLICATIONS_LIST_CHANGED], Is.EqualTo(0x29D6));
            Assert.That(server[Opcode.SMSG_QUEST_ITEM_USABILITY_RESPONSE], Is.EqualTo(0x2A82));
            Assert.That(server[Opcode.SMSG_CHAT_REGIONAL_SERVICE_STATUS], Is.EqualTo(0x2BC5));
            Assert.That(server[Opcode.SMSG_CONVERT_RUNE], Is.EqualTo(0x2C60));
            Assert.That(server[Opcode.SMSG_PLAYER_BATTLEFIELD_AUTO_QUEUE], Is.EqualTo(0x301C));
            Assert.That(server[Opcode.SMSG_PLAYER_WORLD_PVP_QUEUE], Is.EqualTo(0x301D));
            Assert.That(server[Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION], Is.EqualTo(0x2847));
            Assert.That(server[Opcode.SMSG_MOVEMENT_ENFORCEMENT_ALERT], Is.EqualTo(0x2848));
            Assert.That(server[Opcode.SMSG_PREPOPULATE_NAME_CACHE], Is.EqualTo(0x284B));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_RESULT], Is.EqualTo(0x285B));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_READY_CHECK], Is.EqualTo(0x285C));
            Assert.That(server[Opcode.SMSG_QUEST_SESSION_READY_CHECK_RESPONSE], Is.EqualTo(0x285D));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_OWNER_ITEMS_RESULT], Is.EqualTo(0x287E));
            Assert.That(server[Opcode.SMSG_AUCTION_LIST_BIDDER_ITEMS_RESULT], Is.EqualTo(0x287F));
            Assert.That(server.ContainsKey(Opcode.SMSG_BROADCAST_SUMMON_CAST), Is.False);
            Assert.That(server.ContainsKey(Opcode.SMSG_BROADCAST_SUMMON_RESPONSE), Is.False);
            Assert.That(server.ContainsKey(Opcode.SMSG_AUCTION_LIST_OWNED_ITEMS_RESULT), Is.False);
            Assert.That(server.ContainsKey(Opcode.SMSG_AUCTION_LIST_BIDDED_ITEMS_RESULT), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestHighRangeMapping343(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
            Assert.That(server.Count, Is.EqualTo(1158));
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_PLAY_SPELL_VISUAL], Is.EqualTo(0x28FE));
            Assert.That(server[Opcode.SMSG_AREA_TRIGGER_UPDATE_DECAL_PROPERTIES], Is.EqualTo(0x28FF));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_STATISTICS], Is.EqualTo(0x2932));
            Assert.That(server[Opcode.SMSG_REQUEST_PVP_BRAWL_INFO_RESPONSE], Is.EqualTo(0x293A));
            Assert.That(server[Opcode.SMSG_REQUEST_SCHEDULED_PVP_INFO_RESPONSE], Is.EqualTo(0x293B));
            Assert.That(server[Opcode.SMSG_PVP_MATCH_COMPLETE], Is.EqualTo(0x2955));
            Assert.That(server[Opcode.SMSG_GET_GARRISON_INFO_RESULT], Is.EqualTo(0x295E));
            Assert.That(server[Opcode.SMSG_GARRISON_AUTO_TROOP_MIN_LEVEL_UPDATE_RESULT], Is.EqualTo(0x29AF));
            Assert.That(server[Opcode.SMSG_QUERY_REALM_GUILD_MASTER_INFO_RESPONSE], Is.EqualTo(0x29E7));
            Assert.That(server[Opcode.SMSG_QUERY_GUILD_FOLLOW_INFO_RESPONSE], Is.EqualTo(0x29E8));
            Assert.That(server[Opcode.SMSG_RESET_QUEST_POI], Is.EqualTo(0x2AA0));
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
        }

        private static void AppendPvpMatchRecord(List<byte> data, bool fullBranches, int statsCount, ClientVersionBuild build)
        {
            bool modern = build >= ClientVersionBuild.V3_4_4_59817;
            bool hasPostMatchMMR = build >= ClientVersionBuild.V3_4_2_50063;
            AddZeroGuid(data); // PlayerGUID
            AddU32(data, 1); // Kills
            if (modern)
                AddU32(data, 4); // Faction (3.4.4+ UInt32 field)
            AddU32(data, 2); // DamageDone
            AddU32(data, 3); // HealingDone
            AddU32(data, (uint)statsCount); // StatsCount
            data.AddRange(BitConverter.GetBytes(4)); // PrimaryTalentTree
            AddU8(data, 5); // Sex
            if (modern)
            {
                AddU8(data, 6); // Race
                AddU8(data, 7); // Class
            }
            else
            {
                data.AddRange(BitConverter.GetBytes(6)); // Race
                data.AddRange(BitConverter.GetBytes(7)); // Class
            }
            data.AddRange(BitConverter.GetBytes(8)); // CreatureID
            data.AddRange(BitConverter.GetBytes(9)); // HonorLevel
            data.AddRange(BitConverter.GetBytes(10)); // Role
            for (int i = 0; i < statsCount; i++)
            {
                data.AddRange(BitConverter.GetBytes(100 + i)); // PvpStatID
                data.AddRange(BitConverter.GetBytes(200 + i)); // PvpStatValue
            }
            byte flags = fullBranches ? (byte)(modern ? 0xFE : (hasPostMatchMMR ? 0xFF : 0xFE)) : (byte)0;
            AddU8(data, flags);
            if (fullBranches)
            {
                AddU32(data, 11); // HonorKills
                AddU32(data, 12); // Deaths
                AddU32(data, 13); // ContributionPoints
                AddU32(data, 14); // PreMatchRating
                AddU32(data, 15); // RatingChange
                AddU32(data, 16); // PreMatchMMR
                AddU32(data, 17); // MmrChange
                if (hasPostMatchMMR)
                    AddU32(data, 18); // PostMatchMMR
            }
        }

        private static byte[] PvpMatchStatisticsData(bool hasRatings, ClientVersionBuild build)
        {
            var data = new List<byte>();
            AddU8(data, hasRatings ? (byte)0x80 : (byte)0x00); // HasRatings
            AddU32(data, 2); // StatisticsCount
            AddU8(data, 1); // PlayerCount[0]
            AddU8(data, 2); // PlayerCount[1]
            if (hasRatings)
            {
                for (int i = 0; i < 2; i++)
                {
                    data.AddRange(BitConverter.GetBytes(1 + i)); // Prematch
                    data.AddRange(BitConverter.GetBytes(3 + i)); // Postmatch
                    data.AddRange(BitConverter.GetBytes(5 + i)); // PrematchMMR
                }
            }
            AppendPvpMatchRecord(data, true, 1, build);
            AppendPvpMatchRecord(data, false, 0, build);
            return data.ToArray();
        }

        private static byte[] PvpMatchCompleteData(bool hasLogData, ClientVersionBuild build)
        {
            var data = new List<byte>();
            if (build >= ClientVersionBuild.V3_4_4_59817)
                AddU32(data, 3); // Winner
            else
                AddU8(data, 3); // Winner
            AddU64(data, 123456); // Duration
            AddU8(data, (byte)((hasLogData ? 0x80 : 0x00) | 0x40)); // HasLogData bit7, 2-bit status bits6-5
            if (hasLogData)
                data.AddRange(PvpMatchStatisticsData(true, build));
            return data.ToArray();
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_52237)]
        [TestCase(ClientVersionBuild.V3_4_3_53622)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestPvpMatchStatisticsWotlk(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandlePvpMatchStatistics",
                Opcode.SMSG_PVP_MATCH_STATISTICS), Is.True);
            foreach (bool hasRatings in new[] { false, true })
            {
                var data = PvpMatchStatisticsData(hasRatings, build);
                var packet = MakePacket("test", data);
                V340BattlegroundHandler.HandlePvpMatchStatistics(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Length));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_52237)]
        [TestCase(ClientVersionBuild.V3_4_3_53622)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestPvpMatchCompleteWotlk(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandlePvpMatchComplete",
                Opcode.SMSG_PVP_MATCH_COMPLETE), Is.True);
            foreach (bool hasLogData in new[] { false, true })
            {
                var data = PvpMatchCompleteData(hasLogData, build);
                var packet = MakePacket("test", data);
                V340BattlegroundHandler.HandlePvpMatchComplete(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Length));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestPvpMatchSetStateWotlkRawWrapper(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandlePvpMatchSetState",
                Opcode.SMSG_PVP_MATCH_SET_STATE), Is.True);
            foreach (byte[] data in new[] { new byte[] { 1 }, new byte[] { 1, 2, 3, 4 } })
            {
                var packet = MakePacket("test", data);
                V340BattlegroundHandler.HandlePvpMatchSetState(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Length));
            }
        }

        [Test]
        public void TestPvpMatchSetStateNotRegisteredBefore343()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_4_2_50664);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandlePvpMatchSetState",
                Opcode.SMSG_PVP_MATCH_SET_STATE), Is.False);
        }

        private static byte[] GossipPoiLegacyData()
        {
            var data = new List<byte>();
            AddU32(data, 1); // ID
            AddU32(data, 2); // X
            AddU32(data, 3); // Y
            AddU32(data, 4); // Z
            AddU32(data, 5); // Icon
            AddU32(data, 6); // Importance
            AddU32(data, 7); // WMOGroupID
            AddU8(data, 0x12); // b0
            AddU8(data, 0x31); // b1: low 2 bits -> name length high bits
            AddU8(data, 0x40); // b2: high 4 bits -> name length low bits (20)
            data.AddRange(Encoding.ASCII.GetBytes("GossipPoiLegacyTest1"));
            return data.ToArray();
        }

        private static byte[] GossipPoiModernData()
        {
            var data = new List<byte>();
            AddU32(data, 1); // ID
            AddU32(data, 8); // Flags
            AddU32(data, 2); // X
            AddU32(data, 3); // Y
            AddU32(data, 4); // Z
            AddU32(data, 5); // Icon
            AddU32(data, 6); // Importance
            AddU32(data, 7); // WMOGroupID
            AddU8(data, 0x10); // 6-bit name length 4 in top bits
            data.AddRange(Encoding.ASCII.GetBytes("Test"));
            return data.ToArray();
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        public void TestGossipPoiLegacySchema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = GossipPoiLegacyData();
            var packet = MakePacket("test", data);
            V340NpcHandler.HandleGossipPoiLegacy(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
            Assert.That(packet.Holder.GossipPoi.Flags, Is.EqualTo((0x12u << 6) | (0x31u >> 2)));
            Assert.That(packet.Holder.GossipPoi.Name, Is.EqualTo("GossipPoiLegacyTest1"));
        }

        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestGossipPoiModernSchema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = GossipPoiModernData();
            var packet = MakePacket("test", data);
            V340NpcHandler.HandleGossipPoi(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
            Assert.That(packet.Holder.GossipPoi.Flags, Is.EqualTo(8));
            Assert.That(packet.Holder.GossipPoi.Name, Is.EqualTo("Test"));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        public void TestGossipPoiLegacyRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340NpcHandler), "HandleGossipPoiLegacy", Opcode.SMSG_GOSSIP_POI), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340NpcHandler), "HandleGossipPoi", Opcode.SMSG_GOSSIP_POI), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestGossipPoiModernRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340NpcHandler), "HandleGossipPoi", Opcode.SMSG_GOSSIP_POI), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340NpcHandler), "HandleGossipPoiLegacy", Opcode.SMSG_GOSSIP_POI), Is.False);
        }

        private static bool HasRegisteredParser(Type handlerType, string methodName, Opcode opcode)
        {
            var method = handlerType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestTextEmoteSchemaAndRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            data.AddRange(new byte[] { 0x00, 0x00 }); // SourceGUID
            data.AddRange(new byte[] { 0x00, 0x00 }); // SourceAccountGUID
            AddU32(data, 1); // EmoteID
            AddU32(data, 2); // SoundIndex
            data.AddRange(new byte[] { 0x00, 0x00 }); // TargetGUID
            var packet = MakePacket("test", data.ToArray());
            V340ChatHandler.HandleTextEmoteServer(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
            Assert.That(HasRegisteredParser(typeof(V340ChatHandler), "HandleTextEmoteServer", Opcode.SMSG_TEXT_EMOTE), Is.True);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestSeasonInfoSchemaAndRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            for (uint value = 1; value <= (build >= ClientVersionBuild.V3_4_4_59817 ? 7u : 6u); value++)
                AddU32(data, value);
            AddU8(data, 0xE0); // bit7 WeeklyRewardChestsEnabled, bit6 CurrentArenaSeasonUsesTeams, bit5 PreviousArenaSeasonUsesTeams
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandleSeasonInfo(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleSeasonInfo", Opcode.SMSG_SEASON_INFO), Is.True);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredBarberShopSchemas(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340CharacterHandler), "HandleBarberShopResult",
                Opcode.SMSG_BARBER_SHOP_RESULT), Is.True);
            var resultData = new List<byte>();
            AddU32(resultData, 2); // Result
            AddU8(resultData, 0x80); // bit7 IgnoreChair
            var resultPacket = MakePacket("test", resultData.ToArray());
            V340CharacterHandler.HandleBarberShopResult(resultPacket);
            Assert.That(resultPacket.Position, Is.EqualTo(5));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleEnableBarberShop",
                Opcode.SMSG_ENABLE_BARBER_SHOP), Is.True);
            var enableData = new byte[] { 0xDE, 0xAD, 0xBE, 0xEF };
            var enablePacket = MakePacket("test", enableData);
            V340MiscellaneousHandler.HandleEnableBarberShop(enablePacket);
            Assert.That(enablePacket.Position, Is.EqualTo(enableData.Length));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestRestoredAuctionFavoriteListSchema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340AuctionHandler), "HandleAuctionFavoriteList",
                Opcode.SMSG_AUCTION_FAVORITE_LIST), Is.True);
            var data = new List<byte>();
            AddU32(data, 5); // DesiredDelay
            AddU8(data, 0x02); // 7-bit count in bits7..1 => 1
            for (uint value = 1; value <= 5; value++)
                AddU32(data, value); // Order, ItemID, ItemLevel, BattlePetSpeciesID, SuffixItemNameDescriptionID
            var packet = MakePacket("test", data.ToArray());
            V340AuctionHandler.HandleAuctionFavoriteList(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredSocialContractAndBinderRespSchemas(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleSocialContractRequestResponse",
                Opcode.SMSG_SOCIAL_CONTRACT_REQUEST_RESPONSE), Is.True);
            var socialData = new byte[] { 0x80 };
            var socialPacket = MakePacket("test", socialData);
            V340MiscellaneousHandler.HandleSocialContractRequestResponse(socialPacket);
            Assert.That(socialPacket.Position, Is.EqualTo(1));

            Assert.That(HasRegisteredParser(typeof(V340NpcHandler), "HandleNpcHello",
                Opcode.SMSG_BINDER_CONFIRM), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleReferAFriendExpired",
                Opcode.SMSG_REFER_A_FRIEND_EXPIRED), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleGrantLevel",
                Opcode.SMSG_PROPOSE_LEVEL_GRANT), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340TransmogrificationHandler), "HandleTransmogrifyNPC",
                Opcode.SMSG_TRANSMOGRIFY_NPC), Is.True);
            var guidBytes = new byte[] { 0x00, 0x00 };
            var binderPacket = MakePacket("test", guidBytes);
            V340NpcHandler.HandleNpcHello(binderPacket);
            Assert.That(binderPacket.Position, Is.EqualTo(2));
            var referPacket = MakePacket("test", guidBytes);
            V340MiscellaneousHandler.HandleReferAFriendExpired(referPacket);
            Assert.That(referPacket.Position, Is.EqualTo(2));
            var grantPacket = MakePacket("test", guidBytes);
            V340MiscellaneousHandler.HandleGrantLevel(grantPacket);
            Assert.That(grantPacket.Position, Is.EqualTo(2));
            var transmogPacket = MakePacket("test", guidBytes);
            V340TransmogrificationHandler.HandleTransmogrifyNPC(transmogPacket);
            Assert.That(transmogPacket.Position, Is.EqualTo(2));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        public void TestPendingSalesLegacyMailListSchema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340AuctionHandler), "HandleAuctionListPendingSalesResult",
                Opcode.SMSG_AUCTION_LIST_PENDING_SALES_RESULT), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340MailHandler), "HandleMailListResult",
                Opcode.SMSG_MAIL_LIST_RESULT), Is.True);
            var data = new List<byte>();
            AddU32(data, 1); // MailsCount
            AddU32(data, 1); // TotalNumRecords
            if (build >= ClientVersionBuild.V3_4_2_50063)
                AddU64(data, 42); // MailID
            else
                AddU32(data, 42); // MailID
            AddU8(data, 1); // SenderType
            AddU64(data, 5); // Cod
            AddU32(data, 6); // StationeryID
            AddU64(data, 7); // SentMoney
            AddU32(data, 8); // Flags
            AddU32(data, BitConverter.ToUInt32(BitConverter.GetBytes(1.0f), 0)); // DaysLeft
            AddU32(data, 9); // MailTemplateID
            AddU32(data, 0); // AttachmentsCount
            AppendBits(data, (1u, 1), (0u, 1), (1u, 8), (1u, 13)); // HasSenderCharacter, HasAltSenderID, SubjectLen, BodyLen
            AddZeroGuid(data); // SenderCharacter
            data.Add((byte)'S');
            data.Add((byte)'B');
            var packet = MakePacket("test", data.ToArray());
            V340AuctionHandler.HandleAuctionListPendingSalesResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestPendingSalesCurrentMailListSchema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340AuctionHandler), "HandleAuctionListPendingSalesResult",
                Opcode.SMSG_AUCTION_LIST_PENDING_SALES_RESULT), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340MailHandler), "HandleMailListResult",
                Opcode.SMSG_MAIL_LIST_RESULT), Is.True);
            var data = new List<byte>();
            AddU32(data, 1); // MailsCount
            AddU32(data, 1); // TotalNumRecords
            AddU64(data, 42); // MailID
            AddU32(data, (uint)MailType.Normal); // SenderType
            AddU64(data, 5); // Cod
            AddU32(data, 6); // StationeryID
            AddU64(data, 7); // SentMoney
            AddU32(data, 8); // Flags
            AddU32(data, BitConverter.ToUInt32(BitConverter.GetBytes(1.0f), 0)); // DaysLeft
            AddU32(data, 9); // MailTemplateID
            AddU32(data, 0); // AttachmentsCount
            AddZeroGuid(data); // SenderCharacter (Normal)
            AppendBits(data, (1u, 8), (1u, 13)); // SubjectLen, BodyLen
            data.Add((byte)'S');
            data.Add((byte)'B');
            var packet = MakePacket("test", data.ToArray());
            V340AuctionHandler.HandleAuctionListPendingSalesResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestRestoredShipmentHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            bool before341 = build == ClientVersionBuild.V3_4_0_45327 ||
                             build == ClientVersionBuild.V3_4_0_47168;

            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleOpenShipmentNPCFromGossip",
                Opcode.SMSG_OPEN_SHIPMENT_NPC_FROM_GOSSIP), Is.True);
            var openData = new List<byte>();
            AddZeroGuid(openData);
            AddU32(openData, 7);
            var openPacket = MakePacket("test", openData.ToArray());
            V340GarrisonHandler.HandleOpenShipmentNPCFromGossip(openPacket);
            Assert.That(openPacket.Position, Is.EqualTo(openData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleGetShipmentInfoResponse",
                Opcode.SMSG_GET_SHIPMENT_INFO_RESPONSE), Is.True);
            var infoData = new List<byte>();
            AddU8(infoData, 0x80); // Success
            AddU32(infoData, 1); // ShipmentID
            AddU32(infoData, 2); // MaxShipments
            AddU32(infoData, 1); // CharacterShipmentCount
            AddU32(infoData, 3); // PlotInstanceID
            AddU64(infoData, 4); // ShipmentRecID
            AddU64(infoData, 5); // ShipmentID
            AddU64(infoData, 6); // AssignedFollowerDbID
            AddU64(infoData, 7); // CreationTime
            AddU32(infoData, 8); // ShipmentDuration
            AddU32(infoData, 9); // BuildingType
            var infoPacket = MakePacket("test", infoData.ToArray());
            V340GarrisonHandler.HandleGetShipmentInfoResponse(infoPacket);
            Assert.That(infoPacket.Position, Is.EqualTo(infoData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleOpenShipmentNPCResult",
                Opcode.SMSG_OPEN_SHIPMENT_NPC_RESULT), Is.True);
            var resultData = new List<byte>();
            AddU8(resultData, 0x80); // Success
            if (!before341)
                AddZeroGuid(resultData);
            AddU32(resultData, 10); // CharShipmentContainerID
            var resultPacket = MakePacket("test", resultData.ToArray());
            V340GarrisonHandler.HandleOpenShipmentNPCResult(resultPacket);
            Assert.That(resultPacket.Position, Is.EqualTo(resultData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleCreateOrCompleteShipmentResponse",
                Opcode.SMSG_CREATE_SHIPMENT_RESPONSE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleCreateOrCompleteShipmentResponse",
                Opcode.SMSG_COMPLETE_SHIPMENT_RESPONSE), Is.True);
            var rawShipment = new byte[] { 1, 2, 3 };
            var createPacket = MakePacket("test", rawShipment);
            V340GarrisonHandler.HandleCreateOrCompleteShipmentResponse(createPacket);
            Assert.That(createPacket.Position, Is.EqualTo(3));
            var completePacket = MakePacket("test", rawShipment);
            V340GarrisonHandler.HandleCreateOrCompleteShipmentResponse(completePacket);
            Assert.That(completePacket.Position, Is.EqualTo(3));

            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleGetShipmentsResponse",
                Opcode.SMSG_GET_SHIPMENTS_OF_TYPE_RESPONSE), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleGetShipmentsResponse",
                Opcode.SMSG_GET_LANDING_PAGE_SHIPMENTS_RESPONSE), Is.True);
            var shipmentsData = new List<byte>();
            AddU32(shipmentsData, 11); // UnkUInt32
            AddU32(shipmentsData, 1); // ShipmentsCount
            AddU64(shipmentsData, 12); // ShipmentRecID
            AddU64(shipmentsData, 13); // ShipmentID
            AddU64(shipmentsData, 14); // AssignedFollowerDbID
            AddU64(shipmentsData, 15); // CreationTime
            AddU32(shipmentsData, 16); // ShipmentDuration
            AddU32(shipmentsData, 17); // BuildingType
            var shipmentsPacket = MakePacket("test", shipmentsData.ToArray());
            V340GarrisonHandler.HandleGetShipmentsResponse(shipmentsPacket);
            Assert.That(shipmentsPacket.Position, Is.EqualTo(shipmentsData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestRestoredTrophyHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleReplaceTrophyResponse",
                Opcode.SMSG_REPLACE_TROPHY_RESPONSE), Is.True);
            var replaceData = new byte[] { 0x80 };
            var replacePacket = MakePacket("test", replaceData);
            V340GarrisonHandler.HandleReplaceTrophyResponse(replacePacket);
            Assert.That(replacePacket.Position, Is.EqualTo(1));

            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleGetTrophyListResponse",
                Opcode.SMSG_GET_TROPHY_LIST_RESPONSE), Is.True);
            var listData = new List<byte>();
            AddU8(listData, 0x80); // Success
            AddU32(listData, 1); // TrophyCount
            AddU32(listData, 10); // TrophyID
            AddU32(listData, 2); // LockCode
            AddU32(listData, 20); // AchievementRequired
            var listPacket = MakePacket("test", listData.ToArray());
            V340GarrisonHandler.HandleGetTrophyListResponse(listPacket);
            Assert.That(listPacket.Position, Is.EqualTo(listData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleGetSelectedTrophyIDResponse",
                Opcode.SMSG_GET_SELECTED_TROPHY_ID_RESPONSE), Is.True);
            var selectedData = new List<byte>();
            AddU8(selectedData, 0x80); // Success
            AddU32(selectedData, 10); // TrophyID
            var selectedPacket = MakePacket("test", selectedData.ToArray());
            V340GarrisonHandler.HandleGetSelectedTrophyIDResponse(selectedPacket);
            Assert.That(selectedPacket.Position, Is.EqualTo(selectedData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestRestoredNpcOpenAndAdventureJournalHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            Assert.That(HasRegisteredParser(typeof(V340AdventureMapHandler), "HandleAdventureJournalDataResponse",
                Opcode.SMSG_ADVENTURE_JOURNAL_DATA_RESPONSE), Is.True);
            var journalData = new List<byte>();
            AddU8(journalData, 0x80); // OnLevelUp
            AddU32(journalData, 1); // NumEntries
            AddU32(journalData, 2); // AdventureJournalID
            AddU32(journalData, 3); // Priority
            var journalPacket = MakePacket("test", journalData.ToArray());
            V340AdventureMapHandler.HandleAdventureJournalDataResponse(journalPacket);
            Assert.That(journalPacket.Position, Is.EqualTo(journalData.Count));

            void AssertGuidU32(string method, Opcode opcode, Action<Packet> handler)
            {
                Assert.That(HasRegisteredParser(typeof(V340NpcHandler), method, opcode), Is.True);
                var data = new List<byte>();
                AddZeroGuid(data);
                AddU32(data, 4);
                var packet = MakePacket("test", data.ToArray());
                handler(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Count));
            }

            void AssertGuidOnly(string method, Opcode opcode, Action<Packet> handler)
            {
                Assert.That(HasRegisteredParser(typeof(V340NpcHandler), method, opcode), Is.True);
                var data = new byte[] { 0x00, 0x00 };
                var packet = MakePacket("test", data);
                handler(packet);
                Assert.That(packet.Position, Is.EqualTo(2));
            }

            AssertGuidU32("HandleAdventureMapOpenNpc", Opcode.SMSG_ADVENTURE_MAP_OPEN_NPC,
                V340NpcHandler.HandleAdventureMapOpenNpc);
            AssertGuidU32("HandleWorldMapOpenNPC", Opcode.SMSG_WORLD_MAP_OPEN_NPC,
                V340NpcHandler.HandleWorldMapOpenNPC);
            AssertGuidOnly("HandleChromieTimeOpenNpc", Opcode.SMSG_CHROMIE_TIME_OPEN_NPC,
                V340NpcHandler.HandleChromieTimeOpenNpc);
            Assert.That(HasRegisteredParser(typeof(V340NpcHandler), "HandleChromieTimeSelectExpansionSuccess",
                Opcode.SMSG_CHROMIE_TIME_SELECT_EXPANSION_SUCCESS), Is.True);
            var chromieRaw = new byte[] { 1, 2, 3 };
            var chromiePacket = MakePacket("test", chromieRaw);
            V340NpcHandler.HandleChromieTimeSelectExpansionSuccess(chromiePacket);
            Assert.That(chromiePacket.Position, Is.EqualTo(3));
            AssertGuidU32("HandleGarrisonCovenantPreviewOpenNpc", Opcode.SMSG_COVENANT_PREVIEW_OPEN_NPC,
                V340NpcHandler.HandleGarrisonCovenantPreviewOpenNpc);
            AssertGuidOnly("HandleIslandsMissionNPC", Opcode.SMSG_ISLANDS_MISSION_NPC,
                V340NpcHandler.HandleIslandsMissionNPC);
            Assert.That(HasRegisteredParser(typeof(V340NpcHandler), "HandleRuneforgeLegendaryCraftingOpenNpc",
                Opcode.SMSG_RUNEFORGE_LEGENDARY_CRAFTING_OPEN_NPC), Is.True);
            var runeforgeData = new List<byte>();
            AddZeroGuid(runeforgeData);
            AddU8(runeforgeData, 0x80);
            var runeforgePacket = MakePacket("test", runeforgeData.ToArray());
            V340NpcHandler.HandleRuneforgeLegendaryCraftingOpenNpc(runeforgePacket);
            Assert.That(runeforgePacket.Position, Is.EqualTo(runeforgeData.Count));
            AssertGuidOnly("HandleAzeriteRespecNPC", Opcode.SMSG_AZERITE_RESPEC_NPC,
                V340NpcHandler.HandleAzeriteRespecNPC);

            Assert.That(HasRegisteredParser(typeof(V340NpcHandler), "HandleUIItemInteractionNPC",
                Opcode.SMSG_UI_ITEM_INTERACTION_NPC), Is.True);
            var uiItemData = new List<byte>();
            AddZeroGuid(uiItemData);
            AddU32(uiItemData, 5);
            AddU32(uiItemData, 6);
            var uiItemPacket = MakePacket("test", uiItemData.ToArray());
            V340NpcHandler.HandleUIItemInteractionNPC(uiItemPacket);
            Assert.That(uiItemPacket.Position, Is.EqualTo(uiItemData.Count));

            AssertGuidOnly("HandleOpenHeartForge", Opcode.SMSG_OPEN_HEART_FORGE,
                V340NpcHandler.HandleOpenHeartForge);

            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleGarrisonCovenantRenownOpenNpc",
                Opcode.SMSG_COVENANT_RENOWN_OPEN_NPC), Is.True);
            var renownData = new List<byte>();
            AddZeroGuid(renownData);
            AddU8(renownData, 0x80);
            var renownPacket = MakePacket("test", renownData.ToArray());
            V340GarrisonHandler.HandleGarrisonCovenantRenownOpenNpc(renownPacket);
            Assert.That(renownPacket.Position, Is.EqualTo(renownData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GarrisonHandler), "HandleAnimaOpenUI",
                Opcode.SMSG_OPEN_ANIMA_DIVERSION_UI), Is.True);
            var animaData = new List<byte>();
            AddZeroGuid(animaData);
            AddU32(animaData, 7);
            AddU32(animaData, 8);
            var animaPacket = MakePacket("test", animaData.ToArray());
            V340GarrisonHandler.HandleAnimaOpenUI(animaPacket);
            Assert.That(animaPacket.Position, Is.EqualTo(animaData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_57978)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredContactClubFinderHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleBatchPresenceSubscription",
                Opcode.SMSG_BATCH_PRESENCE_SUBSCRIPTION), Is.True);
            var presenceData = new List<byte>();
            AddU8(presenceData, 0x80);
            AddU32(presenceData, 1);
            AddU32(presenceData, 2);
            var presencePacket = MakePacket("test", presenceData.ToArray());
            V340ContactHandler.HandleBatchPresenceSubscription(presencePacket);
            Assert.That(presencePacket.Position, Is.EqualTo(presenceData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleReturnRecruitingClubs",
                Opcode.SMSG_RETURN_RECRUITING_CLUBS), Is.True);
            var recruitingData = new List<byte>();
            AddU32(recruitingData, 1);
            AddU32(recruitingData, 2);
            AppendBits(recruitingData, (1u, 3));
            var recruitingPacket = MakePacket("test", recruitingData.ToArray());
            V340ContactHandler.HandleReturnRecruitingClubs(recruitingPacket);
            Assert.That(recruitingPacket.Position, Is.EqualTo(recruitingData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleClubFinderErrorMessage",
                Opcode.SMSG_CLUB_FINDER_ERROR_MESSAGE), Is.True);
            var errorData = new List<byte>();
            AppendBits(errorData, (1u, 3), (2u, 4));
            var errorPacket = MakePacket("test", errorData.ToArray());
            V340ContactHandler.HandleClubFinderErrorMessage(errorPacket);
            Assert.That(errorPacket.Position, Is.EqualTo(errorData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleClubFinderResponsePostRecruitmentMessage",
                Opcode.SMSG_CLUB_FINDER_RESPONSE_POST_RECRUITMENT_MESSAGE), Is.True);
            var postData = new List<byte>();
            AddZeroGuid(postData);
            AppendBits(postData, (1u, 3), (2u, 3));
            var postPacket = MakePacket("test", postData.ToArray());
            V340ContactHandler.HandleClubFinderResponsePostRecruitmentMessage(postPacket);
            Assert.That(postPacket.Position, Is.EqualTo(postData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleClubFinderGetClubPostingIdsResponse",
                Opcode.SMSG_CLUB_FINDER_GET_CLUB_POSTING_IDS_RESPONSE), Is.True);
            var postingIdsData = new List<byte>();
            AddU32(postingIdsData, 1);
            AddU64(postingIdsData, 2);
            AddU32(postingIdsData, 3);
            AddU32(postingIdsData, 4);
            var postingIdsPacket = MakePacket("test", postingIdsData.ToArray());
            V340ContactHandler.HandleClubFinderGetClubPostingIdsResponse(postingIdsPacket);
            Assert.That(postingIdsPacket.Position, Is.EqualTo(postingIdsData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleClubFinderLookupClubPostingsList",
                Opcode.SMSG_CLUB_FINDER_LOOKUP_CLUB_POSTINGS_LIST), Is.True);
            var lookupData = new List<byte>();
            AddU32(lookupData, 1);
            AddU8(lookupData, 0x30);
            AppendBits(lookupData, (1u, 7), (2u, 12), (3u, 6));
            AddZeroGuid(lookupData);
            AddU32(lookupData, 4);
            AddU64(lookupData, 5);
            AddU32(lookupData, 6);
            AddU32(lookupData, 7);
            AddU32(lookupData, 8);
            AddZeroGuid(lookupData);
            AddU64(lookupData, 9);
            AddU64(lookupData, 10);
            lookupData.AddRange(Encoding.UTF8.GetBytes("abcdef"));
            var lookupPacket = MakePacket("test", lookupData.ToArray());
            V340ContactHandler.HandleClubFinderLookupClubPostingsList(lookupPacket);
            Assert.That(lookupPacket.Position, Is.EqualTo(lookupData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleClubFinderApplicationList",
                Opcode.SMSG_CLUB_FINDER_RESPONSE_CHARACTER_APPLICATION_LIST), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleClubFinderApplicationList",
                Opcode.SMSG_CLUB_FINDER_UPDATE_APPLICATIONS), Is.True);
            var applicationData = new List<byte>();
            AddU32(applicationData, 1);
            AddU8(applicationData, 0x20);
            AddZeroGuid(applicationData);
            AddZeroGuid(applicationData);
            AddU32(applicationData, 2);
            AddU64(applicationData, 3);
            AddU8(applicationData, 0x50);
            var applicationPacket = MakePacket("test", applicationData.ToArray());
            V340ContactHandler.HandleClubFinderApplicationList(applicationPacket);
            Assert.That(applicationPacket.Position, Is.EqualTo(applicationData.Count));

            if ((int)build < (int)ClientVersionBuild.V3_4_4_59817)
            {
                Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleReturnApplicantListLegacy",
                    Opcode.SMSG_RETURN_APPLICANT_LIST), Is.True);
                Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleReturnApplicantList",
                    Opcode.SMSG_RETURN_APPLICANT_LIST), Is.False);

                var applicantData = new List<byte>();
                AddZeroGuid(applicantData);
                AddU32(applicantData, 1);
                AddU8(applicantData, 0x20);
                AddZeroGuid(applicantData);
                AddZeroGuid(applicantData);
                for (var i = 0; i < 5; ++i)
                    AddU32(applicantData, (uint)(i + 1));
                AddU64(applicantData, 10);
                AddU64(applicantData, 11);
                AddU32(applicantData, 12);
                AppendBits(applicantData, (2u, 6), (3u, 10), (5u, 4), (1u, 1));
                applicantData.AddRange(new byte[] { 1, 2, 3, 4, 5 });
                var applicantPacket = MakePacket("test", applicantData.ToArray());
                V340ContactHandler.HandleReturnApplicantListLegacy(applicantPacket);
                Assert.That(applicantPacket.Position, Is.EqualTo(applicantData.Count));
            }
            else
            {
                Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleReturnApplicantListLegacy",
                    Opcode.SMSG_RETURN_APPLICANT_LIST), Is.False);
                Assert.That(HasRegisteredParser(typeof(V340ContactHandler), "HandleReturnApplicantList",
                    Opcode.SMSG_RETURN_APPLICANT_LIST), Is.True);

                var applicantData = new List<byte>();
                AddZeroGuid(applicantData);
                AddU32(applicantData, 1);
                AddU8(applicantData, 0x20);
                AddZeroGuid(applicantData);
                AddZeroGuid(applicantData);
                AddU32(applicantData, 2);
                AddU8(applicantData, 3);
                AddU8(applicantData, 4);
                AddU32(applicantData, 5);
                AddU32(applicantData, 6);
                AddU64(applicantData, 7);
                AddU64(applicantData, 8);
                AddU8(applicantData, 9);
                AppendBits(applicantData, (2u, 6), (3u, 10), (5u, 4), (1u, 1));
                applicantData.AddRange(new byte[] { 1, 2, 3, 4, 5 });
                var applicantPacket = MakePacket("test", applicantData.ToArray());
                V340ContactHandler.HandleReturnApplicantList(applicantPacket);
                Assert.That(applicantPacket.Position, Is.EqualTo(applicantData.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_57978)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredQuestSessionHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            Assert.That(HasRegisteredParser(typeof(V340QuestHandler), "HandleQuestSessionResult",
                Opcode.SMSG_QUEST_SESSION_RESULT), Is.True);
            var resultData = new List<byte>();
            AddU8(resultData, 1);
            AddZeroGuid(resultData);
            var resultPacket = MakePacket("test", resultData.ToArray());
            V340QuestHandler.HandleQuestSessionResult(resultPacket);
            Assert.That(resultPacket.Position, Is.EqualTo(resultData.Count));

            Assert.That(HasRegisteredParser(typeof(V340QuestHandler), "HandleQuestSessionReadyCheck",
                Opcode.SMSG_QUEST_SESSION_READY_CHECK), Is.True);
            var readyData = new List<byte>();
            AddZeroGuid(readyData);
            var readyPacket = MakePacket("test", readyData.ToArray());
            V340QuestHandler.HandleQuestSessionReadyCheck(readyPacket);
            Assert.That(readyPacket.Position, Is.EqualTo(readyData.Count));

            Assert.That(HasRegisteredParser(typeof(V340QuestHandler), "HandleQuestSessionReadyCheckResponse",
                Opcode.SMSG_QUEST_SESSION_READY_CHECK_RESPONSE), Is.True);
            var responseData = new List<byte>();
            AddZeroGuid(responseData);
            AddU8(responseData, 0x80);
            var responsePacket = MakePacket("test", responseData.ToArray());
            V340QuestHandler.HandleQuestSessionReadyCheckResponse(responsePacket);
            Assert.That(responsePacket.Position, Is.EqualTo(responseData.Count));

            var before344 = (int)build < (int)ClientVersionBuild.V3_4_4_59817;
            Assert.That(HasRegisteredParser(typeof(V340QuestHandler), "HandleQuestSessionInfoResponse",
                Opcode.SMSG_QUEST_SESSION_INFO_RESPONSE), Is.EqualTo(before344));
            if (before344)
            {
                var infoData = new List<byte>();
                AppendBits(infoData, (4u, 9));
                AddU32(infoData, 5);
                AddU8(infoData, 6);
                infoData.AddRange(Encoding.UTF8.GetBytes("test"));
                var infoPacket = MakePacket("test", infoData.ToArray());
                V340QuestHandler.HandleQuestSessionInfoResponse(infoPacket);
                Assert.That(infoPacket.Position, Is.EqualTo(infoData.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredMovementLobbySpectateHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMovementEnforcementAlert",
                Opcode.SMSG_MOVEMENT_ENFORCEMENT_ALERT), Is.True);
            var alertData = new List<byte>();
            AppendBits(alertData, (1u, 12));
            alertData.Add(0x41);
            var alertPacket = MakePacket("test", alertData.ToArray());
            V340MovementHandler.HandleMovementEnforcementAlert(alertPacket);
            Assert.That(alertPacket.Position, Is.EqualTo(alertData.Count));

            var has341 = (int)build >= (int)ClientVersionBuild.V3_4_1_47612;
            var has342 = (int)build >= (int)ClientVersionBuild.V3_4_2_50063;
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleLobbyMatchmakerLobbyAcquiredServer",
                Opcode.SMSG_LOBBY_MATCHMAKER_LOBBY_ACQUIRED_SERVER), Is.EqualTo(has341));
            if (has341)
            {
                var acquiredData = new List<byte>();
                AddU32(acquiredData, 1);
                AddU16(acquiredData, 2);
                AddU8(acquiredData, 3);
                AddU32(acquiredData, 4);
                var acquiredPacket = MakePacket("test", acquiredData.ToArray());
                V340MiscellaneousHandler.HandleLobbyMatchmakerLobbyAcquiredServer(acquiredPacket);
                Assert.That(acquiredPacket.Position, Is.EqualTo(acquiredData.Count));
            }

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleLobbyMatchmakerPartyInviteRejected",
                Opcode.SMSG_LOBBY_MATCHMAKER_PARTY_INVITE_REJECTED), Is.EqualTo(has342));
            if (has342)
            {
                var rejectedData = new List<byte>();
                AppendBits(rejectedData, (1u, 6));
                rejectedData.Add(0x41);
                var rejectedPacket = MakePacket("test", rejectedData.ToArray());
                V340MiscellaneousHandler.HandleLobbyMatchmakerPartyInviteRejected(rejectedPacket);
                Assert.That(rejectedPacket.Position, Is.EqualTo(rejectedData.Count));
            }

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleLobbyMatchmakerReceiveInvite",
                Opcode.SMSG_LOBBY_MATCHMAKER_RECEIVE_INVITE), Is.EqualTo(has342));
            if (has342)
            {
                var inviteData = new List<byte>();
                AddZeroGuid(inviteData);
                AppendBits(inviteData, (1u, 6));
                inviteData.Add(0x41);
                var invitePacket = MakePacket("test", inviteData.ToArray());
                V340MiscellaneousHandler.HandleLobbyMatchmakerReceiveInvite(invitePacket);
                Assert.That(invitePacket.Position, Is.EqualTo(inviteData.Count));
            }

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleLobbyMatchmakerQueueResult",
                Opcode.SMSG_LOBBY_MATCHMAKER_QUEUE_RESULT), Is.EqualTo(has344));
            if (has344)
            {
                var queueData = new List<byte>();
                AppendBits(queueData, (1u, 3));
                var queuePacket = MakePacket("test", queueData.ToArray());
                V340MiscellaneousHandler.HandleLobbyMatchmakerQueueResult(queuePacket);
                Assert.That(queuePacket.Position, Is.EqualTo(queueData.Count));
            }

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleLobbyMatchmakerPartyInfoLegacy",
                Opcode.SMSG_LOBBY_MATCHMAKER_PARTY_INFO), Is.EqualTo(has342 && !has344));
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleLobbyMatchmakerPartyInfo",
                Opcode.SMSG_LOBBY_MATCHMAKER_PARTY_INFO), Is.EqualTo(has344));
            if (has342)
            {
                void AddPartyInfoEntryLegacy(List<byte> data)
                {
                    AppendBits(data, (1u, 6), (1u, 1));
                    AddZeroGuid(data);
                    AddZeroGuid(data);
                    AddU8(data, 2);
                    AddU8(data, 3);
                    AddU32(data, 1);
                    for (var i = 0; i < 19; ++i)
                        AddU32(data, (uint)(i + 10));
                    data.Add(0x41);
                    AddU32(data, 100);
                    AddU32(data, 101);
                }

                void AddPartyInfoEntryNew(List<byte> data)
                {
                    AppendBits(data, (1u, 6), (1u, 1));
                    AddZeroGuid(data);
                    AddZeroGuid(data);
                    AddU64(data, 50);
                    AddU8(data, 2);
                    AddU8(data, 3);
                    AddU32(data, 1);
                    for (var i = 0; i < 19; ++i)
                        AddU32(data, (uint)(i + 10));
                    AddU32(data, 1);
                    data.Add(0x41);
                    AddU32(data, 100);
                    AddU32(data, 101);
                    AddU32(data, 102);
                    AddU32(data, 103);
                }

                var infoData = new List<byte>();
                AddZeroGuid(infoData);
                AddU32(infoData, 2);
                AddU32(infoData, 1);
                AddU32(infoData, 1);
                AddZeroGuid(infoData);
                AddZeroGuid(infoData);
                if (has344)
                {
                    AppendBits(infoData, (1u, 2), (1u, 1), (0u, 1), (1u, 1));
                    AddPartyInfoEntryNew(infoData);
                    AddPartyInfoEntryNew(infoData);
                    var infoPacket = MakePacket("test", infoData.ToArray());
                    V340MiscellaneousHandler.HandleLobbyMatchmakerPartyInfo(infoPacket);
                    Assert.That(infoPacket.Position, Is.EqualTo(infoData.Count));
                }
                else
                {
                    AppendBits(infoData, (1u, 2), (1u, 1), (0u, 1));
                    AddPartyInfoEntryLegacy(infoData);
                    AddPartyInfoEntryLegacy(infoData);
                    var infoPacket = MakePacket("test", infoData.ToArray());
                    V340MiscellaneousHandler.HandleLobbyMatchmakerPartyInfoLegacy(infoPacket);
                    Assert.That(infoPacket.Position, Is.EqualTo(infoData.Count));
                }
            }

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleSpectatePlayer",
                Opcode.SMSG_SPECTATE_PLAYER), Is.EqualTo(has342));
            if (has342)
            {
                var spectatePlayerData = new List<byte>();
                AddZeroGuid(spectatePlayerData);
                var spectatePlayerPacket = MakePacket("test", spectatePlayerData.ToArray());
                V340MiscellaneousHandler.HandleSpectatePlayer(spectatePlayerPacket);
                Assert.That(spectatePlayerPacket.Position, Is.EqualTo(spectatePlayerData.Count));

                Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleSpectateEnd",
                    Opcode.SMSG_SPECTATE_END), Is.True);
                var spectateEndData = new byte[] { 1, 2, 3, 4 };
                var spectateEndPacket = MakePacket("test", spectateEndData);
                V340MiscellaneousHandler.HandleSpectateEnd(spectateEndPacket);
                Assert.That(spectateEndPacket.Position, Is.EqualTo(spectateEndData.Length));
            }
            else
            {
                Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleSpectateEnd",
                    Opcode.SMSG_SPECTATE_END), Is.False);
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredPrepopulateNameCacheHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;
            Assert.That(HasRegisteredParser(typeof(V340QueryHandler), "HandlePrepopulateNameCacheLegacy",
                Opcode.SMSG_PREPOPULATE_NAME_CACHE), Is.EqualTo(!has344));
            Assert.That(HasRegisteredParser(typeof(V340QueryHandler), "HandlePrepopulateNameCache",
                Opcode.SMSG_PREPOPULATE_NAME_CACHE), Is.EqualTo(has344));

            void AddEntry(List<byte> data)
            {
                AppendBits(data, (1u, 1), (1u, 6), (1u, 7), (2u, 7), (3u, 7), (4u, 7), (5u, 7));
                data.AddRange(Encoding.UTF8.GetBytes("abcdefghijklmno"));
                AddZeroGuid(data);
                AddZeroGuid(data);
                AddZeroGuid(data);
                AddU64(data, 10);
                AddU32(data, 11);
                AddU8(data, 1);
                AddU8(data, 2);
                AddU8(data, 3);
                AddU8(data, 4);
                AddU8(data, 5);
                if (has344)
                    AddU32(data, 12);
                data.Add(0x41);
            }

            var data = new List<byte>();
            AddU64(data, 100);
            AddU32(data, 2);
            AddEntry(data);
            AddEntry(data);
            var packet = MakePacket("test", data.ToArray());
            if (has344)
                V340QueryHandler.HandlePrepopulateNameCache(packet);
            else
                V340QueryHandler.HandlePrepopulateNameCacheLegacy(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredWeeklyRewardsHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var hasWeekly = (int)build < (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340WeeklyRewardsHandler), "HandleWeeklyRewardsResult",
                Opcode.SMSG_WEEKLY_REWARDS_RESULT), Is.EqualTo(hasWeekly));
            Assert.That(HasRegisteredParser(typeof(V340WeeklyRewardsHandler), "HandleWeeklyRewardsProgressResult",
                Opcode.SMSG_WEEKLY_REWARDS_PROGRESS_RESULT), Is.EqualTo(hasWeekly));
            Assert.That(HasRegisteredParser(typeof(V340WeeklyRewardsHandler), "HandleWeeklyRewardClaimResult",
                Opcode.SMSG_WEEKLY_REWARD_CLAIM_RESULT), Is.EqualTo(hasWeekly));
            if (!hasWeekly)
                return;

            void AddNested(List<byte> data, bool hasConditional)
            {
                AddU32(data, 1);
                AddU32(data, 2);
                AddU32(data, 3);
                AppendBits(data, (hasConditional ? 1u : 0u, 1));
                AppendBits(data, (1u, 6));
                AddU32(data, 4);
                AddU8(data, 5);
                if (hasConditional)
                {
                    AddU8(data, 6);
                    AddU32(data, 1);
                    AddU32(data, 7);
                }
            }

            var resultData = new List<byte>();
            AddU32(resultData, 1);
            AddU32(resultData, 2);
            AddU32(resultData, 3);
            AddU32(resultData, 1);
            AddU32(resultData, 4);
            AddU32(resultData, 5);
            AppendBits(resultData, (15u, 4));
            AddNested(resultData, true);
            AddU64(resultData, 6);
            AddU64(resultData, 7);
            AddU32(resultData, 8);
            var resultPacket = MakePacket("test", resultData.ToArray());
            V340WeeklyRewardsHandler.HandleWeeklyRewardsResult(resultPacket);
            Assert.That(resultPacket.Position, Is.EqualTo(resultData.Count));

            var progressData = new List<byte>();
            AddU32(progressData, 1);
            AddU32(progressData, 1);
            AddU32(progressData, 2);
            AddU32(progressData, 3);
            AddU32(progressData, 4);
            AddU32(progressData, 5);
            AddU32(progressData, 1);
            AddU32(progressData, 6);
            AddU32(progressData, 7);
            AppendBits(progressData, (7u, 3));
            AddNested(progressData, true);
            AddNested(progressData, false);
            var progressPacket = MakePacket("test", progressData.ToArray());
            V340WeeklyRewardsHandler.HandleWeeklyRewardsProgressResult(progressPacket);
            Assert.That(progressPacket.Position, Is.EqualTo(progressData.Count));

            var claimData = new byte[] { 1, 2, 3, 4 };
            var claimPacket = MakePacket("test", claimData);
            V340WeeklyRewardsHandler.HandleWeeklyRewardClaimResult(claimPacket);
            Assert.That(claimPacket.Position, Is.EqualTo(claimData.Length));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredSimpleMiscPacketHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has342 = (int)build >= (int)ClientVersionBuild.V3_4_2_50063;
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleCameraEffect",
                Opcode.SMSG_CAMERA_EFFECT), Is.True);
            var cameraData = new List<byte>();
            AddZeroGuid(cameraData);
            AddU32(cameraData, 1);
            AddU32(cameraData, 2);
            var cameraPacket = MakePacket("test", cameraData.ToArray());
            V340MiscellaneousHandler.HandleCameraEffect(cameraPacket);
            Assert.That(cameraPacket.Position, Is.EqualTo(cameraData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleXpGainEnabled",
                Opcode.SMSG_XP_GAIN_ENABLED), Is.True);
            var xpData = new List<byte> { 0x80 };
            var xpPacket = MakePacket("test", xpData.ToArray());
            V340MiscellaneousHandler.HandleXpGainEnabled(xpPacket);
            Assert.That(xpPacket.Position, Is.EqualTo(xpData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleStartElapsedTimer",
                Opcode.SMSG_START_ELAPSED_TIMER), Is.True);
            var startData = new List<byte>();
            AddU64(startData, 1);
            AddU32(startData, 2);
            var startPacket = MakePacket("test", startData.ToArray());
            V340MiscellaneousHandler.HandleStartElapsedTimer(startPacket);
            Assert.That(startPacket.Position, Is.EqualTo(startData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleStopElapsedTimer",
                Opcode.SMSG_STOP_ELAPSED_TIMER), Is.True);
            var stopData = new List<byte>();
            AddU32(stopData, 1);
            AddU8(stopData, 0x80);
            var stopPacket = MakePacket("test", stopData.ToArray());
            V340MiscellaneousHandler.HandleStopElapsedTimer(stopPacket);
            Assert.That(stopPacket.Position, Is.EqualTo(stopData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleStreamingMovies",
                Opcode.SMSG_STREAMING_MOVIES), Is.True);
            var moviesData = new List<byte>();
            AddU32(moviesData, 2);
            AddU16(moviesData, 1);
            AddU16(moviesData, 2);
            var moviesPacket = MakePacket("test", moviesData.ToArray());
            V340MiscellaneousHandler.HandleStreamingMovies(moviesPacket);
            Assert.That(moviesPacket.Position, Is.EqualTo(moviesData.Count));

            Assert.That(HasRegisteredParser(typeof(V340CurrencyHandler), "HandleSetMaxWeeklyQuantity",
                Opcode.SMSG_SET_MAX_WEEKLY_QUANTITY), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340CurrencyHandler), "HandleCurrencyZero",
                Opcode.SMSG_RESET_WEEKLY_CURRENCY), Is.True);
            var currencyData = new byte[] { 1, 2, 3, 4 };
            var maxWeeklyPacket = MakePacket("test", currencyData);
            V340CurrencyHandler.HandleSetMaxWeeklyQuantity(maxWeeklyPacket);
            Assert.That(maxWeeklyPacket.Position, Is.EqualTo(currencyData.Length));
            var resetWeeklyPacket = MakePacket("test", currencyData);
            V340CurrencyHandler.HandleCurrencyZero(resetWeeklyPacket);
            Assert.That(resetWeeklyPacket.Position, Is.EqualTo(currencyData.Length));

            var oldOnly = !has344;
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleClearResurrect",
                Opcode.SMSG_CLEAR_RESURRECT), Is.EqualTo(oldOnly));
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleArtifactXPGain",
                Opcode.SMSG_ARTIFACT_XP_GAIN), Is.EqualTo(oldOnly));
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleDisplayWorldText",
                Opcode.SMSG_DISPLAY_WORLD_TEXT), Is.EqualTo(oldOnly));
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleChainMissileBounce",
                Opcode.SMSG_CHAIN_MISSILE_BOUNCE), Is.EqualTo(oldOnly));
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandlePastTimeEventsLegacy",
                Opcode.SMSG_PAST_TIME_EVENTS), Is.EqualTo(oldOnly && !has342));
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandlePastTimeEvents",
                Opcode.SMSG_PAST_TIME_EVENTS), Is.EqualTo(oldOnly && has342));

            if (oldOnly)
            {
                var clearData = new byte[] { 1, 2, 3 };
                var clearPacket = MakePacket("test", clearData);
                V340MiscellaneousHandler.HandleClearResurrect(clearPacket);
                Assert.That(clearPacket.Position, Is.EqualTo(clearData.Length));

                var artifactData = new List<byte>();
                AddZeroGuid(artifactData);
                AddU64(artifactData, 1);
                var artifactPacket = MakePacket("test", artifactData.ToArray());
                V340MiscellaneousHandler.HandleArtifactXPGain(artifactPacket);
                Assert.That(artifactPacket.Position, Is.EqualTo(artifactData.Count));

                var worldTextData = new List<byte>();
                AddZeroGuid(worldTextData);
                AddU32(worldTextData, 1);
                AddU32(worldTextData, 2);
                AppendBits(worldTextData, (1u, 12));
                worldTextData.Add(0x41);
                var worldTextPacket = MakePacket("test", worldTextData.ToArray());
                V340MiscellaneousHandler.HandleDisplayWorldText(worldTextPacket);
                Assert.That(worldTextPacket.Position, Is.EqualTo(worldTextData.Count));

                var pastData = new List<byte>();
                AddU32(pastData, 1);
                AddU32(pastData, 2);
                if (has342)
                    AddU32(pastData, 3);
                var pastPacket = MakePacket("test", pastData.ToArray());
                if (has342)
                    V340MiscellaneousHandler.HandlePastTimeEvents(pastPacket);
                else
                    V340MiscellaneousHandler.HandlePastTimeEventsLegacy(pastPacket);
                Assert.That(pastPacket.Position, Is.EqualTo(pastData.Count));

                var bounceData = new List<byte>();
                AddZeroGuid(bounceData);
                AddZeroGuid(bounceData);
                AddU8(bounceData, 1);
                AddU8(bounceData, 2);
                AddU8(bounceData, 3);
                AddU8(bounceData, 0x80);
                var bouncePacket = MakePacket("test", bounceData.ToArray());
                V340MiscellaneousHandler.HandleChainMissileBounce(bouncePacket);
                Assert.That(bouncePacket.Position, Is.EqualTo(bounceData.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredStateNotificationHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            void AssertBitPacket(Type handlerType, string methodName, Opcode opcode, Action<Packet> handler)
            {
                Assert.That(HasRegisteredParser(handlerType, methodName, opcode), Is.True);
                var data = new byte[] { 0x80 };
                var packet = MakePacket("test", data);
                handler(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Length));
            }

            AssertBitPacket(typeof(V340MiscellaneousHandler), "HandleGodMode",
                Opcode.SMSG_GOD_MODE, V340MiscellaneousHandler.HandleGodMode);
            AssertBitPacket(typeof(V340MiscellaneousHandler), "HandlePetGodMode",
                Opcode.SMSG_PET_GOD_MODE, V340MiscellaneousHandler.HandlePetGodMode);
            AssertBitPacket(typeof(V340SpellHandler), "HandleTalentsInvoluntarilyReset",
                Opcode.SMSG_TALENTS_INVOLUNTARILY_RESET, V340SpellHandler.HandleTalentsInvoluntarilyReset);
            AssertBitPacket(typeof(V340SpellHandler), "HandleSpecInvoluntarilyChanged",
                Opcode.SMSG_SPEC_INVOLUNTARILY_CHANGED, V340SpellHandler.HandleSpecInvoluntarilyChanged);

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleSplashScreenShowLatest",
                Opcode.SMSG_SPLASH_SCREEN_SHOW_LATEST), Is.EqualTo(!has344));
            if (!has344)
            {
                var splashData = new byte[] { 1, 2, 3 };
                var splashPacket = MakePacket("test", splashData);
                V340MiscellaneousHandler.HandleSplashScreenShowLatest(splashPacket);
                Assert.That(splashPacket.Position, Is.EqualTo(splashData.Length));
            }

            foreach (var (methodName, opcode, handler) in new (string, Opcode, Action<Packet>)[]
            {
                ("HandleInvalidPromotionCode", Opcode.SMSG_INVALID_PROMOTION_CODE, V340MiscellaneousHandler.HandleInvalidPromotionCode),
                ("HandleSummonCancel", Opcode.SMSG_SUMMON_CANCEL, V340MiscellaneousHandler.HandleSummonCancel),
                ("HandleDismountResult", Opcode.SMSG_DISMOUNT_RESULT, V340SpellHandler.HandleDismountResult)
            })
            {
                var type = methodName == "HandleInvalidPromotionCode" || methodName == "HandleSummonCancel"
                    ? typeof(V340MiscellaneousHandler) : typeof(V340SpellHandler);
                Assert.That(HasRegisteredParser(type, methodName, opcode), Is.True);
                var rawData = new byte[] { 1, 2, 3 };
                var rawPacket = MakePacket("test", rawData);
                handler(rawPacket);
                Assert.That(rawPacket.Position, Is.EqualTo(rawData.Length));
            }

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleStartElapsedTimers",
                Opcode.SMSG_START_ELAPSED_TIMERS), Is.True);
            var timersData = new List<byte>();
            AddU32(timersData, 1);
            AddU64(timersData, 2);
            AddU32(timersData, 3);
            var timersPacket = MakePacket("test", timersData.ToArray());
            V340MiscellaneousHandler.HandleStartElapsedTimers(timersPacket);
            Assert.That(timersPacket.Position, Is.EqualTo(timersData.Count));

            Assert.That(HasRegisteredParser(typeof(V340SessionHandler), "HandleLatencyReportPing",
                Opcode.SMSG_LATENCY_REPORT_PING), Is.True);
            var latencyData = new List<byte>();
            AddU32(latencyData, 1);
            AddU32(latencyData, 1);
            AddU32(latencyData, 2);
            AddU16(latencyData, 3);
            AddU8(latencyData, 4);
            AddU64(latencyData, 5);
            AddU32(latencyData, 6);
            var latencyPacket = MakePacket("test", latencyData.ToArray());
            V340SessionHandler.HandleLatencyReportPing(latencyPacket);
            Assert.That(latencyPacket.Position, Is.EqualTo(latencyData.Count));

            Assert.That(HasRegisteredParser(typeof(V340SpellHandler), "HandleDismount",
                Opcode.SMSG_DISMOUNT), Is.True);
            var dismountData = new List<byte>();
            AddZeroGuid(dismountData);
            var dismountPacket = MakePacket("test", dismountData.ToArray());
            V340SpellHandler.HandleDismount(dismountPacket);
            Assert.That(dismountPacket.Position, Is.EqualTo(dismountData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ReputationHandler), "HandleSetFactionAtWarLegacy",
                Opcode.SMSG_SET_FACTION_AT_WAR), Is.EqualTo(!has344));
            Assert.That(HasRegisteredParser(typeof(V340ReputationHandler), "HandleSetFactionAtWarResponse",
                Opcode.SMSG_SET_FACTION_AT_WAR), Is.EqualTo(has344));
            if (has344)
            {
                var factionData = new List<byte>();
                AddU32(factionData, 1);
                AddU16(factionData, 2);
                var factionPacket = MakePacket("test", factionData.ToArray());
                V340ReputationHandler.HandleSetFactionAtWarResponse(factionPacket);
                Assert.That(factionPacket.Position, Is.EqualTo(factionData.Count));
            }
            else
            {
                var factionData = new byte[] { 1, 2, 3 };
                var factionPacket = MakePacket("test", factionData);
                V340ReputationHandler.HandleSetFactionAtWarLegacy(factionPacket);
                Assert.That(factionPacket.Position, Is.EqualTo(factionData.Length));
            }

            Assert.That(HasRegisteredParser(typeof(V340CharacterHandler), "HandleUpdateCharacterFlagsLegacy",
                Opcode.SMSG_UPDATE_CHARACTER_FLAGS), Is.EqualTo(!has344));
            Assert.That(HasRegisteredParser(typeof(V340CharacterHandler), "HandleUpdateCharacterFlags",
                Opcode.SMSG_UPDATE_CHARACTER_FLAGS), Is.EqualTo(has344));
            var flagsData = new List<byte>();
            AddZeroGuid(flagsData);
            if (has344)
            {
                AppendBits(flagsData, (15u, 4));
                AddU32(flagsData, 1);
                AddU32(flagsData, 2);
                AddU32(flagsData, 3);
                AddU32(flagsData, 4);
                var flagsPacket = MakePacket("test", flagsData.ToArray());
                V340CharacterHandler.HandleUpdateCharacterFlags(flagsPacket);
                Assert.That(flagsPacket.Position, Is.EqualTo(flagsData.Count));
            }
            else
            {
                AppendBits(flagsData, (7u, 3));
                AddU32(flagsData, 1);
                AddU32(flagsData, 2);
                AddU32(flagsData, 3);
                var flagsPacket = MakePacket("test", flagsData.ToArray());
                V340CharacterHandler.HandleUpdateCharacterFlagsLegacy(flagsPacket);
                Assert.That(flagsPacket.Position, Is.EqualTo(flagsData.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredArenaInstanceCommentatorHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has343 = (int)build >= (int)ClientVersionBuild.V3_4_3_51666;

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleArenaPrepOpponentSpecializationsLegacy",
                Opcode.SMSG_ARENA_PREP_OPPONENT_SPECIALIZATIONS), Is.EqualTo(!has343));
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleArenaPrepOpponentSpecializations",
                Opcode.SMSG_ARENA_PREP_OPPONENT_SPECIALIZATIONS), Is.EqualTo(has343));
            var arenaData = new List<byte>();
            AddU32(arenaData, 1);
            AddU32(arenaData, 2);
            if (has343)
                AddU8(arenaData, 3);
            else
                AddU32(arenaData, 3);
            AddZeroGuid(arenaData);
            var arenaPacket = MakePacket("test", arenaData.ToArray());
            if (has343)
                V340BattlegroundHandler.HandleArenaPrepOpponentSpecializations(arenaPacket);
            else
                V340BattlegroundHandler.HandleArenaPrepOpponentSpecializationsLegacy(arenaPacket);
            Assert.That(arenaPacket.Position, Is.EqualTo(arenaData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleCommentatorStateChanged",
                Opcode.SMSG_COMMENTATOR_STATE_CHANGED), Is.True);
            var commentatorData = new List<byte>();
            AddZeroGuid(commentatorData);
            AddU8(commentatorData, 0x80);
            var commentatorPacket = MakePacket("test", commentatorData.ToArray());
            V340BattlegroundHandler.HandleCommentatorStateChanged(commentatorPacket);
            Assert.That(commentatorPacket.Position, Is.EqualTo(commentatorData.Count));

            Assert.That(HasRegisteredParser(typeof(V340InstanceHandler), "HandleInstanceGroupSizeChanged",
                Opcode.SMSG_INSTANCE_GROUP_SIZE_CHANGED), Is.True);
            var groupSizeData = new byte[] { 1, 2, 3, 4 };
            var groupSizePacket = MakePacket("test", groupSizeData);
            V340InstanceHandler.HandleInstanceGroupSizeChanged(groupSizePacket);
            Assert.That(groupSizePacket.Position, Is.EqualTo(groupSizeData.Length));

            Assert.That(HasRegisteredParser(typeof(V340InstanceHandler), "HandleInstanceEncounterUpdateAllowReleaseInProgress",
                Opcode.SMSG_INSTANCE_ENCOUNTER_UPDATE_ALLOW_RELEASE_IN_PROGRESS), Is.True);
            var allowData = new byte[] { 0x80 };
            var allowPacket = MakePacket("test", allowData);
            V340InstanceHandler.HandleInstanceEncounterUpdateAllowReleaseInProgress(allowPacket);
            Assert.That(allowPacket.Position, Is.EqualTo(allowData.Length));

            Assert.That(HasRegisteredParser(typeof(V340InstanceHandler), "HandleInstanceEncounterUpdateSuppressRelease",
                Opcode.SMSG_INSTANCE_ENCOUNTER_UPDATE_SUPPRESS_RELEASE), Is.True);
            var suppressPacket = MakePacket("test", allowData);
            V340InstanceHandler.HandleInstanceEncounterUpdateSuppressRelease(suppressPacket);
            Assert.That(suppressPacket.Position, Is.EqualTo(allowData.Length));

            Assert.That(HasRegisteredParser(typeof(V340SpellHandler), "HandleTalentGroupRoleChanged",
                Opcode.SMSG_TALENT_GROUP_ROLE_CHANGED), Is.EqualTo(has343));
            if (has343)
            {
                var talentData = new byte[] { 1, 2 };
                var talentPacket = MakePacket("test", talentData);
                V340SpellHandler.HandleTalentGroupRoleChanged(talentPacket);
                Assert.That(talentPacket.Position, Is.EqualTo(talentData.Length));
            }

            Assert.That(HasRegisteredParser(typeof(V340ItemHandler), "HandleSocketGemsFailure",
                Opcode.SMSG_SOCKET_GEMS_FAILURE), Is.True);
            var gemsData = new List<byte>();
            AddZeroGuid(gemsData);
            var gemsPacket = MakePacket("test", gemsData.ToArray());
            V340ItemHandler.HandleSocketGemsFailure(gemsPacket);
            Assert.That(gemsPacket.Position, Is.EqualTo(gemsData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredAccountGroupUtilityHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;
            var has345 = (int)build >= (int)ClientVersionBuild.V3_4_5_61815;

            foreach (var opcode in new[] { Opcode.SMSG_LIVE_REGION_ACCOUNT_RESTORE_RESULT, Opcode.SMSG_LIVE_REGION_CHARACTER_COPY_RESULT })
            {
                Assert.That(HasRegisteredParser(typeof(V340AccountDataHandler), "HandleLiveRegionResultLegacy",
                    opcode), Is.EqualTo(!has345));
                Assert.That(HasRegisteredParser(typeof(V340AccountDataHandler), "HandleLiveRegionResult",
                    opcode), Is.EqualTo(has345));
                var liveData = new List<byte>();
                if (has345)
                {
                    AddU32(liveData, 1);
                    AddU8(liveData, 0x80);
                }
                else
                {
                    AddU8(liveData, 0x80);
                    AddU32(liveData, 1);
                }
                var livePacket = MakePacket("test", liveData.ToArray());
                if (has345)
                    V340AccountDataHandler.HandleLiveRegionResult(livePacket);
                else
                    V340AccountDataHandler.HandleLiveRegionResultLegacy(livePacket);
                Assert.That(livePacket.Position, Is.EqualTo(liveData.Count));
            }

            Assert.That(HasRegisteredParser(typeof(V340AccountDataHandler), "HandleGetRemainingGameTimeResponse",
                Opcode.SMSG_GET_REMAINING_GAME_TIME_RESPONSE), Is.True);
            var gameTimeData = new List<byte>();
            AddU32(gameTimeData, 1);
            AddU32(gameTimeData, 2);
            AddU8(gameTimeData, 0x80);
            var gameTimePacket = MakePacket("test", gameTimeData.ToArray());
            V340AccountDataHandler.HandleGetRemainingGameTimeResponse(gameTimePacket);
            Assert.That(gameTimePacket.Position, Is.EqualTo(gameTimeData.Count));

            Assert.That(HasRegisteredParser(typeof(V340AccountDataHandler), "HandleGenerateSsoTokenResponse",
                Opcode.SMSG_GENERATE_SSO_TOKEN_RESPONSE), Is.True);
            var ssoData = new List<byte>();
            AddU32(ssoData, 1);
            AddU32(ssoData, 2);
            AddU64(ssoData, 3);
            AddU64(ssoData, 4);
            AppendBits(ssoData, (1u, 7));
            AddU8(ssoData, 0x41);
            var ssoPacket = MakePacket("test", ssoData.ToArray());
            V340AccountDataHandler.HandleGenerateSsoTokenResponse(ssoPacket);
            Assert.That(ssoPacket.Position, Is.EqualTo(ssoData.Count));

            Assert.That(HasRegisteredParser(typeof(V340AccountDataHandler), "HandleUpdateGameTimeState",
                Opcode.SMSG_UPDATE_GAME_TIME_STATE), Is.True);
            var gameStateData = new List<byte>();
            AddU32(gameStateData, 1);
            AddU32(gameStateData, 2);
            AddU32(gameStateData, 3);
            AppendBits(gameStateData, (7u, 3));
            var gameStatePacket = MakePacket("test", gameStateData.ToArray());
            V340AccountDataHandler.HandleUpdateGameTimeState(gameStatePacket);
            Assert.That(gameStatePacket.Position, Is.EqualTo(gameStateData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GroupHandler), "HandleSuggestInviteInform",
                Opcode.SMSG_SUGGEST_INVITE_INFORM), Is.True);
            var suggestData = new List<byte>();
            AppendBits(suggestData, (1u, 9), (2u, 9));
            AddU8(suggestData, 0x41);
            AddU8(suggestData, 0x42);
            AddU8(suggestData, 0x43);
            var suggestPacket = MakePacket("test", suggestData.ToArray());
            V340GroupHandler.HandleSuggestInviteInform(suggestPacket);
            Assert.That(suggestPacket.Position, Is.EqualTo(suggestData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GroupHandler), "HandleGroupRequestDecline",
                Opcode.SMSG_GROUP_REQUEST_DECLINE), Is.True);
            var declineData = new List<byte>();
            AppendBits(declineData, (1u, 9));
            AddU8(declineData, 0x41);
            var declinePacket = MakePacket("test", declineData.ToArray());
            V340GroupHandler.HandleGroupRequestDecline(declinePacket);
            Assert.That(declinePacket.Position, Is.EqualTo(declineData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GroupHandler), "HandleSummonRaidMemberValidateFailed",
                Opcode.SMSG_SUMMON_RAID_MEMBER_VALIDATE_FAILED), Is.True);
            var summonData = new List<byte>();
            AddU32(summonData, 1);
            AddZeroGuid(summonData);
            AddU32(summonData, 2);
            var summonPacket = MakePacket("test", summonData.ToArray());
            V340GroupHandler.HandleSummonRaidMemberValidateFailed(summonPacket);
            Assert.That(summonPacket.Position, Is.EqualTo(summonData.Count));

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandlePartyNotifyLfgLeaderChange",
                Opcode.SMSG_PARTY_NOTIFY_LFG_LEADER_CHANGE), Is.True);
            var lfgData = new byte[] { 1, 2, 3 };
            var lfgPacket = MakePacket("test", lfgData);
            V340LfgHandler.HandlePartyNotifyLfgLeaderChange(lfgPacket);
            Assert.That(lfgPacket.Position, Is.EqualTo(lfgData.Length));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleReattachResurrect",
                Opcode.SMSG_REATTACH_RESURRECT), Is.True);
            var reattachData = new List<byte>();
            AddZeroGuid(reattachData);
            var reattachPacket = MakePacket("test", reattachData.ToArray());
            V340MiscellaneousHandler.HandleReattachResurrect(reattachPacket);
            Assert.That(reattachPacket.Position, Is.EqualTo(reattachData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleShowNeutralPlayerFactionSelectUI",
                Opcode.SMSG_SHOW_NEUTRAL_PLAYER_FACTION_SELECT_UI), Is.True);
            var neutralData = new byte[] { 1, 2, 3 };
            var neutralPacket = MakePacket("test", neutralData);
            V340MiscellaneousHandler.HandleShowNeutralPlayerFactionSelectUI(neutralPacket);
            Assert.That(neutralPacket.Position, Is.EqualTo(neutralData.Length));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleSetForgeMaster",
                Opcode.SMSG_SET_FORGE_MASTER), Is.EqualTo(has344));
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleUiAction",
                Opcode.SMSG_UI_ACTION), Is.EqualTo(has344));
            if (has344)
            {
                var forgeData = new List<byte>();
                AddZeroGuid(forgeData);
                var forgePacket = MakePacket("test", forgeData.ToArray());
                V340MiscellaneousHandler.HandleSetForgeMaster(forgePacket);
                Assert.That(forgePacket.Position, Is.EqualTo(forgeData.Count));

                var uiData = new List<byte>();
                AddU32(uiData, 1);
                var uiPacket = MakePacket("test", uiData.ToArray());
                V340MiscellaneousHandler.HandleUiAction(uiPacket);
                Assert.That(uiPacket.Position, Is.EqualTo(uiData.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredPetItemGameObjectQuestHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340BattlePetHandler), "HandleBattlePetsHealed",
                Opcode.SMSG_BATTLE_PETS_HEALED), Is.True);
            var healedData = new byte[] { 1, 2, 3 };
            var healedPacket = MakePacket("test", healedData);
            V340BattlePetHandler.HandleBattlePetsHealed(healedPacket);
            Assert.That(healedPacket.Position, Is.EqualTo(healedData.Length));

            foreach (var opcode in new[] { Opcode.SMSG_BATTLE_PET_RESTORED, Opcode.SMSG_BATTLE_PET_REVOKED })
                Assert.That(HasRegisteredParser(typeof(V340BattlePetHandler), "HandleBattlePetRestoredRevoked",
                    opcode), Is.True);
            var petData = new List<byte>();
            AddZeroGuid(petData);
            var petPacket = MakePacket("test", petData.ToArray());
            V340BattlePetHandler.HandleBattlePetRestoredRevoked(petPacket);
            Assert.That(petPacket.Position, Is.EqualTo(petData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ItemHandler), "HandleInventoryFixupComplete",
                Opcode.SMSG_INVENTORY_FIXUP_COMPLETE), Is.True);
            var fixupData = new List<byte>();
            AddU8(fixupData, 0xC0);
            var fixupPacket = MakePacket("test", fixupData.ToArray());
            V340ItemHandler.HandleInventoryFixupComplete(fixupPacket);
            Assert.That(fixupPacket.Position, Is.EqualTo(fixupData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ItemHandler), "HandleAddItemPassive",
                Opcode.SMSG_ADD_ITEM_PASSIVE), Is.True);
            var passiveData = new byte[] { 1, 2, 3, 4, 5 };
            var passivePacket = MakePacket("test", passiveData);
            V340ItemHandler.HandleAddItemPassive(passivePacket);
            Assert.That(passivePacket.Position, Is.EqualTo(passiveData.Length));

            Assert.That(HasRegisteredParser(typeof(V340SpellHandler), "HandleDisenchantCredit",
                Opcode.SMSG_DISENCHANT_CREDIT), Is.True);
            var disenchantData = new List<byte>();
            AddZeroGuid(disenchantData);
            var itemData = new List<byte>();
            AddU32(itemData, 123);
            AddU32(itemData, 456);
            AddU32(itemData, 789);
            AddU8(itemData, 0x80);
            AddU8(itemData, 0x04);
            if (has344)
            {
                AddU8(itemData, 5);
                AddU32(itemData, 42);
            }
            else
            {
                AddU32(itemData, 42);
                AddU8(itemData, 5);
            }
            AddU8(itemData, 7);
            AddU32(itemData, 1);
            AddU32(itemData, 99);
            disenchantData.AddRange(itemData);
            var disenchantPacket = MakePacket("test", disenchantData.ToArray());
            V340SpellHandler.HandleDisenchantCredit(disenchantPacket);
            Assert.That(disenchantPacket.Position, Is.EqualTo(disenchantData.Count));

            var itemPacket = MakePacket("test", itemData.ToArray());
            var itemInstance = WowPacketParserModule.Substructures.ItemHandler.ReadItemInstance(itemPacket);
            Assert.That(itemInstance.ItemID, Is.EqualTo(123));
            Assert.That(itemInstance.RandomPropertiesSeed, Is.EqualTo(456u));
            Assert.That(itemInstance.RandomPropertiesID, Is.EqualTo(789u));
            Assert.That(itemInstance.ItemModifier[(ItemModifier)5], Is.EqualTo(42));
            Assert.That(itemInstance.Context, Is.EqualTo(7));
            Assert.That(itemInstance.BonusListIDs, Is.EqualTo(new uint[] { 99 }));
            Assert.That(itemPacket.Position, Is.EqualTo(itemData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GameObjectHandler), "HandleGameObjectBase",
                Opcode.SMSG_GAME_OBJECT_BASE), Is.True);
            var goBaseData = new List<byte>();
            AddZeroGuid(goBaseData);
            AddU8(goBaseData, 0x80);
            AddU8(goBaseData, 0x80);
            AddU8(goBaseData, 0x80);
            AddU32(goBaseData, 1);
            var goBasePacket = MakePacket("test", goBaseData.ToArray());
            V340GameObjectHandler.HandleGameObjectBase(goBasePacket);
            Assert.That(goBasePacket.Position, Is.EqualTo(goBaseData.Count));

            var goBaseInnerFalse = new List<byte>();
            AddZeroGuid(goBaseInnerFalse);
            AddU8(goBaseInnerFalse, 0x80);
            AddU8(goBaseInnerFalse, 0x00);
            var goBaseInnerPacket = MakePacket("test", goBaseInnerFalse.ToArray());
            V340GameObjectHandler.HandleGameObjectBase(goBaseInnerPacket);
            Assert.That(goBaseInnerPacket.Position, Is.EqualTo(goBaseInnerFalse.Count));

            var goBaseOuterFalse = new List<byte>();
            AddZeroGuid(goBaseOuterFalse);
            AddU8(goBaseOuterFalse, 0x00);
            var goBaseOuterPacket = MakePacket("test", goBaseOuterFalse.ToArray());
            V340GameObjectHandler.HandleGameObjectBase(goBaseOuterPacket);
            Assert.That(goBaseOuterPacket.Position, Is.EqualTo(goBaseOuterFalse.Count));

            Assert.That(HasRegisteredParser(typeof(V340GameObjectHandler), "HandleForceObjectRelink",
                Opcode.SMSG_FORCE_OBJECT_RELINK), Is.True);
            var relinkData = new List<byte>();
            AddZeroGuid(relinkData);
            var relinkPacket = MakePacket("test", relinkData.ToArray());
            V340GameObjectHandler.HandleForceObjectRelink(relinkPacket);
            Assert.That(relinkPacket.Position, Is.EqualTo(relinkData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GameObjectHandler), "HandleGameObjectResetState",
                Opcode.SMSG_GAME_OBJECT_RESET_STATE), Is.True);
            var resetData = new List<byte>();
            AddZeroGuid(resetData);
            var resetPacket = MakePacket("test", resetData.ToArray());
            V340GameObjectHandler.HandleGameObjectResetState(resetPacket);
            Assert.That(resetPacket.Position, Is.EqualTo(resetData.Count));

            foreach (var (opcode, methodName) in new[]
            {
                (Opcode.SMSG_GAME_TIME_SET, "HandleGameTimeSet"),
                (Opcode.SMSG_GAME_TIME_UPDATE, "HandleGameTimeUpdate")
            })
            {
                Assert.That(HasRegisteredParser(typeof(V340MovementHandler), methodName, opcode), Is.True);
                var gameTimeData = new byte[] { 1, 2, 3, 4 };
                var gameTimePacket = MakePacket("test", gameTimeData);
                if (methodName == "HandleGameTimeSet")
                    V340MovementHandler.HandleGameTimeSet(gameTimePacket);
                else
                    V340MovementHandler.HandleGameTimeUpdate(gameTimePacket);
                Assert.That(gameTimePacket.Position, Is.EqualTo(gameTimeData.Length));
            }

            Assert.That(HasRegisteredParser(typeof(V340QuestHandler), "HandleQuestItemUsabilityResponse",
                Opcode.SMSG_QUEST_ITEM_USABILITY_RESPONSE), Is.True);
            var usabilityData = new List<byte>();
            AddZeroGuid(usabilityData);
            AddU32(usabilityData, 1);
            AddU32(usabilityData, 1);
            AddZeroGuid(usabilityData);
            AddU8(usabilityData, 0x80);
            var usabilityPacket = MakePacket("test", usabilityData.ToArray());
            V340QuestHandler.HandleQuestItemUsabilityResponse(usabilityPacket);
            Assert.That(usabilityPacket.Position, Is.EqualTo(usabilityData.Count));

            Assert.That(HasRegisteredParser(typeof(V340QuestHandler), "HandleFailedQuestTurnIn",
                Opcode.SMSG_FAILED_QUEST_TURN_IN), Is.True);
            var failedTurnInData = new List<byte>();
            AppendBits(failedTurnInData, (1u, 9));
            AddU8(failedTurnInData, 0x41);
            var failedTurnInPacket = MakePacket("test", failedTurnInData.ToArray());
            V340QuestHandler.HandleFailedQuestTurnIn(failedTurnInPacket);
            Assert.That(failedTurnInPacket.Position, Is.EqualTo(failedTurnInData.Count));

            Assert.That(HasRegisteredParser(typeof(V340QuestHandler), "HandleIsQuestCompleteResponse",
                Opcode.SMSG_IS_QUEST_COMPLETE_RESPONSE), Is.True);
            var questCompleteData = new List<byte>();
            AddU32(questCompleteData, 1);
            AddU8(questCompleteData, 0x80);
            var questCompletePacket = MakePacket("test", questCompleteData.ToArray());
            V340QuestHandler.HandleIsQuestCompleteResponse(questCompletePacket);
            Assert.That(questCompletePacket.Position, Is.EqualTo(questCompleteData.Count));

            Assert.That(HasRegisteredParser(typeof(V340CombatHandler), "HandleCheatIgnoreDiminishingReturns",
                Opcode.SMSG_CHEAT_IGNORE_DIMISHING_RETURNS), Is.True);
            var diminishingData = new List<byte>();
            AddU8(diminishingData, 0x80);
            var diminishingPacket = MakePacket("test", diminishingData.ToArray());
            V340CombatHandler.HandleCheatIgnoreDiminishingReturns(diminishingPacket);
            Assert.That(diminishingPacket.Position, Is.EqualTo(diminishingData.Count));

            Assert.That(HasRegisteredParser(typeof(V340SpellHandler), "HandleCooldownCheat",
                Opcode.SMSG_COOLDOWN_CHEAT), Is.True);
            var cooldownData = new List<byte>();
            AddU8(cooldownData, 0x80);
            var cooldownPacket = MakePacket("test", cooldownData.ToArray());
            V340SpellHandler.HandleCooldownCheat(cooldownPacket);
            Assert.That(cooldownPacket.Position, Is.EqualTo(cooldownData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredSystemNotificationHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var rawCases = new (Type Type, string Method, Opcode Opcode, Action<Packet> Invoke)[]
            {
                (typeof(V340AuthenticationHandler), "HandleAuthFailed", Opcode.SMSG_AUTH_FAILED, V340AuthenticationHandler.HandleAuthFailed),
                (typeof(V340GroupHandler), "HandleGroupActionThrottled", Opcode.SMSG_GROUP_ACTION_THROTTLED, V340GroupHandler.HandleGroupActionThrottled),
                (typeof(V340BattlegroundHandler), "HandleBattlegroundInfoThrottled", Opcode.SMSG_BATTLEGROUND_INFO_THROTTLED, V340BattlegroundHandler.HandleBattlegroundInfoThrottled),
                (typeof(V340MiscellaneousHandler), "HandleConfirmBarbersChoice", Opcode.SMSG_CONFIRM_BARBERS_CHOICE, V340MiscellaneousHandler.HandleConfirmBarbersChoice),
                (typeof(V340CombatHandler), "HandleFeignDeathResisted", Opcode.SMSG_FEIGN_DEATH_RESISTED, V340CombatHandler.HandleFeignDeathResisted),
                (typeof(V340CombatHandler), "HandleForcedDeathUpdate", Opcode.SMSG_FORCED_DEATH_UPDATE, V340CombatHandler.HandleForcedDeathUpdate),
                (typeof(V340MovementHandler), "HandleGameSpeedSet", Opcode.SMSG_GAME_SPEED_SET, V340MovementHandler.HandleGameSpeedSet),
                (typeof(V340MiscellaneousHandler), "HandleKickReason", Opcode.SMSG_KICK_REASON, V340MiscellaneousHandler.HandleKickReason),
                (typeof(V340WorldStateHandler), "HandleServerTime", Opcode.SMSG_SERVER_TIME, V340WorldStateHandler.HandleServerTime),
                (typeof(V340MiscellaneousHandler), "HandleTimeAdjustment", Opcode.SMSG_TIME_ADJUSTMENT, V340MiscellaneousHandler.HandleTimeAdjustment),
                (typeof(V340MiscellaneousHandler), "HandleUnloadChildMap", Opcode.SMSG_UNLOAD_CHILD_MAP, V340MiscellaneousHandler.HandleUnloadChildMap),
                (typeof(V340MiscellaneousHandler), "HandleUpdatePrimarySpec", Opcode.SMSG_UPDATE_PRIMARY_SPEC, V340MiscellaneousHandler.HandleUpdatePrimarySpec),
                (typeof(V340MiscellaneousHandler), "HandleWarden3Disabled", Opcode.SMSG_WARDEN3_DISABLED, V340MiscellaneousHandler.HandleWarden3Disabled),
                (typeof(V340MiscellaneousHandler), "HandleWillBeKickedForAddedSubscriptionTime", Opcode.SMSG_WILL_BE_KICKED_FOR_ADDED_SUBSCRIPTION_TIME, V340MiscellaneousHandler.HandleWillBeKickedForAddedSubscriptionTime),
                (typeof(V340MiscellaneousHandler), "HandleSetLootMethodFailed", Opcode.SMSG_SET_LOOT_METHOD_FAILED, V340MiscellaneousHandler.HandleSetLootMethodFailed),
                (typeof(V340MiscellaneousHandler), "HandleFailedPlayerCondition", Opcode.SMSG_FAILED_PLAYER_CONDITION, V340MiscellaneousHandler.HandleFailedPlayerCondition),
                (typeof(V340MiscellaneousHandler), "HandleResetCompressionContext", Opcode.SMSG_RESET_COMPRESSION_CONTEXT, V340MiscellaneousHandler.HandleResetCompressionContext),
                (typeof(V340MiscellaneousHandler), "HandleDropNewConnection", Opcode.SMSG_DROP_NEW_CONNECTION, V340MiscellaneousHandler.HandleDropNewConnection)
            };

            foreach (var (type, method, opcode, invoke) in rawCases)
            {
                Assert.That(HasRegisteredParser(type, method, opcode), Is.True);
                var data = new byte[] { 1, 2, 3, 4 };
                var packet = MakePacket("test", data);
                invoke(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Length));
            }

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleArenaCrowdControlSpellResult",
                Opcode.SMSG_ARENA_CROWD_CONTROL_SPELL_RESULT), Is.True);
            var crowdData = new List<byte>();
            AddZeroGuid(crowdData);
            AddU32(crowdData, 1);
            AddU32(crowdData, 2);
            var crowdPacket = MakePacket("test", crowdData.ToArray());
            V340BattlegroundHandler.HandleArenaCrowdControlSpellResult(crowdPacket);
            Assert.That(crowdPacket.Position, Is.EqualTo(crowdData.Count));

            Assert.That(HasRegisteredParser(typeof(V340SpellHandler), "HandleRuneRegenDebug",
                Opcode.SMSG_RUNE_REGEN_DEBUG), Is.True);
            var runeData = new List<byte>();
            AddU32(runeData, 1);
            AddU32(runeData, 2);
            AddU32(runeData, 3);
            AddU32(runeData, 1);
            AddU32(runeData, 1);
            AddU32(runeData, 4);
            AddU32(runeData, 5);
            var runePacket = MakePacket("test", runeData.ToArray());
            V340SpellHandler.HandleRuneRegenDebug(runePacket);
            Assert.That(runePacket.Position, Is.EqualTo(runeData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleGmRequestPlayerInfo",
                Opcode.SMSG_GM_REQUEST_PLAYER_INFO), Is.True);
            var gmData = new List<byte>();
            AddU8(gmData, 0x82);
            AddU8(gmData, 0x41);
            var gmPacket = MakePacket("test", gmData.ToArray());
            V340MiscellaneousHandler.HandleGmRequestPlayerInfo(gmPacket);
            Assert.That(gmPacket.Position, Is.EqualTo(gmData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredStructuredNotificationHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has345 = (int)build >= (int)ClientVersionBuild.V3_4_5_61815;

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleAddBattlenetFriendResponse",
                Opcode.SMSG_ADD_BATTLENET_FRIEND_RESPONSE), Is.True);
            var bnetData = new List<byte>();
            AddU64(bnetData, 1);
            AddU8(bnetData, 0xA8);
            AddU32(bnetData, 2);
            var bnetPacket = MakePacket("test", bnetData.ToArray());
            V340MiscellaneousHandler.HandleAddBattlenetFriendResponse(bnetPacket);
            Assert.That(bnetPacket.Position, Is.EqualTo(bnetData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleBattlegroundPoints",
                Opcode.SMSG_BATTLEGROUND_POINTS), Is.True);
            var pointsData = new List<byte>();
            AddU16(pointsData, 7);
            AddU8(pointsData, 0x80);
            var pointsPacket = MakePacket("test", pointsData.ToArray());
            V340BattlegroundHandler.HandleBattlegroundPoints(pointsPacket);
            Assert.That(pointsPacket.Position, Is.EqualTo(pointsData.Count));

            Assert.That(HasRegisteredParser(typeof(V340TokenHandler), "HandleCanRedeemTokenForBalanceResponseLegacy",
                Opcode.SMSG_CAN_REDEEM_TOKEN_FOR_BALANCE_RESPONSE), Is.EqualTo(!has345));
            Assert.That(HasRegisteredParser(typeof(V340TokenHandler), "HandleCanRedeemTokenForBalanceResponse",
                Opcode.SMSG_CAN_REDEEM_TOKEN_FOR_BALANCE_RESPONSE), Is.EqualTo(has345));
            var redeemData = new List<byte>();
            if (has345)
            {
                AddU64(redeemData, 1);
                AddU32(redeemData, 2);
                AddU64(redeemData, 3);
                AddU32(redeemData, 4);
            }
            else
            {
                AddU32(redeemData, 2);
                AddU64(redeemData, 1);
                AddU64(redeemData, 3);
                AddU32(redeemData, 4);
            }
            AddU8(redeemData, 0x80);
            var redeemPacket = MakePacket("test", redeemData.ToArray());
            if (has345)
                V340TokenHandler.HandleCanRedeemTokenForBalanceResponse(redeemPacket);
            else
                V340TokenHandler.HandleCanRedeemTokenForBalanceResponseLegacy(redeemPacket);
            Assert.That(redeemPacket.Position, Is.EqualTo(redeemData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GroupHandler), "HandleChangePlayerDifficultyResult",
                Opcode.SMSG_CHANGE_PLAYER_DIFFICULTY_RESULT), Is.True);
            foreach (var (header, payload) in new (byte, byte[])[]
            {
                (0x08, BitConverter.GetBytes(1UL)),
                (0x58, BitConverter.GetBytes(1UL)),
                (0xB0, BitConverter.GetBytes(1u).Concat(BitConverter.GetBytes(2u)).ToArray()),
                (0x70, BitConverter.GetBytes(1u)),
                (0x80, new byte[2])
            })
            {
                var data = new List<byte> { header };
                data.AddRange(payload);
                var packet = MakePacket("test", data.ToArray());
                V340GroupHandler.HandleChangePlayerDifficultyResult(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Count));
            }

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleCheckWargameEntry",
                Opcode.SMSG_CHECK_WARGAME_ENTRY), Is.True);
            var wargameData = new List<byte>();
            AddZeroGuid(wargameData);
            AddU64(wargameData, 1);
            AddU64(wargameData, 2);
            AddU8(wargameData, 0x80);
            var wargamePacket = MakePacket("test", wargameData.ToArray());
            V340BattlegroundHandler.HandleCheckWargameEntry(wargamePacket);
            Assert.That(wargamePacket.Position, Is.EqualTo(wargameData.Count));

            Assert.That(HasRegisteredParser(typeof(V340TokenHandler), "HandleCommerceTokenGetCountResponse",
                Opcode.SMSG_COMMERCE_TOKEN_GET_COUNT_RESPONSE), Is.True);
            var tokenData = new List<byte>();
            AddU32(tokenData, 1);
            AddU32(tokenData, 2);
            AddU32(tokenData, 1);
            AddU32(tokenData, 1);
            AddU64(tokenData, 3);
            AddU64(tokenData, 4);
            var tokenPacket = MakePacket("test", tokenData.ToArray());
            V340TokenHandler.HandleCommerceTokenGetCountResponse(tokenPacket);
            Assert.That(tokenPacket.Position, Is.EqualTo(tokenData.Count));

            Assert.That(HasRegisteredParser(typeof(V340QuestHandler), "HandleCovenantCallingsAvailability",
                Opcode.SMSG_COVENANT_CALLINGS_AVAILABILITY_RESPONSE), Is.True);
            var callingData = new List<byte>();
            AddU8(callingData, 0x80);
            AddU32(callingData, 1);
            AddU32(callingData, 2);
            var callingPacket = MakePacket("test", callingData.ToArray());
            V340QuestHandler.HandleCovenantCallingsAvailability(callingPacket);
            Assert.That(callingPacket.Position, Is.EqualTo(callingData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GameObjectHandler), "HandleGameObjectUiLink",
                Opcode.SMSG_GAME_OBJECT_UI_LINK), Is.True);
            var uiLinkData = new List<byte>();
            AddZeroGuid(uiLinkData);
            AddU32(uiLinkData, 5);
            var uiLinkPacket = MakePacket("test", uiLinkData.ToArray());
            V340GameObjectHandler.HandleGameObjectUiLink(uiLinkPacket);
            Assert.That(uiLinkPacket.Position, Is.EqualTo(uiLinkData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleMapObjEvents",
                Opcode.SMSG_MAP_OBJ_EVENTS), Is.True);
            var mapObjData = new List<byte>();
            AddU32(mapObjData, 1);
            AddU32(mapObjData, 3);
            mapObjData.AddRange(new byte[] { 1, 2, 3 });
            var mapObjPacket = MakePacket("test", mapObjData.ToArray());
            V340MiscellaneousHandler.HandleMapObjEvents(mapObjPacket);
            Assert.That(mapObjPacket.Position, Is.EqualTo(mapObjData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleMessageBox",
                Opcode.SMSG_MESSAGE_BOX), Is.True);
            var messageData = new List<byte>();
            AddU32(messageData, 3);
            messageData.AddRange(new byte[] { 1, 2, 3 });
            var messagePacket = MakePacket("test", messageData.ToArray());
            V340MiscellaneousHandler.HandleMessageBox(messagePacket);
            Assert.That(messagePacket.Position, Is.EqualTo(messageData.Count));

            Assert.That(HasRegisteredParser(typeof(V340CharacterHandler), "HandlePlayerChoiceClear",
                Opcode.SMSG_PLAYER_CHOICE_CLEAR), Is.True);
            var choiceData = new List<byte>();
            AddU32(choiceData, 1);
            AddU8(choiceData, 0x80);
            var choicePacket = MakePacket("test", choiceData.ToArray());
            V340CharacterHandler.HandlePlayerChoiceClear(choicePacket);
            Assert.That(choicePacket.Position, Is.EqualTo(choiceData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ScenarioHandler), "HandleScenarioShowCriteria",
                Opcode.SMSG_SCENARIO_SHOW_CRITERIA), Is.True);
            var showCriteriaData = new List<byte>();
            AddU8(showCriteriaData, 0x80);
            var showCriteriaPacket = MakePacket("test", showCriteriaData.ToArray());
            V340ScenarioHandler.HandleScenarioShowCriteria(showCriteriaPacket);
            Assert.That(showCriteriaPacket.Position, Is.EqualTo(showCriteriaData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ScenarioHandler), "HandleScenarioUiUpdate",
                Opcode.SMSG_SCENARIO_UI_UPDATE), Is.True);
            var scenarioData = new List<byte>();
            AddU32(scenarioData, 1);
            AddU32(scenarioData, 1);
            AddU32(scenarioData, 2);
            AddU8(scenarioData, 0x80);
            var scenarioPacket = MakePacket("test", scenarioData.ToArray());
            V340ScenarioHandler.HandleScenarioUiUpdate(scenarioPacket);
            Assert.That(scenarioPacket.Position, Is.EqualTo(scenarioData.Count));

            Assert.That(HasRegisteredParser(typeof(V340AchievementHandler), "HandleServerFirstAchievements",
                Opcode.SMSG_SERVER_FIRST_ACHIEVEMENTS), Is.True);
            var firstData = new List<byte>();
            AddU32(firstData, 1);
            AddZeroGuid(firstData);
            AddU32(firstData, 2);
            AddU8(firstData, 0xC0);
            var firstPacket = MakePacket("test", firstData.ToArray());
            V340AchievementHandler.HandleServerFirstAchievements(firstPacket);
            Assert.That(firstPacket.Position, Is.EqualTo(firstData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleWargameRequestSuccessfullySentToOpponent",
                Opcode.SMSG_WARGAME_REQUEST_SUCCESSFULLY_SENT_TO_OPPONENT), Is.True);
            var wargameSentData = new List<byte>();
            AddZeroGuid(wargameSentData);
            var wargameSentPacket = MakePacket("test", wargameSentData.ToArray());
            V340BattlegroundHandler.HandleWargameRequestSuccessfullySentToOpponent(wargameSentPacket);
            Assert.That(wargameSentPacket.Position, Is.EqualTo(wargameSentData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredGuildSceneUpgradeTokenHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has343 = (int)build >= (int)ClientVersionBuild.V3_4_3_51666;
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleAddonListRequest",
                Opcode.SMSG_ADDON_LIST_REQUEST), Is.True);
            var addonData = new List<byte>();
            AddZeroGuid(addonData);
            AddU32(addonData, 1);
            AddU16(addonData, 2);
            AddU8(addonData, 3);
            var addonPacket = MakePacket("test", addonData.ToArray());
            V340MiscellaneousHandler.HandleAddonListRequest(addonPacket);
            Assert.That(addonPacket.Position, Is.EqualTo(addonData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlePayHandler), "HandleCharacterUpgradeAbortedStarted",
                Opcode.SMSG_CHARACTER_UPGRADE_ABORTED), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340BattlePayHandler), "HandleCharacterUpgradeAbortedStarted",
                Opcode.SMSG_CHARACTER_UPGRADE_STARTED), Is.True);
            foreach (var opcode in new[] { Opcode.SMSG_CHARACTER_UPGRADE_ABORTED, Opcode.SMSG_CHARACTER_UPGRADE_STARTED })
            {
                var data = new List<byte>();
                AddZeroGuid(data);
                var packet = MakePacket("test", data.ToArray());
                V340BattlePayHandler.HandleCharacterUpgradeAbortedStarted(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Count));
            }

            Assert.That(HasRegisteredParser(typeof(V340BattlePayHandler), "HandleCharacterUpgradeCompleteLegacy",
                Opcode.SMSG_CHARACTER_UPGRADE_COMPLETE), Is.EqualTo(!has343));
            Assert.That(HasRegisteredParser(typeof(V340BattlePayHandler), "HandleCharacterUpgradeComplete343",
                Opcode.SMSG_CHARACTER_UPGRADE_COMPLETE), Is.EqualTo(has343 && !has344));
            Assert.That(HasRegisteredParser(typeof(V340BattlePayHandler), "HandleCharacterUpgradeComplete",
                Opcode.SMSG_CHARACTER_UPGRADE_COMPLETE), Is.EqualTo(has344));
            var upgradeData = new List<byte>();
            AddZeroGuid(upgradeData);
            if (!has344)
            {
                AddU32(upgradeData, 1);
                AddU32(upgradeData, 5);
                if (has343)
                    AddU8(upgradeData, 0x80);
            }
            var upgradePacket = MakePacket("test", upgradeData.ToArray());
            if (has344)
                V340BattlePayHandler.HandleCharacterUpgradeComplete(upgradePacket);
            else if (has343)
                V340BattlePayHandler.HandleCharacterUpgradeComplete343(upgradePacket);
            else
                V340BattlePayHandler.HandleCharacterUpgradeCompleteLegacy(upgradePacket);
            Assert.That(upgradePacket.Position, Is.EqualTo(upgradeData.Count));

            Assert.That(HasRegisteredParser(typeof(V340TokenHandler), "HandleConsumableTokenRedeemConfirmRequired",
                Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_CONFIRM_REQUIRED), Is.True);
            var confirmData = new List<byte>();
            AddU32(confirmData, 1);
            AddU32(confirmData, 2);
            AddU32(confirmData, 3);
            AddU64(confirmData, 4);
            AddU64(confirmData, 5);
            AddU32(confirmData, 6);
            AddU8(confirmData, 0xC0);
            var confirmPacket = MakePacket("test", confirmData.ToArray());
            V340TokenHandler.HandleConsumableTokenRedeemConfirmRequired(confirmPacket);
            Assert.That(confirmPacket.Position, Is.EqualTo(confirmData.Count));

            Assert.That(HasRegisteredParser(typeof(V340TokenHandler), "HandleConsumableTokenRedeemResponseLegacy",
                Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_RESPONSE), Is.EqualTo(!has344));
            Assert.That(HasRegisteredParser(typeof(V340TokenHandler), "HandleConsumableTokenRedeemResponse",
                Opcode.SMSG_CONSUMABLE_TOKEN_REDEEM_RESPONSE), Is.EqualTo(has344));
            var redeemData = new List<byte>();
            if (has344)
            {
                AddU32(redeemData, 1);
                AddU32(redeemData, 2);
                AddU32(redeemData, 3);
            }
            else
            {
                redeemData.AddRange(new byte[] { 1, 2, 3 });
            }
            var redeemPacket = MakePacket("test", redeemData.ToArray());
            if (has344)
                V340TokenHandler.HandleConsumableTokenRedeemResponse(redeemPacket);
            else
                V340TokenHandler.HandleConsumableTokenRedeemResponseLegacy(redeemPacket);
            Assert.That(redeemPacket.Position, Is.EqualTo(redeemData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleGuildChangeNameResponse",
                Opcode.SMSG_GUILD_CHANGE_NAME_RESULT), Is.True);
            var guildNameData = new List<byte>();
            AddU8(guildNameData, 0x80);
            var guildNamePacket = MakePacket("test", guildNameData.ToArray());
            V340GuildHandler.HandleGuildChangeNameResponse(guildNamePacket);
            Assert.That(guildNamePacket.Position, Is.EqualTo(guildNameData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleGuildKnownRecipes",
                Opcode.SMSG_GUILD_KNOWN_RECIPES), Is.True);
            var recipeData = new List<byte>();
            AddU32(recipeData, 1);
            AddU32(recipeData, 2);
            recipeData.AddRange(new byte[300]);
            var recipePacket = MakePacket("test", recipeData.ToArray());
            V340GuildHandler.HandleGuildKnownRecipes(recipePacket);
            Assert.That(recipePacket.Position, Is.EqualTo(recipeData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleGuildMoveStarting",
                Opcode.SMSG_GUILD_MOVE_STARTING), Is.True);
            var guildMoveData = new List<byte>();
            AddZeroGuid(guildMoveData);
            var guildMovePacket = MakePacket("test", guildMoveData.ToArray());
            V340GuildHandler.HandleGuildMoveStarting(guildMovePacket);
            Assert.That(guildMovePacket.Position, Is.EqualTo(guildMoveData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleGuildMoved",
                Opcode.SMSG_GUILD_MOVED), Is.True);
            var movedData = new List<byte>();
            AddZeroGuid(movedData);
            AddU8(movedData, 1);
            AddU8(movedData, 0x41);
            var movedPacket = MakePacket("test", movedData.ToArray());
            V340GuildHandler.HandleGuildMoved(movedPacket);
            Assert.That(movedPacket.Position, Is.EqualTo(movedData.Count));

            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleGuildReset",
                Opcode.SMSG_GUILD_RESET), Is.True);
            var guildResetData = new List<byte>();
            AddZeroGuid(guildResetData);
            var guildResetPacket = MakePacket("test", guildResetData.ToArray());
            V340GuildHandler.HandleGuildReset(guildResetPacket);
            Assert.That(guildResetPacket.Position, Is.EqualTo(guildResetData.Count));

            Assert.That(HasRegisteredParser(typeof(V340SceneHandler), "HandleSceneObjectEvent",
                Opcode.SMSG_SCENE_OBJECT_EVENT), Is.True);
            var sceneData = new List<byte>();
            AddZeroGuid(sceneData);
            AddU8(sceneData, 1);
            AddU8(sceneData, 0x41);
            var scenePacket = MakePacket("test", sceneData.ToArray());
            V340SceneHandler.HandleSceneObjectEvent(scenePacket);
            Assert.That(scenePacket.Position, Is.EqualTo(sceneData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleForceAnim",
                Opcode.SMSG_FORCE_ANIM), Is.True);
            var animData = new List<byte>();
            AddZeroGuid(animData);
            AppendBits(animData, (1u, 9));
            AddU8(animData, 0x41);
            var animPacket = MakePacket("test", animData.ToArray());
            V340MiscellaneousHandler.HandleForceAnim(animPacket);
            Assert.That(animPacket.Position, Is.EqualTo(animData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleMapObjectivesInit",
                Opcode.SMSG_MAP_OBJECTIVES_INIT), Is.True);
            var objectivesData = new List<byte>();
            AddU32(objectivesData, 2);
            AddZeroGuid(objectivesData);
            AddU32(objectivesData, 0);
            AddU32(objectivesData, 0);
            AddU8(objectivesData, 1);
            AddZeroGuid(objectivesData);
            AddU32(objectivesData, 0);
            AddU32(objectivesData, 0);
            AddU8(objectivesData, 2);
            AddU64(objectivesData, 3);
            AddU32(objectivesData, 4);
            var objectivesPacket = MakePacket("test", objectivesData.ToArray());
            V340BattlegroundHandler.HandleMapObjectivesInit(objectivesPacket);
            Assert.That(objectivesPacket.Position, Is.EqualTo(objectivesData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandlePlayerBattlefieldAutoQueue",
                Opcode.SMSG_PLAYER_BATTLEFIELD_AUTO_QUEUE), Is.True);
            var autoQueueData = new List<byte>();
            AddU32(autoQueueData, 1);
            AddU8(autoQueueData, 0x80);
            var autoQueuePacket = MakePacket("test", autoQueueData.ToArray());
            V340BattlegroundHandler.HandlePlayerBattlefieldAutoQueue(autoQueuePacket);
            Assert.That(autoQueuePacket.Position, Is.EqualTo(autoQueueData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredLfgEncounterAreaTriggerTradeSkillHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340AccountDataHandler), "HandleAccountNotificationsResponse",
                Opcode.SMSG_ACCOUNT_NOTIFICATIONS_RESPONSE), Is.True);
            var notificationsData = new List<byte>();
            AddU32(notificationsData, 1);
            AddU64(notificationsData, 2);
            AddU64(notificationsData, 3);
            var notificationsPacket = MakePacket("test", notificationsData.ToArray());
            V340AccountDataHandler.HandleAccountNotificationsResponse(notificationsPacket);
            Assert.That(notificationsPacket.Position, Is.EqualTo(notificationsData.Count));

            Assert.That(HasRegisteredParser(typeof(V340HotfixHandler), "HandleAvailableHotfixes",
                Opcode.SMSG_AVAILABLE_HOTFIXES), Is.True);
            var hotfixData = new List<byte>();
            AddU32(hotfixData, 1);
            AddU32(hotfixData, 1);
            AddU32(hotfixData, 2);
            AddU32(hotfixData, 3);
            var hotfixPacket = MakePacket("test", hotfixData.ToArray());
            V340HotfixHandler.HandleAvailableHotfixes(hotfixPacket);
            Assert.That(hotfixPacket.Position, Is.EqualTo(hotfixData.Count));

            Assert.That(HasRegisteredParser(typeof(V340SessionHandler), "HandleBattlenetChallengeAbort",
                Opcode.SMSG_BATTLENET_CHALLENGE_ABORT), Is.True);
            var battlenetData = new List<byte>();
            AddU32(battlenetData, 1);
            AddU8(battlenetData, 0x80);
            var battlenetPacket = MakePacket("test", battlenetData.ToArray());
            V340SessionHandler.HandleBattlenetChallengeAbort(battlenetPacket);
            Assert.That(battlenetPacket.Position, Is.EqualTo(battlenetData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleDuelArranged",
                Opcode.SMSG_DUEL_ARRANGED), Is.True);
            var duelData = new List<byte>();
            AddZeroGuid(duelData);
            AddZeroGuid(duelData);
            var duelPacket = MakePacket("test", duelData.ToArray());
            V340MiscellaneousHandler.HandleDuelArranged(duelPacket);
            Assert.That(duelPacket.Position, Is.EqualTo(duelData.Count));

            Assert.That(HasRegisteredParser(typeof(V340InstanceHandler), "HandleEncounterEnd",
                Opcode.SMSG_ENCOUNTER_END), Is.True);
            var encounterData = new List<byte>();
            AddU32(encounterData, 1);
            AddU32(encounterData, 2);
            AddU32(encounterData, 3);
            AddU32(encounterData, 4);
            AddU8(encounterData, 0x80);
            var encounterPacket = MakePacket("test", encounterData.ToArray());
            V340InstanceHandler.HandleEncounterEnd(encounterPacket);
            Assert.That(encounterPacket.Position, Is.EqualTo(encounterData.Count));

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgReadyCheckResult",
                Opcode.SMSG_LFG_READY_CHECK_RESULT), Is.True);
            var readyCheckData = new List<byte>();
            AddZeroGuid(readyCheckData);
            AddU8(readyCheckData, 0x80);
            var readyCheckPacket = MakePacket("test", readyCheckData.ToArray());
            V340LfgHandler.HandleLfgReadyCheckResult(readyCheckPacket);
            Assert.That(readyCheckPacket.Position, Is.EqualTo(readyCheckData.Count));

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgExpandSearchPrompt",
                Opcode.SMSG_LFG_EXPAND_SEARCH_PROMPT), Is.True);
            var promptData = new List<byte>();
            AddZeroGuid(promptData);
            AddU32(promptData, 1);
            AddU32(promptData, 2);
            AddU64(promptData, 3);
            AddU8(promptData, 0x80);
            var promptPacket = MakePacket("test", promptData.ToArray());
            V340LfgHandler.HandleLfgExpandSearchPrompt(promptPacket);
            Assert.That(promptPacket.Position, Is.EqualTo(promptData.Count));

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgInstanceShutdownCountdown",
                Opcode.SMSG_LFG_INSTANCE_SHUTDOWN_COUNTDOWN), Is.True);
            var shutdownData = new List<byte>();
            AddZeroGuid(shutdownData);
            AddU32(shutdownData, 1);
            AddU32(shutdownData, 2);
            AddU64(shutdownData, 3);
            AddU8(shutdownData, 0x80);
            AddU32(shutdownData, 4);
            var shutdownPacket = MakePacket("test", shutdownData.ToArray());
            V340LfgHandler.HandleLfgInstanceShutdownCountdown(shutdownPacket);
            Assert.That(shutdownPacket.Position, Is.EqualTo(shutdownData.Count));

            Assert.That(HasRegisteredParser(typeof(V340IslandHandler), "HandleIslandAzeriteGain",
                Opcode.SMSG_ISLAND_AZERITE_GAIN), Is.True);
            var islandData = new List<byte>();
            AddU32(islandData, 1);
            AddZeroGuid(islandData);
            AddZeroGuid(islandData);
            AddU32(islandData, 2);
            var islandPacket = MakePacket("test", islandData.ToArray());
            V340IslandHandler.HandleIslandAzeriteGain(islandPacket);
            Assert.That(islandPacket.Position, Is.EqualTo(islandData.Count));

            Assert.That(HasRegisteredParser(typeof(V340SceneHandler), "HandleSceneObjectPetBattleFinished",
                Opcode.SMSG_SCENE_OBJECT_PET_BATTLE_FINISHED), Is.True);
            var petFinishedData = new List<byte>();
            AddZeroGuid(petFinishedData);
            var petFinishedPacket = MakePacket("test", petFinishedData.ToArray());
            V340SceneHandler.HandleSceneObjectPetBattleFinished(petFinishedPacket);
            Assert.That(petFinishedPacket.Position, Is.EqualTo(petFinishedData.Count));

            Assert.That(HasRegisteredParser(typeof(V340SceneHandler), "HandleSceneObjectPetBattleFinalRound",
                Opcode.SMSG_SCENE_OBJECT_PET_BATTLE_FINAL_ROUND), Is.True);
            var finalRoundData = new List<byte>();
            AddZeroGuid(finalRoundData);
            AddU8(finalRoundData, 0xF0);
            AddU32(finalRoundData, 1);
            AddU32(finalRoundData, 2);
            AddU32(finalRoundData, 1);
            AddZeroGuid(finalRoundData);
            AddU16(finalRoundData, 3);
            AddU16(finalRoundData, 4);
            AddU32(finalRoundData, 5);
            AddU32(finalRoundData, 6);
            AddU16(finalRoundData, 7);
            AddU8(finalRoundData, 8);
            AddU8(finalRoundData, 0xF0);
            var finalRoundPacket = MakePacket("test", finalRoundData.ToArray());
            V340SceneHandler.HandleSceneObjectPetBattleFinalRound(finalRoundPacket);
            Assert.That(finalRoundPacket.Position, Is.EqualTo(finalRoundData.Count));

            Assert.That(HasRegisteredParser(typeof(V340AreaTriggerHandler), "HandleAreaTriggerShape",
                Opcode.SMSG_AREA_TRIGGER_RE_SHAPE), Is.True);
            var shapeData = new List<byte>();
            AddZeroGuid(shapeData);
            AddU32(shapeData, 1);
            AddU32(shapeData, 1);
            AddU32(shapeData, 0);
            AddU32(shapeData, 0);
            AddU32(shapeData, 0);
            AddU32(shapeData, 0);
            AddU32(shapeData, 0);
            AddU32(shapeData, 0);
            var shapePacket = MakePacket("test", shapeData.ToArray());
            V340AreaTriggerHandler.HandleAreaTriggerShape(shapePacket);
            Assert.That(shapePacket.Position, Is.EqualTo(shapeData.Count));

            Assert.That(HasRegisteredParser(typeof(V340AreaTriggerHandler), "HandleAreaTriggerUnattach",
                Opcode.SMSG_AREA_TRIGGER_UNATTACH), Is.True);
            var unattachData = new List<byte>();
            AddZeroGuid(unattachData);
            AddU32(unattachData, 1);
            AddU32(unattachData, 2);
            AddU8(unattachData, 0);
            AddU8(unattachData, 1);
            AddU32(unattachData, 0);
            AddU32(unattachData, 0);
            AddU32(unattachData, 0);
            var unattachPacket = MakePacket("test", unattachData.ToArray());
            V340AreaTriggerHandler.HandleAreaTriggerUnattach(unattachPacket);
            Assert.That(unattachPacket.Position, Is.EqualTo(unattachData.Count));

            Assert.That(HasRegisteredParser(typeof(V340AreaTriggerHandler),
                "HandleAreaTriggerForceSetPositionAndFacingLegacy",
                Opcode.SMSG_AREA_TRIGGER_FORCE_SET_POSITION_AND_FACING), Is.EqualTo(!has344));
            Assert.That(HasRegisteredParser(typeof(V340AreaTriggerHandler),
                "HandleAreaTriggerForceSetPositionAndFacing",
                Opcode.SMSG_AREA_TRIGGER_FORCE_SET_POSITION_AND_FACING), Is.EqualTo(has344));
            var forceData = new List<byte>();
            AddZeroGuid(forceData);
            if (has344)
                AddZeroGuid(forceData);
            AddU32(forceData, 0);
            AddU32(forceData, 0);
            AddU32(forceData, 0);
            AddU32(forceData, 0);
            AddU32(forceData, 1);
            AddU32(forceData, 2);
            AddU8(forceData, 0);
            AddU8(forceData, 1);
            AddU32(forceData, 0);
            AddU32(forceData, 0);
            AddU32(forceData, 0);
            var forcePacket = MakePacket("test", forceData.ToArray());
            if (has344)
                V340AreaTriggerHandler.HandleAreaTriggerForceSetPositionAndFacing(forcePacket);
            else
                V340AreaTriggerHandler.HandleAreaTriggerForceSetPositionAndFacingLegacy(forcePacket);
            Assert.That(forcePacket.Position, Is.EqualTo(forceData.Count));

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleSetDfFastLaunchResult",
                Opcode.SMSG_SET_DF_FAST_LAUNCH_RESULT), Is.True);
            var launchData = new List<byte>();
            AddU8(launchData, 0x80);
            var launchPacket = MakePacket("test", launchData.ToArray());
            V340LfgHandler.HandleSetDfFastLaunchResult(launchPacket);
            Assert.That(launchPacket.Position, Is.EqualTo(launchData.Count));

            Assert.That(HasRegisteredParser(typeof(V340SpellHandler), "HandleShowTradeSkillResponse",
                Opcode.SMSG_SHOW_TRADE_SKILL_RESPONSE), Is.True);
            var tradeData = new List<byte>();
            AddZeroGuid(tradeData);
            AddU32(tradeData, 1);
            for (var i = 0; i < 7; ++i)
                AddU32(tradeData, 1);
            for (var i = 0; i < 5; ++i)
                AddU32(tradeData, 0);
            AddU16(tradeData, 0);
            AddU16(tradeData, 0);
            var tradePacket = MakePacket("test", tradeData.ToArray());
            V340SpellHandler.HandleShowTradeSkillResponse(tradePacket);
            Assert.That(tradePacket.Position, Is.EqualTo(tradeData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredChatVoiceArenaTutorialLfgHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var isBefore341 = build == ClientVersionBuild.V3_4_0_47168 ||
                              (int)build == 47659 ||
                              (int)build < (int)ClientVersionBuild.V3_4_1_47014;
            var has345 = (int)build >= (int)ClientVersionBuild.V3_4_5_61815;

            Assert.That(HasRegisteredParser(typeof(V340SessionHandler), "HandleBattlenetChallengeStart",
                Opcode.SMSG_BATTLENET_CHALLENGE_START), Is.True);
            var challengeData = new List<byte>();
            AddU32(challengeData, 1);
            AppendBits(challengeData, (3u, 9));
            challengeData.AddRange(new byte[] { 0x41, 0x42, 0x43 });
            var challengePacket = MakePacket("test", challengeData.ToArray());
            V340SessionHandler.HandleBattlenetChallengeStart(challengePacket);
            Assert.That(challengePacket.Position, Is.EqualTo(challengeData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ChatHandler), "HandleChatAutoResponded",
                Opcode.SMSG_CHAT_AUTO_RESPONDED), Is.True);
            var autoRespondData = new List<byte>();
            AppendBits(autoRespondData, (1u, 1), (3u, isBefore341 ? 9 : 11));
            AddU32(autoRespondData, 2);
            autoRespondData.AddRange(new byte[] { 0x41, 0x42, 0x43 });
            var autoRespondPacket = MakePacket("test", autoRespondData.ToArray());
            V340ChatHandler.HandleChatAutoResponded(autoRespondPacket);
            Assert.That(autoRespondPacket.Position, Is.EqualTo(autoRespondData.Count));

            Assert.That(HasRegisteredParser(typeof(V340ChatHandler), "HandleExpectedSpamRecords",
                Opcode.SMSG_EXPECTED_SPAM_RECORDS), Is.True);
            var spamData = new List<byte>();
            AddU32(spamData, 2);
            AppendBits(spamData, (1u, 9));
            spamData.Add(0x41);
            AppendBits(spamData, (2u, 9));
            spamData.AddRange(new byte[] { 0x42, 0x43 });
            var spamPacket = MakePacket("test", spamData.ToArray());
            V340ChatHandler.HandleExpectedSpamRecords(spamPacket);
            Assert.That(spamPacket.Position, Is.EqualTo(spamData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleConsoleWrite",
                Opcode.SMSG_CONSOLE_WRITE), Is.True);
            var consoleData = new List<byte>();
            AppendBits(consoleData, (3u, 14));
            AddU32(consoleData, 1);
            consoleData.AddRange(new byte[] { 0x41, 0x42, 0x43 });
            var consolePacket = MakePacket("test", consoleData.ToArray());
            V340MiscellaneousHandler.HandleConsoleWrite(consolePacket);
            Assert.That(consolePacket.Position, Is.EqualTo(consoleData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleArenaTeamCommandResult",
                Opcode.SMSG_ARENA_TEAM_COMMAND_RESULT), Is.True);
            var commandData = new List<byte>();
            AddU8(commandData, 1);
            AddU8(commandData, 2);
            AppendBits(commandData, (2u, 7), (3u, 6));
            commandData.AddRange(new byte[] { 0x41, 0x42 });
            commandData.AddRange(new byte[] { 0x43, 0x44, 0x45 });
            var commandPacket = MakePacket("test", commandData.ToArray());
            V340BattlegroundHandler.HandleArenaTeamCommandResult(commandPacket);
            Assert.That(commandPacket.Position, Is.EqualTo(commandData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleArenaTeamInvite",
                Opcode.SMSG_ARENA_TEAM_INVITE), Is.True);
            var inviteData = new List<byte>();
            AddZeroGuid(inviteData);
            AddU32(inviteData, 1);
            AddZeroGuid(inviteData);
            AppendBits(inviteData, (2u, 6), (3u, 7));
            inviteData.AddRange(new byte[] { 0x41, 0x42 });
            inviteData.AddRange(new byte[] { 0x43, 0x44, 0x45 });
            var invitePacket = MakePacket("test", inviteData.ToArray());
            V340BattlegroundHandler.HandleArenaTeamInvite(invitePacket);
            Assert.That(invitePacket.Position, Is.EqualTo(inviteData.Count));

            Assert.That(HasRegisteredParser(typeof(V340TutorialHandler), "HandlePlayerTutorialHighlightSpell",
                Opcode.SMSG_PLAYER_TUTORIAL_HIGHLIGHT_SPELL), Is.True);
            var tutorialData = new List<byte>();
            AddU32(tutorialData, 1);
            AppendBits(tutorialData, (3u, 7));
            tutorialData.AddRange(new byte[] { 0x41, 0x42, 0x43 });
            var tutorialPacket = MakePacket("test", tutorialData.ToArray());
            V340TutorialHandler.HandlePlayerTutorialHighlightSpell(tutorialPacket);
            Assert.That(tutorialPacket.Position, Is.EqualTo(tutorialData.Count));

            Assert.That(HasRegisteredParser(typeof(V340VoiceChatHandler), "HandleVoiceChannelSttTokenResponse",
                Opcode.SMSG_VOICE_CHANNEL_STT_TOKEN_RESPONSE), Is.True);
            var sttData = new List<byte>();
            AddU32(sttData, 1);
            AppendBits(sttData, (2u, 7), (3u, 9));
            sttData.AddRange(new byte[] { 0x41, 0x42 });
            sttData.AddRange(new byte[] { 0x43, 0x44, 0x45 });
            var sttPacket = MakePacket("test", sttData.ToArray());
            V340VoiceChatHandler.HandleVoiceChannelSttTokenResponse(sttPacket);
            Assert.That(sttPacket.Position, Is.EqualTo(sttData.Count));

            Assert.That(HasRegisteredParser(typeof(V340VoiceChatHandler), "HandleVoiceLoginResponse",
                Opcode.SMSG_VOICE_LOGIN_RESPONSE), Is.True);
            var voiceLoginData = new List<byte>();
            AddU8(voiceLoginData, 1);
            AddU32(voiceLoginData, 2);
            AppendBits(voiceLoginData, (2u, 7), (3u, 6), (4u, 9));
            voiceLoginData.AddRange(new byte[] { 0x41, 0x42 });
            voiceLoginData.AddRange(new byte[] { 0x43, 0x44, 0x45 });
            voiceLoginData.AddRange(new byte[] { 0x46, 0x47, 0x48, 0x49 });
            var voiceLoginPacket = MakePacket("test", voiceLoginData.ToArray());
            V340VoiceChatHandler.HandleVoiceLoginResponse(voiceLoginPacket);
            Assert.That(voiceLoginPacket.Position, Is.EqualTo(voiceLoginData.Count));

            Assert.That(HasRegisteredParser(typeof(V340VoiceChatHandler), "HandleVoiceChannelInfoResponse",
                Opcode.SMSG_VOICE_CHANNEL_INFO_RESPONSE), Is.True);
            var voiceInfoData = new List<byte>();
            AddU8(voiceInfoData, 1);
            AddU32(voiceInfoData, 2);
            AddU8(voiceInfoData, 3);
            AddU64(voiceInfoData, 4);
            AddU64(voiceInfoData, 5);
            AddZeroGuid(voiceInfoData);
            AppendBits(voiceInfoData, (2u, 7), (3u, 9), (4u, 7));
            voiceInfoData.AddRange(new byte[] { 0x41, 0x42 });
            voiceInfoData.AddRange(new byte[] { 0x43, 0x44, 0x45 });
            voiceInfoData.AddRange(new byte[] { 0x46, 0x47, 0x48, 0x49 });
            var voiceInfoPacket = MakePacket("test", voiceInfoData.ToArray());
            V340VoiceChatHandler.HandleVoiceChannelInfoResponse(voiceInfoPacket);
            Assert.That(voiceInfoPacket.Position, Is.EqualTo(voiceInfoData.Count));

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListJoinResultLegacy",
                Opcode.SMSG_LFG_LIST_JOIN_RESULT), Is.EqualTo(!has345));
            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListJoinResult",
                Opcode.SMSG_LFG_LIST_JOIN_RESULT), Is.EqualTo(has345));
            var joinData = new List<byte>();
            AddZeroGuid(joinData);
            AddU32(joinData, 1);
            AddU32(joinData, 2);
            AddU64(joinData, 3);
            AddU8(joinData, 0x80);
            if (has345)
                AddU32(joinData, 4);
            else
                AddU8(joinData, 4);
            AddU8(joinData, 5);
            var joinPacket = MakePacket("test", joinData.ToArray());
            if (has345)
                V340LfgHandler.HandleLfgListJoinResult(joinPacket);
            else
                V340LfgHandler.HandleLfgListJoinResultLegacy(joinPacket);
            Assert.That(joinPacket.Position, Is.EqualTo(joinData.Count));

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListSearchStatus",
                Opcode.SMSG_LFG_LIST_SEARCH_STATUS), Is.True);
            var searchData = new List<byte>();
            AddZeroGuid(searchData);
            AddU32(searchData, 1);
            AddU32(searchData, 2);
            AddU64(searchData, 3);
            AddU8(searchData, 0x80);
            AddU8(searchData, 4);
            AddU8(searchData, 0x80);
            var searchPacket = MakePacket("test", searchData.ToArray());
            V340LfgHandler.HandleLfgListSearchStatus(searchPacket);
            Assert.That(searchPacket.Position, Is.EqualTo(searchData.Count));

            foreach (var (handlerType, methodName, opcode, handler) in new (Type, string, Opcode, Action<Packet>)[]
            {
                (typeof(V340BattlegroundHandler), "HandleArenaTeamStatsRaw", Opcode.SMSG_ARENA_TEAM_STATS, V340BattlegroundHandler.HandleArenaTeamStatsRaw),
                (typeof(V340BattlegroundHandler), "HandleBattlegroundInitRaw", Opcode.SMSG_BATTLEGROUND_INIT, V340BattlegroundHandler.HandleBattlegroundInitRaw),
                (typeof(V340BattlePetHandler), "HandleBattlePetCageDateError", Opcode.SMSG_BATTLE_PET_CAGE_DATE_ERROR, V340BattlePetHandler.HandleBattlePetCageDateError),
                (typeof(V340BattlePetHandler), "HandleBattlePetTrapLevel", Opcode.SMSG_BATTLE_PET_TRAP_LEVEL, V340BattlePetHandler.HandleBattlePetTrapLevel),
                (typeof(V340LootHandler), "HandleBonusRollEmpty", Opcode.SMSG_BONUS_ROLL_EMPTY, V340LootHandler.HandleBonusRollEmpty)
            })
            {
                Assert.That(HasRegisteredParser(handlerType, methodName, opcode), Is.True);
                var rawData = new List<byte> { 1, 2, 3 };
                var rawPacket = MakePacket("test", rawData.ToArray());
                handler(rawPacket);
                Assert.That(rawPacket.Position, Is.EqualTo(rawData.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredLfgReadyCheckUpdateAndRawWrappers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has343 = (int)build >= (int)ClientVersionBuild.V3_4_3_51666;

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgReadyCheckUpdateLegacy",
                Opcode.SMSG_LFG_READY_CHECK_UPDATE), Is.EqualTo(!has343));
            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgReadyCheckUpdate",
                Opcode.SMSG_LFG_READY_CHECK_UPDATE), Is.EqualTo(has343));
            var readyUpdateData = new List<byte>();
            AddU8(readyUpdateData, 1);
            AddU8(readyUpdateData, 2);
            if (has343)
            {
                AddU32(readyUpdateData, 1);
                AddU32(readyUpdateData, 1);
                AddU64(readyUpdateData, 3);
            }
            else
            {
                AddU64(readyUpdateData, 3);
                AddU32(readyUpdateData, 1);
            }
            AddU8(readyUpdateData, 0x80);
            AddZeroGuid(readyUpdateData);
            AddU8(readyUpdateData, 0xC0);
            var readyUpdatePacket = MakePacket("test", readyUpdateData.ToArray());
            if (has343)
                V340LfgHandler.HandleLfgReadyCheckUpdate(readyUpdatePacket);
            else
                V340LfgHandler.HandleLfgReadyCheckUpdateLegacy(readyUpdatePacket);
            Assert.That(readyUpdatePacket.Position, Is.EqualTo(readyUpdateData.Count));

            foreach (var (methodName, opcode, handler) in new (string, Opcode, Action<Packet>)[]
            {
                ("HandleAuctionableTokenAuctionSold", Opcode.SMSG_AUCTIONABLE_TOKEN_AUCTION_SOLD, V340MiscellaneousHandler.HandleAuctionableTokenAuctionSold),
                ("HandleAuctionableTokenSellAtMarketPriceResponse", Opcode.SMSG_AUCTIONABLE_TOKEN_SELL_AT_MARKET_PRICE_RESPONSE, V340MiscellaneousHandler.HandleAuctionableTokenSellAtMarketPriceResponse),
                ("HandleAuctionableTokenSellConfirmRequired", Opcode.SMSG_AUCTIONABLE_TOKEN_SELL_CONFIRM_REQUIRED, V340MiscellaneousHandler.HandleAuctionableTokenSellConfirmRequired),
                ("HandleCharacterCheckUpgradeResult", Opcode.SMSG_CHARACTER_CHECK_UPGRADE_RESULT, V340MiscellaneousHandler.HandleCharacterCheckUpgradeResult),
                ("HandleCharacterObjectTestResponse", Opcode.SMSG_CHARACTER_OBJECT_TEST_RESPONSE, V340MiscellaneousHandler.HandleCharacterObjectTestResponse),
                ("HandleCharacterUpgradeManualUnrevokeResult", Opcode.SMSG_CHARACTER_UPGRADE_MANUAL_UNREVOKE_RESULT, V340MiscellaneousHandler.HandleCharacterUpgradeManualUnrevokeResult),
                ("HandleChatDown", Opcode.SMSG_CHAT_DOWN, V340MiscellaneousHandler.HandleChatDown),
                ("HandleChatIgnoredAccountMuted", Opcode.SMSG_CHAT_IGNORED_ACCOUNT_MUTED, V340MiscellaneousHandler.HandleChatIgnoredAccountMuted),
                ("HandleChatIsDown", Opcode.SMSG_CHAT_IS_DOWN, V340MiscellaneousHandler.HandleChatIsDown),
                ("HandleChatNotInParty", Opcode.SMSG_CHAT_NOT_IN_PARTY, V340MiscellaneousHandler.HandleChatNotInParty),
                ("HandleChatReconnect", Opcode.SMSG_CHAT_RECONNECT, V340MiscellaneousHandler.HandleChatReconnect),
                ("HandleConsumableTokenBuyAtMarketPriceResponse", Opcode.SMSG_CONSUMABLE_TOKEN_BUY_AT_MARKET_PRICE_RESPONSE, V340MiscellaneousHandler.HandleConsumableTokenBuyAtMarketPriceResponse),
                ("HandleConsumableTokenBuyChoiceRequired", Opcode.SMSG_CONSUMABLE_TOKEN_BUY_CHOICE_REQUIRED, V340MiscellaneousHandler.HandleConsumableTokenBuyChoiceRequired),
                ("HandleConsumableTokenCanVeteranBuyResponse", Opcode.SMSG_CONSUMABLE_TOKEN_CAN_VETERAN_BUY_RESPONSE, V340MiscellaneousHandler.HandleConsumableTokenCanVeteranBuyResponse),
                ("HandleContributionLastUpdateResponse", Opcode.SMSG_CONTRIBUTION_LAST_UPDATE_RESPONSE, V340MiscellaneousHandler.HandleContributionLastUpdateResponse)
            })
            {
                Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), methodName, opcode), Is.True);
                var rawData = new List<byte> { 1, 2, 3 };
                var rawPacket = MakePacket("test", rawData.ToArray());
                handler(rawPacket);
                Assert.That(rawPacket.Position, Is.EqualTo(rawData.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredLfgListStatusArenaRosterBattlefieldGmInfoAndRawWrappers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;
            var has345 = (int)build >= (int)ClientVersionBuild.V3_4_5_61815;

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListApplicationStatusUpdateLegacy",
                Opcode.SMSG_LFG_LIST_APPLICATION_STATUS_UPDATE), Is.EqualTo(!has345));
            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListApplicationStatusUpdate",
                Opcode.SMSG_LFG_LIST_APPLICATION_STATUS_UPDATE), Is.EqualTo(has345));
            var statusData = new List<byte>();
            AddZeroGuid(statusData);
            AddU32(statusData, 1);
            AddU32(statusData, 2);
            AddU64(statusData, 3);
            AddU8(statusData, 0x80);
            AddU64(statusData, 4);
            if (has345)
            {
                AddU32(statusData, 5);
                AddU8(statusData, 6);
            }
            else
            {
                AddU8(statusData, 5);
                AddU8(statusData, 6);
            }
            AddZeroGuid(statusData);
            AddU32(statusData, 7);
            AddU32(statusData, 8);
            AddU64(statusData, 9);
            AddU8(statusData, 0x80);
            AddU8(statusData, 0x50);
            var statusPacket = MakePacket("test", statusData.ToArray());
            if (has345)
                V340LfgHandler.HandleLfgListApplicationStatusUpdate(statusPacket);
            else
                V340LfgHandler.HandleLfgListApplicationStatusUpdateLegacy(statusPacket);
            Assert.That(statusPacket.Position, Is.EqualTo(statusData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleBattlefieldStatusWaitForGroups",
                Opcode.SMSG_BATTLEFIELD_STATUS_WAIT_FOR_GROUPS), Is.True);
            var battlefieldData = new List<byte>();
            AddZeroGuid(battlefieldData);
            AddU32(battlefieldData, 1);
            AddU32(battlefieldData, 2);
            AddU64(battlefieldData, 3);
            AddU8(battlefieldData, 0x80);
            AddU32(battlefieldData, 1);
            AddU8(battlefieldData, 4);
            AddU8(battlefieldData, 5);
            AddU8(battlefieldData, 6);
            AddU32(battlefieldData, 7);
            AddU64(battlefieldData, 8);
            AddU8(battlefieldData, 0xC0);
            AddU32(battlefieldData, 9);
            AddU32(battlefieldData, 10);
            AddU8(battlefieldData, 11);
            AddU8(battlefieldData, 12);
            AddU8(battlefieldData, 13);
            AddU8(battlefieldData, 14);
            AddU8(battlefieldData, 0x80);
            for (var i = 0; i < 9; ++i)
                AddU8(battlefieldData, (byte)(20 + i));
            var battlefieldPacket = MakePacket("test", battlefieldData.ToArray());
            V340BattlegroundHandler.HandleBattlefieldStatusWaitForGroups(battlefieldPacket);
            Assert.That(battlefieldPacket.Position, Is.EqualTo(battlefieldData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleArenaTeamRoster",
                Opcode.SMSG_ARENA_TEAM_ROSTER), Is.True);
            var rosterData = new List<byte>();
            for (var i = 0; i < 8; ++i)
                AddU32(rosterData, (uint)(i + 1));
            AddU32(rosterData, 1);
            AddU8(rosterData, 0x80);
            AddZeroGuid(rosterData);
            AddU8(rosterData, 1);
            AddU32(rosterData, 2);
            AddU8(rosterData, 3);
            AddU8(rosterData, 4);
            for (var i = 0; i < 5; ++i)
                AddU32(rosterData, (uint)(i + 5));
            AddU8(rosterData, 0x0B);
            rosterData.AddRange(new byte[] { 0x41, 0x42 });
            AddU32(rosterData, 0);
            AddU32(rosterData, 0);
            var rosterPacket = MakePacket("test", rosterData.ToArray());
            V340BattlegroundHandler.HandleArenaTeamRoster(rosterPacket);
            Assert.That(rosterPacket.Position, Is.EqualTo(rosterData.Count));

            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleGmPlayerInfoLegacy",
                Opcode.SMSG_GM_PLAYER_INFO), Is.EqualTo(!has344));
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleGmPlayerInfo",
                Opcode.SMSG_GM_PLAYER_INFO), Is.EqualTo(has344));
            var gmData = new List<byte>();
            AddZeroGuid(gmData);
            if (has344)
            {
                AddU32(gmData, 1);
                AddU32(gmData, 2);
                AddU8(gmData, 3);
                for (var i = 0; i < 5; ++i)
                    AddU32(gmData, (uint)(i + 4));
            }
            else
            {
                for (var i = 0; i < 8; ++i)
                    AddU32(gmData, (uint)(i + 1));
            }
            for (var i = 0; i < 4; ++i)
                AddU32(gmData, 0);
            AppendBits(gmData, (2u, 6), (3u, 7), (4u, 11), (5u, 11));
            gmData.AddRange(new byte[] { 0x41, 0x42 });
            gmData.AddRange(new byte[] { 0x43, 0x44, 0x45 });
            gmData.AddRange(new byte[] { 0x46, 0x47, 0x48, 0x49 });
            gmData.AddRange(new byte[] { 0x4A, 0x4B, 0x4C, 0x4D, 0x4E });
            var gmPacket = MakePacket("test", gmData.ToArray());
            if (has344)
                V340MiscellaneousHandler.HandleGmPlayerInfo(gmPacket);
            else
                V340MiscellaneousHandler.HandleGmPlayerInfoLegacy(gmPacket);
            Assert.That(gmPacket.Position, Is.EqualTo(gmData.Count));

            foreach (var (methodName, opcode, handler) in new (string, Opcode, Action<Packet>)[]
            {
                ("HandleDebugMenuManagerFullUpdate", Opcode.SMSG_DEBUG_MENU_MANAGER_FULL_UPDATE, V340MiscellaneousHandler.HandleDebugMenuManagerFullUpdate),
                ("HandleDifferentInstanceFromParty", Opcode.SMSG_DIFFERENT_INSTANCE_FROM_PARTY, V340MiscellaneousHandler.HandleDifferentInstanceFromParty),
                ("HandleDisplayQuestPopup", Opcode.SMSG_DISPLAY_QUEST_POPUP, V340MiscellaneousHandler.HandleDisplayQuestPopup),
                ("HandleDontAutoPushSpellsToActionBar", Opcode.SMSG_DONT_AUTO_PUSH_SPELLS_TO_ACTION_BAR, V340MiscellaneousHandler.HandleDontAutoPushSpellsToActionBar),
                ("HandleGroupAutoKick", Opcode.SMSG_GROUP_AUTO_KICK, V340MiscellaneousHandler.HandleGroupAutoKick),
                ("HandleGuildEventTabDeleted", Opcode.SMSG_GUILD_EVENT_TAB_DELETED, V340MiscellaneousHandler.HandleGuildEventTabDeleted),
                ("HandleGuildInviteExpired", Opcode.SMSG_GUILD_INVITE_EXPIRED, V340MiscellaneousHandler.HandleGuildInviteExpired),
                ("HandleGuildNewsDeleted", Opcode.SMSG_GUILD_NEWS_DELETED, V340MiscellaneousHandler.HandleGuildNewsDeleted),
                ("HandleInvalidatePageText", Opcode.SMSG_INVALIDATE_PAGE_TEXT, V340MiscellaneousHandler.HandleInvalidatePageText),
                ("HandleLfgSlotInvalid", Opcode.SMSG_LFG_SLOT_INVALID, V340MiscellaneousHandler.HandleLfgSlotInvalid),
                ("HandlePlayerBonusRollFailed", Opcode.SMSG_PLAYER_BONUS_ROLL_FAILED, V340MiscellaneousHandler.HandlePlayerBonusRollFailed),
                ("HandlePlayerChoiceDisplayError", Opcode.SMSG_PLAYER_CHOICE_DISPLAY_ERROR, V340MiscellaneousHandler.HandlePlayerChoiceDisplayError)
            })
            {
                Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), methodName, opcode), Is.True);
                var rawData = new List<byte> { 1, 2, 3 };
                var rawPacket = MakePacket("test", rawData.ToArray());
                handler(rawPacket);
                Assert.That(rawPacket.Position, Is.EqualTo(rawData.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredArenaTeamEventAndRawWrappers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleArenaTeamEventLegacy",
                Opcode.SMSG_ARENA_TEAM_EVENT), Is.EqualTo(!has344));
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleArenaTeamEvent",
                Opcode.SMSG_ARENA_TEAM_EVENT), Is.EqualTo(has344));
            var eventData = new List<byte>();
            if (has344)
                AddU32(eventData, 1);
            else
                AddU8(eventData, 1);
            AppendBits(eventData, (2u, 9), (3u, 9), (4u, 9));
            eventData.AddRange(new byte[] { 0x41, 0x42 });
            eventData.AddRange(new byte[] { 0x43, 0x44, 0x45 });
            eventData.AddRange(new byte[] { 0x46, 0x47, 0x48, 0x49 });
            var eventPacket = MakePacket("test", eventData.ToArray());
            if (has344)
                V340BattlegroundHandler.HandleArenaTeamEvent(eventPacket);
            else
                V340BattlegroundHandler.HandleArenaTeamEventLegacy(eventPacket);
            Assert.That(eventPacket.Position, Is.EqualTo(eventData.Count));

            foreach (var (methodName, opcode, handler) in new (string, Opcode, Action<Packet>)[]
            {
                ("HandlePlayerConditionResult", Opcode.SMSG_PLAYER_CONDITION_RESULT, V340MiscellaneousHandler.HandlePlayerConditionResult),
                ("HandlePlayerShowUiEventToast", Opcode.SMSG_PLAYER_SHOW_UI_EVENT_TOAST, V340MiscellaneousHandler.HandlePlayerShowUiEventToast),
                ("HandlePlayerTutorialUnhighlightSpell", Opcode.SMSG_PLAYER_TUTORIAL_UNHIGHLIGHT_SPELL, V340MiscellaneousHandler.HandlePlayerTutorialUnhighlightSpell),
                ("HandlePlayerWorldPvpQueue", Opcode.SMSG_PLAYER_WORLD_PVP_QUEUE, V340MiscellaneousHandler.HandlePlayerWorldPvpQueue),
                ("HandlePreloadChildMap", Opcode.SMSG_PRELOAD_CHILD_MAP, V340MiscellaneousHandler.HandlePreloadChildMap),
                ("HandlePushSpellToActionBar", Opcode.SMSG_PUSH_SPELL_TO_ACTION_BAR, V340MiscellaneousHandler.HandlePushSpellToActionBar),
                ("HandleQuestNonLogUpdateComplete", Opcode.SMSG_QUEST_NON_LOG_UPDATE_COMPLETE, V340MiscellaneousHandler.HandleQuestNonLogUpdateComplete),
                ("HandleQuestUpdateFailed", Opcode.SMSG_QUEST_UPDATE_FAILED, V340MiscellaneousHandler.HandleQuestUpdateFailed),
                ("HandleRefreshComponent", Opcode.SMSG_REFRESH_COMPONENT, V340MiscellaneousHandler.HandleRefreshComponent),
                ("HandleRemoveSpellFromActionBar", Opcode.SMSG_REMOVE_SPELL_FROM_ACTION_BAR, V340MiscellaneousHandler.HandleRemoveSpellFromActionBar),
                ("HandleResetQuestPoi", Opcode.SMSG_RESET_QUEST_POI, V340MiscellaneousHandler.HandleResetQuestPoi),
                ("HandleResetRangedCombatTimer", Opcode.SMSG_RESET_RANGED_COMBAT_TIMER, V340MiscellaneousHandler.HandleResetRangedCombatTimer),
                ("HandleScriptCast", Opcode.SMSG_SCRIPT_CAST, V340MiscellaneousHandler.HandleScriptCast),
                ("HandleSetChrUpgradeTier", Opcode.SMSG_SET_CHR_UPGRADE_TIER, V340MiscellaneousHandler.HandleSetChrUpgradeTier)
            })
            {
                Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), methodName, opcode), Is.True);
                var rawData = new List<byte> { 1, 2, 3 };
                var rawPacket = MakePacket("test", rawData.ToArray());
                handler(rawPacket);
                Assert.That(rawPacket.Position, Is.EqualTo(rawData.Count));
            }
        }

        private static void AppendPetBattlePetForTest(List<byte> data, bool has344)
        {
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU16(data, 4);
            AddU16(data, 5);
            AddU32(data, 6);
            AddU32(data, 7);
            AddU32(data, 8);
            AddU32(data, 9);
            AddU32(data, 10);
            if (has344)
            {
                AddU8(data, 1);
                AddU16(data, 2);
                AddU8(data, 3);
            }
            else
            {
                AddU16(data, 4);
                AddU16(data, 5);
                AddU8(data, 6);
            }
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 7);
            AddU16(data, 8);
            AddU16(data, 9);
            AddU8(data, 10);
            AddU8(data, 11);
            AddU32(data, 12);
            AddU32(data, 13);
            AddU32(data, 14);
            AddU32(data, 15);
            AddU8(data, 16);
            AddU32(data, 17);
            AddU32(data, 18);
            AddU8(data, 4);
            data.AddRange(new byte[] { 0x41, 0x42 });
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredSceneObjectPetBattleRoundAndInitialUpdateHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var has344 = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340SceneHandler), "HandleSceneObjectPetBattleRound",
                Opcode.SMSG_SCENE_OBJECT_PET_BATTLE_FIRST_ROUND), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340SceneHandler), "HandleSceneObjectPetBattleRound",
                Opcode.SMSG_SCENE_OBJECT_PET_BATTLE_ROUND_RESULT), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340SceneHandler), "HandleSceneObjectPetBattleRound",
                Opcode.SMSG_SCENE_OBJECT_PET_BATTLE_REPLACEMENTS_MADE), Is.True);

            foreach (var opcode in new[]
            {
                Opcode.SMSG_SCENE_OBJECT_PET_BATTLE_FIRST_ROUND,
                Opcode.SMSG_SCENE_OBJECT_PET_BATTLE_ROUND_RESULT,
                Opcode.SMSG_SCENE_OBJECT_PET_BATTLE_REPLACEMENTS_MADE
            })
            {
                var roundData = new List<byte>();
                AddZeroGuid(roundData);
                AddU32(roundData, 1);
                AddU8(roundData, 0);
                AddU32(roundData, 1);
                for (var i = 0; i < 2; ++i)
                {
                    AddU8(roundData, 1);
                    AddU8(roundData, 0);
                    AddU16(roundData, 2);
                }
                AddU32(roundData, 1);
                AddU32(roundData, 7);
                AddU16(roundData, 8);
                AddU16(roundData, 9);
                AddU8(roundData, 10);
                AddU8(roundData, 11);
                AddU8(roundData, 0x20);
                AddU32(roundData, 12);
                AddU16(roundData, 13);
                AddU16(roundData, 14);
                AddU16(roundData, 15);
                AddU8(roundData, 1);
                AddU8(roundData, 2);
                AddU8(roundData, 3);
                AddU32(roundData, 1);
                AddU8(roundData, 0x80);
                AddU8(roundData, 4);
                AppendPetBattlePetForTest(roundData, has344);
                AddU8(roundData, 0);
                var roundPacket = MakePacket("test", roundData.ToArray());
                V340SceneHandler.HandleSceneObjectPetBattleRound(roundPacket);
                Assert.That(roundPacket.Position, Is.EqualTo(roundData.Count));
            }

            Assert.That(HasRegisteredParser(typeof(V340SceneHandler), "HandleSceneObjectPetBattleInitialUpdate",
                Opcode.SMSG_SCENE_OBJECT_PET_BATTLE_INITIAL_UPDATE), Is.True);
            var initialData = new List<byte>();
            AddZeroGuid(initialData);
            for (var player = 0; player < 2; ++player)
            {
                AddZeroGuid(initialData);
                AddU32(initialData, 1);
                AddU32(initialData, 2);
                AddU16(initialData, 3);
                AddU8(initialData, 4);
                AddU8(initialData, 5);
                AddU8(initialData, 0x40);
                AppendPetBattlePetForTest(initialData, has344);
            }
            for (var enviro = 0; enviro < 3; ++enviro)
            {
                if (enviro == 0)
                {
                    AddU32(initialData, 1);
                    AddU32(initialData, 1);
                    AddU32(initialData, 6);
                    AddU32(initialData, 7);
                    AddU32(initialData, 8);
                    AddU32(initialData, 9);
                    AddU8(initialData, 10);
                    AddU32(initialData, 11);
                    AddU32(initialData, 12);
                }
                else
                {
                    AddU32(initialData, 0);
                    AddU32(initialData, 0);
                }
            }
            AddU16(initialData, 13);
            AddU16(initialData, 14);
            AddU32(initialData, 15);
            AddU32(initialData, 16);
            AddU32(initialData, 17);
            AddU8(initialData, 18);
            AddU8(initialData, 19);
            AddZeroGuid(initialData);
            AddU8(initialData, 0xC0);
            var initialPacket = MakePacket("test", initialData.ToArray());
            V340SceneHandler.HandleSceneObjectPetBattleInitialUpdate(initialPacket);
            Assert.That(initialPacket.Position, Is.EqualTo(initialData.Count));

            foreach (var (methodName, opcode, handler) in new (string, Opcode, Action<Packet>)[]
            {
                ("HandleSorStartExperienceIncomplete", Opcode.SMSG_SOR_START_EXPERIENCE_INCOMPLETE, V340MiscellaneousHandler.HandleSorStartExperienceIncomplete),
                ("HandleSpellFailureMessage", Opcode.SMSG_SPELL_FAILURE_MESSAGE, V340MiscellaneousHandler.HandleSpellFailureMessage),
                ("HandleUpdateCelestialBody", Opcode.SMSG_UPDATE_CELESTIAL_BODY, V340MiscellaneousHandler.HandleUpdateCelestialBody),
                ("HandleWarfrontComplete", Opcode.SMSG_WARFRONT_COMPLETE, V340MiscellaneousHandler.HandleWarfrontComplete)
            })
            {
                Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), methodName, opcode), Is.True);
                var rawData = new List<byte> { 1, 2, 3 };
                var rawPacket = MakePacket("test", rawData.ToArray());
                handler(rawPacket);
                Assert.That(rawPacket.Position, Is.EqualTo(rawData.Count));
            }
        }

        private static void AppendCommentatorNestedForTest(List<byte> data)
        {
            AddU32(data, 1);
            AddU16(data, 2);
            AddU8(data, 3);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredCommentatorAndQuestCompletionHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var before341 = build == ClientVersionBuild.V3_4_0_47168 || (int)build < (int)ClientVersionBuild.V3_4_1_47014;
            var modernPlayer = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleCommentatorMapInfo",
                Opcode.SMSG_COMMENTATOR_MAP_INFO), Is.True);
            var mapData = new List<byte>();
            AddU64(mapData, 11);
            AddU32(mapData, 1);
            AddU32(mapData, 21);
            AddU32(mapData, 22);
            AddU32(mapData, 23);
            AddU32(mapData, 24);
            AddU32(mapData, 1);
            AddU32(mapData, 31);
            AppendCommentatorNestedForTest(mapData);
            AddU64(mapData, 32);
            AddU32(mapData, 33);
            for (var g = 0; g < 2; ++g)
            {
                AddZeroGuid(mapData);
                AddU32(mapData, g == 0 ? 1u : 0u);
                if (g == 0)
                {
                    AddZeroGuid(mapData);
                    AppendCommentatorNestedForTest(mapData);
                }
            }
            var mapPacket = MakePacket("test", mapData.ToArray());
            V340BattlegroundHandler.HandleCommentatorMapInfo(mapPacket);
            Assert.That(mapPacket.Position, Is.EqualTo(mapData.Count));

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleCommentatorPlayerInfo",
                Opcode.SMSG_COMMENTATOR_PLAYER_INFO), Is.True);
            var playerData = new List<byte>();
            AddU32(playerData, 1);
            AddU32(playerData, 2);
            AddU16(playerData, 3);
            AddU8(playerData, 4);
            AddU64(playerData, 5);
            AddU32(playerData, 2);
            AddU8(playerData, 0x80);
            for (var i = 0; i < 2; ++i)
            {
                AddZeroGuid(playerData);
                AddU8(playerData, 1);
                if (modernPlayer)
                {
                    AddU8(playerData, 2);
                    AddU8(playerData, 3);
                }
                else
                    AddU32(playerData, 2);
                AddU16(playerData, 4);
                AddU16(playerData, 5);
                for (var j = 0; j < 4; ++j)
                    AddU32(playerData, 6);
                AddU8(playerData, 7);
                AddU8(playerData, 8);
                AddU32(playerData, 1);
                AddU32(playerData, 1);
                AddU32(playerData, 1);
                AddU32(playerData, 9);
                AddU32(playerData, 10);
                AddU32(playerData, 0x3f800000);
                AddU8(playerData, 11);
                AddU32(playerData, 12);
                AddU32(playerData, 13);
                for (var j = 0; j < 5; ++j)
                    AddU32(playerData, 14 + (uint)j);
                AddU32(playerData, 0x40000000);
                AddU8(playerData, i == 0 ? (byte)0xE0 : (byte)0x00);
                if (i == 0)
                {
                    AddU32(playerData, 20);
                    AddU32(playerData, 21);
                }
            }
            var playerPacket = MakePacket("test", playerData.ToArray());
            V340BattlegroundHandler.HandleCommentatorPlayerInfo(playerPacket);
            Assert.That(playerPacket.Position, Is.EqualTo(playerData.Count));

            Assert.That(HasRegisteredParser(typeof(V340QuestHandler), "HandleShowQuestCompletionText",
                Opcode.SMSG_SHOW_QUEST_COMPLETION_TEXT), Is.True);
            var questData = new List<byte>();
            AddU32(questData, 123);
            if (before341)
            {
                for (var i = 0; i < 4; ++i)
                    AddU32(questData, (uint)(10 + i));
                var legacyLengths = new[] { 2, 3, 4, 5, 6, 7 };
                AppendBits(questData,
                    ((uint)legacyLengths[0], 9), ((uint)legacyLengths[1], 12),
                    ((uint)legacyLengths[2], 10), ((uint)legacyLengths[3], 8),
                    ((uint)legacyLengths[4], 10), ((uint)legacyLengths[5], 8));
                foreach (var len in legacyLengths)
                    for (var j = 0; j < len; ++j)
                        AddU8(questData, (byte)('A' + j));
            }
            else
            {
                for (var i = 0; i < 5; ++i)
                    AddU32(questData, (uint)(10 + i));
                AddU32(questData, 2);
                var lengths = new[] { 2, 3, 4, 5, 6, 7 };
                AppendBits(questData,
                    ((uint)lengths[0], 9), ((uint)lengths[1], 12),
                    ((uint)lengths[2], 10), ((uint)lengths[3], 8),
                    ((uint)lengths[4], 10), ((uint)lengths[5], 8));
                for (var i = 0; i < 2; ++i)
                {
                    AddU32(questData, (uint)(30 + i));
                    AddU32(questData, (uint)(40 + i));
                    var textLength = (uint)(i + 2);
                    AddU8(questData, (byte)(textLength >> 4));
                    AddU8(questData, (byte)((textLength & 0xF) << 4));
                    for (var j = 0u; j < textLength; ++j)
                        AddU8(questData, (byte)('a' + j));
                }
                foreach (var len in lengths)
                    for (var j = 0; j < len; ++j)
                        AddU8(questData, (byte)('A' + j));
            }
            var questPacket = MakePacket("test", questData.ToArray());
            V340QuestHandler.HandleShowQuestCompletionText(questPacket);
            Assert.That(questPacket.Position, Is.EqualTo(questData.Count));
        }

        private static void AppendQueueSummaryStringsForTest(List<byte> data, uint len1, uint len2, uint len3)
        {
            for (var i = 0u; i < len1; ++i) data.Add((byte)('A' + i));
            for (var i = 0u; i < len2; ++i) data.Add((byte)('a' + i));
            for (var i = 0u; i < len3; ++i) data.Add((byte)('0' + i));
        }

        private static void AppendQueueSummaryNestedStandardForTest(List<byte> data)
        {
            AddU32(data, 1);
            AddU32(data, 0x3f800000);
            AddU32(data, 2);
            AddU32(data, 3);
            var len1 = 2u;
            var len2 = 3u;
            var len3 = 4u;
            var flags = new bool[7];
            flags[4] = true;
            AppendBits(data,
                (len1, 10), (len2, 11), (len3, 8),
                (flags[0] ? 1u : 0u, 1), (flags[1] ? 1u : 0u, 1), (flags[2] ? 1u : 0u, 1),
                (flags[3] ? 1u : 0u, 1), (flags[4] ? 1u : 0u, 1), (flags[5] ? 1u : 0u, 1),
                (flags[6] ? 1u : 0u, 1));
            AppendQueueSummaryStringsForTest(data, len1, len2, len3);
            AddU32(data, 99);
        }

        private static void AppendQueueSummaryNested343ForTest(List<byte> data)
        {
            AddU32(data, 1);
            AddU32(data, 0x3f800000);
            AddU32(data, 2);
            var len1 = 6u;
            var len2 = 3u;
            var len3 = 4u;
            AddU8(data, (byte)(len1 >> 2));
            var flags = new bool[10];
            flags[4] = true;
            flags[6] = true;
            flags[7] = true;
            flags[8] = true;
            flags[9] = true;
            AppendBits(data,
                (len1 & 3u, 2), (len2, 11), (len3, 8),
                (flags[0] ? 1u : 0u, 1), (flags[1] ? 1u : 0u, 1), (flags[2] ? 1u : 0u, 1),
                (flags[3] ? 1u : 0u, 1), (flags[4] ? 1u : 0u, 1), (flags[5] ? 1u : 0u, 1),
                (flags[6] ? 1u : 0u, 1), (flags[7] ? 1u : 0u, 1), (flags[8] ? 1u : 0u, 1),
                (flags[9] ? 1u : 0u, 1), (flags[8] ? 1u : 0u, 1));
            AppendQueueSummaryStringsForTest(data, len1, len2, len3);
            AddU32(data, 11);
            AddU32(data, 12);
            AddU8(data, 13);
            AddU8(data, 14);
        }

        private static void AppendQueueSummaryFloatList343ForTest(List<byte> data)
        {
            AddU32(data, 0x3f800000);
            AddU32(data, 0x40000000);
            AddU32(data, 1);
            AddU32(data, 5);
            AddU32(data, 0x40400000);
            AddU32(data, 6);
            AddU32(data, 7);
            AddU8(data, 0x80);
        }

        private static void AppendQueueSummaryNestedList344ForTest(List<byte> data)
        {
            AddU32(data, 0x3f800000);
            AddU32(data, 0x40000000);
            AddU32(data, 1);
            AddU32(data, 11);
            AddU32(data, 0x40400000);
            AddU32(data, 12);
            AddU32(data, 13);
            AddU8(data, 0x42);
            AddU8(data, 0x80);
        }

        private static void AppendQueueSummaryNested344ForTest(List<byte> data)
        {
            var len1 = 5u;
            var len2 = 3u;
            var len3 = 4u;
            var count = 1u;
            var flags = new bool[9];
            flags[4] = true;
            flags[5] = true;
            flags[6] = true;
            flags[7] = true;
            AppendBits(data,
                (count, 5), (len1, 10), (len2, 11), (len3, 8),
                (flags[0] ? 1u : 0u, 1), (flags[1] ? 1u : 0u, 1), (flags[2] ? 1u : 0u, 1),
                (flags[3] ? 1u : 0u, 1), (flags[4] ? 1u : 0u, 1), (flags[5] ? 1u : 0u, 1),
                (flags[6] ? 1u : 0u, 1), (flags[7] ? 1u : 0u, 1), (flags[8] ? 1u : 0u, 1));
            AppendQueueSummaryNestedList344ForTest(data);
            AddU32(data, 14);
            AddU32(data, 0x40800000);
            for (var i = 0u; i < count; ++i)
                AddU32(data, 15 + i);
            AppendQueueSummaryStringsForTest(data, len1, len2, len3);
            AddU32(data, 21);
            AddU32(data, 22);
            AddU32(data, 23);
            AddU8(data, 24);
        }

        private static void AppendQueueSummaryTag1ForTest(List<byte> data, bool legacy, bool v342, bool v343, bool modern, bool v345)
        {
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU32(data, 2);
            AddU64(data, 3);
            AddU8(data, 0x80);
            AddU32(data, 4);
            if (!legacy)
                AddU8(data, 5);
            for (var i = 0; i < 5; ++i)
                AddZeroGuid(data);
            for (var i = 0; i < 3; ++i)
                AddU32(data, 6 + (uint)i);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 7);
            AddU64(data, 8);
            AddU8(data, 9);
            AddZeroGuid(data);
            if (v343)
            {
                for (var i = 0; i < 7; ++i)
                {
                    AddU32(data, 10 + (uint)i);
                    AddU8(data, (byte)i);
                }
                AddU32(data, 11);
            }
            else if (modern)
            {
                for (var i = 0; i < 9; ++i)
                {
                    AddU32(data, 10 + (uint)i);
                    AddU8(data, (byte)i);
                }
                AddU8(data, 12);
                if (v345)
                    AddU8(data, 13);
            }
            for (var i = 0; i < 3; ++i)
                AddZeroGuid(data);
            if (legacy || v342)
            {
                AppendQueueSummaryNestedStandardForTest(data);
                AddU8(data, 0);
            }
            else if (v343)
            {
                AppendQueueSummaryNested343ForTest(data);
                AddU8(data, 0);
                AppendQueueSummaryFloatList343ForTest(data);
            }
            else
            {
                AppendQueueSummaryNested344ForTest(data);
                AddU8(data, 0);
                AppendQueueSummaryNestedList344ForTest(data);
            }
            AddZeroGuid(data);
            AddU8(data, 1);
            AddU8(data, 2);
            if (legacy)
            {
                AddU32(data, 3);
                AddU8(data, 4);
                AddU8(data, 5);
            }
            else
            {
                AddU8(data, 3);
                AddU32(data, 4);
                AddU8(data, 5);
                AddU8(data, 6);
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredQueueSummaryUpdateHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var legacy = (int)build < (int)ClientVersionBuild.V3_4_2_50063;
            var v342 = !legacy && (int)build < (int)ClientVersionBuild.V3_4_3_51666;
            var v343 = !legacy && !v342 && (int)build < (int)ClientVersionBuild.V3_4_4_59817;
            var modern = !legacy && !v342 && !v343;
            var v345 = (int)build >= (int)ClientVersionBuild.V3_4_5_61815;

            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleQueueSummaryUpdate",
                Opcode.SMSG_QUEUE_SUMMARY_UPDATE), Is.True);

            var data = new List<byte>();
            AddU64(data, 1);
            AddU64(data, 2);
            AddZeroGuid(data);
            AddZeroGuid(data);
            AddZeroGuid(data);
            if (legacy)
            {
                AddU32(data, 4);
                AddU8(data, 0xC0);
            }
            else if (v342 || v343)
            {
                AddU32(data, 3);
                AddU32(data, 4);
                AddU8(data, 0xC0);
            }
            else
            {
                AddU8(data, 7);
                AddU32(data, 4);
                AddU8(data, 0xC0);
            }

            // tag 0
            AddU8(data, 0x00);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 21);
            AddU32(data, 22);
            AddU8(data, 23);
            AddU8(data, 0xC0);

            // tag 1
            AddU8(data, 0x20);
            AppendQueueSummaryTag1ForTest(data, legacy, v342, v343, modern, v345);

            // tag 2
            AddU8(data, 0x40);
            AddU32(data, 31);
            AddU32(data, 32);
            AddU32(data, 33);
            AddU8(data, 34);
            AddU32(data, 35);
            AddU8(data, 0xE0);

            // tag 3: no payload
            AddU8(data, 0x60);

            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandleQueueSummaryUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredLiveRegionCharacterListAndDamageCalcHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var damageCalcModern = (int)build >= (int)ClientVersionBuild.V3_4_3_51666;

            Assert.That(HasRegisteredParser(typeof(V340AccountDataHandler), "HandleLiveRegionGetAccountCharacterListResult",
                Opcode.SMSG_LIVE_REGION_GET_ACCOUNT_CHARACTER_LIST_RESULT), Is.True);
            var liveData = new List<byte>();
            AddU32(liveData, 1);
            AddU32(liveData, 1);
            AddU8(liveData, 0x80);
            AddZeroGuid(liveData);
            AddZeroGuid(liveData);
            AddU32(liveData, 2);
            AddU8(liveData, 1);
            AddU8(liveData, 2);
            AddU8(liveData, 3);
            AddU8(liveData, 4);
            AddU64(liveData, 5);
            AddU32(liveData, 6);
            var liveLen1 = 2u;
            var liveLen2 = 3u;
            AppendBits(liveData, (liveLen1, 6), (liveLen2, 9));
            for (var i = 0u; i < liveLen1; ++i) AddU8(liveData, (byte)('A' + i));
            for (var i = 0u; i < liveLen2; ++i) AddU8(liveData, (byte)('a' + i));
            var livePacket = MakePacket("test", liveData.ToArray());
            V340AccountDataHandler.HandleLiveRegionGetAccountCharacterListResult(livePacket);
            Assert.That(livePacket.Position, Is.EqualTo(liveData.Count));

            Assert.That(HasRegisteredParser(typeof(V340CombatLogHandler), "HandleDamageCalcLog",
                Opcode.SMSG_DAMAGE_CALC_LOG), Is.True);
            var damageData = new List<byte>();
            AddZeroGuid(damageData);
            AddZeroGuid(damageData);
            AddU32(damageData, 1);
            AddU32(damageData, 2);
            if (!damageCalcModern)
            {
                AddU32(damageData, 1);
                var nameLength = 3u;
                AddU8(damageData, (byte)(nameLength << 3));
                AddU32(damageData, 3);
                AddU32(damageData, 0x3f800000);
                AddU32(damageData, 0x40000000);
                for (var i = 0u; i < nameLength; ++i)
                    AddU8(damageData, (byte)('X' + i));
            }
            else
            {
                AddU32(damageData, 2);
                // type 1 entry: String_2 length 3, String_1 length 2
                var len1 = 2u;
                var len2 = 3u;
                AddU8(damageData, (byte)((len1 << 3) | (1 << 2)));
                AddU8(damageData, (byte)(len2 >> 1));
                AddU8(damageData, (byte)(((len2 & 1) << 7) | 0x40));
                for (var i = 0u; i < len2; ++i)
                    AddU8(damageData, (byte)('a' + i));
                AddU32(damageData, 10);
                for (var i = 0u; i < len1; ++i)
                    AddU8(damageData, (byte)('A' + i));

                // type 0 entry: String_1 length 2, then three floats and one sub-entry
                AddU8(damageData, (byte)(len1 << 3));
                AddU32(damageData, 11);
                for (var i = 0u; i < len1; ++i)
                    AddU8(damageData, (byte)('B' + i));
                AddU32(damageData, 0x3f800000);
                AddU32(damageData, 0x40000000);
                AddU32(damageData, 0x40400000);
                AddU32(damageData, 1);
                AddZeroGuid(damageData);
                AddU32(damageData, 12);
                AddU32(damageData, 13);
                AddU32(damageData, 0x40800000);
            }
            var damagePacket = MakePacket("test", damageData.ToArray());
            V340CombatLogHandler.HandleDamageCalcLog(damagePacket);
            Assert.That(damagePacket.Position, Is.EqualTo(damageData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredGuildItemLootedNotifyHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var modernElementOrder = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;
            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleGuildItemLootedNotify",
                Opcode.SMSG_GUILD_ITEM_LOOTED_NOTIFY), Is.True);

            foreach (var hasExtra in new[] { false, true })
            {
                var data = new List<byte>();
                AddZeroGuid(data);
                AddU32(data, 1);
                var stringLength = 3u;
                AddU8(data, (byte)(stringLength << 2));
                AddU32(data, 2);
                AddU32(data, 3);
                AddU32(data, 4);
                AddU8(data, hasExtra ? (byte)0x80 : (byte)0x00);
                var count = 1u;
                AddU8(data, (byte)(count << 2));
                if (modernElementOrder)
                {
                    AddU8(data, 5);
                    AddU32(data, 6);
                }
                else
                {
                    AddU32(data, 6);
                    AddU8(data, 5);
                }
                if (hasExtra)
                {
                    AddU8(data, 7);
                    AddU32(data, 1);
                    AddU32(data, 8);
                }
                for (var i = 0u; i < stringLength; ++i)
                    AddU8(data, (byte)('A' + i));
                var packet = MakePacket("test", data.ToArray());
                V340GuildHandler.HandleGuildItemLootedNotify(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredConfirmPartyInviteHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var modern = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;
            Assert.That(HasRegisteredParser(typeof(V340GroupHandler), "HandleConfirmPartyInvite",
                Opcode.SMSG_CONFIRM_PARTY_INVITE), Is.True);

            var data = new List<byte>();
            AddZeroGuid(data);
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 11);
            AddU32(data, 12);
            AddU64(data, 13);
            AddU64(data, 14);
            AddU8(data, 15);
            AddU32(data, 16);
            AddU32(data, 17);
            if (modern)
            {
                AddU8(data, 18);
                AddU8(data, 19);
            }
            else
            {
                AddU32(data, 18);
                AddU8(data, 19);
            }

            var nameLength = 2u;
            var subNameLength = 3u;
            AppendBits(data,
                (nameLength, 9), (1u, 1), (0u, 1), (1u, 1));
            AppendBits(data,
                (subNameLength, 9), (1u, 1), (0u, 1));

            AddZeroGuid(data);
            AddU32(data, 20);
            AddU64(data, 21);
            if (modern)
            {
                AddU8(data, 22);
                AddU8(data, 23);
            }
            else
            {
                AddU32(data, 22);
                AddU8(data, 23);
            }
            for (var i = 0u; i < subNameLength; ++i)
                AddU8(data, (byte)('a' + i));
            for (var i = 0u; i < nameLength; ++i)
                AddU8(data, (byte)('A' + i));

            var packet = MakePacket("test", data.ToArray());
            V340GroupHandler.HandleConfirmPartyInvite(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredLfgListUpdateStatusHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var legacyNested = (int)build < (int)ClientVersionBuild.V3_4_3_51666;
            var v343Nested = !legacyNested && (int)build < (int)ClientVersionBuild.V3_4_4_59817;
            var modernNested = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListUpdateStatus",
                Opcode.SMSG_LFG_LIST_UPDATE_STATUS), Is.True);

            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU32(data, 2);
            AddU64(data, 3);
            AddU8(data, 0x80);
            AddU64(data, 4);
            AddU8(data, 5);
            if (legacyNested)
                AppendQueueSummaryNestedStandardForTest(data);
            else if (v343Nested)
                AppendQueueSummaryNested343ForTest(data);
            else
            {
                Assert.That(modernNested, Is.True);
                AppendQueueSummaryNested344ForTest(data);
            }
            AddU8(data, 0x80);

            var packet = MakePacket("test", data.ToArray());
            V340LfgHandler.HandleLfgListUpdateStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        private static void AppendEncounterStartNested50ForTest(List<byte> data, bool includeChild)
        {
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, includeChild ? 1u : 0u);
            AddU32(data, 1);
            AddU32(data, 1);
            if (includeChild)
                AddU32(data, 3);
            AddU32(data, 4);
            if (includeChild)
            {
                AddU32(data, 5);
                AddU32(data, 6);
                AddU32(data, 0);
                AddU32(data, 0);
                AddU32(data, 0);
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_45772)]
        [TestCase(ClientVersionBuild.V3_4_0_45854)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredEncounterStartHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var early = (int)build < (int)ClientVersionBuild.V3_4_0_45854;
            var modern = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340InstanceHandler), "HandleEncounterStart",
                Opcode.SMSG_ENCOUNTER_START), Is.True);

            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU32(data, 1);

            AddZeroGuid(data);
            AddU8(data, 4);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 1);
            for (var i = 0; i < 5; ++i)
                AddU32(data, (uint)(10 + i));
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 5);
            AddU32(data, 6);
            AddU32(data, 1);
            if (!early)
                AddU32(data, 1);
            AddU32(data, 8);
            AddU32(data, 9);
            AddZeroGuid(data);
            AddU32(data, 10);
            if (modern)
                AddU32(data, 11);
            if (!early)
                AddU32(data, 12);
            AppendEncounterStartNested50ForTest(data, true);

            AddU8(data, 0xC0);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 13);
            AddU16(data, 14);
            AddU8(data, 15);
            AddU32(data, 16);
            AddU8(data, 17);
            AddU8(data, 18);

            AddU32(data, 19);
            AddU32(data, 20);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 21);
            AddU32(data, 22);
            AddU32(data, 23);
            AddU32(data, 24);
            AddU32(data, 25);
            AddU32(data, 26);

            var packet = MakePacket("test", data.ToArray());
            V340InstanceHandler.HandleEncounterStart(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredLfgListSearchResultsHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var legacy = (int)build < (int)ClientVersionBuild.V3_4_2_50063;
            var v342 = !legacy && (int)build < (int)ClientVersionBuild.V3_4_3_51666;
            var v343 = !legacy && !v342 && (int)build < (int)ClientVersionBuild.V3_4_4_59817;
            var modern = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;
            var v345 = (int)build >= (int)ClientVersionBuild.V3_4_5_61815;

            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListSearchResults",
                Opcode.SMSG_LFG_LIST_SEARCH_RESULTS), Is.True);

            var data = new List<byte>();
            AddU16(data, 1);
            AddU32(data, 1);
            AppendQueueSummaryTag1ForTest(data, legacy, v342, v343, modern, v345);

            var packet = MakePacket("test", data.ToArray());
            V340LfgHandler.HandleLfgListSearchResults(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        private static void AppendIslandItemInstanceForTest(List<byte> data, bool modern)
        {
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU8(data, 0x80); // HasItemBonus
            AddU8(data, 0x04); // modification count 1 (6 bits)
            if (modern)
            {
                AddU8(data, 4);
                AddU32(data, 5);
            }
            else
            {
                AddU32(data, 5);
                AddU8(data, 4);
            }
            AddU8(data, 6);
            AddU32(data, 1);
            AddU32(data, 7);
        }

        private static void AppendIslandInspectItemForTest(List<byte> data, bool modern)
        {
            AddZeroGuid(data);
            AddU8(data, 1);
            AddU32(data, 1);
            AddU32(data, 1);
            AddU32(data, 2);
            AppendIslandItemInstanceForTest(data, modern);
            AppendBits(data, (1u, 1), (1u, 4), (1u, 2)); // usable, 1 enchant, 1 gem
            AddU32(data, 3);
            AddU32(data, 4);
            AddU32(data, 5);
            AddU8(data, 0x80); // slot unlocked
            AddU32(data, 6);
            AddU8(data, 7);
            AddU8(data, 8);
            AppendIslandItemInstanceForTest(data, modern);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredIslandCompleteHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var modern = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340IslandHandler), "HandleIslandComplete",
                Opcode.SMSG_ISLAND_COMPLETE), Is.True);

            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 1);
            AddZeroGuid(data);
            AddU32(data, 3);
            AddU32(data, 1);
            AppendBits(data, (2u, 6)); // name length
            AddU8(data, 1);
            AddU8(data, 2);
            AddU8(data, 3);
            AddU32(data, 1);
            AddU8(data, (byte)'A');
            AddU8(data, (byte)'B');
            AddU32(data, 4);
            AddU32(data, 5);
            AppendIslandInspectItemForTest(data, modern);

            var packet = MakePacket("test", data.ToArray());
            V340IslandHandler.HandleIslandComplete(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        private static void AppendMovementStatsForTest(List<byte> data, bool modern)
        {
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU32(data, 4);
            for (var i = 0; i < 4; ++i)
                AddU32(data, 0);
            AddU32(data, 0);
            AddU32(data, 0);
            AddU32(data, 0);
            AddU32(data, 0);
            AddU8(data, 0);
            if (modern)
                AddU8(data, 0);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredInertiaMovementHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var before341 = (int)build <= (int)ClientVersionBuild.V3_4_0_47168;
            var modern = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMoveApplyMovementInertia",
                Opcode.SMSG_MOVE_APPLY_INERTIA), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMoveRemoveMovementInertia",
                Opcode.SMSG_MOVE_REMOVE_INERTIA), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMoveUpdateApplyMovementInertia",
                Opcode.SMSG_MOVE_UPDATE_APPLY_INERTIA), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMoveUpdateRemoveMovementInertia",
                Opcode.SMSG_MOVE_UPDATE_REMOVE_INERTIA), Is.True);

            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            if (before341)
                AddZeroGuid(data);
            else
                AddU32(data, 2);
            AddU32(data, 3);
            var packet = MakePacket("test", data.ToArray());
            V340MovementHandler.HandleMoveApplyMovementInertia(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));

            data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            if (before341)
                AddZeroGuid(data);
            else
                AddU32(data, 2);
            packet = MakePacket("test", data.ToArray());
            V340MovementHandler.HandleMoveRemoveMovementInertia(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));

            data = new List<byte>();
            AppendMovementStatsForTest(data, modern);
            if (before341)
                AddZeroGuid(data);
            else
                AddU32(data, 2);
            AddU32(data, 3);
            packet = MakePacket("test", data.ToArray());
            V340MovementHandler.HandleMoveUpdateApplyMovementInertia(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));

            data = new List<byte>();
            AppendMovementStatsForTest(data, modern);
            if (before341)
                AddZeroGuid(data);
            else
                AddU32(data, 2);
            packet = MakePacket("test", data.ToArray());
            V340MovementHandler.HandleMoveUpdateRemoveMovementInertia(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }
        private static void AppendLfgListSearchUpdateJoinForTest(List<byte> data, ClientVersionBuild build, bool full)
        {
            var before343 = (int)build < (int)ClientVersionBuild.V3_4_3_51666;
            var before344 = (int)build < (int)ClientVersionBuild.V3_4_4_59817;
            var nameLength = full ? 2u : 0u;
            var commentLength = full ? 3u : 0u;
            var voiceLength = full ? 4u : 0u;

            if (before343)
            {
                AddU32(data, full ? 1u : 0u);
                AddU32(data, 0);
                AddU32(data, 0);
                if (full)
                    AddU32(data, 1);

                var fields = new List<(uint Value, int Bits)>
                {
                    (nameLength, 10), (commentLength, 11), (voiceLength, 8),
                    (full ? 1u : 0u, 1), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1),
                    (full ? 1u : 0u, 1), (full ? 1u : 0u, 1)
                };
                if (full)
                    fields.Add((1u, 1));
                AppendBits(data, fields.ToArray());
            }
            else if (before344)
            {
                AddU32(data, 0);
                AddU32(data, 0);
                AddU32(data, 0);
                var fields = new List<(uint Value, int Bits)>
                {
                    (nameLength, 10), (commentLength, 11), (voiceLength, 8),
                    (full ? 1u : 0u, 4),
                    (full ? 1u : 0u, 1), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1),
                    (full ? 1u : 0u, 1), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1)
                };
                if (full)
                    fields.Add((1u, 1));
                AppendBits(data, fields.ToArray());
            }
            else
            {
                var fields = new List<(uint Value, int Bits)>
                {
                    (full ? 1u : 0u, 5), (nameLength, 10), (commentLength, 11), (voiceLength, 8),
                    (full ? 1u : 0u, 4),
                    (full ? 1u : 0u, 1), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1),
                    (full ? 1u : 0u, 1), (full ? 1u : 0u, 1)
                };
                AppendBits(data, fields.ToArray());

                AddU32(data, 0);
                AddU32(data, 0);
                AddU32(data, full ? 1u : 0u);
                if (full)
                {
                    AddU32(data, 1);
                    AddU32(data, 0);
                    AddU32(data, 2);
                    AddU32(data, 3);
                    AddU8(data, 4);
                    AddU8(data, 0x80);
                }

                AddU32(data, 0);
                AddU32(data, 0);
                if (full)
                    AddU32(data, 1);
            }

            for (var i = 0u; i < nameLength; ++i)
                AddU8(data, (byte)('a' + i));
            for (var i = 0u; i < commentLength; ++i)
                AddU8(data, (byte)('A' + i));
            for (var i = 0u; i < voiceLength; ++i)
                AddU8(data, (byte)('0' + i));

            if (!full)
                return;

            if (before343)
            {
                AddU32(data, 1);
            }
            else if (before344)
            {
                AddU32(data, 1);
                AddU32(data, 2);
                AddU32(data, 3);
                AddU8(data, 4);
                AddU8(data, 5);
            }
            else
            {
                AddU32(data, 1);
                AddU32(data, 2);
                AddU32(data, 3);
                AddU8(data, 4);
            }
        }

        private static void AppendLfgListSearchUpdateEntryForTest(List<byte> data, ClientVersionBuild build, bool full)
        {
            var before342 = (int)build < (int)ClientVersionBuild.V3_4_2_50063;
            var before344 = (int)build < (int)ClientVersionBuild.V3_4_4_59817;
            var v345 = (int)build >= (int)ClientVersionBuild.V3_4_5_61815;

            AddZeroGuid(data);
            AddU32(data, 1);
            AddU32(data, 2);
            AddU64(data, 3);
            AddU8(data, 0x80);
            AddU32(data, 4);
            AddU32(data, full ? 1u : 0u);
            if (v345)
                AddU8(data, 5);

            if (before344)
            {
                var fields = new List<(uint Value, int Bits)>
                {
                    (full ? 1u : 0u, 1), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1),
                    (full ? 1u : 0u, 1), (0u, 2), (full ? 1u : 0u, 1),
                    (full ? 1u : 0u, 1), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1),
                    (0u, 5), (0u, 5)
                };
                if (full)
                    fields.Add((1u, 1));
                AppendBits(data, fields.ToArray());
            }
            else
            {
                var fields = new List<(uint Value, int Bits)>
                {
                    (full ? 1u : 0u, 1), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1),
                    (0u, 2), (full ? 1u : 0u, 1), (full ? 1u : 0u, 1),
                    (full ? 1u : 0u, 1), (full ? 1u : 0u, 1),
                    (0u, 6), (0u, 3)
                };
                if (full)
                    fields.Add((1u, 1));
                AppendBits(data, fields.ToArray());
            }

            AppendLfgListSearchUpdateJoinForTest(data, build, full);

            if (before344)
            {
                if (full)
                {
                    AddZeroGuid(data);
                    AddU32(data, 1);
                    AddU32(data, 2);
                    AddU32(data, 3);
                    AddZeroGuid(data);
                    AddZeroGuid(data);
                    AddZeroGuid(data);
                    AddZeroGuid(data);
                }
            }
            else
            {
                if (full)
                {
                    AddZeroGuid(data);
                    AddU32(data, 1);
                    AddU32(data, 2);
                    AddZeroGuid(data);
                    AddZeroGuid(data);
                    AddZeroGuid(data);
                    AddZeroGuid(data);
                }
            }

            if (!full)
                return;

            AddZeroGuid(data);
            if (before342)
            {
                AddU8(data, 1);
                AddU8(data, 2);
                AddU32(data, 3);
                AddU8(data, 4);
                AddU8(data, 0x80);
            }
            else
            {
                AddU8(data, 1);
                AddU8(data, 2);
                AddU8(data, 3);
                AddU32(data, 4);
                AddU8(data, 5);
                AddU8(data, 0x80);
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredLfgListSearchResultsUpdateHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListSearchResultsUpdate",
                Opcode.SMSG_LFG_LIST_SEARCH_RESULTS_UPDATE), Is.True);

            foreach (var full in new[] { false, true })
            {
                var data = new List<byte>();
                AddU32(data, 1);
                AppendLfgListSearchUpdateEntryForTest(data, build, full);

                var packet = MakePacket("test", data.ToArray());
                V340LfgHandler.HandleLfgListSearchResultsUpdate(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Count));
            }
        }


        private static void AppendTreasurePickerItemForTest(List<byte> data, bool modern)
        {
            AppendIslandItemInstanceForTest(data, modern);
            AddU32(data, 42);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredTreasurePickerResponseHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var modern = (int)build >= (int)ClientVersionBuild.V3_4_4_59817;

            Assert.That(HasRegisteredParser(typeof(V340QuestHandler), "HandleTreasurePickerResponse",
                Opcode.SMSG_TREASURE_PICKER_RESPONSE), Is.True);

            foreach (var full in new[] { false, true })
            {
                var data = new List<byte>();
                AddU32(data, 1);
                AddU32(data, 2);
                AddU32(data, full ? 1u : 0u);
                AddU32(data, full ? 1u : 0u);
                AddU64(data, 3);
                AddU32(data, full ? 1u : 0u);
                AddU32(data, 4);

                if (full)
                {
                    AddU32(data, 5);
                    AddU32(data, 6);
                }

                if (modern)
                    AddU8(data, full ? (byte)0x80 : (byte)0);

                if (full)
                    AppendTreasurePickerItemForTest(data, modern);

                if (full)
                {
                    AddU32(data, 1);
                    AddU32(data, 1);
                    AddU64(data, 7);
                    AddU32(data, 8);
                    AddU32(data, 9);
                    AddU8(data, 0x80);
                    AppendTreasurePickerItemForTest(data, modern);
                }

                var packet = MakePacket("test", data.ToArray());
                V340QuestHandler.HandleTreasurePickerResponse(packet);
                Assert.That(packet.Position, Is.EqualTo(data.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestRestoredLfGuildPostHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleLFGuildPost",
                Opcode.SMSG_LF_GUILD_POST), Is.True);

            var empty = new List<byte> { 0 };
            var emptyPacket = MakePacket("test", empty.ToArray());
            V340GuildHandler.HandleLFGuildPost(emptyPacket);
            Assert.That(emptyPacket.Position, Is.EqualTo(empty.Count));

            var data = new List<byte> { 0x80 };
            AppendBits(data, (1u, 1), (3u, 10));
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU32(data, 4);
            AddU64(data, 5);
            AddU8(data, (byte)'A');
            AddU8(data, (byte)'B');
            AddU8(data, (byte)'C');

            var packet = MakePacket("test", data.ToArray());
            V340GuildHandler.HandleLFGuildPost(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        private static List<byte> AddCliRideTicket(List<byte> data)
        {
            AddZeroGuid(data); // RequesterGuid PackedGuid128 (zero masks)
            AddU32(data, 1);   // Id
            AddU32(data, 2);   // Type
            AddU64(data, 3);   // Time
            AppendBits(data, (1u, 1)); // Unknown925
            return data;
        }

        private static List<byte> AddBattlefieldStatusHeader(List<byte> data, uint queueIdCount)
        {
            AddCliRideTicket(data);
            AddU32(data, queueIdCount);
            AddU8(data, 1); // RangeMin
            AddU8(data, 2); // RangeMax
            AddU8(data, 3); // TeamSize
            AddU32(data, 4); // InstanceID
            for (var i = 0u; i < queueIdCount; ++i)
                AddU64(data, 100 + i);
            AppendBits(data, (1u, 1), (1u, 1)); // RegisteredMatch, TournamentRules
            return data;
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredBattlefieldStatusGroupProposalFailedHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler),
                "HandleBattlefieldStatus_GroupProposalFailed",
                Opcode.SMSG_BATTLEFIELD_STATUS_GROUP_PROPOSAL_FAILED), Is.True);

            var data = new List<byte>();
            AddBattlefieldStatusHeader(data, 2);
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_5_61815))
            {
                // 3.4.5+ trailing helper: nine bytes first, then the bit byte.
                for (var i = 0; i < 9; ++i)
                    AddU8(data, (byte)(i + 1));
                AddU8(data, 0x80);
            }
            else
            {
                // 3.4.0-3.4.4 trailing helper: bit byte first, then nine bytes.
                AddU8(data, 0x80);
                for (var i = 0; i < 9; ++i)
                    AddU8(data, (byte)(i + 1));
            }

            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandleBattlefieldStatus_GroupProposalFailed(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredBattlefieldStatusWaitForGroupsHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler),
                "HandleBattlefieldStatusWaitForGroups",
                Opcode.SMSG_BATTLEFIELD_STATUS_WAIT_FOR_GROUPS), Is.True);

            var data = new List<byte>();
            AddBattlefieldStatusHeader(data, 1);
            AddU32(data, 5); // Mapid
            AddU32(data, 6); // Timeout
            for (var i = 0; i < 2; ++i)
            {
                AddU8(data, (byte)(7 + i)); // TotalPlayers
                AddU8(data, (byte)(9 + i)); // AwaitingPlayers
            }

            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_5_61815))
            {
                // 3.4.5+ trailing helper: nine bytes first, then the bit byte.
                for (var i = 0; i < 3; ++i)
                {
                    AddU8(data, (byte)(20 + i)); // UnkByte_1
                    AddU8(data, (byte)(30 + i)); // UnkByte_2
                    AddU8(data, (byte)(40 + i)); // UnkByte_3
                }
                AddU8(data, 0x80); // UnkBool bit byte
            }
            else
            {
                // 3.4.0-3.4.4 trailing helper: bit byte first, then nine bytes.
                AddU8(data, 0x80); // UnkBool bit byte
                for (var i = 0; i < 3; ++i)
                {
                    AddU8(data, (byte)(20 + i)); // UnkByte_1
                    AddU8(data, (byte)(30 + i)); // UnkByte_2
                    AddU8(data, (byte)(40 + i)); // UnkByte_3
                }
            }

            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandleBattlefieldStatusWaitForGroups(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredBattlefieldStatusFamilyHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var is344Plus = build == ClientVersionBuild.V3_4_4_59817
                || build == ClientVersionBuild.V3_4_4_61581
                || build == ClientVersionBuild.V3_4_5_61815
                || build == ClientVersionBuild.V3_4_5_63697;

            // Identical-schema handlers now cover every 3.4.x build.
            foreach (var (method, opcode) in new[]
            {
                ("HandleBattlefieldStatus_None", Opcode.SMSG_BATTLEFIELD_STATUS_NONE),
                ("HandleBattlefieldStatus_Failed", Opcode.SMSG_BATTLEFIELD_STATUS_FAILED),
                ("HandleBattlefieldStatus_NeedConfirmation", Opcode.SMSG_BATTLEFIELD_STATUS_NEED_CONFIRMATION),
                ("HandleBattlefieldStatus_Queued", Opcode.SMSG_BATTLEFIELD_STATUS_QUEUED),
            })
                Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), method, opcode), Is.True);

            // ACTIVE splits at 3.4.4: three-bit tail below, ArenaFaction byte + two bits above.
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleBattlefieldStatus_Active340",
                Opcode.SMSG_BATTLEFIELD_STATUS_ACTIVE), Is.EqualTo(!is344Plus));
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandleBattlefieldStatus_Active",
                Opcode.SMSG_BATTLEFIELD_STATUS_ACTIVE), Is.EqualTo(is344Plus));

            var none = AddCliRideTicket(new List<byte>());
            var nonePacket = MakePacket("test", none.ToArray());
            V340BattlegroundHandler.HandleBattlefieldStatus_None(nonePacket);
            Assert.That(nonePacket.Position, Is.EqualTo(none.Count));

            var failed = AddCliRideTicket(new List<byte>());
            AddU64(failed, 5);  // PackedBattlegroundQueueTypeID
            AddU32(failed, 6);  // Reason
            AddZeroGuid(failed); // ClientID
            var failedPacket = MakePacket("test", failed.ToArray());
            V340BattlegroundHandler.HandleBattlefieldStatus_Failed(failedPacket);
            Assert.That(failedPacket.Position, Is.EqualTo(failed.Count));

            var confirm = AddBattlefieldStatusHeader(new List<byte>(), 1);
            AddU32(confirm, 7); // Mapid
            AddU32(confirm, 8); // Timeout
            AddU8(confirm, 9);  // Role
            var confirmPacket = MakePacket("test", confirm.ToArray());
            V340BattlegroundHandler.HandleBattlefieldStatus_NeedConfirmation(confirmPacket);
            Assert.That(confirmPacket.Position, Is.EqualTo(confirm.Count));

            var queued = AddBattlefieldStatusHeader(new List<byte>(), 1);
            AddU32(queued, 10); // AverageWaitTime
            AddU32(queued, 11); // WaitTime
            AddU32(queued, 12); // Unused920
            AppendBits(queued, (1u, 1), (1u, 1), (1u, 1)); // AsGroup, EligibleForMatchmaking, SuspendedQueue
            var queuedPacket = MakePacket("test", queued.ToArray());
            V340BattlegroundHandler.HandleBattlefieldStatus_Queued(queuedPacket);
            Assert.That(queuedPacket.Position, Is.EqualTo(queued.Count));

            var active = AddBattlefieldStatusHeader(new List<byte>(), 1);
            AddU32(active, 13); // Mapid
            AddU32(active, 14); // ShutdownTimer
            AddU32(active, 15); // StartTimer
            if (is344Plus)
            {
                AddU8(active, 16); // ArenaFaction
                AppendBits(active, (1u, 1), (1u, 1)); // LeftEarly, IsInBrawl
                var activePacket = MakePacket("test", active.ToArray());
                V340BattlegroundHandler.HandleBattlefieldStatus_Active(activePacket);
                Assert.That(activePacket.Position, Is.EqualTo(active.Count));
            }
            else
            {
                AppendBits(active, (1u, 1), (1u, 1), (1u, 1)); // three-bit tail
                var activePacket = MakePacket("test", active.ToArray());
                V340BattlegroundHandler.HandleBattlefieldStatus_Active340(activePacket);
                Assert.That(activePacket.Position, Is.EqualTo(active.Count));
            }
        }

        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredMoveAddImpulseHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMoveAddImpulse",
                Opcode.SMSG_MOVE_ADD_IMPULSE), Is.True);

            // PackedGuid128 (zero masks) + UInt32 + 3 x Single.
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            AddU32(data, 4);

            var packet = MakePacket("test", data.ToArray());
            V340MovementHandler.HandleMoveAddImpulse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        public void TestMoveAddImpulseNotRegisteredOn340(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // The packet has no 3.4.0 binary case and no V3_4_0_45166 opcode
            // mapping; registration starts at V3_4_1_47014.
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMoveAddImpulse",
                Opcode.SMSG_MOVE_ADD_IMPULSE), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredAreaTriggerPlaySpellVisualHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340AreaTriggerHandler), "HandleAreaTriggerPlaySpellVisual",
                Opcode.SMSG_AREA_TRIGGER_PLAY_SPELL_VISUAL), Is.True);

            // PackedGuid128 (zero masks) + UInt32 SpellVisualID.
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 7);

            var packet = MakePacket("test", data.ToArray());
            V340AreaTriggerHandler.HandleAreaTriggerPlaySpellVisual(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestRestoredRafActivityStateChangedHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340RafHandler), "HandleRafActivityStateChanged",
                Opcode.SMSG_RAF_ACTIVITY_STATE_CHANGED), Is.True);

            // UInt32 Count + Count x (bit-flag byte + UInt64 + UInt32).
            var data = new List<byte>();
            AddU32(data, 2);
            for (var i = 0; i < 2; ++i)
            {
                AddU8(data, 0x80);
                AddU64(data, 100 + (ulong)i);
                AddU32(data, (uint)(200 + i));
            }

            var packet = MakePacket("test", data.ToArray());
            V340RafHandler.HandleRafActivityStateChanged(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRafActivityStateChangedNotRegisteredOn344Plus(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // Removed from the 3.4.4/3.4.5 tables and binaries.
            Assert.That(HasRegisteredParser(typeof(V340RafHandler), "HandleRafActivityStateChanged",
                Opcode.SMSG_RAF_ACTIVITY_STATE_CHANGED), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredGuildHardcoreMemberDeathHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleGuildHardcoreMemberDeath",
                Opcode.SMSG_GUILD_HARDCORE_MEMBER_DEATH), Is.True);

            var data = new List<byte>();
            AddZeroGuid(data);
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_3_51666))
            {
                AddU32(data, 1);
                AddU32(data, 2);
                AddU32(data, 3);
                AddU8(data, 0xC0); // bit7 -> Guid, bit6 -> Byte
                AddZeroGuid(data);
                AddU8(data, 4);
            }

            var packet = MakePacket("test", data.ToArray());
            V340GuildHandler.HandleGuildHardcoreMemberDeath(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        public void TestGuildHardcoreMemberDeathNotRegisteredOn341(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // The 0x29BD slot in 3.4.0/3.4.1 is SMSG_GUILD_MEMBER_RECIPES;
            // GHMD registration starts at V3_4_2_50063.
            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleGuildHardcoreMemberDeath",
                Opcode.SMSG_GUILD_HARDCORE_MEMBER_DEATH), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestRestoredForceAnimationsHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleForceAnimations",
                Opcode.SMSG_FORCE_ANIMATIONS), Is.True);

            // PackedGuid128 + count1 + count2 + UInt32 + Single + Byte
            // + count1 x UInt32 + count2 x Byte.
            var data = new List<byte>();
            AddZeroGuid(data);
            AddU32(data, 2); // UnkUInt32Count
            AddU32(data, 1); // UnkByteCount
            AddU32(data, 3);
            AddU32(data, 4); // Single bits
            AddU8(data, 5);
            AddU32(data, 6);
            AddU32(data, 7);
            AddU8(data, 8);

            var packet = MakePacket("test", data.ToArray());
            V340MiscellaneousHandler.HandleForceAnimations(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestForceAnimationsNotRegisteredOn344(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // Removed from the 3.4.4/3.4.5 tables and binaries (no case at
            // 0x274E/0x2754/0x2752).
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleForceAnimations",
                Opcode.SMSG_FORCE_ANIMATIONS), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestRestoredExternalTransactionIdGeneratedHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleExternalTransactionIdGenerated",
                Opcode.SMSG_EXTERNAL_TRANSACTION_ID_GENERATED), Is.True);

            // Byte with the length in bits 1-7 (byte >> 1), then that many
            // raw bytes; opcode shifts per patch (0x287B/0x2881/0x287F/0x2879).
            var data = new List<byte>();
            AddU8(data, 0x06); // length 3
            data.AddRange(new byte[] { 1, 2, 3 });
            var packet = MakePacket("test", data.ToArray());
            V340MiscellaneousHandler.HandleExternalTransactionIdGenerated(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestExternalTransactionIdGeneratedNotRegisteredOn344(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // Absent from the 3.4.4/3.4.5 tables and binaries (raw probes of
            // 0x287B/0x2881/0x287F/0x2879 find no case).
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleExternalTransactionIdGenerated",
                Opcode.SMSG_EXTERNAL_TRANSACTION_ID_GENERATED), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestRestoredItemInteractionCompleteHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340ItemHandler), "HandleItemInteractionComplete",
                Opcode.SMSG_ITEM_INTERACTION_COMPLETE), Is.True);

            // One byte; the client stores the top three bits (byte >> 5);
            // opcode shifts per patch (0x2873/0x2879/0x2877/0x2871).
            var data = new List<byte>();
            AddU8(data, 0xA0); // bit 7 set -> stored value 5
            var packet = MakePacket("test", data.ToArray());
            V340ItemHandler.HandleItemInteractionComplete(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestItemInteractionCompleteNotRegisteredOn344(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // Absent from the 3.4.4/3.4.5 tables and binaries (raw probes of
            // 0x2873/0x2879/0x2877/0x2871 find no case).
            Assert.That(HasRegisteredParser(typeof(V340ItemHandler), "HandleItemInteractionComplete",
                Opcode.SMSG_ITEM_INTERACTION_COMPLETE), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestRestoredLiveRegionKeyBindingsCopyResultHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340AccountDataHandler), "HandleLiveRegionKeyBindingsCopyResult",
                Opcode.SMSG_LIVE_REGION_KEY_BINDINGS_COPY_RESULT), Is.True);

            // Shares the account restore / character copy parser in
            // 3.4.0-3.4.3 (parser [addr]): result-flag byte then UInt32.
            var data = new List<byte>();
            AddU8(data, 0x80); // bit 7 result flag
            AddU32(data, 1);
            var packet = MakePacket("test", data.ToArray());
            V340AccountDataHandler.HandleLiveRegionKeyBindingsCopyResult(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestLiveRegionKeyBindingsCopyResultNotRegisteredOn344(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // Absent from the 3.4.4/3.4.5 tables and binaries (raw probes of
            // 0x276F/0x2775/0x2773 find no case).
            Assert.That(HasRegisteredParser(typeof(V340AccountDataHandler), "HandleLiveRegionKeyBindingsCopyResult",
                Opcode.SMSG_LIVE_REGION_KEY_BINDINGS_COPY_RESULT), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        public void TestRestoredUpdateWeeklySpellUsageHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340SpellHandler), "HandleUpdateWeeklySpellUsage",
                Opcode.SMSG_UPDATE_WEEKLY_SPELL_USAGE), Is.True);

            // UInt32 then byte (parsers [addr]/[addr]/[addr]/
            // [addr] read in that order).
            var data = new List<byte>();
            AddU32(data, 1);
            AddU8(data, 2);
            var packet = MakePacket("test", data.ToArray());
            V340SpellHandler.HandleUpdateWeeklySpellUsage(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestUpdateWeeklySpellUsageNotRegisteredOn342(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // The name leaves the tables at 3.4.2; the 0x2C19 slot in
            // 3.4.2/3.4.3 carries a different, unmapped packet and no case
            // exists in the 3.4.4/3.4.5 binaries.
            Assert.That(HasRegisteredParser(typeof(V340SpellHandler), "HandleUpdateWeeklySpellUsage",
                Opcode.SMSG_UPDATE_WEEKLY_SPELL_USAGE), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredWowLabsPartyErrorHandler(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleWowLabsPartyError",
                Opcode.SMSG_WOW_LABS_PARTY_ERROR), Is.True);

            // One byte; the client stores the top four bits (byte >> 4).
            // Opcode shifts at 3.4.5 (0x3C0327 -> 0x3C0328).
            var data = new List<byte>();
            AddU8(data, 0x10); // bit 4 set -> stored value 1
            var packet = MakePacket("test", data.ToArray());
            V340MiscellaneousHandler.HandleWowLabsPartyError(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestWowLabsPartyErrorNotRegisteredBefore344(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // First binary case appears at 3.4.4 (0x3C0327).
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleWowLabsPartyError",
                Opcode.SMSG_WOW_LABS_PARTY_ERROR), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        public void TestRestoredWowLabsSetPredictionCircleHandler344(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleWowLabsSetPredictionCircle",
                Opcode.SMSG_WOW_LABS_SET_PREDICTION_CIRCLE), Is.True);

            // 3.4.4 (parser [addr]): three UInt32 then a Single
            // (fourth value loaded via movss).
            var data = new List<byte>();
            AddU32(data, 1);
            AddU32(data, 2);
            AddU32(data, 3);
            data.AddRange(BitConverter.GetBytes(0.5f));
            var packet = MakePacket("test", data.ToArray());
            V340MiscellaneousHandler.HandleWowLabsSetPredictionCircle(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredWowLabsSetPredictionCircleHandler345(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleWowLabsSetPredictionCircle",
                Opcode.SMSG_WOW_LABS_SET_PREDICTION_CIRCLE), Is.True);

            // 3.4.5 (parser [addr]): raw remaining-bytes wrapper.
            var data = new List<byte>();
            AddU32(data, 1);
            AddU8(data, 2);
            var packet = MakePacket("test", data.ToArray());
            V340MiscellaneousHandler.HandleWowLabsSetPredictionCircle(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestWowLabsSetPredictionCircleNotRegisteredBefore344(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // First binary case appears at 3.4.4 (0x3C0320).
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleWowLabsSetPredictionCircle",
                Opcode.SMSG_WOW_LABS_SET_PREDICTION_CIRCLE), Is.False);
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestRestoredHighRange344MovementHandlers(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            // MoverGUID + SequenceIndex (binary: PG + Int32, no movss).
            var indexOpcodes = new[]
            {
                Opcode.SMSG_MOVE_SET_CANNOT_SWIM, Opcode.SMSG_MOVE_UNSET_CANNOT_SWIM,
                Opcode.SMSG_MOVE_SET_CAN_ADV_FLY, Opcode.SMSG_MOVE_UNSET_CAN_ADV_FLY,
                Opcode.SMSG_MOVE_ENABLE_FULL_SPEED_TURNING, Opcode.SMSG_MOVE_DISABLE_FULL_SPEED_TURNING,
                Opcode.SMSG_MOVE_UNSET_CAN_DRIVE,
            };
            foreach (var opcode in indexOpcodes)
                Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMovementIndex", opcode), Is.True);
            var indexData = new List<byte>();
            AddZeroGuid(indexData);
            AddU32(indexData, 1);
            var indexPacket = MakePacket("test", indexData.ToArray());
            V340MovementHandler.HandleMovementIndex(indexPacket);
            Assert.That(indexPacket.Position, Is.EqualTo(indexData.Count));

            // MoverGUID + SequenceIndex + Single (movss-verified at
            // AIR_FRICTION [addr] and LAUNCH_SPEED_COEFFICIENT
            // [addr] on 3.4.4).
            var speedOpcodes = new[]
            {
                Opcode.SMSG_MOVE_SET_ADV_FLYING_AIR_FRICTION, Opcode.SMSG_MOVE_SET_ADV_FLYING_MAX_VEL,
                Opcode.SMSG_MOVE_SET_ADV_FLYING_LIFT_COEFFICIENT, Opcode.SMSG_MOVE_SET_ADV_FLYING_DOUBLE_JUMP_VEL_MOD,
                Opcode.SMSG_MOVE_SET_ADV_FLYING_GLIDE_START_MIN_HEIGHT, Opcode.SMSG_MOVE_SET_ADV_FLYING_ADD_IMPULSE_MAX_SPEED,
                Opcode.SMSG_MOVE_SET_ADV_FLYING_SURFACE_FRICTION, Opcode.SMSG_MOVE_SET_ADV_FLYING_OVER_MAX_DECELERATION,
                Opcode.SMSG_MOVE_SET_ADV_FLYING_LAUNCH_SPEED_COEFFICIENT,
            };
            foreach (var opcode in speedOpcodes)
                Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMovementIndexSpeed", opcode), Is.True);
            var speedData = new List<byte>();
            AddZeroGuid(speedData);
            AddU32(speedData, 1);
            speedData.AddRange(BitConverter.GetBytes(0.5f));
            var speedPacket = MakePacket("test", speedData.ToArray());
            V340MovementHandler.HandleMovementIndexSpeed(speedPacket);
            Assert.That(speedPacket.Position, Is.EqualTo(speedData.Count));

            // MoverGUID + SequenceIndex + 2x Single (movss-verified at
            // BANKING_RATE [addr] and PITCHING_RATE_UP [addr]).
            var rangeOpcodes = new[]
            {
                Opcode.SMSG_MOVE_SET_ADV_FLYING_BANKING_RATE, Opcode.SMSG_MOVE_SET_ADV_FLYING_PITCHING_RATE_DOWN,
                Opcode.SMSG_MOVE_SET_ADV_FLYING_PITCHING_RATE_UP, Opcode.SMSG_MOVE_SET_ADV_FLYING_TURN_VELOCITY_THRESHOLD,
            };
            foreach (var opcode in rangeOpcodes)
                Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMovementIndexSpeedRange", opcode), Is.True);
            var rangeData = new List<byte>();
            AddZeroGuid(rangeData);
            AddU32(rangeData, 1);
            rangeData.AddRange(BitConverter.GetBytes(0.25f));
            rangeData.AddRange(BitConverter.GetBytes(0.75f));
            var rangePacket = MakePacket("test", rangeData.ToArray());
            V340MovementHandler.HandleMovementIndexSpeedRange(rangePacket);
            Assert.That(rangePacket.Position, Is.EqualTo(rangeData.Count));

            // MoverGUID + SequenceIndex + DriveCapabilityID (Int32, no movss;
            // case [addr] on 3.4.4).
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMoveSetCanDrive",
                Opcode.SMSG_MOVE_SET_CAN_DRIVE), Is.True);
            var driveData = new List<byte>();
            AddZeroGuid(driveData);
            AddU32(driveData, 1);
            AddU32(driveData, 2);
            var drivePacket = MakePacket("test", driveData.ToArray());
            V340MovementHandler.HandleMoveSetCanDrive(drivePacket);
            Assert.That(drivePacket.Position, Is.EqualTo(driveData.Count));

            // Single PackedGuid128 (case [addr] on 3.4.4).
            Assert.That(HasRegisteredParser(typeof(V340AreaTriggerHandler), "HandleAreaTriggerUpdateDecalProperties",
                Opcode.SMSG_AREA_TRIGGER_UPDATE_DECAL_PROPERTIES), Is.True);
            var decalData = new List<byte>();
            AddZeroGuid(decalData);
            var decalPacket = MakePacket("test", decalData.ToArray());
            V340AreaTriggerHandler.HandleAreaTriggerUpdateDecalProperties(decalPacket);
            Assert.That(decalPacket.Position, Is.EqualTo(decalData.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_47168)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        [TestCase(ClientVersionBuild.V3_4_1_49936)]
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestHighRange344MovementNotRegisteredBefore344(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // The high-range 0x4D0035/36/64-77 and 0x3D0005 slots first carry
            // these packets in 3.4.4; registrations start at V3_4_4_59817.
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMovementIndex",
                Opcode.SMSG_MOVE_SET_CANNOT_SWIM), Is.False);
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMovementIndex",
                Opcode.SMSG_MOVE_UNSET_CAN_DRIVE), Is.False);
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMovementIndexSpeed",
                Opcode.SMSG_MOVE_SET_ADV_FLYING_AIR_FRICTION), Is.False);
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMovementIndexSpeedRange",
                Opcode.SMSG_MOVE_SET_ADV_FLYING_BANKING_RATE), Is.False);
            Assert.That(HasRegisteredParser(typeof(V340MovementHandler), "HandleMoveSetCanDrive",
                Opcode.SMSG_MOVE_SET_CAN_DRIVE), Is.False);
            Assert.That(HasRegisteredParser(typeof(V340AreaTriggerHandler), "HandleAreaTriggerUpdateDecalProperties",
                Opcode.SMSG_AREA_TRIGGER_UPDATE_DECAL_PROPERTIES), Is.False);
        }

        // ---- SMSG_SYNC_WOW_ENTITLEMENTS / SMSG_WOW_ENTITLEMENT_NOTIFICATION (3.4.4/3.4.5) ----
        //
        // Wire layout decoded from the shipped 3.4.4.59817 client (binary-verified).
        // The descriptor bit machine is a continuous MSB-first reader seeded at the
        // post-BITS5 state. CAVEAT: no .pkt capture of either opcode exists, so these
        // are deterministic round-trip tests (byte-exact consumption), not wire captures.

        private static IEnumerable<TestCaseData> WowEntitlementBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_59817); // lower bound
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_63697); // upper bound
        }

        // Builds the [addr] descriptor payload for a fixed prefix whose string
        // lengths were computed offline with the verified bit-machine model. The string
        // lengths below are the model's outputs for this prefix; the handler must derive
        // the same values for the round-trip to consume exactly this many bytes.
        private static byte[] BuildEntitlementDescriptorPayload()
        {
            // prefix bytes f1..f4 + bits5, then 7 machine bytes (all consumed by the reader)
            byte[] prefix = { 0xC5, 0xD1, 0xC0, 0x00, 0x82, 0x39, 0x01, 0xC6, 0x14, 0x0B, 0x6C, 0x47 };
            // model-computed string lengths: 0x10,0x211,0x412,0x1413,0x2414,0x3454,0x4455
            int[] lens = { 93, 112, 4, 761, 56, 1349, 866 };
            // model-computed sticky flags and prefix sticky (f1 bits 7 and 6 both set)
            bool[] sticky = { true, true, false, false };
            bool preSticky0 = true, preSticky1 = true;

            var data = new List<byte>(prefix);
            data.AddRange(BitConverter.GetBytes((uint)0)); // sub-array count
            data.AddRange(BitConverter.GetBytes((uint)0)); // field 0x3450
            data.AddRange(BitConverter.GetBytes((uint)0)); // field 0x53f8
            data.AddRange(BitConverter.GetBytes((uint)0)); // field 0x53fc
            if (preSticky0) data.AddRange(BitConverter.GetBytes((uint)0));
            if (preSticky1) data.AddRange(BitConverter.GetBytes((uint)0));
            for (int i = 0; i < 5; i++) data.AddRange(new byte[lens[i]]);
            for (int i = 0; i < 4; i++) if (sticky[i]) data.AddRange(BitConverter.GetBytes((uint)0));
            for (int i = 5; i < 7; i++) data.AddRange(new byte[lens[i]]);
            return data.ToArray();
        }

        [TestCaseSource(nameof(WowEntitlementBuilds))]
        public void TestSyncWowEntitlementsEmpty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); // smallCount
            AddU32(data, 0); // bigCount
            var packet = MakePacket("test", data.ToArray());
            V340EntitlementHandler.HandleSyncWowEntitlements(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(WowEntitlementBuilds))]
        public void TestSyncWowEntitlementsSmallEntry(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 1); // smallCount
            AddU32(data, 0); // bigCount
            // entry_small: U32 + U64 + U64 + U32 + U8
            AddU32(data, 0x1000);
            AddU64(data, 0x2000);
            AddU64(data, 0x3000);
            AddU32(data, 0x4000);
            AddU8(data, 0x80);
            var packet = MakePacket("test", data.ToArray());
            V340EntitlementHandler.HandleSyncWowEntitlements(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(WowEntitlementBuilds))]
        public void TestSyncWowEntitlementsBigEntryNoDescriptor(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); // smallCount
            AddU32(data, 1); // bigCount
            // entry_big: 13*U32 + strLen U8 + b2 U8 + b3 U8 (no sub-array, no descriptor)
            for (uint i = 0; i < 13; i++) AddU32(data, 0);
            AddU8(data, 0);  // strLen = 0
            AddU8(data, 0);  // b2 = 0 (no sticky, sub-count low bits 0)
            AddU8(data, 0);  // b3 = 0 (main gate off)
            var packet = MakePacket("test", data.ToArray());
            V340EntitlementHandler.HandleSyncWowEntitlements(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(WowEntitlementBuilds))]
        public void TestWowEntitlementNotificationWithDescriptor(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x01); // notification type
            // entry_small
            AddU32(data, 0x1000);
            AddU64(data, 0x2000);
            AddU64(data, 0x3000);
            AddU32(data, 0x4000);
            AddU8(data, 0x80);
            // entry_big: 13*U32 + strLen + b2 + b3 + Name(0) + descriptor
            for (uint i = 0; i < 13; i++) AddU32(data, 0);
            AddU8(data, 0);  // strLen = 0
            AddU8(data, 0);  // b2 = 0
            AddU8(data, 0x40); // b3 = 0x40 -> main descriptor gate on (bit 6), sub-count 0
            // Name (strLen = 0) -> nothing
            data.AddRange(BuildEntitlementDescriptorPayload());
            var packet = MakePacket("test", data.ToArray());
            V340EntitlementHandler.HandleWowEntitlementNotification(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(WowEntitlementBuilds))]
        public void TestWowEntitlementRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340EntitlementHandler), "HandleSyncWowEntitlements",
                Opcode.SMSG_SYNC_WOW_ENTITLEMENTS), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340EntitlementHandler), "HandleWowEntitlementNotification",
                Opcode.SMSG_WOW_ENTITLEMENT_NOTIFICATION), Is.True);
        }

        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestWowEntitlementNotRegisteredBefore344(ClientVersionBuild build)
        {
            // The entitlement schema was decoded from the 3.4.4 client; the opcode name
            // exists in earlier 3.4.x tables but the schema is unverified there, so the
            // registration starts at V3_4_4_59817.
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340EntitlementHandler), "HandleSyncWowEntitlements",
                Opcode.SMSG_SYNC_WOW_ENTITLEMENTS), Is.False);
            Assert.That(HasRegisteredParser(typeof(V340EntitlementHandler), "HandleWowEntitlementNotification",
                Opcode.SMSG_WOW_ENTITLEMENT_NOTIFICATION), Is.False);
        }

        // ---- SMSG_GUILD_RENAME_STATUS_UPDATE (3.4.5-only, 0x480043) ----
        //
        // Decoded from the shipped 3.4.5 clients (case [addr] on 63697 /
        // [addr] on 61815; payload helper [addr] / [addr], both
        // len 0x14e). The two 24-bit length windows come from a fixed-offset(2)
        // shift-register bit reader seeded with the flag byte's low 6 bits as a
        // prefix; proven bit-order-identical to Packet.ReadBits over 100k random
        // inputs (0 mismatches), so the round-trip tests below exercise the real
        // extraction math. CAVEAT: no .pkt capture exists and the client cannot
        // be executed headlessly, so these are deterministic round-trip tests
        // (byte-exact consumption), not wire captures.

        private static IEnumerable<TestCaseData> GuildRenameBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_61815); // lower bound
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_63697); // upper bound
        }

        [TestCaseSource(nameof(GuildRenameBuilds))]
        public void TestGuildRenameStatusUpdateNoPayload(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // Status2 bit7 clear -> no payload.
            var data = new List<byte> { 0x11, 0x00 };
            var packet = MakePacket("test", data.ToArray());
            V340GuildHandler.HandleGuildRenameStatusUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(GuildRenameBuilds))]
        public void TestGuildRenameStatusUpdateEmptyPayload(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte> { 0x11, 0x80, 0x00 };
            // 42 bits (18 + 24) of zero lengths -> 6 wire bytes for the windows,
            // then 6x U64, then both strings empty.
            data.AddRange(new byte[6]);
            for (uint i = 0; i < 6; i++) AddU64(data, 0);
            var packet = MakePacket("test", data.ToArray());
            V340GuildHandler.HandleGuildRenameStatusUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(GuildRenameBuilds))]
        public void TestGuildRenameStatusUpdateWithStrings(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte> { 0x11, 0x80, 0xC0 };
            // flags 0xC0: bit7/bit6 set, low 6 bits (bit-reader prefix) zero.
            // Window1 = 5, window2 = 3 -> string1 = 5 bytes, string2 = 3 bytes.
            AppendBits(data, ((uint)5, 18), ((uint)3, 24));
            for (uint i = 0; i < 6; i++) AddU64(data, 0x1000 + i);
            data.AddRange(new byte[] { (byte)'a', (byte)'b', (byte)'c', 0x00, 0x00 });
            data.AddRange(new byte[] { (byte)'x', (byte)'y', 0x00 });
            var packet = MakePacket("test", data.ToArray());
            V340GuildHandler.HandleGuildRenameStatusUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(GuildRenameBuilds))]
        public void TestGuildRenameStatusUpdatePrefixBits(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte> { 0x11, 0x80, 0xC1 };
            // flags 0xC1: low 6 bits = 1 -> window1 = (1 << 18) | 0 = 262144.
            // Without the prefix the handler would consume 0 bytes here instead.
            AppendBits(data, ((uint)0, 18), ((uint)0, 24));
            for (uint i = 0; i < 6; i++) AddU64(data, 0);
            data.AddRange(new byte[262144]); // string1
            var packet = MakePacket("test", data.ToArray());
            V340GuildHandler.HandleGuildRenameStatusUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(GuildRenameBuilds))]
        public void TestGuildRenameStatusUpdateRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleGuildRenameStatusUpdate",
                Opcode.SMSG_GUILD_RENAME_STATUS_UPDATE), Is.True);
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        public void TestGuildRenameStatusUpdateNotRegisteredBefore345(ClientVersionBuild build)
        {
            // The opcode is absent from the 3.4.0-3.4.4 tables and from the
            // 3.4.4/earlier binaries; the schema was decoded from the 3.4.5
            // clients only, so registration starts at V3_4_5_61815.
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340GuildHandler), "HandleGuildRenameStatusUpdate",
                Opcode.SMSG_GUILD_RENAME_STATUS_UPDATE), Is.False);
        }

        // ---- SMSG_UPDATE_DAILY_MISSION_COUNTER (3.4.2+, opcode shift) ----
        //
        // Decoded from the shipped 3.4.2-3.4.5 clients via get_case case
        // boundaries: 3.4.2/3.4.3 (0x297F) cases are 0x53-byte single
        // remaining-bytes reads; 3.4.4/3.4.5 (0x460021) cases are 0x7e-byte
        // U8+U16 reads at identical relative offsets. The earlier "~95/~200
        // reads" estimate was a scanner artifact running past the case
        // boundary. CAVEAT: no .pkt capture exists; deterministic round-trip
        // tests only.

        private static IEnumerable<TestCaseData> DailyMissionCounterBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50063); // lower bound
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50664);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_51666);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_58936); // 3.4.3 upper bound
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_59817); // 3.4.4 lower bound
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_61581);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_61815);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_63697); // upper bound
        }

        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestUpdateDailyMissionCounter342RemainingBytes(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // 3.4.2/3.4.3: the case swallows the entire remaining payload.
            var data = new List<byte> { 0x01, 0x02, 0x03, 0x04, 0x05 };
            var packet = MakePacket("test", data.ToArray());
            V340MiscellaneousHandler.HandleUpdateDailyMissionCounter(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestUpdateDailyMissionCounter344U8U16(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // 3.4.4/3.4.5: U8 + U16 (3 bytes on the wire).
            var data = new List<byte> { 0xAA, 0xBB, 0xCC };
            var packet = MakePacket("test", data.ToArray());
            V340MiscellaneousHandler.HandleUpdateDailyMissionCounter(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(DailyMissionCounterBuilds))]
        public void TestUpdateDailyMissionCounterTableMapping(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
            int expected = build < ClientVersionBuild.V3_4_4_59817 ? 0x297F : 0x460021;
            Assert.That(server[Opcode.SMSG_UPDATE_DAILY_MISSION_COUNTER], Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(DailyMissionCounterBuilds))]
        public void TestUpdateDailyMissionCounterRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleUpdateDailyMissionCounter",
                Opcode.SMSG_UPDATE_DAILY_MISSION_COUNTER), Is.True);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        public void TestUpdateDailyMissionCounterNotRegisteredBefore342(ClientVersionBuild build)
        {
            // The opcode is absent from the 3.4.0/3.4.1 tables and binaries;
            // registration starts at V3_4_2_50063.
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleUpdateDailyMissionCounter",
                Opcode.SMSG_UPDATE_DAILY_MISSION_COUNTER), Is.False);
        }

        // ---- SMSG_UPDATE_CRAFTING_NPC_RECIPES (3.4.2+, opcode shift) ----
        //
        // Decoded from all eight 3.4.2-3.4.5 bounds: identical case shape
        // (PG + U32 count1 + count1*U32 + U32 count2 + count2*U32); the 3.4.4
        // table was missing the 0x460038 mapping (added with the handler).
        // The PG read is byte-identical to Packet.ReadPackedGuid128. CAVEAT:
        // no .pkt capture exists; deterministic round-trip tests only.

        private static IEnumerable<TestCaseData> CraftingNpcRecipesBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50063); // lower bound
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50664);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_51666);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_58936); // 3.4.3 upper bound
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_59817); // 3.4.4 lower bound
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_61581);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_61815);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_63697); // upper bound
        }

        [TestCaseSource(nameof(CraftingNpcRecipesBuilds))]
        public void TestUpdateCraftingNpcRecipesEmpty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            // PG with both masks zero (no payload bytes) + count1 = count2 = 0.
            var data = new List<byte>();
            AddU8(data, 0x00); // low mask
            AddU8(data, 0x00); // high mask
            AddU32(data, 0);   // count1
            AddU32(data, 0);   // count2
            var packet = MakePacket("test", data.ToArray());
            V340MiscellaneousHandler.HandleUpdateCraftingNpcRecipes(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(CraftingNpcRecipesBuilds))]
        public void TestUpdateCraftingNpcRecipesWithRecipes(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU8(data, 0x03); // low mask: bytes 0 and 1 present
            AddU8(data, 0x01); // high mask: byte 0 present
            AddU8(data, 0x34); // low byte 0
            AddU8(data, 0x12); // low byte 1
            AddU8(data, 0x56); // high byte 0
            AddU32(data, 2);   // count1
            AddU32(data, 0xAA);
            AddU32(data, 0xBB);
            AddU32(data, 1);   // count2
            AddU32(data, 0xCC);
            var packet = MakePacket("test", data.ToArray());
            V340MiscellaneousHandler.HandleUpdateCraftingNpcRecipes(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCaseSource(nameof(CraftingNpcRecipesBuilds))]
        public void TestUpdateCraftingNpcRecipesTableMapping(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var server = Opcodes.GetOpcodeDictionary(build, Direction.ServerToClient);
            int expected = build < ClientVersionBuild.V3_4_4_59817 ? 0x2996 : 0x460038;
            Assert.That(server[Opcode.SMSG_UPDATE_CRAFTING_NPC_RECIPES], Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(CraftingNpcRecipesBuilds))]
        public void TestUpdateCraftingNpcRecipesRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleUpdateCraftingNpcRecipes",
                Opcode.SMSG_UPDATE_CRAFTING_NPC_RECIPES), Is.True);
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_1_47612)]
        public void TestUpdateCraftingNpcRecipesNotRegisteredBefore342(ClientVersionBuild build)
        {
            // The opcode is absent from the 3.4.0/3.4.1 tables and binaries;
            // registration starts at V3_4_2_50063.
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340MiscellaneousHandler), "HandleUpdateCraftingNpcRecipes",
                Opcode.SMSG_UPDATE_CRAFTING_NPC_RECIPES), Is.False);
        }

        // ---- SMSG_PVP_MATCH_START (3.4.4/3.4.5, 0x420031) ----
        //
        // Decoded from the shipped 3.4.4.59817 client (case [addr], element
        // reader [addr] len 0x4dd); 3.4.5 equality proven (61815 element
        // reader [addr] identical). The recursive vec@0xa8 tree node
        // ([addr]) and the gate2 sub-reader ([addr]) are fully
        // transcribed; the trailing gates are flags2 bit7/bit6 (helpers
        // [addr]/[addr] set the record gates deterministically). The
        // 3.4.2/3.4.3 are registered separately below (HandlePvpMatchStart342 /
        // HandlePvpMatchStart343) with their own top-level headers; only this
        // 3.4.4/3.4.5 handler is addedIn V3_4_4_59817. CAVEAT: no .pkt capture
        // exists; deterministic round-trip tests only.

        private static void AddZeroPackedGuid(List<byte> b) { b.AddRange(new byte[2]); }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestPvpMatchStartEmpty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); // UnkUInt32
            AddU32(data, 0); // UnkUInt32_1
            AddU8(data, 0);  // UnkByte
            AddU8(data, 0);  // UnkByte_1
            AddU32(data, 0); // PlayerCount = 0
            AddU64(data, 0); // UnkUInt64
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandlePvpMatchStart(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestPvpMatchStartMinimalPlayer(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); AddU32(data, 0); AddU8(data, 0); AddU8(data, 0);
            AddU32(data, 1); // PlayerCount = 1
            AddU64(data, 0);
            // element: all counts zero, flags2 = 0 (no gated tail)
            AddZeroPackedGuid(data); // PlayerGuid
            AddU8(data, 0);          // Flags
            AddU32(data, 0);         // Array1Count
            AddU32(data, 0);         // Array2Count
            AddU32(data, 0);         // Array3Count
            for (int i = 0; i < 5; i++) AddU32(data, 0); // five direct U32
            AddU32(data, 0);         // Array4Count
            AddU32(data, 0);         // Array5Count
            AddU32(data, 0);         // TreeCount
            AddU32(data, 0);         // Array6Count
            AddU8(data, 0);          // Flags2
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandlePvpMatchStart(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestPvpMatchStartTreeAndGates(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); AddU32(data, 0); AddU8(data, 0); AddU8(data, 0);
            AddU32(data, 1); // PlayerCount = 1
            AddU64(data, 0);
            // element with one tree node and both gated tails
            AddZeroPackedGuid(data); // PlayerGuid
            AddU8(data, 0);          // Flags
            AddU32(data, 0);         // Array1Count
            AddU32(data, 0);         // Array2Count
            AddU32(data, 0);         // Array3Count
            for (int i = 0; i < 5; i++) AddU32(data, 0);
            AddU32(data, 0);         // Array4Count
            AddU32(data, 0);         // Array5Count
            AddU32(data, 1);         // TreeCount = 1
            AddU32(data, 0);         // Array6Count
            // one tree node: Field1, Field2, c1=0, c2=0, c3=0 (no children)
            for (int i = 0; i < 5; i++) AddU32(data, 0);
            AddU8(data, 0xC0);       // Flags2: bit7 + bit6 (both gates)
            // gate1 (bit7): tail-array1 count=1 (U32+U16+U8), tail-array2 count=1 (U32+U8+U8)
            AddU32(data, 1);         // TailArray1Count
            AddU32(data, 1);         // TailArray2Count
            AddU32(data, 0); AddU16(data, 0); AddU8(data, 0);  // tail-array1[0]
            AddU32(data, 0); AddU8(data, 0); AddU8(data, 0);   // tail-array2[0]
            // gate2 (bit6): 5xU32 + [g1 x U32] + [g2 x 2xU32] + [g3 x 3xU32]
            AddU32(data, 0);         // TailStructField1
            AddU32(data, 0);         // TailStructField2
            AddU32(data, 1);         // TailStructArray1Count
            AddU32(data, 1);         // TailStructArray2Count
            AddU32(data, 1);         // TailStructArray3Count
            AddU32(data, 0);         // TailStructArray1[0]
            AddU32(data, 0); AddU32(data, 0);              // TailStructArray2[0]
            AddU32(data, 0); AddU32(data, 0); AddU32(data, 0); // TailStructArray3[0]
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandlePvpMatchStart(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestPvpMatchStartRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandlePvpMatchStart",
                Opcode.SMSG_PVP_MATCH_START), Is.True);
        }

        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        public void TestPvpMatchStartNotRegisteredBefore344(ClientVersionBuild build)
        {
            // The 3.4.4/3.4.5 handler (HandlePvpMatchStart) is addedIn
            // V3_4_4_59817 only. 3.4.2/3.4.3 use HandlePvpMatchStart342/343
            // (tested below), so this name must not resolve before 3.4.4.
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandlePvpMatchStart",
                Opcode.SMSG_PVP_MATCH_START), Is.False);
        }

        // ---- SMSG_PVP_MATCH_START 3.4.2/3.4.3 (0x2952 / 0x2953) ----
        //
        // Decoded from the shipped 3.4.2.50063 (case [addr], element
        // [addr] len 0x657) and 3.4.3.51666 (case [addr], element
        // [addr] len 0x4fd) clients. The element wires are identical
        // (vec@0x48 = PG + U32; tree/gate1/gate2 match the 3.4.4 element); the
        // top-level headers differ: 3.4.2 = U32,U32,U32,U8,U32,U64 while
        // 3.4.3 = U32,U32,U8,U8,U32,U64 (same as 3.4.4/3.4.5). CAVEAT: no .pkt
        // capture exists; deterministic round-trip tests only.

        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        public void TestPvpMatchStart342Empty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); // UnkUInt32
            AddU32(data, 0); // UnkUInt32_1
            AddU32(data, 0); // UnkUInt32_2
            AddU8(data, 0);  // UnkByte (bit7 -> client-internal)
            AddU32(data, 0); // PlayerCount = 0
            AddU64(data, 0); // UnkUInt64
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandlePvpMatchStart342(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        public void TestPvpMatchStart342MinimalPlayer(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); AddU32(data, 0); AddU32(data, 0); AddU8(data, 0);
            AddU32(data, 1); // PlayerCount = 1
            AddU64(data, 0);
            // element: all counts zero, flags2 = 0 (no gated tail)
            AddZeroPackedGuid(data); // PlayerGuid
            AddU8(data, 0);          // Flags
            AddU32(data, 0);         // Array1Count
            AddU32(data, 0);         // Array2Count
            AddU32(data, 0);         // Array3Count
            for (int i = 0; i < 5; i++) AddU32(data, 0); // five direct U32
            AddU32(data, 0);         // Array4Count
            AddU32(data, 0);         // Array5Count
            AddU32(data, 0);         // TreeCount
            AddU32(data, 0);         // Array6Count
            AddU8(data, 0);          // Flags2
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandlePvpMatchStart342(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45854)] // 3.4.0b lower bound
        [TestCase(ClientVersionBuild.V3_4_1_49936)] // 3.4.1 upper bound
        [TestCase(ClientVersionBuild.V3_4_2_50063)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        public void TestPvpMatchStart342TreeAndGates(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); AddU32(data, 0); AddU32(data, 0); AddU8(data, 0);
            AddU32(data, 1); // PlayerCount = 1
            AddU64(data, 0);
            // element with one Array3 entry (PG + U32), one tree node, both gates
            AddZeroPackedGuid(data); // PlayerGuid
            AddU8(data, 0);          // Flags
            AddU32(data, 0);         // Array1Count
            AddU32(data, 0);         // Array2Count
            AddU32(data, 1);         // Array3Count = 1 (exercises PG + U32)
            for (int i = 0; i < 5; i++) AddU32(data, 0); // five direct U32
            AddU32(data, 0);         // Array4Count
            AddU32(data, 0);         // Array5Count
            AddU32(data, 1);         // TreeCount = 1
            AddU32(data, 0);         // Array6Count
            // Array3[0]: PG + U32 (3.4.2/3.4.3 - one U32, not two)
            AddZeroPackedGuid(data); // Array3Guid
            AddU32(data, 0);         // Array3Field1
            // one tree node: Field1, Field2, c1=0, c2=0, c3=0 (no children)
            for (int i = 0; i < 5; i++) AddU32(data, 0);
            AddU8(data, 0xC0);       // Flags2: bit7 + bit6 (both gates)
            // gate1 (bit7): tail-array1 count=1 (U32+U16+U8), tail-array2 count=1 (U32+U8+U8)
            AddU32(data, 1);         // TailArray1Count
            AddU32(data, 1);         // TailArray2Count
            AddU32(data, 0); AddU16(data, 0); AddU8(data, 0);  // tail-array1[0]
            AddU32(data, 0); AddU8(data, 0); AddU8(data, 0);   // tail-array2[0]
            // gate2 (bit6): 5xU32 + [g1 x U32] + [g2 x 2xU32] + [g3 x 3xU32]
            AddU32(data, 0);         // TailStructField1
            AddU32(data, 0);         // TailStructField2
            AddU32(data, 1);         // TailStructArray1Count
            AddU32(data, 1);         // TailStructArray2Count
            AddU32(data, 1);         // TailStructArray3Count
            AddU32(data, 0);         // TailStructArray1[0]
            AddU32(data, 0); AddU32(data, 0);              // TailStructArray2[0]
            AddU32(data, 0); AddU32(data, 0); AddU32(data, 0); // TailStructArray3[0]
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandlePvpMatchStart342(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestPvpMatchStart343Empty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); // UnkUInt32
            AddU32(data, 0); // UnkUInt32_1
            AddU8(data, 0);  // UnkByte
            AddU8(data, 0);  // UnkByte_1 (bit7 -> client-internal)
            AddU32(data, 0); // PlayerCount = 0
            AddU64(data, 0); // UnkUInt64
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandlePvpMatchStart343(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestPvpMatchStart343TreeAndGates(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); AddU32(data, 0); AddU8(data, 0); AddU8(data, 0);
            AddU32(data, 1); // PlayerCount = 1
            AddU64(data, 0);
            // element with one Array3 entry (PG + U32), one tree node, both gates
            AddZeroPackedGuid(data); // PlayerGuid
            AddU8(data, 0);          // Flags
            AddU32(data, 0);         // Array1Count
            AddU32(data, 0);         // Array2Count
            AddU32(data, 1);         // Array3Count = 1 (exercises PG + U32)
            for (int i = 0; i < 5; i++) AddU32(data, 0); // five direct U32
            AddU32(data, 0);         // Array4Count
            AddU32(data, 0);         // Array5Count
            AddU32(data, 1);         // TreeCount = 1
            AddU32(data, 0);         // Array6Count
            // Array3[0]: PG + U32 (3.4.2/3.4.3 - one U32, not two)
            AddZeroPackedGuid(data); // Array3Guid
            AddU32(data, 0);         // Array3Field1
            // one tree node: Field1, Field2, c1=0, c2=0, c3=0 (no children)
            for (int i = 0; i < 5; i++) AddU32(data, 0);
            AddU8(data, 0xC0);       // Flags2: bit7 + bit6 (both gates)
            // gate1 (bit7): tail-array1 count=1 (U32+U16+U8), tail-array2 count=1 (U32+U8+U8)
            AddU32(data, 1);         // TailArray1Count
            AddU32(data, 1);         // TailArray2Count
            AddU32(data, 0); AddU16(data, 0); AddU8(data, 0);  // tail-array1[0]
            AddU32(data, 0); AddU8(data, 0); AddU8(data, 0);   // tail-array2[0]
            // gate2 (bit6): 5xU32 + [g1 x U32] + [g2 x 2xU32] + [g3 x 3xU32]
            AddU32(data, 0);         // TailStructField1
            AddU32(data, 0);         // TailStructField2
            AddU32(data, 1);         // TailStructArray1Count
            AddU32(data, 1);         // TailStructArray2Count
            AddU32(data, 1);         // TailStructArray3Count
            AddU32(data, 0);         // TailStructArray1[0]
            AddU32(data, 0); AddU32(data, 0);              // TailStructArray2[0]
            AddU32(data, 0); AddU32(data, 0); AddU32(data, 0); // TailStructArray3[0]
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandlePvpMatchStart343(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327, false)] // 3.4.0a -> HandlePvpMatchStart340a
        [TestCase(ClientVersionBuild.V3_4_0_45854, true)]  // 3.4.0b lower bound
        [TestCase(ClientVersionBuild.V3_4_1_47612, true)]  // 3.4.1 (interleaved build)
        [TestCase(ClientVersionBuild.V3_4_1_49936, true)]  // 3.4.1 upper bound
        [TestCase(ClientVersionBuild.V3_4_2_50063, true)]  // 3.4.2 lower bound
        [TestCase(ClientVersionBuild.V3_4_2_50664, true)]  // 3.4.2 upper bound
        [TestCase(ClientVersionBuild.V3_4_3_51666, false)] // 3.4.3 -> HandlePvpMatchStart343
        [TestCase(ClientVersionBuild.V3_4_4_59817, false)] // 3.4.4 -> HandlePvpMatchStart
        public void TestPvpMatchStart342Registration(ClientVersionBuild build, bool expected)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandlePvpMatchStart342",
                Opcode.SMSG_PVP_MATCH_START), Is.EqualTo(expected));
        }

        [TestCase(ClientVersionBuild.V3_4_2_50063, false)]
        [TestCase(ClientVersionBuild.V3_4_3_51666, true)]
        [TestCase(ClientVersionBuild.V3_4_3_58936, true)]
        [TestCase(ClientVersionBuild.V3_4_4_59817, false)]
        public void TestPvpMatchStart343Registration(ClientVersionBuild build, bool expected)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandlePvpMatchStart343",
                Opcode.SMSG_PVP_MATCH_START), Is.EqualTo(expected));
        }

        // ---- SMSG_PVP_MATCH_START 3.4.0a (0x2952, builds [45327, 45854)) ----
        //
        // Decoded from the shipped 3.4.0.45327 client (case [addr], driver
        // [addr], element [addr] len 0x5d7 stride 0x150); the 45772
        // upper-bound element structure is identical. The top-level header
        // matches the 3.4.0b/3.4.1/3.4.2 variant (U32x3 + U8 bit7 + U32 + U64),
        // but the element has SIX vectors: the c150/vec@0x150 vector (the
        // Array6Count read + Array6 fill loop) is absent. The tree node, the
        // bit7/bit6 tail gates, and the gate2 sub-wire match the 3.4.2 element.
        // The 45854 split adds the c150 vector. CAVEAT: no .pkt capture exists;
        // deterministic round-trip tests only. The 3.4.0 ptr/beta builds below
        // 45327 (44832/45166/45189/45264) have no CDN binary and are NOT
        // covered (unverified).

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_45772)]
        public void TestPvpMatchStart340aEmpty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); // UnkUInt32
            AddU32(data, 0); // UnkUInt32_1
            AddU32(data, 0); // UnkUInt32_2
            AddU8(data, 0);  // UnkByte (bit7 -> client-internal)
            AddU32(data, 0); // PlayerCount = 0
            AddU64(data, 0); // UnkUInt64
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandlePvpMatchStart340a(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_0_45772)]
        public void TestPvpMatchStart340aTreeAndGates(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddU32(data, 0); AddU32(data, 0); AddU32(data, 0); AddU8(data, 0);
            AddU32(data, 1); // PlayerCount = 1
            AddU64(data, 0);
            // element with one Array3 entry (PG + U32), one tree node, both
            // gates; NO Array6Count/Array6 (3.4.0a has no c150 vector)
            AddZeroPackedGuid(data); // PlayerGuid
            AddU8(data, 0);          // Flags
            AddU32(data, 0);         // Array1Count
            AddU32(data, 0);         // Array2Count
            AddU32(data, 1);         // Array3Count = 1 (exercises PG + U32)
            for (int i = 0; i < 5; i++) AddU32(data, 0); // five direct U32
            AddU32(data, 0);         // Array4Count
            AddU32(data, 0);         // Array5Count
            AddU32(data, 1);         // TreeCount = 1
            // (no Array6Count - 3.4.0a element has six vectors)
            // Array3[0]: PG + U32
            AddZeroPackedGuid(data); // Array3Guid
            AddU32(data, 0);         // Array3Field1
            // (no Array6 loop)
            // one tree node: Field1, Field2, c1=0, c2=0, c3=0 (no children)
            for (int i = 0; i < 5; i++) AddU32(data, 0);
            AddU8(data, 0xC0);       // Flags2: bit7 + bit6 (both gates)
            // gate1 (bit7): tail-array1 count=1 (U32+U16+U8), tail-array2 count=1 (U32+U8+U8)
            AddU32(data, 1);         // TailArray1Count
            AddU32(data, 1);         // TailArray2Count
            AddU32(data, 0); AddU16(data, 0); AddU8(data, 0);  // tail-array1[0]
            AddU32(data, 0); AddU8(data, 0); AddU8(data, 0);   // tail-array2[0]
            // gate2 (bit6): 5xU32 + [g1 x U32] + [g2 x 2xU32] + [g3 x 3xU32]
            AddU32(data, 0);         // TailStructField1
            AddU32(data, 0);         // TailStructField2
            AddU32(data, 1);         // TailStructArray1Count
            AddU32(data, 1);         // TailStructArray2Count
            AddU32(data, 1);         // TailStructArray3Count
            AddU32(data, 0);         // TailStructArray1[0]
            AddU32(data, 0); AddU32(data, 0);              // TailStructArray2[0]
            AddU32(data, 0); AddU32(data, 0); AddU32(data, 0); // TailStructArray3[0]
            var packet = MakePacket("test", data.ToArray());
            V340BattlegroundHandler.HandlePvpMatchStart340a(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_44832, false)] // ptr/beta below scan, unverified
        [TestCase(ClientVersionBuild.V3_4_0_45327, true)]  // 3.4.0a lower bound
        [TestCase(ClientVersionBuild.V3_4_0_45772, true)]  // 3.4.0a upper bound
        [TestCase(ClientVersionBuild.V3_4_0_45854, false)] // 3.4.0b -> HandlePvpMatchStart342
        [TestCase(ClientVersionBuild.V3_4_2_50063, false)] // 3.4.2 -> HandlePvpMatchStart342
        public void TestPvpMatchStart340aRegistration(ClientVersionBuild build, bool expected)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340BattlegroundHandler), "HandlePvpMatchStart340a",
                Opcode.SMSG_PVP_MATCH_START), Is.EqualTo(expected));
        }

        // ---- SMSG_LFG_LIST_APPLICANT_LIST_UPDATE (0x2A2B, 3.4.0a-3.4.2) ----
        //
        // Decoded from the shipped 3.4.0.45327 (driver [addr]) and
        // 3.4.2.50664 (driver [addr]) clients; both bounds wire-identical.
        // Ticket head = ReadCliRideTicket (PG, U32 Id, U32 Type, U64 Time, U8
        // flags bit7). Applicant tail = 16-bit MSB-first bit-field over two U8s
        // (Status 4 bits, Listed 1 bit, comment length 8 bits) + comment string
        // - matching the retail ReadBitsE(Status,4)+ReadBit(Listed)+ReadBits(8)
        // + ReadWoWString and the WPP BitReader semantics. Member loop: PG +
        // 3xU32 + 2xU8 + pair-vector + 2 floats. CAVEAT: no .pkt capture;
        // deterministic round-trip tests only. 3.4.3/3.4.4/3.4.5 are separate
        // variants and not registered.

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        public void TestLfgListApplicantListUpdateEmpty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);      // Ticket: RequesterGuid PG
            AddU32(data, 1);        // Id
            AddU32(data, 2);        // Type
            AddU64(data, 3);        // Time
            AddU8(data, 0x80);      // flags (bit7 = Unknown925)
            AddU32(data, 0);        // ApplicantCount = 0
            AddU32(data, 0);        // Result
            var packet = MakePacket("test", data.ToArray());
            V340LfgHandler.HandleLfgListApplicantListUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327)]
        [TestCase(ClientVersionBuild.V3_4_2_50664)]
        public void TestLfgListApplicantListUpdateFull(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            // Ticket head
            AddZeroGuid(data); AddU32(data, 1); AddU32(data, 2); AddU64(data, 3); AddU8(data, 0x80);
            AddU32(data, 1);   // ApplicantCount = 1
            AddU32(data, 7);   // Result
            // applicant[0]
            AddZeroGuid(data); AddU32(data, 1); AddU32(data, 2); AddU64(data, 3); AddU8(data, 0x80); // head
            AddZeroGuid(data); // Joiner PG
            AddU32(data, 1);   // MemberCount = 1
            // member[0]: PG + 3xU32 + 2xU8 + pair-vector(1) + 2 floats
            AddZeroGuid(data); // Guid PG
            AddU32(data, 10); AddU32(data, 11); AddU32(data, 12); // 3xU32
            AddU8(data, 13); AddU8(data, 14);                     // 2xU8
            AddU32(data, 1);   // PairCount = 1
            AddU32(data, 15); AddU32(data, 16); // PairField1, PairField2
            AddU32(data, 0);   // UnkSingle (float bits)
            AddU32(data, 0);   // UnkSingle_1 (float bits)
            // status/comment bit-field: Status=2 (4 bits), Listed=1 (1 bit), commentLen=3 (8 bits)
            AppendBits(data, (2u, 4), (1u, 1), (3u, 8));
            data.AddRange(Encoding.UTF8.GetBytes("abc")); // comment (3 bytes)
            var packet = MakePacket("test", data.ToArray());
            V340LfgHandler.HandleLfgListApplicantListUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_44832, false)] // ptr/beta below scan, unverified
        [TestCase(ClientVersionBuild.V3_4_0_45327, true)]  // 3.4.0a lower bound
        [TestCase(ClientVersionBuild.V3_4_2_50063, true)]  // 3.4.2 lower bound
        [TestCase(ClientVersionBuild.V3_4_2_50664, true)]  // 3.4.2 upper bound
        [TestCase(ClientVersionBuild.V3_4_3_51666, false)] // 3.4.3 -> separate variant
        [TestCase(ClientVersionBuild.V3_4_4_59817, false)] // 3.4.4 -> separate variant
        public void TestLfgListApplicantListUpdateRegistration(ClientVersionBuild build, bool expected)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListApplicantListUpdate",
                Opcode.SMSG_LFG_LIST_APPLICANT_LIST_UPDATE), Is.EqualTo(expected));
        }

        // ---- SMSG_LFG_LIST_APPLICANT_LIST_UPDATE (0x2A2B, 3.4.3) ----
        //
        // Decoded from the shipped 3.4.3.51666 (case [addr], applicant
        // helper [addr]) and 3.4.3.58936 (case [addr], applicant
        // helper [addr]) clients; both bounds wire-identical (matching
        // member sub-helper lengths 0x71 / 0x132 and read sequences). Differs
        // from 3.4.0-3.4.2: the applicant status/comment 16-bit MSB-first
        // bit-field (Status 4 / Listed 1 / comment length 8) is read BEFORE the
        // member loop and the comment string follows it (per applicant). Member
        // record: PG + 3xU32 + 2xU8 + 2 floats + pairCount + 7x(U32+U8) + 2xU32
        // + pairCount x (U32+U32) + helper B (2 floats + U32 count + count x
        // (U32 + float + U32 + U32 + U8 bit7)). CAVEAT: no .pkt capture;
        // deterministic round-trip tests only. 3.4.4/3.4.5 (opcode 0x4A000F)
        // are separate deeper variants and not registered.

        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestLfgListApplicantListUpdate343Empty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);      // Ticket: RequesterGuid PG
            AddU32(data, 1);        // Id
            AddU32(data, 2);        // Type
            AddU64(data, 3);        // Time
            AddU8(data, 0x80);      // flags (bit7 = Unknown925)
            AddU32(data, 0);        // ApplicantCount = 0
            AddU32(data, 0);        // Result
            var packet = MakePacket("test", data.ToArray());
            V340LfgHandler.HandleLfgListApplicantListUpdate343(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_3_51666)]
        [TestCase(ClientVersionBuild.V3_4_3_58936)]
        public void TestLfgListApplicantListUpdate343Full(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            // Ticket head
            AddZeroGuid(data); AddU32(data, 1); AddU32(data, 2); AddU64(data, 3); AddU8(data, 0x80);
            AddU32(data, 1);   // ApplicantCount = 1
            AddU32(data, 7);   // Result
            // applicant[0]
            AddZeroGuid(data); AddU32(data, 1); AddU32(data, 2); AddU64(data, 3); AddU8(data, 0x80); // head
            AddZeroGuid(data); // Joiner PG
            AddU32(data, 1);   // MemberCount = 1
            // status/comment bit-field BEFORE the member loop: Status=2 (4 bits),
            // Listed=1 (1 bit), commentLen=3 (8 bits)
            AppendBits(data, (2u, 4), (1u, 1), (3u, 8));
            // member[0]
            AddZeroGuid(data); // Guid PG
            AddU32(data, 10); AddU32(data, 11); AddU32(data, 12); // 3xU32
            AddU8(data, 13); AddU8(data, 14);                     // 2xU8
            AddU32(data, 0); AddU32(data, 0);                     // 2 floats (0.0f)
            AddU32(data, 1);   // PairCount = 1
            for (var k = 0; k < 7; ++k) { AddU32(data, (uint)(100 + k)); AddU8(data, (byte)k); } // 7x(U32+U8)
            AddU32(data, 20); AddU32(data, 21);                   // 2xU32
            AddU32(data, 22); AddU32(data, 23);                   // PairCount x (U32+U32)
            // helper B: 2 floats + EntryCount + EntryCount x (U32 + float + U32 + U32 + U8 bit7)
            AddU32(data, 0); AddU32(data, 0);                     // 2 floats (0.0f)
            AddU32(data, 1);   // EntryCount = 1
            AddU32(data, 30); AddU32(data, 0); AddU32(data, 31); AddU32(data, 32); // U32, float, U32, U32
            AppendBits(data, (1u, 1));                            // U8 bit7 (EntryField5)
            // comment (3 bytes) AFTER the member loop
            data.AddRange(Encoding.UTF8.GetBytes("abc"));
            var packet = MakePacket("test", data.ToArray());
            V340LfgHandler.HandleLfgListApplicantListUpdate343(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_0_45327, false)] // 3.4.0a-3.4.2 -> other handler
        [TestCase(ClientVersionBuild.V3_4_2_50664, false)] // 3.4.2 -> other handler
        [TestCase(ClientVersionBuild.V3_4_3_51505, true)]  // 3.4.3 lower bound
        [TestCase(ClientVersionBuild.V3_4_3_51666, true)]  // 3.4.3 scanned bound
        [TestCase(ClientVersionBuild.V3_4_3_58936, true)]  // 3.4.3 upper bound
        [TestCase(ClientVersionBuild.V3_4_4_59817, false)] // 3.4.4 -> 0x4A000F variant
        public void TestLfgListApplicantListUpdate343Registration(ClientVersionBuild build, bool expected)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListApplicantListUpdate343",
                Opcode.SMSG_LFG_LIST_APPLICANT_LIST_UPDATE), Is.EqualTo(expected));
        }

        // ---- SMSG_LFG_LIST_APPLICANT_LIST_UPDATE (0x4A000F, 3.4.4) ----
        //
        // Decoded from the shipped 3.4.4.59817 (case [addr], applicant
        // helper [addr]) and 3.4.4.61581 (case [addr], applicant
        // helper [addr]) clients; both bounds wire-identical (identical
        // read sequence + matching sub-helper lengths AND immediates: helper A
        // count 9, helper B resize 0x1f5). Differs from 3.4.3: deeper member
        // record. Applicant status/comment bit-field BEFORE the member loop,
        // comment AFTER (per applicant). Member record: PG + 3xU32 + 2xU8 + 2
        // floats + U32 + pairCount + 9x(U32+U8) + 2xU8 + pairCount x (U32+U32)
        // + helper B (2 floats + U32 count + count x (U32 + float + U32 + U32 +
        // U8 + U8 bit7) - TWO trailing U8s). CAVEAT: no .pkt capture;
        // deterministic round-trip tests only. 3.4.5 (within-version split
        // 61815/63697) not registered.

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        public void TestLfgListApplicantListUpdate344Empty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data);      // Ticket: RequesterGuid PG
            AddU32(data, 1);        // Id
            AddU32(data, 2);        // Type
            AddU64(data, 3);        // Time
            AddU8(data, 0x80);      // flags (bit7 = Unknown925)
            AddU32(data, 0);        // ApplicantCount = 0
            AddU32(data, 0);        // Result
            var packet = MakePacket("test", data.ToArray());
            V340LfgHandler.HandleLfgListApplicantListUpdate344(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_4_59817)]
        [TestCase(ClientVersionBuild.V3_4_4_61581)]
        public void TestLfgListApplicantListUpdate344Full(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            // Ticket head
            AddZeroGuid(data); AddU32(data, 1); AddU32(data, 2); AddU64(data, 3); AddU8(data, 0x80);
            AddU32(data, 1);   // ApplicantCount = 1
            AddU32(data, 7);   // Result
            // applicant[0]
            AddZeroGuid(data); AddU32(data, 1); AddU32(data, 2); AddU64(data, 3); AddU8(data, 0x80); // head
            AddZeroGuid(data); // Joiner PG
            AddU32(data, 1);   // MemberCount = 1
            // status/comment bit-field BEFORE the member loop
            AppendBits(data, (2u, 4), (1u, 1), (3u, 8));
            // member[0]
            AddZeroGuid(data); // Guid PG
            AddU32(data, 10); AddU32(data, 11); AddU32(data, 12); // 3xU32
            AddU8(data, 13); AddU8(data, 14);                     // 2xU8
            AddU32(data, 0); AddU32(data, 0);                     // 2 floats (0.0f) helper 0x5a
            AddU32(data, 15);                                     // U32
            AddU32(data, 1);   // PairCount = 1
            for (var k = 0; k < 9; ++k) { AddU32(data, (uint)(100 + k)); AddU8(data, (byte)k); } // 9x(U32+U8) helper A
            AddU8(data, 16); AddU8(data, 17);                     // 2xU8
            AddU32(data, 22); AddU32(data, 23);                   // PairCount x (U32+U32)
            // helper B: 2 floats + EntryCount + EntryCount x (U32 + float + U32 + U32 + U8 + U8 bit7)
            AddU32(data, 0); AddU32(data, 0);                     // 2 floats (0.0f)
            AddU32(data, 1);   // EntryCount = 1
            AddU32(data, 30); AddU32(data, 0); AddU32(data, 31); AddU32(data, 32); // U32, float, U32, U32
            AddU8(data, 0x80);                                    // U8 full byte (EntryField5)
            AppendBits(data, (1u, 1));                            // U8 bit7 (EntryField6)
            // comment (3 bytes) AFTER the member loop
            data.AddRange(Encoding.UTF8.GetBytes("abc"));
            var packet = MakePacket("test", data.ToArray());
            V340LfgHandler.HandleLfgListApplicantListUpdate344(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_3_51666, false)] // 3.4.3 -> other handler
        [TestCase(ClientVersionBuild.V3_4_3_58936, false)] // 3.4.3 -> other handler
        [TestCase(ClientVersionBuild.V3_4_4_59817, true)]  // 3.4.4 lower bound
        [TestCase(ClientVersionBuild.V3_4_4_61581, true)]  // 3.4.4 upper bound
        [TestCase(ClientVersionBuild.V3_4_5_61815, true)]  // 3.4.5 lower (same wire, helper-wrapped tail)
        [TestCase(ClientVersionBuild.V3_4_5_63697, true)]  // 3.4.5 upper (wire-identical to 3.4.4)
        public void TestLfgListApplicantListUpdate344Registration(ClientVersionBuild build, bool expected)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340LfgHandler), "HandleLfgListApplicantListUpdate344",
                Opcode.SMSG_LFG_LIST_APPLICANT_LIST_UPDATE), Is.EqualTo(expected));
        }

        // ---- SMSG_LFG_LIST_APPLICANT_LIST_UPDATE (0x4A000F, 3.4.5) ----
        //
        // The within-3.4.5 split is a code-organization difference, NOT a wire
        // difference: 63697 (driver [addr] len 0x28c) is normalized
        // wire-identical to 3.4.4; 61815 (driver [addr] len 0x1d4) wraps
        // the member tail in helper [addr] len 0x106 which expands to the
        // identical sequence (helper A count 9, helper B tail-call len 0x14a
        // resize 0x1f5). The shorter driver / lower flat read count (33 vs 42)
        // are code-walk artifacts. Both bounds therefore use
        // HandleLfgListApplicantListUpdate344 ([V3_4_4_59817, +inf)). These
        // round-trip tests prove the 3.4.4 wire parses at the 3.4.5 bounds.
        // CAVEAT: no .pkt capture; deterministic round-trip tests only.

        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestLfgListApplicantListUpdate345Empty(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            AddZeroGuid(data); AddU32(data, 1); AddU32(data, 2); AddU64(data, 3); AddU8(data, 0x80);
            AddU32(data, 0);        // ApplicantCount = 0
            AddU32(data, 0);        // Result
            var packet = MakePacket("test", data.ToArray());
            V340LfgHandler.HandleLfgListApplicantListUpdate344(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }

        [TestCase(ClientVersionBuild.V3_4_5_61815)]
        [TestCase(ClientVersionBuild.V3_4_5_63697)]
        public void TestLfgListApplicantListUpdate345Full(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var data = new List<byte>();
            // Ticket head
            AddZeroGuid(data); AddU32(data, 1); AddU32(data, 2); AddU64(data, 3); AddU8(data, 0x80);
            AddU32(data, 1);   // ApplicantCount = 1
            AddU32(data, 7);   // Result
            // applicant[0]
            AddZeroGuid(data); AddU32(data, 1); AddU32(data, 2); AddU64(data, 3); AddU8(data, 0x80); // head
            AddZeroGuid(data); // Joiner PG
            AddU32(data, 1);   // MemberCount = 1
            // status/comment bit-field BEFORE the member loop
            AppendBits(data, (2u, 4), (1u, 1), (3u, 8));
            // member[0] (same wire as 3.4.4)
            AddZeroGuid(data); // Guid PG
            AddU32(data, 10); AddU32(data, 11); AddU32(data, 12); // 3xU32
            AddU8(data, 13); AddU8(data, 14);                     // 2xU8
            AddU32(data, 0); AddU32(data, 0);                     // 2 floats (0.0f) helper 0x5a
            AddU32(data, 15);                                     // U32
            AddU32(data, 1);   // PairCount = 1
            for (var k = 0; k < 9; ++k) { AddU32(data, (uint)(100 + k)); AddU8(data, (byte)k); } // 9x(U32+U8) helper A
            AddU8(data, 16); AddU8(data, 17);                     // 2xU8
            AddU32(data, 22); AddU32(data, 23);                   // PairCount x (U32+U32)
            // helper B: 2 floats + EntryCount + EntryCount x (U32 + float + U32 + U32 + U8 + U8 bit7)
            AddU32(data, 0); AddU32(data, 0);                     // 2 floats (0.0f)
            AddU32(data, 1);   // EntryCount = 1
            AddU32(data, 30); AddU32(data, 0); AddU32(data, 31); AddU32(data, 32); // U32, float, U32, U32
            AddU8(data, 0x80);                                    // U8 full byte (EntryField5)
            AppendBits(data, (1u, 1));                            // U8 bit7 (EntryField6)
            // comment (3 bytes) AFTER the member loop
            data.AddRange(Encoding.UTF8.GetBytes("abc"));
            var packet = MakePacket("test", data.ToArray());
            V340LfgHandler.HandleLfgListApplicantListUpdate344(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Count));
        }
    }
}
