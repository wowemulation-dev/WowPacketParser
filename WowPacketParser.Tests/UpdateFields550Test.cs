using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using Handler = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_0_61735.UpdateFieldHandler;
using PlayerData = WowPacketParserModule.V5_5_0_61735.UpdateFields.V5_5_0_61735.PlayerData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields550Test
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

        private static byte[] Concat(byte[] first, params byte[][] parts)
        {
            var result = new List<byte>(first);
            foreach (var part in parts)
                result.AddRange(part);
            return result.ToArray();
        }

        private static byte[] I32(int value) => BitConverter.GetBytes(value);
        private static byte[] I64(long value) => BitConverter.GetBytes(value);

        [Test]
        public void TestDragonflight550BoundsRouteTo550Handler()
        {
            foreach (var build in new[] { ClientVersionBuild.V5_5_0_61735, ClientVersionBuild.V5_5_0_62959 })
            {
                ClientVersion.SetVersion(build);
                UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V5_5_0_61735);
                Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
            }
        }

        [Test]
        public void TestPlayerUpdate550OldTailLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1u, 5); // mask word 0 present
            bits.WriteBits((1u << 0) | (1u << 29) | (1u << 30) | (1u << 31), 32);
            bits.WriteBits(0u, 1); // noQuestLogChangesMask

            var bytes = Concat(bits.ToArray(), new byte[] { 0x5A }, I32(0x11223344), I64(0x1122334455667788));
            var packet = NewPacket(bytes);
            var data = (PlayerData)new Handler().ReadUpdatePlayerData(packet);

            Assert.That(data.CurrentBattlePetBreedQuality, Is.EqualTo((byte)0x5A));
            Assert.That(data.HonorLevel, Is.EqualTo(0x11223344));
            Assert.That(data.LogoutTime, Is.EqualTo(0x1122334455667788));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
