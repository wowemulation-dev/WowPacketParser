using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using Handler = WowPacketParserModule.V2_5_1_38707.UpdateFields.V1_14_3_42770.UpdateFieldHandler;
using SceneObjectData = WowPacketParserModule.V2_5_1_38707.UpdateFields.V1_14_3_42770.SceneObjectData;
using ConversationData = WowPacketParserModule.V2_5_1_38707.UpdateFields.V1_14_3_42770.ConversationData;
using ActivePlayerData = WowPacketParserModule.V2_5_1_38707.UpdateFields.V1_14_3_42770.ActivePlayerData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields1143Test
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

        [Test]
        public void TestSceneObjectUpdate1143Layout()
        {
            var bits = new BitWriter();
            bits.WriteBits(0x1F, 5); // outer + ScriptPackageID/RndSeedVal/CreatedBy/SceneType
            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(BitConverter.GetBytes(0x11223344));
            bytes.AddRange(BitConverter.GetBytes(0x55667788u));
            bytes.AddRange(new byte[2]); // empty packed GUID128
            bytes.AddRange(BitConverter.GetBytes(0x99AABBCCu));

            var packet = NewPacket(bytes.ToArray());
            var data = (SceneObjectData)new Handler().ReadUpdateSceneObjectData(packet);
            Assert.That(data.ScriptPackageID, Is.EqualTo(0x11223344));
            Assert.That(data.RndSeedVal, Is.EqualTo(0x55667788u));
            Assert.That(data.SceneType, Is.EqualTo(0x99AABBCCu));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestConversationUpdate1143Layout()
        {
            var bits = new BitWriter();
            bits.WriteBits(0x9, 4); // outer + LastLineEndTime
            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(BitConverter.GetBytes(123456));
            var packet = NewPacket(bytes.ToArray());
            var data = (ConversationData)new Handler().ReadUpdateConversationData(packet);
            Assert.That(data.LastLineEndTime, Is.EqualTo(123456));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }


        [Test]
        public void TestActivePlayerUpdate1143QuestCompletedMask()
        {
            // changesMask[605] is rawChangesMask word 18 bit 29; QuestCompleted[0]
            // inner bit is word 18 bit 30 (606). The 1.14.3 binary parser uses
            // outer bit 605 and inner bits 606..1480.
            var bits = new BitWriter();
            bits.WriteBits(0u, 15); // rawMaskMask[1]
            bits.WriteBits((1u << 29) | (1u << 30), 32); // rawChangesMask[18]
            bits.AlignByte();

            var bytes = new List<byte>(BitConverter.GetBytes(1u << 18)); // rawMaskMask[0]
            bytes.AddRange(bits.ToArray());
            bytes.AddRange(BitConverter.GetBytes(0x1122334455667788ul));

            var packet = NewPacket(bytes.ToArray());
            var data = (ActivePlayerData)new Handler().ReadUpdateActivePlayerData(packet);
            Assert.That(data.QuestCompleted[0], Is.EqualTo(0x1122334455667788ul));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

    }
}
