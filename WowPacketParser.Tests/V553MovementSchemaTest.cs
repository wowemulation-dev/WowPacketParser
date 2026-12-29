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
    public class V553MovementSchemaTest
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

        private static IEnumerable<TestCaseData> MovementIndexCases()
        {
            var cases = new (Opcode Opcode, int WireOpcode)[]
            {
                (Opcode.SMSG_MOVE_ROOT, 0x4C0027),
                (Opcode.SMSG_MOVE_UNROOT, 0x4C0028),
                (Opcode.SMSG_MOVE_SET_WATER_WALK, 0x4C0029),
                (Opcode.SMSG_MOVE_SET_LAND_WALK, 0x4C002C),
                (Opcode.SMSG_MOVE_SET_HOVERING, 0x4C002F),
                (Opcode.SMSG_MOVE_UNSET_HOVERING, 0x4C0030),
                (Opcode.SMSG_MOVE_SET_CAN_FLY, 0x4C0033),
                (Opcode.SMSG_MOVE_UNSET_CAN_FLY, 0x4C0034)
            };

            foreach (var build in new[] { ClientVersionBuild.V5_5_3_64802, ClientVersionBuild.V5_5_3_67509 })
                foreach (var item in cases)
                    yield return new TestCaseData(build, item.Opcode, item.WireOpcode);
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

        [TestCaseSource(nameof(MovementIndexCases))]
        public void TestMovementIndex(ClientVersionBuild build, Opcode opcode, int wireOpcode)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MovementHandler), "HandleMovementIndex",
                opcode), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(7)); // SequenceIndex
            AssertParsed(build, wireOpcode, bytes.ToArray(), V550MovementHandler.HandleMovementIndex);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestMoveSetVehicleRecId(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MovementHandler), "HandleMoveSetVehicleRecID",
                Opcode.SMSG_MOVE_SET_VEHICLE_REC_ID), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(7)); // SequenceIndex
            bytes.AddRange(BitConverter.GetBytes(42)); // VehicleRecID
            AssertParsed(build, 0x4C0044, bytes.ToArray(), V550MovementHandler.HandleMoveSetVehicleRecID);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestMoveSkipTime(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MovementHandler), "HandleMoveSkipTime",
                Opcode.SMSG_MOVE_SKIP_TIME), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(123u)); // TimeSkipped
            AssertParsed(build, 0x4C0048, bytes.ToArray(), V550MovementHandler.HandleMoveSkipTime);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestFlightSplineSync(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MovementHandler), "HandleFlightSplineSync",
                Opcode.SMSG_FLIGHT_SPLINE_SYNC), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(1.5f)); // SplineDist
            AssertParsed(build, 0x4C005B, bytes.ToArray(), V550MovementHandler.HandleFlightSplineSync);
        }
    }
}
