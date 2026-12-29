using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;
using V1132SessionHandler = WowPacketParserModule.V1_13_2_31446.Parsers.SessionHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1132SessionSchemaBoundsTest
    {
        private static void AddBits(List<bool> bits, uint value, int count)
        {
            for (var i = count - 1; i >= 0; --i)
                bits.Add(((value >> i) & 1) != 0);
        }

        private static byte[] PackBits(List<bool> bits)
        {
            var bytes = new List<byte>();
            for (var i = 0; i < bits.Count; i += 8)
            {
                byte b = 0;
                for (var j = 0; j < 8; ++j)
                {
                    b <<= 1;
                    if (i + j < bits.Count && bits[i + j])
                        b |= 1;
                }
                bytes.Add(b);
            }
            return bytes.ToArray();
        }

        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestQueryTimeResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var packet = new Packet(new byte[] { 1, 2, 3, 4 }, 0x271F, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            QueryHandler.HandleTimeQueryResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(4));
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestAuthResponseQueued(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // Result
            bytes.Add(0x40); // HasSuccessInfo = 0, HasWaitInfo = 1
            bytes.AddRange(BitConverter.GetBytes(1u)); // WaitCount
            bytes.AddRange(BitConverter.GetBytes(2u)); // WaitTime
            bytes.Add(0); // HasFCM bit

            ClientVersion.SetVersion(build);
            var packet = new Packet(bytes.ToArray(), 0x256C, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            V1132SessionHandler.HandleAuthResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestAuthResponseSuccessEmptyArrays(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // Result
            bytes.Add(0x80); // HasSuccessInfo = 1, HasWaitInfo = 0
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealms count
            bytes.AddRange(BitConverter.GetBytes(0u)); // TimeRested
            bytes.Add(0); // ActiveExpansionLevel
            bytes.Add(0); // AccountExpansionLevel
            bytes.AddRange(BitConverter.GetBytes(0u)); // TimeSecondsUntilPCKick
            bytes.AddRange(BitConverter.GetBytes(0u)); // AvailableClasses count
            bytes.AddRange(BitConverter.GetBytes(0u)); // Templates count
            bytes.AddRange(BitConverter.GetBytes(0u)); // AccountCurrency
            bytes.AddRange(BitConverter.GetBytes(0u)); // Time
            bytes.Add(0); // five flag bits
            bytes.AddRange(BitConverter.GetBytes(0u)); // BillingPlan
            bytes.AddRange(BitConverter.GetBytes(0u)); // TimeRemain
            bytes.AddRange(BitConverter.GetBytes(0u)); // Unk_V7_3_5
            bytes.Add(0); // three InGameRoom bits

            ClientVersion.SetVersion(build);
            var packet = new Packet(bytes.ToArray(), 0x256C, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            V1132SessionHandler.HandleAuthResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestAuthResponseSuccessEntries(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // Result
            bytes.Add(0x80); // HasSuccessInfo = 1, HasWaitInfo = 0
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.AddRange(BitConverter.GetBytes(1u)); // VirtualRealms count
            bytes.AddRange(BitConverter.GetBytes(0u)); // TimeRested
            bytes.Add(0); // ActiveExpansionLevel
            bytes.Add(0); // AccountExpansionLevel
            bytes.AddRange(BitConverter.GetBytes(0u)); // TimeSecondsUntilPCKick
            bytes.AddRange(BitConverter.GetBytes(1u)); // AvailableClasses count
            bytes.AddRange(BitConverter.GetBytes(1u)); // Templates count
            bytes.AddRange(BitConverter.GetBytes(0u)); // AccountCurrency
            bytes.AddRange(BitConverter.GetBytes(0u)); // Time
            bytes.Add(0); // Class
            bytes.Add(0); // ExpansionLevel
            bytes.Add(0); // five flag bits
            bytes.AddRange(BitConverter.GetBytes(0u)); // BillingPlan
            bytes.AddRange(BitConverter.GetBytes(0u)); // TimeRemain
            bytes.AddRange(BitConverter.GetBytes(0u)); // Unk_V7_3_5
            bytes.Add(0); // three InGameRoom bits
            bytes.AddRange(BitConverter.GetBytes(0u)); // RealmAddress
            bytes.AddRange(new byte[3]); // IsLocal/IsInternalRealm + two 8-bit lengths
            bytes.AddRange(BitConverter.GetBytes(0u)); // TemplateSetId
            bytes.AddRange(BitConverter.GetBytes(0u)); // templateClasses count
            bytes.AddRange(new byte[3]); // 7-bit name length + 10-bit description length

            ClientVersion.SetVersion(build);
            var packet = new Packet(bytes.ToArray(), 0x256C, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            V1132SessionHandler.HandleAuthResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        public void TestAuthResponseOptionalFieldsAndStrings(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // Result
            bytes.Add(0x80); // HasSuccessInfo = 1, HasWaitInfo = 0
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.AddRange(BitConverter.GetBytes(1u)); // VirtualRealms count
            bytes.AddRange(BitConverter.GetBytes(0u)); // TimeRested
            bytes.Add(0); // ActiveExpansionLevel
            bytes.Add(0); // AccountExpansionLevel
            bytes.AddRange(BitConverter.GetBytes(0u)); // TimeSecondsUntilPCKick
            bytes.AddRange(BitConverter.GetBytes(0u)); // AvailableClasses count
            bytes.AddRange(BitConverter.GetBytes(1u)); // Templates count
            bytes.AddRange(BitConverter.GetBytes(0u)); // AccountCurrency
            bytes.AddRange(BitConverter.GetBytes(0u)); // Time
            bytes.Add(0x38); // five flag bits: ForceCharacterTemplate=0, horde=1, alliance=1, trialExpiration=1
            bytes.AddRange(BitConverter.GetBytes(0u)); // BillingPlan
            bytes.AddRange(BitConverter.GetBytes(0u)); // TimeRemain
            bytes.AddRange(BitConverter.GetBytes(0u)); // Unk_V7_3_5
            bytes.Add(0); // three InGameRoom bits
            bytes.AddRange(BitConverter.GetBytes((ushort)3)); // NumPlayersHorde
            bytes.AddRange(BitConverter.GetBytes((ushort)4)); // NumPlayersAlliance
            bytes.AddRange(BitConverter.GetBytes(5u)); // ExpansionTrialExpiration

            var realmBits = new List<bool>();
            realmBits.Add(false); // IsLocal
            realmBits.Add(false); // IsInternalRealm
            AddBits(realmBits, 2, 8);
            AddBits(realmBits, 2, 8);
            bytes.AddRange(BitConverter.GetBytes(0u)); // RealmAddress
            bytes.AddRange(PackBits(realmBits));
            bytes.AddRange(Encoding.ASCII.GetBytes("ab"));
            bytes.AddRange(Encoding.ASCII.GetBytes("cd"));

            bytes.AddRange(BitConverter.GetBytes(0u)); // TemplateSetId
            bytes.AddRange(BitConverter.GetBytes(0u)); // templateClasses count
            var templateBits = new List<bool>();
            AddBits(templateBits, 2, 7);
            AddBits(templateBits, 2, 10);
            bytes.AddRange(PackBits(templateBits));
            bytes.AddRange(Encoding.ASCII.GetBytes("ef"));
            bytes.AddRange(Encoding.ASCII.GetBytes("gh"));

            ClientVersion.SetVersion(build);
            var packet = new Packet(bytes.ToArray(), 0x256C, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            V1132SessionHandler.HandleAuthResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
