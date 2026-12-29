using NUnit.Framework;
using System;
using System.Collections.Generic;
using V1132 = WowPacketParser.Enums.Version.V1_13_2_31446;
using V1140 = WowPacketParser.Enums.Version.V1_14_0_40237;
using V1141 = WowPacketParser.Enums.Version.V1_14_1_40688;
using V251 = WowPacketParser.Enums.Version.V2_5_1_38835;
using V252 = WowPacketParser.Enums.Version.V2_5_2_39570;
using V253 = WowPacketParser.Enums.Version.V2_5_3_41812;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFieldsLegacyTest
    {
        private static void AssertDynamicLayout(Type enumType, Type playerDynamicType, IDictionary<string, int> expected)
        {
            var baseValue = Convert.ToInt32(Enum.Parse(playerDynamicType, "PLAYER_DYNAMIC_END"));
            var values = Enum.GetValues(enumType);
            Assert.That(values.Length, Is.EqualTo(expected.Count + 1)); // fields + END

            foreach (var pair in expected)
            {
                var value = Convert.ToInt32(Enum.Parse(enumType, pair.Key));
                Assert.That(value, Is.EqualTo(baseValue + pair.Value), pair.Key);
            }

            var endValue = Convert.ToInt32(Enum.Parse(enumType, "ACTIVE_PLAYER_DYNAMIC_END"));
            Assert.That(endValue, Is.EqualTo(baseValue + expected.Count + (expected.ContainsKey("ACTIVE_PLAYER_DYNAMIC_FIELD_HEIRLOOMS") ? 1 : 0)));
        }

        [Test]
        public void TestClassic1132ActivePlayerDynamicOffsets()
        {
            // Binary descriptor table at 1.13.2.31650 keeps the unused 0x004 slot.
            AssertDynamicLayout(typeof(V1132.ActivePlayerDynamicField), typeof(V1132.PlayerDynamicField), new Dictionary<string, int>
            {
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESERACH_SITE", 0x000 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESEARCH_SITE_PROGRESS", 0x001 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_DAILY_QUESTS", 0x002 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_AVAILABLE_QUEST_LINE_X_QUEST_ID", 0x003 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_HEIRLOOMS", 0x005 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_HEIRLOOM_FLAGS", 0x006 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_TOYS", 0x007 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_TRANSMOG", 0x008 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_CONDITIONAL_TRANSMOG", 0x009 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SELF_RES_SPELLS", 0x00A },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_CHARACTER_RESTRICTIONS", 0x00B },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SPELL_PCT_MOD_BY_LABEL", 0x00C },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SPELL_FLAT_MOD_BY_LABEL", 0x00D },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESEARCH", 0x00E },
            });
        }

        [Test]
        public void TestClassic1140And1141ActivePlayerDynamicOffsets()
        {
            var expected = new Dictionary<string, int>
            {
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESEARCH_SITES", 0x000 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESEARCH_SITE_PROGRESS", 0x001 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_DAILY_QUESTS_COMPLETED", 0x002 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_AVAILABLE_QUEST_LINE_X_QUEST_IDS", 0x003 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_HEIRLOOMS", 0x005 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_HEIRLOOM_FLAGS", 0x006 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_TOYS", 0x007 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_TRANSMOG", 0x008 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_CONDITIONAL_TRANSMOG", 0x009 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SELF_RES_SPELLS", 0x00A },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_CHARACTER_RESTRICTIONS", 0x00B },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SPELL_PCT_MOD_BY_LABEL", 0x00C },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SPELL_FLAT_MOD_BY_LABEL", 0x00D },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESEARCH", 0x00E },
            };
            AssertDynamicLayout(typeof(V1140.ActivePlayerDynamicField), typeof(V1140.PlayerDynamicField), expected);
            AssertDynamicLayout(typeof(V1141.ActivePlayerDynamicField), typeof(V1141.PlayerDynamicField), expected);
        }

        [Test]
        public void TestClassicTbcActivePlayerDynamicOffsets()
        {
            var expected = new Dictionary<string, int>
            {
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESEARCH_SITES", 0x000 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESEARCH_SITE_PROGRESS", 0x001 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_DAILY_QUESTS_COMPLETED", 0x002 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_AVAILABLE_QUEST_LINE_X_QUEST_IDS", 0x003 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_HEIRLOOMS", 0x005 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_HEIRLOOM_FLAGS", 0x006 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_TOYS", 0x007 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_TRANSMOG", 0x008 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_CONDITIONAL_TRANSMOG", 0x009 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SELF_RES_SPELLS", 0x00A },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_CHARACTER_RESTRICTIONS", 0x00B },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SPELL_PCT_MOD_BY_LABEL", 0x00C },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SPELL_FLAT_MOD_BY_LABEL", 0x00D },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESEARCH", 0x00E },
            };
            AssertDynamicLayout(typeof(V251.ActivePlayerDynamicField), typeof(V251.PlayerDynamicField), expected);
            AssertDynamicLayout(typeof(V252.ActivePlayerDynamicField), typeof(V252.PlayerDynamicField), expected);

            var expected253 = new Dictionary<string, int>
            {
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESERACH_SITE", 0x000 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESEARCH_SITE_PROGRESS", 0x001 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_DAILY_QUESTS", 0x002 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_AVAILABLE_QUEST_LINE_X_QUEST_ID", 0x003 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_HEIRLOOMS", 0x005 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_HEIRLOOM_FLAGS", 0x006 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_TOYS", 0x007 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_TRANSMOG", 0x008 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_CONDITIONAL_TRANSMOG", 0x009 },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SELF_RES_SPELLS", 0x00A },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_CHARACTER_RESTRICTIONS", 0x00B },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SPELL_PCT_MOD_BY_LABEL", 0x00C },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_SPELL_FLAT_MOD_BY_LABEL", 0x00D },
                { "ACTIVE_PLAYER_DYNAMIC_FIELD_RESERACH", 0x00E },
            };
            AssertDynamicLayout(typeof(V253.ActivePlayerDynamicField), typeof(V253.PlayerDynamicField), expected253);
        }

        [Test]
        public void TestClassicTbcPlayerQuestLogSize()
        {
            foreach (var type in new[] { typeof(V251.PlayerField), typeof(V252.PlayerField), typeof(V253.PlayerField) })
            {
                var questLog = Convert.ToInt32(Enum.Parse(type, "PLAYER_QUEST_LOG"));
                var next = Convert.ToInt32(Enum.Parse(type, "PLAYER_VISIBLE_ITEM"));
                Assert.That(next - questLog, Is.EqualTo(400), type.FullName);
            }
        }
    }
}
