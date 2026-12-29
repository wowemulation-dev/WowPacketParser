using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550CharacterHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CharacterHandler;
using V550ItemHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ItemHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159256554SimpleHealthItemSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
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
        public void TestHealthUpdateRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CharacterHandler), "HandleHealthUpdate",
                Opcode.SMSG_HEALTH_UPDATE), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestHealthUpdate(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(1234L)); // Health
            var data = bytes.ToArray();
            var packet = new Packet(data, 0x46017F, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550CharacterHandler.HandleHealthUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBuySucceededRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550ItemHandler), "HandleBuyItemResponse",
                Opcode.SMSG_BUY_SUCCEEDED), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBuySucceeded(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(100u)); // Muid
            bytes.AddRange(BitConverter.GetBytes(2)); // NewQuantity
            bytes.AddRange(BitConverter.GetBytes(3u)); // QuantityBought
            var data = bytes.ToArray();
            var packet = new Packet(data, 0x460174, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550ItemHandler.HandleBuyItemResponse(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBuyFailedRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550ItemHandler), "HandleBuyFailed",
                Opcode.SMSG_BUY_FAILED), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBuyFailed(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(100u)); // Muid
            bytes.AddRange(BitConverter.GetBytes(1)); // Reason
            var data = bytes.ToArray();
            var packet = new Packet(data, 0x460175, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550ItemHandler.HandleBuyFailed(packet);
            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }
    }
}
