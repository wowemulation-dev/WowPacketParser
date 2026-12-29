using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550TradeHandler = WowPacketParserModule.V5_5_0_61735.Parsers.TradeHandler;
using V550GroupHandler = WowPacketParserModule.V5_5_0_61735.Parsers.GroupHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553TradeRaidMarkerSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_67509);
        }

        private static byte[] StatusByte(uint status, bool partner = false, bool failure = false)
        {
            var value = (partner ? 0x80u : 0u) | (status << 2) | (failure ? 0x02u : 0u);
            return new[] { (byte)value };
        }

        private static void AssertParsed(ClientVersionBuild build, int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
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

        [TestCaseSource(nameof(Builds))]
        public void TestTradeStatus(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550TradeHandler), "HandleTradeStatus",
                Opcode.SMSG_TRADE_STATUS), Is.True);

            // StateChanged/default path: only the packed status byte.
            AssertParsed(build, 0x3A0017, StatusByte(9, false), V550TradeHandler.HandleTradeStatus);

            // Failed (12): FailureForYou bit in the first byte then two Int32 fields.
            var failed = new List<byte>();
            failed.AddRange(StatusByte(12, true, true));
            failed.AddRange(BitConverter.GetBytes(5));
            failed.AddRange(BitConverter.GetBytes(6));
            AssertParsed(build, 0x3A0017, failed.ToArray(), V550TradeHandler.HandleTradeStatus);

            // Initiated (2): one UInt32.
            var initiated = new List<byte>();
            initiated.AddRange(StatusByte(2));
            initiated.AddRange(BitConverter.GetBytes(7u));
            AssertParsed(build, 0x3A0017, initiated.ToArray(), V550TradeHandler.HandleTradeStatus);

            // Proposed (1): two PackedGuid128 values.
            var proposed = new List<byte>();
            proposed.AddRange(StatusByte(1));
            proposed.AddRange(new byte[4]);
            AssertParsed(build, 0x3A0017, proposed.ToArray(), V550TradeHandler.HandleTradeStatus);

            // WrongRealm (22): one Byte.
            var wrongRealm = new List<byte>();
            wrongRealm.AddRange(StatusByte(22));
            wrongRealm.Add(3);
            AssertParsed(build, 0x3A0017, wrongRealm.ToArray(), V550TradeHandler.HandleTradeStatus);

            // NotEnoughCurrency (25): two Int32 fields.
            var currency = new List<byte>();
            currency.AddRange(StatusByte(25));
            currency.AddRange(BitConverter.GetBytes(8));
            currency.AddRange(BitConverter.GetBytes(9));
            AssertParsed(build, 0x3A0017, currency.ToArray(), V550TradeHandler.HandleTradeStatus);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRaidMarkersChanged(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GroupHandler), "HandleRaidMarkersChanged",
                Opcode.SMSG_RAID_MARKERS_CHANGED), Is.True);

            var empty = new List<byte>();
            empty.Add(1); // PartyIndex
            empty.AddRange(BitConverter.GetBytes(0)); // ActiveMarkers
            empty.Add(0); // count = 0 in high nibble
            AssertParsed(build, 0x3A0039, empty.ToArray(), V550GroupHandler.HandleRaidMarkersChanged);

            var one = new List<byte>();
            one.Add(2); // PartyIndex
            one.AddRange(BitConverter.GetBytes(4)); // ActiveMarkers
            one.Add(0x10); // count = 1 in high nibble
            one.AddRange(new byte[2]); // TransportGUID packed mask
            one.AddRange(BitConverter.GetBytes(100)); // MapID
            one.AddRange(new byte[12]); // Position Vector3
            AssertParsed(build, 0x3A0039, one.ToArray(), V550GroupHandler.HandleRaidMarkersChanged);
        }
    }
}
