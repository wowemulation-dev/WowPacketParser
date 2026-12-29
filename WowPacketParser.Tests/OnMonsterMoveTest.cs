using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParserModule.V1_13_2_31446.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class OnMonsterMoveTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildMonsterMovePacket()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[] { 0, 0 }); // MoverGUID packed guid
            bytes.AddRange(new byte[12]); // Position
            bytes.AddRange(new byte[4]); // Id
            bytes.AddRange(new byte[12]); // Destination
            bytes.Add(0x00); // CrzTeleport + StopDistanceTolerance
            bytes.AddRange(new byte[4]); // Flags
            bytes.Add(0x00); // AnimTier
            bytes.AddRange(new byte[4]); // TierTransStartTime
            bytes.AddRange(new byte[4]); // Elapsed
            bytes.AddRange(new byte[4]); // MoveTime
            bytes.AddRange(new byte[4]); // FadeObjectTime
            bytes.Add(0x00); // Mode
            bytes.Add(0x00); // VehicleExitVoluntary byte
            bytes.AddRange(new byte[] { 0, 0 }); // TransportGUID packed guid
            bytes.Add(0x00); // VehicleSeat
            bytes.AddRange(new byte[5]); // Face/counts/flags bit block (37 bits in 5 bytes)
            return bytes.ToArray();
        }

        [Test]
        public void TestClassic1132MonsterMoveLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_13_2_31650);

            var bytes = BuildMonsterMovePacket();
            var writer = new StringBuilder();
            var packet = new Packet(bytes, 0x2DA2, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            MovementHandler.HandleOnMonsterMove(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
