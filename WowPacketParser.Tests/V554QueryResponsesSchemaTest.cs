using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550BattlegroundHandler = WowPacketParserModule.V5_5_0_61735.Parsers.BattlegroundHandler;
using V550QueryHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryHandler;
using V550QueryCommunityHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryCommunityHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V554QueryResponsesSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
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

        private static void AssertParsed(int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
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

        [Test]
        public void TestBattlePetQueryResponse()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550QueryHandler), "HandleBattlePetQueryResponse",
                Opcode.SMSG_QUERY_BATTLE_PET_NAME_RESPONSE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(1234)); // CreatureID
            bytes.AddRange(BitConverter.GetBytes(1000UL)); // Timestamp
            AppendBitFields(bytes,
                (1u, 1),  // Allow
                (4u, 8),  // Name length
                (1u, 1),  // HasDeclined
                (1u, 7),  // Declined name length 0
                (0u, 7),
                (0u, 7),
                (0u, 7),
                (0u, 7));
            bytes.Add((byte)'D'); // first declined name
            bytes.AddRange(Encoding.ASCII.GetBytes("Name"));
            AssertParsed(0x4A000C, bytes.ToArray(), V550QueryHandler.HandleBattlePetQueryResponse);

            var denied = new List<byte>();
            denied.AddRange(new byte[2]);
            denied.AddRange(BitConverter.GetBytes(0));
            denied.AddRange(BitConverter.GetBytes(0UL));
            AppendBitFields(denied, (0u, 1)); // Allow false
            AssertParsed(0x4A000C, denied.ToArray(), V550QueryHandler.HandleBattlePetQueryResponse);
        }

        [Test]
        public void TestArenaTeamQueryResponse()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleQueryArenaTeamResponse",
                Opcode.SMSG_QUERY_ARENA_TEAM_RESPONSE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(5u)); // initial TeamID
            bytes.Add(0x80); // Allow bit in top bit
            for (var i = 0; i < 7; ++i)
                bytes.AddRange(BitConverter.GetBytes((uint)(10 + i)));
            bytes.Add((byte)(4u << 1)); // 7-bit name length in top bits
            bytes.AddRange(Encoding.ASCII.GetBytes("Team"));
            AssertParsed(0x4A0012, bytes.ToArray(), V550BattlegroundHandler.HandleQueryArenaTeamResponse);

            var denied = new List<byte>();
            denied.AddRange(BitConverter.GetBytes(5u));
            denied.Add(0x00); // Allow false
            AssertParsed(0x4A0012, denied.ToArray(), V550BattlegroundHandler.HandleQueryArenaTeamResponse);
        }

        [Test]
        public void TestCommunityNameQueryResponse()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550QueryCommunityHandler), "HandleQueryPlayerNameByCommunityIdResponse",
                Opcode.SMSG_QUERY_PLAYER_NAME_BY_COMMUNITY_ID_RESPONSE), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0); // Result = 0
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(123UL)); // CommunityId
            bytes.Add(0); // Field0: flag 0, Name0 length 0
            bytes.AddRange(new byte[5]); // five packed length bytes -> all lengths 0
            bytes.AddRange(new byte[6]); // three PackedGuid128 zero masks
            bytes.AddRange(BitConverter.GetBytes(456UL)); // Unk64
            bytes.AddRange(BitConverter.GetBytes(789u)); // Unk32
            bytes.AddRange(new byte[5]); // five bytes
            bytes.AddRange(BitConverter.GetBytes(42)); // TimerunningSeasonID
            AssertParsed(0x63000B, bytes.ToArray(), V550QueryCommunityHandler.HandleQueryPlayerNameByCommunityIdResponse);

            var failed = new List<byte>();
            failed.Add(1); // Result != 0
            failed.AddRange(new byte[2]); // PackedGuid128 zero mask
            failed.AddRange(BitConverter.GetBytes(123UL)); // CommunityId
            AssertParsed(0x63000B, failed.ToArray(), V550QueryCommunityHandler.HandleQueryPlayerNameByCommunityIdResponse);
        }
    }
}
