using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using ClassicChatHandler = WowPacketParserModule.V3_4_0_45166.Parsers.ChatHandler;
using ClassicChatHandlerV9 = WowPacketParserModule.V9_0_1_36216.Parsers.ChatHandler;
using ClassicNpcHandler = WowPacketParserModule.V3_4_0_45166.Parsers.NpcHandler;
using ClassicMovementHandler = WowPacketParserModule.V1_13_2_31446.Parsers.MovementHandler;
using ClassicSpellHandler = WowPacketParserModule.V3_4_0_45166.Parsers.SpellHandler;
using ClassicUpdateHandler = WowPacketParserModule.V2_5_1_38707.Parsers.UpdateHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class Classic1144SchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet NewPacket(byte[] bytes)
        {
            return new Packet(bytes, 0, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        [TestCase(ClientVersionBuild.V1_14_4_51001)]
        [TestCase(ClientVersionBuild.V1_14_4_51829)]
        public void TestGossipComplete1144Layout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var packet = NewPacket(new byte[] { 0x80 });
            ClassicNpcHandler.HandleGossipComplete(packet);
            Assert.That(packet.Position, Is.EqualTo(1));

            var clearPacket = NewPacket(new byte[] { 0x00 });
            ClassicNpcHandler.HandleGossipComplete(clearPacket);
            Assert.That(clearPacket.Position, Is.EqualTo(1));
        }

        [TestCase(ClientVersionBuild.V1_14_4_51001)]
        [TestCase(ClientVersionBuild.V1_14_4_51829)]
        public void TestAuraUpdate1144ContentTuning(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.Add(0x00); // UpdateAll=0 + high 7 bits of AurasCount
            bytes.Add(0x40); // low 2 bits of AurasCount=1
            bytes.Add((byte)7); // Slot
            bytes.Add(0x80); // HasAura=1
            bytes.AddRange(new byte[2]); // CastID empty packed GUID
            bytes.AddRange(BitConverter.GetBytes(100u)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(200)); // SpellXSpellVisualID
            bytes.AddRange(BitConverter.GetBytes((ushort)0x1234)); // Flags
            bytes.AddRange(BitConverter.GetBytes(0x55667788u)); // ActiveFlags
            bytes.AddRange(BitConverter.GetBytes((ushort)42)); // CastLevel
            bytes.Add((byte)3); // Applications
            bytes.AddRange(BitConverter.GetBytes(999)); // ContentTuningID
            bytes.AddRange(new byte[] { 0x00, 0x00, 0x80 }); // bit block with HasContentTuning=1
            bytes.AddRange(BitConverter.GetBytes((ushort)300)); // PlayerItemLevel
            bytes.AddRange(BitConverter.GetBytes((short)-2)); // PlayerLevelDelta
            bytes.AddRange(BitConverter.GetBytes(0x11223344u)); // ItemLevelScalingCurveID
            bytes.Add((byte)10); // TargetLevel
            bytes.Add((byte)11); // Expansion
            bytes.Add((byte)12); // TargetMinScalingLevel
            bytes.Add((byte)13); // TargetMaxScalingLevel
            bytes.Add(unchecked((byte)-3)); // TargetScalingLevelDelta
            bytes.Add(0xA8); // Type=10 (top 4 bits), ScalesWithItemLevel=1 (bit 3)
            bytes.AddRange(new byte[2]); // UnitGUID empty packed GUID

            var packet = NewPacket(bytes.ToArray());
            WowPacketParserModule.V2_5_1_38707.Parsers.SpellHandler.HandleAuraUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V1_14_4_51001)]
        [TestCase(ClientVersionBuild.V1_14_4_51829)]
        public void TestReadContentTuningParams1144Layout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes((ushort)300));
            bytes.AddRange(BitConverter.GetBytes((short)-2));
            bytes.AddRange(BitConverter.GetBytes(0x11223344u));
            bytes.Add((byte)10);
            bytes.Add((byte)11);
            bytes.Add((byte)12);
            bytes.Add((byte)13);
            bytes.Add(unchecked((byte)-3));
            bytes.Add(0xA8);

            var packet = NewPacket(bytes.ToArray());
            WowPacketParserModule.V3_4_0_45166.Parsers.CombatLogHandler.ReadContentTuningParams(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V1_14_4_51001)]
        [TestCase(ClientVersionBuild.V1_14_4_51829)]
        public void TestGossipMessage1144Layout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GossipGUID empty packed GUID
            bytes.AddRange(BitConverter.GetBytes(1)); // GossipID
            bytes.AddRange(BitConverter.GetBytes(2)); // FriendshipFactionID
            bytes.AddRange(BitConverter.GetBytes(0)); // GossipOptionsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // GossipQuestsCount
            bytes.Add(0x00); // HasBroadcastTextID=0, HasBroadcastTextID2=0

            var packet = NewPacket(bytes.ToArray());
            ClassicNpcHandler.HandleNpcGossip(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V1_14_4_51001)]
        [TestCase(ClientVersionBuild.V1_14_4_51829)]
        public void TestOnMonsterMove1144Layout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // MoverGUID empty packed GUID
            bytes.AddRange(new byte[12]); // Position
            bytes.AddRange(BitConverter.GetBytes(123u)); // Id
            bytes.AddRange(new byte[12]); // Destination
            bytes.Add(0x00); // CrzTeleport + StopDistanceTolerance
            bytes.AddRange(BitConverter.GetBytes(0u)); // Flags
            bytes.AddRange(new byte[4]); // Elapsed
            bytes.AddRange(new byte[4]); // MoveTime
            bytes.AddRange(new byte[4]); // FadeObjectTime
            bytes.Add((byte)0); // Mode
            bytes.AddRange(new byte[2]); // TransportGUID empty packed GUID
            bytes.Add((byte)0); // VehicleSeat
            bytes.AddRange(new byte[5]); // Face, counts, and booleans bit block

            var packet = NewPacket(bytes.ToArray());
            ClassicMovementHandler.HandleOnMonsterMove(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));

            var method = typeof(ClassicMovementHandler).GetMethod(
                "HandleOnMonsterMove", BindingFlags.Public | BindingFlags.Static);
            var attributes = method
                .GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>();
            Assert.That(attributes.Any(attribute => attribute.Opcode == Opcode.SMSG_ON_MONSTER_MOVE), Is.True);
        }

        [TestCase(ClientVersionBuild.V1_14_4_51001)]
        [TestCase(ClientVersionBuild.V1_14_4_51829)]
        public void TestChat1144Layout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.Add((byte)0); // Type
            bytes.AddRange(BitConverter.GetBytes(0u)); // Language
            bytes.AddRange(new byte[8]); // Sender, SenderGuild, WowAccount, Target packed GUIDs
            bytes.AddRange(BitConverter.GetBytes(0u)); // TargetVirtualAddress
            bytes.AddRange(BitConverter.GetBytes(0u)); // SenderVirtualAddress
            bytes.AddRange(BitConverter.GetBytes(0)); // AchievementID
            bytes.AddRange(BitConverter.GetBytes(0.0f)); // DisplayTime
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(new byte[9]); // 11+11+5+7+12+15+4 bit fields

            var packet = NewPacket(bytes.ToArray());
            ClassicChatHandlerV9.HandleServerChatMessage(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        private static List<byte> BuildMinimalSpellCastData1144()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[8]); // Caster, CasterUnit, CastID, OriginalCastID packed GUIDs
            bytes.AddRange(BitConverter.GetBytes(1u)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(2u)); // SpellXSpellVisualID
            bytes.AddRange(BitConverter.GetBytes(0u)); // CastFlags
            bytes.AddRange(BitConverter.GetBytes(0u)); // CastFlagsEx
            bytes.AddRange(BitConverter.GetBytes(0u)); // CastTime
            bytes.AddRange(BitConverter.GetBytes(0u)); // TravelTime
            bytes.AddRange(BitConverter.GetBytes(0.0f)); // Pitch
            bytes.Add((byte)0); // DestLocSpellCastIndex
            bytes.AddRange(BitConverter.GetBytes(0u)); // School
            bytes.AddRange(BitConverter.GetBytes(0u)); // Value
            bytes.AddRange(BitConverter.GetBytes(0)); // Heal Prediction Points
            bytes.Add((byte)0); // Heal Prediction Type
            bytes.AddRange(new byte[2]); // BeaconGUID packed GUID
            // 16+16+16+9+1+16+1+1 = 76 bit fields; missStatusCount=1
            bytes.AddRange(new byte[] { 0, 0, 0, 0, 0, 1, 0, 0, 0, 0 });
            bytes.Add((byte)0x50); // MissStatus reason=5, reflect nibble unused
            bytes.AddRange(new byte[5]); // Target flags/booleans/name length bits
            bytes.AddRange(new byte[2]); // Target Unit packed GUID
            bytes.AddRange(new byte[2]); // Target Item packed GUID
            return bytes;
        }

        [TestCase(ClientVersionBuild.V1_14_4_51001)]
        [TestCase(ClientVersionBuild.V1_14_4_51829)]
        public void TestSpellStart1144Layout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = BuildMinimalSpellCastData1144();
            var packet = NewPacket(bytes.ToArray());
            ClassicSpellHandler.HandleSpellStart(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V1_14_4_51001)]
        [TestCase(ClientVersionBuild.V1_14_4_51829)]
        public void TestSpellGo1144Layout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = BuildMinimalSpellCastData1144();
            bytes.Add(0x00); // HasLog=0
            var packet = NewPacket(bytes.ToArray());
            ClassicSpellHandler.HandleSpellGo(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V1_14_4_51001)]
        [TestCase(ClientVersionBuild.V1_14_4_51829)]
        public void TestUpdateObject1144Header(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // NumObjUpdates
            bytes.AddRange(BitConverter.GetBytes((ushort)0)); // MapID
            bytes.Add(0x00); // HasRemovedObjects=0 bit byte
            bytes.AddRange(BitConverter.GetBytes(0u)); // Data size

            var packet = NewPacket(bytes.ToArray());
            ClassicUpdateHandler.HandleUpdateObject(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));

            var removedBytes = new List<byte>();
            removedBytes.AddRange(BitConverter.GetBytes(0u)); // NumObjUpdates
            removedBytes.AddRange(BitConverter.GetBytes((ushort)0)); // MapID
            removedBytes.Add(0x80); // HasRemovedObjects=1
            removedBytes.AddRange(BitConverter.GetBytes((ushort)1)); // DestroyedObjCount
            removedBytes.AddRange(BitConverter.GetBytes(1u)); // RemovedObjCount
            removedBytes.AddRange(new byte[2]); // Destroyed object packed GUID
            removedBytes.AddRange(BitConverter.GetBytes(0u)); // Data size
            var removedPacket = NewPacket(removedBytes.ToArray());
            ClassicUpdateHandler.HandleUpdateObject(removedPacket);
            Assert.That(removedPacket.Position, Is.EqualTo(removedBytes.Count));
        }

        [TestCase(ClientVersionBuild.V1_14_4_51001)]
        [TestCase(ClientVersionBuild.V1_14_4_51829)]
        public void TestClassic1144HandlerGatesActive(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var textEmoteMethod = typeof(ClassicChatHandler).GetMethod(
                "HandleTextEmoteServer", BindingFlags.Public | BindingFlags.Static);
            var textEmoteAttributes = textEmoteMethod
                .GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>();
            Assert.That(textEmoteAttributes.Any(attribute => attribute.Opcode == Opcode.SMSG_TEXT_EMOTE), Is.True);

            var gossipCompleteMethod = typeof(ClassicNpcHandler).GetMethod(
                "HandleGossipComplete", BindingFlags.Public | BindingFlags.Static);
            var gossipCompleteAttributes = gossipCompleteMethod
                .GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>();
            Assert.That(gossipCompleteAttributes.Any(attribute => attribute.Opcode == Opcode.SMSG_GOSSIP_COMPLETE), Is.True);
        }
    }
}
