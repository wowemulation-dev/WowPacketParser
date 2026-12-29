using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using AreaTriggerData552 = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_2_64068.AreaTriggerData;
using AreaTriggerData553 = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_3_64802.AreaTriggerData;
using Handler552 = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_2_64068.UpdateFieldHandler;
using Handler553 = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_3_64802.UpdateFieldHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields552553Test
    {
        private sealed class BitWriter
        {
            private readonly List<byte> _bytes = new List<byte>();
            private int _bit;
            private byte _current;

            public void WriteBits(uint value, int count)
            {
                for (var i = count - 1; i >= 0; --i)
                {
                    if (((value >> i) & 1) != 0)
                        _current |= (byte)(1 << (7 - _bit));
                    if (++_bit == 8)
                    {
                        _bytes.Add(_current);
                        _current = 0;
                        _bit = 0;
                    }
                }
            }

            public void AlignByte()
            {
                if (_bit == 0)
                    return;
                _bytes.Add(_current);
                _current = 0;
                _bit = 0;
            }

            public byte[] ToArray()
            {
                AlignByte();
                return _bytes.ToArray();
            }
        }

        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet BuildAreaTriggerPacket()
        {
            var word0 = 1u << 0; // outer block
            word0 |= 1u << 19; // RollPitchYaw
            word0 |= 1u << 20; // MovementStartTime
            word0 |= 1u << 21; // CreationTime
            word0 |= 1u << 22; // ZOffset
            word0 |= 1u << 23; // TargetRollPitchYaw
            word0 |= 1u << 24; // Flags
            word0 |= 1u << 26; // ScaleCurveId
            word0 |= 1u << 30; // Facing

            var bits = new BitWriter();
            bits.WriteBits(7, 3); // changesMask[32], [33], [34]

            var fields = new List<byte>();
            fields.AddRange(BitConverter.GetBytes(0x3F800000u)); // RollPitchYaw.x = 1.0
            fields.AddRange(BitConverter.GetBytes(0x40000000u)); // RollPitchYaw.y = 2.0
            fields.AddRange(BitConverter.GetBytes(0x40400000u)); // RollPitchYaw.z = 3.0
            fields.AddRange(BitConverter.GetBytes(0x11111111u)); // MovementStartTime
            fields.AddRange(BitConverter.GetBytes(0x22222222u)); // CreationTime
            fields.AddRange(BitConverter.GetBytes(0x3F400000u)); // ZOffset = 0.75
            fields.AddRange(BitConverter.GetBytes(0x33333333u)); // Flags
            fields.AddRange(BitConverter.GetBytes(0x44444444u)); // ScaleCurveId
            fields.AddRange(BitConverter.GetBytes(0x3FA00000u)); // Facing = 1.25
            fields.AddRange(BitConverter.GetBytes(0x00000005)); // PathType = 5
            fields.Add(7); // ShapeType = 7 (no shape payload)
            fields.Add(0x80); // HasTargetRollPitchYaw = 1, HasForced = 0
            fields.AddRange(BitConverter.GetBytes(0x3F000000u)); // TargetRollPitchYaw.x = 0.5
            fields.AddRange(BitConverter.GetBytes(0x3F800000u)); // TargetRollPitchYaw.y = 1.0
            fields.AddRange(BitConverter.GetBytes(0x3FC00000u)); // TargetRollPitchYaw.z = 1.5

            var bytes = new List<byte>(BitConverter.GetBytes(word0));
            bytes.AddRange(bits.ToArray());
            bytes.AddRange(fields);
            return new Packet(bytes.ToArray(), 0, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        [TestCase(ClientVersionBuild.V5_5_2_64068)]
        [TestCase(ClientVersionBuild.V5_5_2_64481)]
        public void TestAreaTriggerUpdate552MaskLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var packet = BuildAreaTriggerPacket();
            var data = (AreaTriggerData552)new Handler552().ReadUpdateAreaTriggerData(packet);

            Assert.That(data.RollPitchYaw.X, Is.EqualTo(1.0f));
            Assert.That(data.RollPitchYaw.Y, Is.EqualTo(2.0f));
            Assert.That(data.RollPitchYaw.Z, Is.EqualTo(3.0f));
            Assert.That(data.MovementStartTime, Is.EqualTo(0x11111111u));
            Assert.That(data.CreationTime, Is.EqualTo(0x22222222u));
            Assert.That(data.ZOffset, Is.EqualTo(0.75f));
            Assert.That(data.Flags, Is.EqualTo(0x33333333u));
            Assert.That(data.ScaleCurveId, Is.EqualTo(0x44444444u));
            Assert.That(data.Facing, Is.EqualTo(1.25f));
            Assert.That(data.PathType, Is.EqualTo(5));
            Assert.That(data.ShapeType, Is.EqualTo((byte)7));
            Assert.That(data.TargetRollPitchYaw.HasValue, Is.True);
            Assert.That(data.TargetRollPitchYaw.Value.X, Is.EqualTo(0.5f));
            Assert.That(data.TargetRollPitchYaw.Value.Y, Is.EqualTo(1.0f));
            Assert.That(data.TargetRollPitchYaw.Value.Z, Is.EqualTo(1.5f));
        }

        [TestCase(ClientVersionBuild.V5_5_3_64802)]
        [TestCase(ClientVersionBuild.V5_5_3_67509)]
        public void TestAreaTriggerUpdate553MaskLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var packet = BuildAreaTriggerPacket();
            var data = (AreaTriggerData553)new Handler553().ReadUpdateAreaTriggerData(packet);

            Assert.That(data.RollPitchYaw.X, Is.EqualTo(1.0f));
            Assert.That(data.RollPitchYaw.Y, Is.EqualTo(2.0f));
            Assert.That(data.RollPitchYaw.Z, Is.EqualTo(3.0f));
            Assert.That(data.MovementStartTime, Is.EqualTo(0x11111111u));
            Assert.That(data.CreationTime, Is.EqualTo(0x22222222u));
            Assert.That(data.ZOffset, Is.EqualTo(0.75f));
            Assert.That(data.Flags, Is.EqualTo(0x33333333u));
            Assert.That(data.ScaleCurveId, Is.EqualTo(0x44444444u));
            Assert.That(data.Facing, Is.EqualTo(1.25f));
            Assert.That(data.PathType, Is.EqualTo(5));
            Assert.That(data.ShapeType, Is.EqualTo((byte)7));
            Assert.That(data.TargetRollPitchYaw.HasValue, Is.True);
            Assert.That(data.TargetRollPitchYaw.Value.X, Is.EqualTo(0.5f));
            Assert.That(data.TargetRollPitchYaw.Value.Y, Is.EqualTo(1.0f));
            Assert.That(data.TargetRollPitchYaw.Value.Z, Is.EqualTo(1.5f));
        }
    }
}
