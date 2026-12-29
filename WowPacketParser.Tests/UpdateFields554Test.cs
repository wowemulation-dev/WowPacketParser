using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using AreaTriggerData = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_4_70032.AreaTriggerData;
using AreaTriggerPeriodModifier = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_4_70032.AreaTriggerActionSetPeriodModifier;
using ConversationData = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_4_70032.ConversationData;
using ConversationLine = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_4_70032.ConversationLine;
using GameObjectData = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_4_70032.GameObjectData;
using Handler = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_4_70032.UpdateFieldHandler;
using OverrideCurve = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_4_70032.OverrideCurve;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields554Test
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

        private static Packet NewPacket(byte[] bytes)
        {
            return new Packet(bytes, 0, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestUpdateFieldHandlerSelection554(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V5_5_0_61735);
            Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
        }


        [Test]
        public void TestActivePlayer554ExplicitlyBlocked()
        {
            var handler = new Handler();
            Assert.Throws<NotSupportedException>(() =>
                handler.ReadCreateActivePlayerData(NewPacket(Array.Empty<byte>()), UpdateFieldFlag.None));
            Assert.Throws<NotSupportedException>(() =>
                handler.ReadUpdateActivePlayerData(NewPacket(Array.Empty<byte>())));
        }

        [Test]
        public void TestConversationUpdate554DontPlayAndLastLineEndTime()
        {
            var bits = new BitWriter();
            bits.WriteBits((1u << 0) | (1u << 1) | (1u << 4), 5); // outer, DontPlay, LastLineEndTime
            bits.WriteBits(1, 1); // DontPlayBroadcastTextSounds
            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(BitConverter.GetBytes(0x11223344));

            var packet = NewPacket(bytes.ToArray());
            var data = (ConversationData)new Handler().ReadUpdateConversationData(packet);

            Assert.That(data.DontPlayBroadcastTextSounds, Is.True);
            Assert.That(data.LastLineEndTime, Is.EqualTo(0x11223344));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestConversationUpdate554Lines()
        {
            var bits = new BitWriter();
            bits.WriteBits((1u << 0) | (1u << 2), 5); // outer + Lines
            bits.WriteBits(1u, 32); // line count
            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(BitConverter.GetBytes(0x11111111)); // ConversationLineID
            bytes.AddRange(BitConverter.GetBytes(0x22222222)); // BroadcastTextID
            bytes.AddRange(BitConverter.GetBytes(0x33333333u)); // StartTime
            bytes.AddRange(BitConverter.GetBytes(0x44444444)); // UiCameraID
            bytes.Add(5); // ActorIndex
            bytes.Add(6); // Flags

            var packet = NewPacket(bytes.ToArray());
            var data = (ConversationData)new Handler().ReadUpdateConversationData(packet);

            Assert.That(data.Lines, Is.Not.Null);
            Assert.That(data.Lines.Length, Is.EqualTo(1));
            Assert.That(data.Lines[0].ConversationLineID, Is.EqualTo(0x11111111));
            Assert.That(((ConversationLine)data.Lines[0]).BroadcastTextID, Is.EqualTo(0x22222222));
            Assert.That(data.Lines[0].StartTime, Is.EqualTo(0x33333333u));
            Assert.That(data.Lines[0].UiCameraID, Is.EqualTo(0x44444444));
            Assert.That(data.Lines[0].ActorIndex, Is.EqualTo((byte)5));
            Assert.That(data.Lines[0].Flags, Is.EqualTo((byte)6));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestAreaTriggerUpdate554Layout()
        {
            var word0 = (1u << 0) | (1u << 13) | (1u << 17) | (1u << 18) | (1u << 26) | (1u << 31);
            var word1Bits = new BitWriter();
            word1Bits.WriteBits((1u << 0) | (1u << 1) | (1u << 3) | (1u << 4) | (1u << 5), 6);
            var bytes = new List<byte>(BitConverter.GetBytes(word0));
            bytes.AddRange(word1Bits.ToArray());

            // First outer block fields (bits 13, 17, 18, 26, 31).
            bytes.AddRange(BitConverter.GetBytes(0x11111111u)); // TimeToTargetShape
            bytes.AddRange(BitConverter.GetBytes(1.5f)); // BoundsRadius2D
            bytes.AddRange(BitConverter.GetBytes(0x22222222u)); // DecalPropertiesID
            bytes.AddRange(BitConverter.GetBytes(0x33333333u)); // Flags
            bytes.AddRange(BitConverter.GetBytes(0x44444444u)); // MoveCurveId

            // High-word block fields (bits 33, 35, 36, 37).
            bytes.AddRange(BitConverter.GetBytes(1.25f)); // Facing
            bytes.AddRange(BitConverter.GetBytes(5)); // PathType
            bytes.Add(7); // ShapeType (no shape payload)
            var periodBits = new BitWriter();
            periodBits.WriteBits(7, 3); // outer + both fields
            bytes.AddRange(periodBits.ToArray());
            bytes.AddRange(BitConverter.GetBytes(0.5f)); // PeriodModifier.Field_0
            bytes.AddRange(BitConverter.GetBytes(0.75f)); // PeriodModifier.Field_4

            var flagBits = new BitWriter();
            flagBits.WriteBits(0, 1); // HasTargetRollPitchYaw
            flagBits.WriteBits(0, 1); // HasForcedPositionAndRotation
            bytes.AddRange(flagBits.ToArray());

            var packet = NewPacket(bytes.ToArray());
            var data = (AreaTriggerData)new Handler().ReadUpdateAreaTriggerData(packet);

            Assert.That(data.TimeToTargetShape, Is.EqualTo(0x11111111u));
            Assert.That(data.BoundsRadius2D, Is.EqualTo(1.5f));
            Assert.That(data.DecalPropertiesID, Is.EqualTo(0x22222222u));
            Assert.That(data.Flags, Is.EqualTo(0x33333333u));
            Assert.That(data.MoveCurveId, Is.EqualTo(0x44444444u));
            Assert.That(data.Facing, Is.EqualTo(1.25f));
            Assert.That(data.PathType, Is.EqualTo(5));
            Assert.That(data.ShapeType, Is.EqualTo((byte)7));
            var period = (AreaTriggerPeriodModifier)data.PeriodModifier;
            Assert.That(period.Field_0, Is.EqualTo(0.5f));
            Assert.That(period.Field_4, Is.EqualTo(0.75f));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }


        [Test]
        public void TestAreaTriggerUpdate554ShapeThenPeriodOrder()
        {
            var word0 = 1u << 0;
            var word1Bits = new BitWriter();
            word1Bits.WriteBits((1u << 0) | (1u << 4) | (1u << 5), 6); // outer, ShapeType, PeriodModifier
            var bytes = new List<byte>(BitConverter.GetBytes(word0));
            bytes.AddRange(word1Bits.ToArray());

            bytes.Add(0); // ShapeType = Sphere
            var periodBits = new BitWriter();
            periodBits.WriteBits(7, 3);
            bytes.AddRange(periodBits.ToArray());
            bytes.AddRange(BitConverter.GetBytes(0.25f));
            bytes.AddRange(BitConverter.GetBytes(0.5f));

            var sphereBits = new BitWriter();
            sphereBits.WriteBits(7, 3);
            bytes.AddRange(sphereBits.ToArray());
            bytes.AddRange(BitConverter.GetBytes(2.0f)); // Radius
            bytes.AddRange(BitConverter.GetBytes(2.5f)); // RadiusTarget

            var flagBits = new BitWriter();
            flagBits.WriteBits(0, 1); // HasTargetRollPitchYaw
            flagBits.WriteBits(0, 1); // HasForcedPositionAndRotation
            bytes.AddRange(flagBits.ToArray());

            var packet = NewPacket(bytes.ToArray());
            var data = (AreaTriggerData)new Handler().ReadUpdateAreaTriggerData(packet);

            var period = (AreaTriggerPeriodModifier)data.PeriodModifier;
            Assert.That(period.Field_0, Is.EqualTo(0.25f));
            Assert.That(period.Field_4, Is.EqualTo(0.5f));
            Assert.That(data.ShapeType, Is.EqualTo((byte)0));
            Assert.That(data.Sphere, Is.Not.Null);
            Assert.That(data.Sphere.Radius, Is.EqualTo(2.0f));
            Assert.That(data.Sphere.RadiusTarget, Is.EqualTo(2.5f));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestAreaTriggerUpdate554OverrideShapeCurve()
        {
            var word0 = (1u << 0) | (1u << 6);
            var bytes = new List<byte>(BitConverter.GetBytes(word0));
            var word1Bits = new BitWriter();
            word1Bits.WriteBits(0, 6);
            bytes.AddRange(word1Bits.ToArray());

            var flagBits = new BitWriter();
            flagBits.WriteBits(0, 1); // HasTargetRollPitchYaw
            bytes.AddRange(flagBits.ToArray());

            var curveBits = new BitWriter();
            curveBits.WriteBits((1u << 0) | (1u << 2) | (1u << 3), 7); // outer, StartTimeOffset, ParameterCurve
            bytes.AddRange(curveBits.ToArray());
            bytes.AddRange(BitConverter.GetBytes(0x55667788u));
            bytes.AddRange(BitConverter.GetBytes(0x99AABBCCu));

            var packet = NewPacket(bytes.ToArray());
            var data = (AreaTriggerData)new Handler().ReadUpdateAreaTriggerData(packet);

            var curve = (OverrideCurve)data.OverrideShapeCurve;
            Assert.That(curve, Is.Not.Null);
            Assert.That(curve.StartTimeOffset, Is.EqualTo(0x55667788u));
            Assert.That(curve.ParameterCurve, Is.EqualTo(0x99AABBCCu));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestGameObjectUpdate554Flags2()
        {
            var maskBits = new BitWriter();
            maskBits.WriteBits((1u << 0) | (1u << 12), 22); // outer + Flags2
            var bytes = new List<byte>(maskBits.ToArray());
            bytes.AddRange(BitConverter.GetBytes(0xDEADBEEFu));
            bytes.Add(0); // HasAssistActionData bit

            var packet = NewPacket(bytes.ToArray());
            var data = (GameObjectData)new Handler().ReadUpdateGameObjectData(packet);

            Assert.That(data.Flags2, Is.EqualTo(0xDEADBEEFu));
            Assert.That(data.Flags, Is.Null);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
