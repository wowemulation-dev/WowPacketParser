using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V340SpellHandler = WowPacketParserModule.V3_4_0_45166.Parsers.SpellHandler;
using V340GameObjectHandler = WowPacketParserModule.V3_4_0_45166.Parsers.GameObjectHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V342343SpellVisualValidationTest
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

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, int opcode, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = NewPacket(bytes, opcode);
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50063);
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50664);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_51666);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_58936);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestNotifyDestLocSpellCast(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[51], 0x2C40, V340SpellHandler.HandleNotifyDestLocSpellCast);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCancelSpellVisual(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Source
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellVisualID
            AssertParsed(build, bytes.ToArray(), 0x2C41, V340SpellHandler.HandleCancelSpellVisual);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPlaySpellVisual(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[41], 0x2C42, V340SpellHandler.HandleCastVisual);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPlayOrphanSpellVisual(ClientVersionBuild build)
        {
            // 3.4.2/3.4.3 omit TargetTransport.
            AssertParsed(build, new byte[55], 0x2C44, V340SpellHandler.HandlePlayOrphanSpellVisual);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCancelSpellVisualKit(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Source
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellVisualKitID
            bytes.Add(0); // MountedVisual bit
            AssertParsed(build, bytes.ToArray(), 0x2C45, V340SpellHandler.HandleCancelSpellVisualKit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPlaySpellVisualKit(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Unit
            bytes.AddRange(BitConverter.GetBytes(0)); // KitRecID
            bytes.AddRange(BitConverter.GetBytes(0)); // KitType
            bytes.AddRange(BitConverter.GetBytes(0u)); // Duration
            bytes.Add(0); // MountedVisual bit
            AssertParsed(build, bytes.ToArray(), 0x2C46, V340SpellHandler.HandleCastVisualKit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGameObjectPlaySpellVisualKit(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // ObjectGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // KitRecID
            bytes.AddRange(BitConverter.GetBytes(0)); // KitType
            bytes.AddRange(BitConverter.GetBytes(0u)); // Duration
            AssertParsed(build, bytes.ToArray(), 0x2C47, V340GameObjectHandler.HandleGameObjectPlaySpellVisualKit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGameObjectPlaySpellVisual(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // ObjectGUID
            bytes.AddRange(new byte[2]); // ActivatorGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellVisualID
            AssertParsed(build, bytes.ToArray(), 0x2C48, V340GameObjectHandler.HandleGameObjectPlaySpellVisual);
        }
    }
}
