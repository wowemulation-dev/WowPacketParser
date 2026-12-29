using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550QuestHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QuestHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V55ShowQuestCompletionTextSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63311);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static void AppendBitFields(List<byte> bytes, params (uint Value, int Bits)[] fields)
        {
            var current = 0;
            var count = 0;
            foreach (var (value, bits) in fields)
            {
                for (var i = bits - 1; i >= 0; --i)
                {
                    current = (current << 1) | (int)((value >> i) & 1);
                    if (++count == 8)
                    {
                        bytes.Add((byte)current);
                        current = 0;
                        count = 0;
                    }
                }
            }

            if (count != 0)
                bytes.Add((byte)(current << (8 - count)));
        }

        private static byte[] BuildPacket()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // QuestID
            for (var i = 0; i < 5; ++i)
                bytes.AddRange(BitConverter.GetBytes((uint)(10 + i)));

            bytes.AddRange(BitConverter.GetBytes(2u)); // EntryCount
            for (var i = 0; i < 2; ++i)
            {
                bytes.AddRange(BitConverter.GetBytes((uint)(100 + i))); // EntryField1
                bytes.AddRange(BitConverter.GetBytes((uint)(200 + i))); // EntryField2
                var entryText = i == 0 ? "obj-a" : "obj-b";
                var len = (uint)entryText.Length;
                bytes.Add((byte)(len >> 4)); // 12-bit length in top bits of two bytes
                bytes.Add((byte)((len & 0x0F) << 4));
                bytes.AddRange(Encoding.ASCII.GetBytes(entryText));
            }

            var texts = new[] { "t1", "text2", "text-three", "t4", "text-five-5", "t6" };
            AppendBitFields(bytes,
                ((uint)texts[0].Length, 9),
                ((uint)texts[1].Length, 12),
                ((uint)texts[2].Length, 10),
                ((uint)texts[3].Length, 8),
                ((uint)texts[4].Length, 10),
                ((uint)texts[5].Length, 8));
            foreach (var text in texts)
                bytes.AddRange(Encoding.ASCII.GetBytes(text));
            return bytes.ToArray();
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
        public void TestShowQuestCompletionTextRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550QuestHandler), "HandleShowQuestCompletionText",
                Opcode.SMSG_SHOW_QUEST_COMPLETION_TEXT), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestShowQuestCompletionText(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPacket();
            var packet = new Packet(bytes, 0x640015, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550QuestHandler.HandleShowQuestCompletionText(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
