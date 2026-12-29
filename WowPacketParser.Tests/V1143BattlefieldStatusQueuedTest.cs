using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1143BattlegroundHandler = WowPacketParserModule.V1_14_3_49821.Parsers.BattlegroundHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1143BattlefieldStatusQueuedTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase(ClientVersionBuild.V1_14_3_43154)]
        [TestCase(ClientVersionBuild.V1_14_3_49821)]
        public void TestBattlefieldStatusQueued1143(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // RequesterGuid PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // Id
            bytes.AddRange(BitConverter.GetBytes(0)); // Type
            bytes.AddRange(BitConverter.GetBytes(0L)); // Time Time64
            bytes.Add(0); // Unknown925 bit
            bytes.AddRange(BitConverter.GetBytes(0u)); // queueIdCount
            bytes.Add(0); // RangeMin
            bytes.Add(0); // RangeMax
            bytes.Add(0); // TeamSize
            bytes.AddRange(BitConverter.GetBytes(0)); // InstanceID
            bytes.Add(0); // RegisteredMatch/TournamentRules bits
            bytes.AddRange(BitConverter.GetBytes(0)); // AverageWaitTime
            bytes.AddRange(BitConverter.GetBytes(0)); // WaitTime
            bytes.AddRange(BitConverter.GetBytes(0)); // Unused920
            bytes.Add(0); // AsGroup/EligibleForMatchmaking/SuspendedQueue bits

            ClientVersion.SetVersion(build);
            var packet = new Packet(bytes.ToArray(), 0x2924, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            V1143BattlegroundHandler.HandleBattlefieldStatusQueued(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
