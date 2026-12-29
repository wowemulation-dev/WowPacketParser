using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550MovementHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MovementHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V554OnMonsterMoveSchemaTest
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

        private static byte[] BuildPacket()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 MoverGUID zero mask
            bytes.AddRange(new byte[3 * 4]); // Position Vector3
            bytes.AddRange(new byte[4]); // Id
            AppendBitFields(bytes,
                (0u, 1), // CrzTeleport
                (0u, 1), // StopUseFaceDirection
                (0u, 3)); // StopDistanceTolerance
            bytes.AddRange(new byte[4]); // Flags
            bytes.Add(0); // Face (default)
            bytes.AddRange(new byte[3 * 4]); // Elapsed, MoveTime, FadeObjectTime
            bytes.Add(0); // Mode
            bytes.AddRange(new byte[2]); // TransportGUID packed mask
            bytes.Add(0); // VehicleSeat
            bytes.Add(0); // PointsCountHi
            bytes.Add(0); // PointsCountLo
            AppendBitFields(bytes,
                (0u, 1), // VehicleExitVoluntary
                (0u, 1), // Interpolate
                (0u, 16), // PackedDeltasCount
                (0u, 1), // HasSplineFilter
                (0u, 1), // HasSpellEffectExtraData
                (0u, 1), // HasJumpExtraData
                (0u, 1), // HasTurnData
                (0u, 1), // HasAnimTier
                (0u, 1)); // SplineBitsUnused
            return bytes.ToArray();
        }

        [Test]
        public void TestOnMonsterMove()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            var method = typeof(V550MovementHandler).GetMethod("HandleOnMonsterMove", BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            Assert.That(method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == Opcode.SMSG_ON_MONSTER_MOVE), Is.True);

            ClientLocale.SetLocale("enUS");
            var bytes = BuildPacket();
            var packet = new Packet(bytes, 0x5E0002, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MovementHandler.HandleOnMonsterMove(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
