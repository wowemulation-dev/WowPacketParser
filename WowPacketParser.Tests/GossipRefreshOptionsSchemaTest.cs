using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V440NpcHandler = WowPacketParserModule.V4_4_0_54481.Parsers.NpcHandler;
using V550NpcHandler = WowPacketParserModule.V5_5_0_61735.Parsers.NpcHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class GossipRefreshOptionsSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V1_15_7_60141,
                ClientVersionBuild.V1_15_7_60277,
                ClientVersionBuild.V1_15_7_61124,
                ClientVersionBuild.V1_15_7_62797,
                ClientVersionBuild.V1_15_7_63696,
                ClientVersionBuild.V1_15_8_63829,
                ClientVersionBuild.V1_15_8_64858,
                ClientVersionBuild.V1_15_8_66564,
                ClientVersionBuild.V1_15_9_69722,
                ClientVersionBuild.V2_5_5_65417,
                ClientVersionBuild.V2_5_5_65795,
                ClientVersionBuild.V2_5_5_66567,
                ClientVersionBuild.V2_5_5_68101,
                ClientVersionBuild.V2_5_6_68502,
                ClientVersionBuild.V2_5_6_70006,
                ClientVersionBuild.V5_5_0_61735,
                ClientVersionBuild.V5_5_0_62044,
                ClientVersionBuild.V5_5_0_62232,
                ClientVersionBuild.V5_5_0_62959,
                ClientVersionBuild.V5_5_1_63311,
                ClientVersionBuild.V5_5_1_63698,
                ClientVersionBuild.V5_5_2_64068,
                ClientVersionBuild.V5_5_2_64481,
                ClientVersionBuild.V5_5_3_64802,
                ClientVersionBuild.V5_5_3_66128,
                ClientVersionBuild.V5_5_3_66509,
                ClientVersionBuild.V5_5_3_67509,
                ClientVersionBuild.V5_5_4_70032
            })
                yield return new TestCaseData(build);
        }

        private static bool UsesV550(ClientVersionBuild build)
        {
            return !(build >= ClientVersionBuild.V1_15_7_60141 && build <= ClientVersionBuild.V1_15_7_61582);
        }

        private static Type NpcHandlerType(ClientVersionBuild build)
        {
            return UsesV550(build) ? typeof(V550NpcHandler) : typeof(V440NpcHandler);
        }

        private static bool UsesInt32OptionNpc(ClientVersionBuild build)
        {
            return build == ClientVersionBuild.V1_15_9_69722 ||
                   build >= ClientVersionBuild.V2_5_5_65417 ||
                   build >= ClientVersionBuild.V5_5_3_64802 ||
                   build == ClientVersionBuild.V1_15_8_63829 ||
                   build == ClientVersionBuild.V1_15_8_64858 ||
                   build == ClientVersionBuild.V1_15_8_66564;
        }

        private static void AppendBitFields(List<byte> bytes, params (uint Value, int Bits)[] fields)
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

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, 0x640027, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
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
        public void TestGossipRefreshOptionsRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(NpcHandlerType(build), "HandleGossipRefreshOptions",
                Opcode.SMSG_GOSSIP_REFRESH_OPTIONS), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGossipRefreshOptions(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // GossipOptionsCount
            bytes.AddRange(BitConverter.GetBytes(4)); // GossipOptionID
            if (UsesInt32OptionNpc(build))
                bytes.AddRange(BitConverter.GetBytes(1)); // OptionNPC
            else
                bytes.Add(1); // OptionNPC
            bytes.Add(0); // OptionFlags
            bytes.AddRange(BitConverter.GetBytes(5UL)); // OptionCost
            bytes.AddRange(BitConverter.GetBytes(1u)); // Language
            bytes.AddRange(BitConverter.GetBytes(6)); // Flags
            bytes.AddRange(BitConverter.GetBytes(7)); // OrderIndex
            AppendBitFields(bytes, (0u, 12), (0u, 12), (0u, 2), (0u, 1), (0u, 1), (0u, 8));
            bytes.AddRange(BitConverter.GetBytes(0u)); // rewardsCount = 0
            AssertParsed(build, bytes.ToArray(), UsesV550(build)
                ? V550NpcHandler.HandleGossipRefreshOptions
                : V440NpcHandler.HandleGossipRefreshOptions);
        }
    }
}
