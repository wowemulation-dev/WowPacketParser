using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V340PetHandler = WowPacketParserModule.V3_4_0_45166.Parsers.PetHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V343PetValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_51666);
            yield return new TestCaseData(ClientVersionBuild.V3_4_3_58936);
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
        public void TestPetActionSound(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetSound",
                Opcode.SMSG_PET_ACTION_SOUND), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // Action
            AssertParsed(build, 0x26A0, bytes.ToArray(), V340PetHandler.HandlePetSound);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetMode(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetMode343",
                Opcode.SMSG_PET_MODE), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.AddRange(BitConverter.GetBytes((ushort)0x0102)); // PetModeAndOrders
            bytes.Add(3); // ReactState
            AssertParsed(build, 0x2588, bytes.ToArray(), V340PetHandler.HandlePetMode343);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetDismissSound(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetDismissSound",
                Opcode.SMSG_PET_DISMISS_SOUND), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetDismissSoundRaw",
                Opcode.SMSG_PET_DISMISS_SOUND), Is.False);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(11)); // CreatureDisplayInfoID
            bytes.AddRange(BitConverter.GetBytes(1.5f)); // ModelPosition.X
            bytes.AddRange(BitConverter.GetBytes(2.5f)); // ModelPosition.Y
            bytes.AddRange(BitConverter.GetBytes(3.5f)); // ModelPosition.Z
            AssertParsed(build, 0x26A1, bytes.ToArray(), V340PetHandler.HandlePetDismissSound);
        }
    }
}
