using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using PlayerData = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_1_63311.PlayerData;
using Handler = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_1_63311.UpdateFieldHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields551Test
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

        [Test]
        public void TestPlayerUpdate551SubTreeMaskBit28()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 5); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 27) | (1u << 28), 32); // outer + CurrentSpecID + SubTreeID
            bits.WriteBits(0, 1); // noQuestLogChangesMask

            var fields = new List<byte>();
            fields.AddRange(BitConverter.GetBytes(0x11223344u)); // CurrentSpecID
            fields.AddRange(BitConverter.GetBytes(0x55667788)); // CurrentCombatTraitConfigSubTreeID
            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(fields);

            var packet = new Packet(bytes.ToArray(), 0, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
            var data = (PlayerData)new Handler().ReadUpdatePlayerData(packet);

            Assert.That(data.CurrentSpecID, Is.EqualTo(0x11223344u));
            Assert.That(data.CurrentCombatTraitConfigSubTreeID, Is.EqualTo(0x55667788));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V5_5_1_63311, false)]
        [TestCase(ClientVersionBuild.V5_5_1_63364, false)]
        [TestCase(ClientVersionBuild.V5_5_1_63393, false)]
        [TestCase(ClientVersionBuild.V5_5_1_63421, false)]
        [TestCase(ClientVersionBuild.V5_5_1_63449, true)]
        [TestCase(ClientVersionBuild.V5_5_1_63538, true)]
        [TestCase(ClientVersionBuild.V5_5_1_63698, true)]
        public void TestPlayerUpdate551LoopMaskShift(ClientVersionBuild build, bool shifted)
        {
            // Bounded mask extraction proved builds >= 63449 shift the five Player loop-section
            // masks by +1 bit. AvgItemLevel (gate 91/92, entry 92/93) discriminates both layouts
            // with a single-float payload; the QuestLog gate (45/46) is left unset in both.
            ClientVersion.SetVersion(build);

            var bits = new BitWriter();
            bits.WriteBits(7, 5); // maskMask: words 0, 1, 2 present
            bits.WriteBits(0u, 32); // word 0: no low-bit fields
            bits.WriteBits(0u, 32); // word 1: QuestLog gate/entries unset
            var word2 = shifted ? (1u << 28) | (1u << 29) // gate 92 + entry 93
                                : (1u << 27) | (1u << 28); // gate 91 + entry 92
            bits.WriteBits(word2, 32);
            bits.WriteBits(0, 1); // noQuestLogChangesMask

            var fields = new List<byte>();
            fields.AddRange(BitConverter.GetBytes(1.0f)); // AvgItemLevel[0]

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(fields);

            var packet = new Packet(bytes.ToArray(), 0, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
            var data = (PlayerData)new Handler().ReadUpdatePlayerData(packet);

            Assert.That(data.AvgItemLevel[0], Is.EqualTo(1.0f));
            Assert.That(data.AvgItemLevel[1], Is.Null);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
        [TestCase(ClientVersionBuild.V5_5_1_63311)]
        [TestCase(ClientVersionBuild.V5_5_1_63698)]
        public void TestAreaTriggerUpdate551MaskLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var word0 = 1u << 0; // outer block
            word0 |= 1u << 19; // RollPitchYaw
            word0 |= 1u << 20; // MovementStartTime
            word0 |= 1u << 21; // CreationTime
            word0 |= 1u << 22; // ZOffset
            word0 |= 1u << 23; // TargetRollPitchYaw
            word0 |= 1u << 24; // Flags
            word0 |= 1u << 26; // ScaleCurveId
            word0 |= 1u << 30; // Facing

            // rawChangesMask[1] = 7 -> changesMask[32], [33], [34].
            var bits = new BitWriter();
            bits.WriteBits(7, 3);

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
            fields.AddRange(BitConverter.GetBytes(0x00000005)); // PathType = 5 (no spline/orbit)
            fields.Add(7); // ShapeType = 7 (no shape payload)
            fields.Add(0x80); // ResetBitReader + HasTargetRollPitchYaw = 1, HasForced = 0
            fields.AddRange(BitConverter.GetBytes(0x3F000000u)); // TargetRollPitchYaw.x = 0.5
            fields.AddRange(BitConverter.GetBytes(0x3F800000u)); // TargetRollPitchYaw.y = 1.0
            fields.AddRange(BitConverter.GetBytes(0x3FC00000u)); // TargetRollPitchYaw.z = 1.5

            var bytes = new List<byte>(BitConverter.GetBytes(word0));
            bytes.AddRange(bits.ToArray());
            bytes.AddRange(fields);

            var packet = new Packet(bytes.ToArray(), 0, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
            var data = (WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_1_63311.AreaTriggerData)new Handler().ReadUpdateAreaTriggerData(packet);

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
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

    }
}
