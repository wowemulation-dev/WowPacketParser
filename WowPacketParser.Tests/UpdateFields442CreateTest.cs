using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using AreaTriggerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.AreaTriggerData;
using ContainerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.ContainerData;
using ConversationData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.ConversationData;
using CorpseData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.CorpseData;
using DynamicObjectData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.DynamicObjectData;
using GameObjectData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.GameObjectData;
using ItemData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.ItemData;
using Handler = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.UpdateFieldHandler;
using ObjectData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.ObjectData;
using SceneObjectData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.SceneObjectData;
using VendorData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.VendorData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields442CreateTest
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

        private static byte[] U16(ushort value) => BitConverter.GetBytes(value);
        private static byte[] I32(int value) => BitConverter.GetBytes(value);
        private static byte[] U32(uint value) => BitConverter.GetBytes(value);
        private static byte[] F32(float value) => BitConverter.GetBytes(value);

        private static byte[] BuildScaleCurve()
        {
            // U32 start, 2x Vector2 (4 floats), U32 curve, one bit byte.
            return new byte[25];
        }

        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestObjectCreate442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(I32(123)); // EntryID
            bytes.AddRange(U32(0x55)); // DynamicFlags
            bytes.AddRange(F32(1.5f)); // Scale

            var packet = NewPacket(bytes.ToArray());
            var data = (ObjectData)new Handler().ReadCreateObjectData(packet, UpdateFieldFlag.None);

            Assert.That(data.EntryID, Is.EqualTo(123));
            Assert.That(data.DynamicFlags, Is.EqualTo(0x55u));
            Assert.That(data.Scale, Is.EqualTo(1.5f));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestContainerCreate442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            for (var i = 0; i < 36; ++i)
                bytes.AddRange(new byte[2]); // empty PackedGuid128 Slots[i]
            bytes.AddRange(U32(36)); // NumSlots

            var packet = NewPacket(bytes.ToArray());
            var data = (ContainerData)new Handler().ReadCreateContainerData(packet, UpdateFieldFlag.None);

            Assert.That(data.NumSlots, Is.EqualTo(36u));
            Assert.That(data.Slots.Length, Is.EqualTo(36));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestDynamicObjectCreate442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster
            bytes.Add(3); // Type
            bytes.AddRange(I32(4)); // SpellXSpellVisualID
            bytes.AddRange(I32(5)); // SpellID
            bytes.AddRange(F32(1.5f)); // Radius
            bytes.AddRange(U32(6)); // CastTime

            var packet = NewPacket(bytes.ToArray());
            var data = (DynamicObjectData)new Handler().ReadCreateDynamicObjectData(packet, UpdateFieldFlag.None);

            Assert.That(data.Type, Is.EqualTo(3));
            Assert.That(data.SpellXSpellVisualID, Is.EqualTo(4));
            Assert.That(data.SpellID, Is.EqualTo(5));
            Assert.That(data.Radius, Is.EqualTo(1.5f));
            Assert.That(data.CastTime, Is.EqualTo(6u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestSceneObjectCreate442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(I32(0x11223344)); // ScriptPackageID
            bytes.AddRange(U32(0x55667788)); // RndSeedVal
            bytes.AddRange(new byte[2]); // CreatedBy
            bytes.AddRange(U32(9)); // SceneType

            var packet = NewPacket(bytes.ToArray());
            var data = (SceneObjectData)new Handler().ReadCreateSceneObjectData(packet, UpdateFieldFlag.None);

            Assert.That(data.ScriptPackageID, Is.EqualTo(0x11223344));
            Assert.That(data.RndSeedVal, Is.EqualTo(0x55667788u));
            Assert.That(data.SceneType, Is.EqualTo(9u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestConversationCreate442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(U32(0)); // Lines count
            bytes.AddRange(I32(777)); // LastLineEndTime
            bytes.AddRange(U32(0)); // Actors count

            var packet = NewPacket(bytes.ToArray());
            var data = (ConversationData)new Handler().ReadCreateConversationData(packet, UpdateFieldFlag.None);

            Assert.That(data.LastLineEndTime, Is.EqualTo(777));
            Assert.That(data.Lines.Length, Is.EqualTo(0));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestCorpseCreate442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(U32(0xCAFEBABE)); // DynamicFlags
            bytes.AddRange(new byte[2]); // Owner
            bytes.AddRange(new byte[2]); // PartyGUID
            bytes.AddRange(new byte[2]); // GuildGUID
            bytes.AddRange(U32(42)); // DisplayID
            for (var i = 0; i < 19; ++i)
                bytes.AddRange(U32((uint)(100 + i))); // Items
            bytes.Add(1); // RaceID
            bytes.Add(2); // Sex
            bytes.Add(3); // Class
            bytes.AddRange(U32(0)); // Customizations count
            bytes.AddRange(U32(9)); // Flags
            bytes.AddRange(I32(10)); // FactionTemplate

            var packet = NewPacket(bytes.ToArray());
            var data = (CorpseData)new Handler().ReadCreateCorpseData(packet, UpdateFieldFlag.None);

            Assert.That(data.DynamicFlags, Is.EqualTo(0xCAFEBABEu));
            Assert.That(data.DisplayID, Is.EqualTo(42u));
            Assert.That(data.Items[18], Is.EqualTo(118u));
            Assert.That(data.RaceID, Is.EqualTo(1));
            Assert.That(data.Sex, Is.EqualTo(2));
            Assert.That(data.Class, Is.EqualTo(3));
            Assert.That(data.Flags, Is.EqualTo(9u));
            Assert.That(data.FactionTemplate, Is.EqualTo(10));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestAreaTriggerCreate442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(BuildScaleCurve()); // OverrideScaleCurve
            bytes.AddRange(new byte[2]); // Caster
            for (var i = 0; i < 10; ++i)
                bytes.AddRange(U32(0)); // Duration through DecalPropertiesID
            bytes.AddRange(new byte[4]); // CreatingEffectGUID + OrbitPathTarget
            for (var i = 0; i < 4; ++i)
                bytes.AddRange(BuildScaleCurve()); // Extra/X/Y/Z curves
            bytes.AddRange(new byte[13]); // VisualAnim: 3 U32 + bit byte
            Assert.That(bytes.Count, Is.EqualTo(184));

            var packet = NewPacket(bytes.ToArray());
            var data = (AreaTriggerData)new Handler().ReadCreateAreaTriggerData(packet, UpdateFieldFlag.None);

            Assert.That(data.SpellID, Is.EqualTo(0));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestGameObjectCreate442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(I32(1)); // DisplayID
            bytes.AddRange(U32(2)); // SpellVisualID
            bytes.AddRange(U32(3)); // StateSpellVisualID
            bytes.AddRange(U32(4)); // SpawnTrackingStateAnimID
            bytes.AddRange(U32(5)); // SpawnTrackingStateAnimKitID
            bytes.AddRange(U32(0)); // StateWorldEffectIDs count
            bytes.AddRange(new byte[2]); // CreatedBy
            bytes.AddRange(new byte[2]); // GuildGUID
            bytes.AddRange(U32(9)); // Flags
            bytes.AddRange(new byte[16]); // ParentRotation
            bytes.AddRange(I32(10)); // FactionTemplate
            bytes.AddRange(I32(11)); // Level
            bytes.Add(12); // State
            bytes.Add(13); // TypeID
            bytes.Add(50); // PercentHealth
            bytes.AddRange(U32(14)); // ArtKit
            bytes.AddRange(U32(0)); // EnableDoodadSets count
            bytes.AddRange(U32(15)); // CustomParam
            bytes.AddRange(U32(0)); // WorldEffects count

            var packet = NewPacket(bytes.ToArray());
            var data = (GameObjectData)new Handler().ReadCreateGameObjectData(packet, UpdateFieldFlag.None);

            Assert.That(data.DisplayID, Is.EqualTo(1));
            Assert.That(data.SpellVisualID, Is.EqualTo(2u));
            Assert.That(data.Level, Is.EqualTo(11));
            Assert.That(data.FactionTemplate, Is.EqualTo(10));
            Assert.That(data.ArtKit, Is.EqualTo(14u));
            Assert.That(data.CustomParam, Is.EqualTo(15u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestItemCreate442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[8]); // Owner/ContainedIn/Creator/GiftCreator empty GUIDs
            bytes.AddRange(U32(2)); // StackCount
            bytes.AddRange(U32(3)); // Expiration
            for (var i = 0; i < 5; ++i)
                bytes.AddRange(I32(i)); // SpellCharges
            bytes.AddRange(U32(4)); // DynamicFlags
            for (var i = 0; i < 13; ++i)
            {
                bytes.AddRange(I32(i)); // ID
                bytes.AddRange(U32((uint)(10 + i))); // Duration
                bytes.AddRange(U16(1)); // Charges
                bytes.AddRange(U16(2)); // Inactive
            }
            bytes.AddRange(I32(5)); // PropertySeed
            bytes.AddRange(I32(6)); // RandomPropertiesID
            bytes.AddRange(U32(7)); // Durability
            bytes.AddRange(U32(8)); // MaxDurability
            bytes.AddRange(U32(9)); // CreatePlayedTime
            bytes.Add(11); // Context
            bytes.AddRange(BitConverter.GetBytes(0x0102030405060708L)); // CreateTime
            bytes.AddRange(BitConverter.GetBytes(0x1112131415161718UL)); // ArtifactXP
            bytes.Add(12); // ItemAppearanceModID
            bytes.AddRange(U32(0)); // ArtifactPowers count
            bytes.AddRange(U32(0)); // Gems count
            bytes.AddRange(U32(13)); // ZoneFlags
            bytes.AddRange(I32(14)); // ItemBonusKey.ItemID
            bytes.AddRange(U32(0)); // ItemBonusKey.itemBonusListCount
            bytes.AddRange(U16(15)); // DEBUGItemLevel
            bytes.Add(0); // ItemModList ReadBits(6) count = 0

            var packet = NewPacket(bytes.ToArray());
            var data = (ItemData)new Handler().ReadCreateItemData(packet, UpdateFieldFlag.Owner);

            Assert.That(data.StackCount, Is.EqualTo(2u));
            Assert.That(data.Expiration, Is.EqualTo(3u));
            Assert.That(data.DynamicFlags, Is.EqualTo(4u));
            Assert.That(data.PropertySeed, Is.EqualTo(5));
            Assert.That(data.Context, Is.EqualTo(11));
            Assert.That(data.CreateTime, Is.EqualTo(0x0102030405060708L));
            Assert.That(data.ArtifactXP, Is.EqualTo(0x1112131415161718UL));
            Assert.That(data.ItemAppearanceModID, Is.EqualTo(12));
            Assert.That(data.ZoneFlags, Is.EqualTo(13u));
            Assert.That(data.DEBUGItemLevel, Is.EqualTo(15));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCase(ClientVersionBuild.V4_4_2_59185)]
        [TestCase(ClientVersionBuild.V4_4_2_60895)]
        public void TestVendorCreate442(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            byte[] bytes = I32(0x12345678);
            var packet = NewPacket(bytes);
            var data = (VendorData)new Handler().ReadCreateVendorData(packet, UpdateFieldFlag.None);

            Assert.That(data.Flags, Is.EqualTo(0x12345678));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
