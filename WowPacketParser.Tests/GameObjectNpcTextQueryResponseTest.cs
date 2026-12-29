using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550QueryHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class GameObjectNpcTextQueryResponseTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet NewPacket(byte[] bytes, int opcode)
        {
            return new Packet(bytes, opcode, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static byte[] U32(uint value) => BitConverter.GetBytes(value);
        private static byte[] I32(int value) => BitConverter.GetBytes(value);

        private static byte[] BuildGameObjectResponse()
        {
            const int innerSize = 168;
            var bytes = new List<byte>();
            bytes.AddRange(U32(12345)); // Entry
            bytes.AddRange(new byte[2]); // empty PackedGuid128 GUID
            bytes.Add(0x80); // Allow bit
            bytes.AddRange(I32(innerSize)); // DataSize
            bytes.AddRange(I32(5)); // Type
            bytes.AddRange(I32(100)); // DisplayID
            bytes.AddRange(new byte[7]); // 4 names + icon + opening + closing empty CStrings
            bytes.AddRange(new byte[35 * 4]); // Data[35]
            bytes.AddRange(BitConverter.GetBytes(1.0f)); // Size
            bytes.Add(0); // QuestItemsCount
            bytes.AddRange(I32(2)); // ContentTuningId
            bytes.AddRange(I32(3)); // Unk550
            Assert.That(bytes.Count - 11, Is.EqualTo(innerSize));
            return bytes.ToArray();
        }

        private static byte[] BuildNpcTextResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(U32(54321)); // Entry
            bytes.Add(0x80); // Has Data bit
            bytes.AddRange(I32(64)); // Size: 8 floats + 8 u32s
            bytes.AddRange(new byte[64]);
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGameObjectQueryResponseV550Module(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildGameObjectResponse();
            var packet = NewPacket(bytes, 0x4A0007);

            V550QueryHandler.HandleGameObjectQueryResponse1141(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestNpcTextQueryResponseV550Module(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildNpcTextResponse();
            var packet = NewPacket(bytes, 0x4A0008);

            V550QueryHandler.HandleNpcTextUpdate(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.NpcText.Texts.Count, Is.EqualTo(8));
        }
    }
}
