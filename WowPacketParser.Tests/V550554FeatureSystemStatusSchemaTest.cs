using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V440MiscHandler = WowPacketParserModule.V4_4_0_54481.Parsers.MiscellaneousHandler;
using V550MiscHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MiscellaneousHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550554FeatureSystemStatusSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static IEnumerable<TestCaseData> LegacyBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
        }

        private static IEnumerable<TestCaseData> Builds550()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_62959);
        }

        private static IEnumerable<TestCaseData> Builds551()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63311);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63698);
        }

        private static IEnumerable<TestCaseData> Builds1157Early()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_60141, false);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_61124, true);
        }

        private static IEnumerable<TestCaseData> Builds1157Late()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_62797, false);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_63306, true);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_63696, true);
        }

        private static IEnumerable<TestCaseData> Builds255()
        {
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_65417);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_68101);
        }

        private static byte[] U32(uint value) => BitConverter.GetBytes(value);
        private static byte[] U16(ushort value) => BitConverter.GetBytes(value);
        private static byte[] U64(ulong value) => BitConverter.GetBytes(value);
        private static byte[] F32(float value) => BitConverter.GetBytes(value);

        private static byte[] PackBits(IReadOnlyList<bool> bits)
        {
            var bytes = new byte[(bits.Count + 7) / 8];
            for (var i = 0; i < bits.Count; ++i)
                if (bits[i])
                    bytes[i / 8] |= (byte)(0x80 >> (i % 8));
            return bytes;
        }

        private static byte[] BuildPacket(bool populated, bool legacy54Bits = false)
        {
            var bytes = new List<byte>();
            var disabledGameModesCount = populated ? 2u : 0u;
            var gameRuleValuesCount = populated ? 2u : 0u;
            var unknown1027Length = populated ? 3 : 0;

            bytes.Add(0); // ComplaintStatus
            bytes.AddRange(U32(1)); // CfgRealmID
            bytes.AddRange(U32(2)); // CfgRealmRecID

            for (var i = 0; i < 5; ++i)
                bytes.AddRange(U32((uint)i)); // RAFSystem

            bytes.AddRange(U32(10)); // CommercePricePollTimeSeconds
            bytes.AddRange(U32(20)); // KioskSessionDurationMinutes
            bytes.AddRange(U64(30)); // RedeemForBalanceAmount
            bytes.AddRange(U32(40)); // BpayStorePurchaseTimeout
            bytes.AddRange(U32(50)); // ClubsPresenceDelay
            bytes.AddRange(U32(60)); // ContentSetID

            bytes.AddRange(U32(disabledGameModesCount));
            bytes.AddRange(U32(gameRuleValuesCount));

            bytes.AddRange(U32(70)); // ActiveTimerunningSeasonID
            bytes.AddRange(U32(80)); // RemainingTimerunningSeasonSeconds
            bytes.AddRange(U16(1)); // MaxPlayerGuidLookupsPerRequest
            bytes.AddRange(U16(2)); // NameLookupTelemetryInterval
            bytes.AddRange(U32(90)); // NotFoundCacheTimeSeconds
            bytes.AddRange(U32(100)); // RealmPvpTypeOverride

            for (var i = 0; i < 3; ++i)
                bytes.AddRange(U32((uint)(110 + i))); // AddonChatThrottle

            for (var i = 0; i < 2; ++i)
                bytes.AddRange(U32((uint)(120 + i))); // GuildChatThrottle

            for (var i = 0; i < 2; ++i)
                bytes.AddRange(U32((uint)(130 + i))); // GroupChatThrottle

            for (var i = 0; i < 3; ++i)
                bytes.AddRange(F32(i + 0.5f)); // AddonPerformanceMsg

            for (var i = 0; i < disabledGameModesCount; ++i)
            {
                bytes.Add((byte)i); // GameMode
                bytes.AddRange(U32((uint)(200 + i))); // ContentSetID
                bytes.AddRange(U32((uint)(300 + i))); // GameModeRecordID
            }

            for (var i = 0; i < gameRuleValuesCount; ++i)
            {
                bytes.AddRange(U32((uint)(400 + i))); // Rule
                bytes.AddRange(U32((uint)(500 + i))); // Value
                bytes.AddRange(F32(i + 1.25f)); // ValueF
            }

            var bits = new List<bool>();
            for (var i = 0; i < (legacy54Bits ? 45 : 43); ++i)
                bits.Add(populated);
            for (var i = 9; i >= 0; --i)
                bits.Add(((unknown1027Length >> i) & 1) != 0);
            for (var i = 0; i < (legacy54Bits ? 9 : 7); ++i)
                bits.Add(populated);
            while (bits.Count < 64)
                bits.Add(false);
            bytes.AddRange(PackBits(bits));

            for (var i = 0; i < 22; ++i)
                bytes.AddRange(F32(i + 0.25f)); // QuickJoinConfig
            bytes.Add(0); // ToastsDisabled bit

            if (populated)
            {
                for (var i = 0; i < 3; ++i)
                    bytes.AddRange(U32((uint)(600 + i))); // SessionAlert

                bytes.AddRange(U32(3)); // RaceClassExpansionLevelsCount
                bytes.AddRange(new byte[] { 1, 2, 3 }); // RaceClassExpansionLevels
            }

            for (var i = 0; i < unknown1027Length; ++i)
                bytes.Add((byte)('A' + i)); // Unknown1027

            bytes.Add(0); // VoiceChatManagerSettings.IsSquelched bit
            bytes.Add(0); // VoiceChatManagerSettings.BnetAccountID low mask
            bytes.Add(0); // VoiceChatManagerSettings.BnetAccountID high mask
            bytes.Add(0); // VoiceChatManagerSettings.GuildGUID low mask
            bytes.Add(0); // VoiceChatManagerSettings.GuildGUID high mask

            if (populated)
            {
                bytes.Add(0); // EuropaTicketSystemStatus flags
                for (var i = 0; i < 8; ++i)
                    bytes.AddRange(U32((uint)(700 + i))); // ThrottleState + ExpensiveThrottleState
            }

            return bytes.ToArray();
        }

        private static byte[] BuildLegacyPacket(bool populated)
        {
            var bytes = new List<byte>();
            var gameRuleValuesCount = populated ? 2u : 0u;
            var unknown1027Length = populated ? 3 : 0;

            bytes.Add(0); // ComplaintStatus
            bytes.AddRange(U32(1)); // CfgRealmID
            bytes.AddRange(U32(2)); // CfgRealmRecID

            for (var i = 0; i < 5; ++i)
                bytes.AddRange(U32((uint)i)); // RAFSystem

            bytes.AddRange(U32(10)); // CommercePricePollTimeSeconds
            bytes.AddRange(U32(20)); // KioskSessionDurationMinutes
            bytes.AddRange(U64(30)); // RedeemForBalanceAmount
            bytes.AddRange(U32(40)); // BpayStorePurchaseTimeout
            bytes.AddRange(U32(50)); // ClubsPresenceDelay
            bytes.AddRange(U32(60)); // ContentSetID
            bytes.AddRange(U32(gameRuleValuesCount));

            bytes.AddRange(U32(70)); // ActiveTimerunningSeasonID
            bytes.AddRange(U32(80)); // RemainingTimerunningSeasonSeconds
            bytes.AddRange(U16(1)); // MaxPlayerGuidLookupsPerRequest
            bytes.AddRange(U16(2)); // NameLookupTelemetryInterval
            bytes.AddRange(U32(90)); // NotFoundCacheTimeSeconds
            bytes.AddRange(U32(100)); // RealmPvpTypeOverride

            for (var i = 0; i < 3; ++i)
                bytes.AddRange(U32((uint)(110 + i))); // AddonChatThrottle

            for (var i = 0; i < 2; ++i)
                bytes.AddRange(U32((uint)(120 + i))); // GuildChatThrottle

            for (var i = 0; i < 2; ++i)
                bytes.AddRange(U32((uint)(130 + i))); // GroupChatThrottle

            for (var i = 0; i < 3; ++i)
                bytes.AddRange(F32(i + 0.5f)); // AddonPerformanceMsg

            for (var i = 0; i < gameRuleValuesCount; ++i)
            {
                bytes.AddRange(U32((uint)(400 + i))); // Rule
                bytes.AddRange(U32((uint)(500 + i))); // Value
                bytes.AddRange(F32(i + 1.25f)); // ValueF
            }

            var bits = new List<bool>();
            for (var i = 0; i < 45; ++i)
                bits.Add(populated);
            for (var i = 9; i >= 0; --i)
                bits.Add(((unknown1027Length >> i) & 1) != 0);
            for (var i = 0; i < 9; ++i)
                bits.Add(populated);
            bytes.AddRange(PackBits(bits));

            for (var i = 0; i < 22; ++i)
                bytes.AddRange(F32(i + 0.25f)); // QuickJoinConfig
            bytes.Add(0); // ToastsDisabled bit

            if (populated)
            {
                for (var i = 0; i < 3; ++i)
                    bytes.AddRange(U32((uint)(600 + i))); // SessionAlert

                bytes.AddRange(U32(3)); // RaceClassExpansionLevelsCount
                bytes.AddRange(new byte[] { 1, 2, 3 }); // RaceClassExpansionLevels
            }

            for (var i = 0; i < unknown1027Length; ++i)
                bytes.Add((byte)('A' + i)); // Unknown1027

            bytes.Add(0); // VoiceChatManagerSettings.IsSquelched bit
            bytes.Add(0); // VoiceChatManagerSettings.BnetAccountID low mask
            bytes.Add(0); // VoiceChatManagerSettings.BnetAccountID high mask
            bytes.Add(0); // VoiceChatManagerSettings.GuildGUID low mask
            bytes.Add(0); // VoiceChatManagerSettings.GuildGUID high mask

            if (populated)
            {
                bytes.Add(0); // EuropaTicketSystemStatus flags
                for (var i = 0; i < 4; ++i)
                    bytes.AddRange(U32((uint)(700 + i))); // ThrottleState
            }

            return bytes.ToArray();
        }

        private static byte[] Build550Packet(bool populated)
        {
            var bytes = new List<byte>();
            var gameRuleValuesCount = populated ? 2u : 0u;
            var unknown1027Length = populated ? 3 : 0;

            bytes.Add(0); // ComplaintStatus
            bytes.AddRange(U32(1)); // CfgRealmID
            bytes.AddRange(U32(2)); // CfgRealmRecID
            for (var i = 0; i < 5; ++i)
                bytes.AddRange(U32((uint)i)); // RAFSystem
            bytes.AddRange(U32(10)); // CommercePricePollTimeSeconds
            bytes.AddRange(U32(20)); // KioskSessionDurationMinutes
            bytes.AddRange(U64(30)); // RedeemForBalanceAmount
            bytes.AddRange(U32(40)); // BpayStorePurchaseTimeout
            bytes.AddRange(U32(50)); // ClubsPresenceDelay
            bytes.AddRange(U32(55)); // ClubPresenceUnsubscribeDelay
            bytes.AddRange(U32(60)); // ContentSetID
            bytes.AddRange(U32(gameRuleValuesCount));

            bytes.AddRange(U32(70)); // ActiveTimerunningSeasonID
            bytes.AddRange(U32(80)); // RemainingTimerunningSeasonSeconds
            bytes.AddRange(U16(1)); // MaxPlayerGuidLookupsPerRequest
            bytes.AddRange(U16(2)); // NameLookupTelemetryInterval
            bytes.AddRange(U32(90)); // NotFoundCacheTimeSeconds
            bytes.AddRange(U32(100)); // RealmPvpTypeOverride
            for (var i = 0; i < 3; ++i)
                bytes.AddRange(U32((uint)(110 + i))); // AddonChatThrottle
            for (var i = 0; i < 3; ++i)
                bytes.AddRange(F32(i + 0.5f)); // AddonPerformanceMsg

            for (var i = 0; i < gameRuleValuesCount; ++i)
            {
                bytes.AddRange(U32((uint)(400 + i))); // Rule
                bytes.AddRange(U32((uint)(500 + i))); // Value
                bytes.AddRange(F32(i + 1.25f)); // ValueF
            }

            var bits = new List<bool>();
            for (var i = 0; i < 47; ++i)
                bits.Add(populated);
            for (var i = 6; i >= 0; --i)
                bits.Add(((unknown1027Length >> i) & 1) != 0);
            for (var i = 0; i < 9; ++i)
                bits.Add(populated);
            while (bits.Count < 64)
                bits.Add(false);
            bytes.AddRange(PackBits(bits));

            for (var i = 0; i < 22; ++i)
                bytes.AddRange(F32(i + 0.25f)); // QuickJoinConfig
            bytes.Add(0); // ToastsDisabled bit

            if (populated)
            {
                for (var i = 0; i < 3; ++i)
                    bytes.AddRange(U32((uint)(600 + i))); // SessionAlert
                bytes.AddRange(U32(3)); // RaceClassExpansionLevelsCount
                bytes.AddRange(new byte[] { 1, 2, 3 }); // RaceClassExpansionLevels
            }

            for (var i = 0; i < unknown1027Length; ++i)
                bytes.Add((byte)('A' + i)); // Unknown1027

            bytes.Add(0); // IsSquelched bit
            bytes.Add(0); bytes.Add(0); // BnetAccountID masks
            bytes.Add(0); bytes.Add(0); // GuildGUID masks

            if (populated)
            {
                bytes.Add(0); // EuropaTicketSystemStatus flags
                for (var i = 0; i < 4; ++i)
                    bytes.AddRange(U32((uint)(700 + i))); // ThrottleState
            }

            return bytes.ToArray();
        }

        private static byte[] Build551Packet(bool populated)
        {
            var bytes = new List<byte>();
            var gameRuleValuesCount = populated ? 2u : 0u;
            var unknown1027Length = populated ? 3 : 0;

            bytes.Add(0); // ComplaintStatus
            bytes.AddRange(U32(1)); // CfgRealmID
            bytes.AddRange(U32(2)); // CfgRealmRecID
            for (var i = 0; i < 5; ++i)
                bytes.AddRange(U32((uint)i)); // RAFSystem
            bytes.AddRange(U32(10)); // CommercePricePollTimeSeconds
            bytes.AddRange(U32(20)); // KioskSessionDurationMinutes
            bytes.AddRange(U64(30)); // RedeemForBalanceAmount
            bytes.AddRange(U32(40)); // BpayStorePurchaseTimeout
            bytes.AddRange(U32(50)); // ClubsPresenceDelay
            bytes.AddRange(U32(60)); // ContentSetID
            bytes.AddRange(U32(gameRuleValuesCount));

            bytes.AddRange(U32(70)); // ActiveTimerunningSeasonID
            bytes.AddRange(U32(80)); // RemainingTimerunningSeasonSeconds
            bytes.AddRange(U16(1)); // MaxPlayerGuidLookupsPerRequest
            bytes.AddRange(U16(2)); // NameLookupTelemetryInterval
            bytes.AddRange(U32(90)); // NotFoundCacheTimeSeconds
            bytes.AddRange(U32(100)); // RealmPvpTypeOverride
            for (var i = 0; i < 3; ++i)
                bytes.AddRange(U32((uint)(110 + i))); // AddonChatThrottle
            for (var i = 0; i < 3; ++i)
                bytes.AddRange(F32(i + 0.5f)); // AddonPerformanceMsg

            for (var i = 0; i < gameRuleValuesCount; ++i)
            {
                bytes.AddRange(U32((uint)(400 + i))); // Rule
                bytes.AddRange(U32((uint)(500 + i))); // Value
                bytes.AddRange(F32(i + 1.25f)); // ValueF
            }

            var bits = new List<bool>();
            for (var i = 0; i < 45; ++i)
                bits.Add(populated);
            for (var i = 9; i >= 0; --i)
                bits.Add(((unknown1027Length >> i) & 1) != 0);
            for (var i = 0; i < 9; ++i)
                bits.Add(populated);
            bytes.AddRange(PackBits(bits));

            for (var i = 0; i < 22; ++i)
                bytes.AddRange(F32(i + 0.25f)); // QuickJoinConfig
            bytes.Add(0); // ToastsDisabled bit

            if (populated)
            {
                for (var i = 0; i < 3; ++i)
                    bytes.AddRange(U32((uint)(600 + i))); // SessionAlert
                bytes.AddRange(U32(3)); // RaceClassExpansionLevelsCount
                bytes.AddRange(new byte[] { 1, 2, 3 }); // RaceClassExpansionLevels
            }

            for (var i = 0; i < unknown1027Length; ++i)
                bytes.Add((byte)('A' + i)); // Unknown1027

            bytes.Add(0); // IsSquelched bit
            bytes.Add(0); bytes.Add(0); // BnetAccountID masks
            bytes.Add(0); bytes.Add(0); // GuildGUID masks

            if (populated)
            {
                bytes.Add(0); // EuropaTicketSystemStatus flags
                for (var i = 0; i < 4; ++i)
                    bytes.AddRange(U32((uint)(700 + i))); // ThrottleState
            }

            return bytes.ToArray();
        }

        private static byte[] Build1157Packet(bool populated, bool extendedBits, bool guildGroupChat, bool legacyQuickJoinBitFirst)
        {
            var bytes = new List<byte>();
            var gameRuleValuesCount = populated ? 2u : 0u;
            var unknown1027Length = populated ? 3 : 0;

            bytes.Add(0); // ComplaintStatus
            bytes.AddRange(U32(1)); // CfgRealmID
            bytes.AddRange(U32(2)); // CfgRealmRecID
            for (var i = 0; i < 5; ++i)
                bytes.AddRange(U32((uint)i)); // RAFSystem
            bytes.AddRange(U32(10)); // CommercePricePollTimeSeconds
            bytes.AddRange(U32(20)); // KioskSessionDurationMinutes
            bytes.AddRange(U64(30)); // RedeemForBalanceAmount
            bytes.AddRange(U32(40)); // BpayStorePurchaseTimeout
            bytes.AddRange(U32(50)); // ClubsPresenceDelay
            bytes.AddRange(U32(55)); // ClubPresenceUnsubscribeDelay
            bytes.AddRange(U32(60)); // ContentSetID
            bytes.AddRange(U32(gameRuleValuesCount));

            bytes.AddRange(U32(70)); // ActiveTimerunningSeasonID
            bytes.AddRange(U32(80)); // RemainingTimerunningSeasonSeconds
            bytes.AddRange(U16(1)); // MaxPlayerGuidLookupsPerRequest
            bytes.AddRange(U16(2)); // NameLookupTelemetryInterval
            bytes.AddRange(U32(90)); // NotFoundCacheTimeSeconds
            bytes.AddRange(U32(100)); // RealmPvpTypeOverride
            for (var i = 0; i < 3; ++i)
                bytes.AddRange(U32((uint)(110 + i))); // AddonChatThrottle
            if (guildGroupChat)
            {
                for (var i = 0; i < 2; ++i)
                    bytes.AddRange(U32((uint)(120 + i))); // GuildChatThrottle
                for (var i = 0; i < 2; ++i)
                    bytes.AddRange(U32((uint)(130 + i))); // GroupChatThrottle
            }
            for (var i = 0; i < 3; ++i)
                bytes.AddRange(F32(i + 0.5f)); // AddonPerformanceMsg

            for (var i = 0; i < gameRuleValuesCount; ++i)
            {
                bytes.AddRange(U32((uint)(400 + i))); // Rule
                bytes.AddRange(U32((uint)(500 + i))); // Value
                bytes.AddRange(F32(i + 1.25f)); // ValueF
            }

            var bits = new List<bool>();
            for (var i = 0; i < 48; ++i)
                bits.Add(populated);
            for (var i = 6; i >= 0; --i)
                bits.Add(((unknown1027Length >> i) & 1) != 0);
            var postFlags = extendedBits ? 9 : 7;
            for (var i = 0; i < postFlags; ++i)
                bits.Add(populated);
            while (bits.Count < 64)
                bits.Add(false);
            bytes.AddRange(PackBits(bits));

            if (legacyQuickJoinBitFirst)
            {
                bytes.Add(0); // ToastsDisabled bit
                for (var i = 0; i < 22; ++i)
                    bytes.AddRange(F32(i + 0.25f)); // QuickJoinConfig
            }
            else
            {
                for (var i = 0; i < 22; ++i)
                    bytes.AddRange(F32(i + 0.25f)); // QuickJoinConfig
                bytes.Add(0); // ToastsDisabled bit
            }

            if (populated)
            {
                for (var i = 0; i < 3; ++i)
                    bytes.AddRange(U32((uint)(600 + i))); // SessionAlert
                bytes.AddRange(U32(3)); // RaceClassExpansionLevelsCount
                bytes.AddRange(new byte[] { 1, 2, 3 }); // RaceClassExpansionLevels
            }

            for (var i = 0; i < unknown1027Length; ++i)
                bytes.Add((byte)('A' + i)); // Unknown1027

            bytes.Add(0); // IsSquelched bit
            bytes.Add(0); bytes.Add(0); // BnetAccountID masks
            bytes.Add(0); bytes.Add(0); // GuildGUID masks

            if (populated)
            {
                bytes.Add(0); // EuropaTicketSystemStatus flags
                for (var i = 0; i < 4; ++i)
                    bytes.AddRange(U32((uint)(700 + i))); // ThrottleState
            }

            return bytes.ToArray();
        }

        private static bool HasRegisteredParser(Type type, string methodName, Opcode opcode)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestFeatureSystemStatusRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscHandler), "HandleFeatureSystemStatus",
                Opcode.SMSG_FEATURE_SYSTEM_STATUS), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestFeatureSystemStatusMinimal(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPacket(false);
            var packet = new Packet(bytes, 0x460063, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestFeatureSystemStatusPopulated(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPacket(true);
            var packet = new Packet(bytes, 0x460063, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(LegacyBuilds))]
        public void TestLegacyFeatureSystemStatusRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscHandler), "HandleFeatureSystemStatus",
                Opcode.SMSG_FEATURE_SYSTEM_STATUS), Is.True);
        }

        [TestCaseSource(nameof(LegacyBuilds))]
        public void TestLegacyFeatureSystemStatusMinimal(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildLegacyPacket(false);
            var packet = new Packet(bytes, 0x3A0059, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(LegacyBuilds))]
        public void TestLegacyFeatureSystemStatusPopulated(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildLegacyPacket(true);
            var packet = new Packet(bytes, 0x3A0059, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds550))]
        public void Test550FeatureSystemStatusMinimal(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = Build550Packet(false);
            var packet = new Packet(bytes, 0x3C0059, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds550))]
        public void Test550FeatureSystemStatusPopulated(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = Build550Packet(true);
            var packet = new Packet(bytes, 0x3C0059, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds551))]
        public void Test551FeatureSystemStatusMinimal(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = Build551Packet(false);
            var packet = new Packet(bytes, 0x3A0059, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds551))]
        public void Test551FeatureSystemStatusPopulated(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = Build551Packet(true);
            var packet = new Packet(bytes, 0x3A0059, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds1157Early))]
        public void Test1157EarlyFeatureSystemStatusPopulated(ClientVersionBuild build, bool extendedBits)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = Build1157Packet(true, extendedBits, false, true);
            var packet = new Packet(bytes, 0x3C0059, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V440MiscHandler.HandleFeatureSystemStatus442(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds1157Early))]
        public void Test1157EarlyFeatureSystemStatusMinimal(ClientVersionBuild build, bool extendedBits)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = Build1157Packet(false, extendedBits, false, true);
            var packet = new Packet(bytes, 0x3C0059, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V440MiscHandler.HandleFeatureSystemStatus442(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds1157Late))]
        public void Test1157LateFeatureSystemStatusPopulated(ClientVersionBuild build, bool guildGroupChat)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = Build1157Packet(true, true, guildGroupChat, true);
            var packet = new Packet(bytes, 0x3C0059, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds1157Late))]
        public void Test1157LateFeatureSystemStatusMinimal(ClientVersionBuild build, bool guildGroupChat)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = Build1157Packet(false, true, guildGroupChat, true);
            var packet = new Packet(bytes, 0x3C0059, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds255))]
        public void Test255FeatureSystemStatusPopulated(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPacket(true, legacy54Bits: true);
            var packet = new Packet(bytes, 0x44005D, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds255))]
        public void Test255FeatureSystemStatusMinimal(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPacket(false, legacy54Bits: true);
            var packet = new Packet(bytes, 0x44005D, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MiscHandler.HandleFeatureSystemStatus(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
