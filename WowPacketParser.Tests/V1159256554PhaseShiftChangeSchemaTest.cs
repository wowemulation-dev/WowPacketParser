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
    public class V1159256554PhaseShiftChangeSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<ClientVersionBuild> Builds()
        {
            yield return ClientVersionBuild.V5_5_3_64802;
            yield return ClientVersionBuild.V1_15_8_66564;
            yield return ClientVersionBuild.V1_15_9_69722;
            yield return ClientVersionBuild.V2_5_6_68502;
            yield return ClientVersionBuild.V2_5_6_70006;
            yield return ClientVersionBuild.V5_5_4_70032;
        }

        private static bool HasRegisteredParser(Opcode opcode)
        {
            var method = typeof(V550MovementHandler).GetMethod("HandlePhaseShift", BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        private static byte[] BuildPacket()
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Client Guid low mask
            bytes.Add(0); // Client Guid high mask
            bytes.AddRange(BitConverter.GetBytes(1)); // PhaseShiftFlags
            bytes.AddRange(BitConverter.GetBytes(1)); // PhaseShiftCount
            bytes.Add(0); // PersonalGuid low mask
            bytes.Add(0); // PersonalGuid high mask
            bytes.AddRange(BitConverter.GetBytes(2u)); // PhaseFlags
            bytes.AddRange(BitConverter.GetBytes((ushort)123)); // Phase ID
            bytes.AddRange(BitConverter.GetBytes(4)); // VisibleMapIDs byte length
            bytes.AddRange(BitConverter.GetBytes((short)1));
            bytes.AddRange(BitConverter.GetBytes((short)2));
            bytes.AddRange(BitConverter.GetBytes(2)); // PreloadMapIDs byte length
            bytes.AddRange(BitConverter.GetBytes((short)3));
            bytes.AddRange(BitConverter.GetBytes(2)); // UiMapPhaseIDs byte length
            bytes.AddRange(BitConverter.GetBytes((short)4));
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPhaseShiftChangeSchema(ClientVersionBuild build)
        {
            var bytes = BuildPacket();
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(Opcode.SMSG_PHASE_SHIFT_CHANGE), Is.True);

            var packet = new Packet(bytes, 0x46000C, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550MovementHandler.HandlePhaseShift(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(packet.Holder.PhaseShift.Phases.Count, Is.EqualTo(1));
            Assert.That(packet.Holder.PhaseShift.Phases[0], Is.EqualTo(123));
        }
    }
}
