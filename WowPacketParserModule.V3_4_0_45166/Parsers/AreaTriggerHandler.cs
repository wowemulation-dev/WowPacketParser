using System;
using System.Collections.Generic;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParser.Store;
using WowPacketParser.Store.Objects;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class AreaTriggerHandler
    {
        public static List<AreaTriggerCreatePropertiesSplinePoint> ReadAreaTriggerSpline(AreaTriggerCreateProperties createProperties, Packet packet, params object[] indexes)
        {
            var moveTime = packet.ReadInt32("TimeToTarget", indexes);
            packet.ReadInt32("ElapsedTimeForMovement", indexes);

            packet.ResetBitReader();

            var pointCount = (int)packet.ReadBits("PointsCount", 16, indexes);
            var points = new List<AreaTriggerCreatePropertiesSplinePoint>(pointCount);
            var distance = 0.0;
            var prevPoint = new Vector3();

            for (var i = 0u; i < pointCount; ++i)
            {
                var point = packet.ReadVector3("Points", indexes, i);
                if (createProperties != null)
                {
                    points.Add(new AreaTriggerCreatePropertiesSplinePoint()
                    {
                        areatriggerGuid = createProperties.Guid,
                        Idx = i,
                        X = point.X,
                        Y = point.Y,
                        Z = point.Z
                    });
                }

                if (i > 1 && i < pointCount - 1) // ignore first and last points (dummy spline points)
                    distance += Vector3.GetDistance(prevPoint, point);

                prevPoint = point;
            }

            if (distance > 0)
            {
                packet.AddValue("Computed Distance", distance, indexes);
                double speed = packet.AddValue("Computed Speed", (distance / moveTime) * 1000, indexes);
                if (createProperties != null)
                    createProperties.Speed = (float)speed;
            }

            return points;
        }

        public static AreaTriggerCreatePropertiesOrbit ReadAreaTriggerOrbit(AreaTriggerCreateProperties createProperties, Packet packet, params object[] indexes)
        {
            packet.ResetBitReader();
            var orbit = new AreaTriggerCreatePropertiesOrbit();
            orbit.CreateProperties = createProperties;

            var hasTarget = packet.ReadBit("HasPathTarget", indexes);
            var hasCenter = packet.ReadBit("HasCenter", indexes);
            orbit.CounterClockwise = packet.ReadBit("CounterClockwise", indexes);
            orbit.CanLoop = packet.ReadBit("CanLoop", indexes);

            var moveTime = packet.ReadUInt32("TimeToTarget", indexes);
            packet.ReadInt32("ElapsedTimeForMovement", indexes);
            orbit.StartDelay = packet.ReadUInt32("StartDelay", indexes);
            orbit.CircleRadius = packet.ReadSingle("Radius", indexes);
            orbit.BlendFromRadius = packet.ReadSingle("BlendFromRadius", indexes);
            orbit.InitialAngle = packet.ReadSingle("InitialAngle", indexes);
            orbit.ZOffset = packet.ReadSingle("ZOffset", indexes);

            if (hasTarget)
                packet.ReadPackedGuid128("PathTarget", indexes);

            if (hasCenter)
                packet.ReadVector3("Center", indexes);

            var distance = 2 * Math.PI * orbit.CircleRadius.Value;
            packet.AddValue("Computed Distance", distance, indexes);
            var speed = packet.AddValue("Computed Speed", (distance / moveTime) * 1000, indexes);
            if (createProperties != null)
                createProperties.Speed = (float)speed;

            return orbit;
        }

        [Parser(Opcode.SMSG_AREA_TRIGGER_DENIED, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAreaTriggerDenied(Packet packet)
        {
            packet.ReadInt32("AreaTriggerID");
            packet.ReadBit("Entered");
        }

        [Parser(Opcode.SMSG_AREA_TRIGGER_MESSAGE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAreaTriggerMessage(Packet packet)
        {
            packet.ReadUInt32("AreaTriggerID");
            packet.ReadUInt32("MessageID");
        }

        public static void ReadAreaTriggerMovementScript(Packet packet, params object[] indexes)
        {
            packet.ReadInt32("SpellScriptID", indexes);
            packet.ReadVector3("Center", indexes);
        }

        [Parser(Opcode.SMSG_AREA_TRIGGER_RE_PATH, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAreaTriggerReShape(Packet packet)
        {
            var areaTriggerGuid = packet.ReadPackedGuid128("TriggerGUID");
            
            packet.ReadPackedGuid128("Unused_1100");

            Storage.Objects.TryGetValue(areaTriggerGuid, out WoWObject createProperties);

            packet.ResetBitReader();
            var hasAreaTriggerSpline = packet.ReadBit("HasAreaTriggerSpline");
            var hasAreaTriggerOrbit = packet.ReadBit("HasAreaTriggerOrbit");
            var hasAreaTriggerMovementScript = packet.ReadBit("HasAreaTriggerMovementScript");

            if (hasAreaTriggerSpline)
                ReadAreaTriggerSpline((AreaTriggerCreateProperties)createProperties, packet, "Spline");

            if (hasAreaTriggerMovementScript)
                ReadAreaTriggerMovementScript(packet, "MovementScript");

            if (hasAreaTriggerOrbit)
                ReadAreaTriggerOrbit((AreaTriggerCreateProperties)createProperties, packet, "Orbit");
        }

        [Parser(Opcode.CMSG_AREA_TRIGGER, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleClientAreaTrigger(Packet packet)
        {
            var entry = packet.ReadEntry("AreaTriggerID");
            var entered = packet.ReadBit("Entered");
            packet.ReadBit("FromClient");

            packet.AddSniffData(StoreNameType.AreaTrigger, entry.Key, "AREATRIGGER");
            packet.Holder.ClientAreaTrigger = new() { Enter = entered, AreaTrigger = (uint)entry.Key };
        }

        [Parser(Opcode.SMSG_AREA_TRIGGER_NO_CORPSE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleCorpseNull(Packet packet)
        {
        }

        public static void ReadAreaTriggerUnattachData(Packet packet, params object[] indexes)
        {
            packet.ReadUInt32("UnkUInt32_1", indexes);
            packet.ReadUInt32("UnkUInt32_2", indexes);
            var first = packet.ReadByte("UnkByte_1", indexes);
            var second = packet.ReadByte("UnkByte_2", indexes);
            var count = ((uint)first << 8) | second;
            for (var i = 0u; i < count; ++i)
                packet.ReadVector3("Points", indexes, i);
        }

        [Parser(Opcode.SMSG_AREA_TRIGGER_RE_SHAPE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleAreaTriggerShape(Packet packet)
        {
            packet.ReadPackedGuid128("TriggerGUID");
            var count1 = packet.ReadUInt32("Count1");
            var count2 = packet.ReadUInt32("Count2");
            packet.ReadVector2("UnkVector2");
            for (var i = 0u; i < count1; ++i)
                packet.ReadVector2("Vertices1", i);
            for (var i = 0u; i < count2; ++i)
                packet.ReadVector2("Vertices2", i);
        }

        [Parser(Opcode.SMSG_AREA_TRIGGER_UNATTACH, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleAreaTriggerUnattach(Packet packet)
        {
            packet.ReadPackedGuid128("TriggerGUID");
            ReadAreaTriggerUnattachData(packet);
        }

        [Parser(Opcode.SMSG_AREA_TRIGGER_FORCE_SET_POSITION_AND_FACING, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAreaTriggerForceSetPositionAndFacingLegacy(Packet packet)
        {
            packet.ReadPackedGuid128("TriggerGUID");
            packet.ReadVector3("Position");
            packet.ReadSingle("Facing");
            ReadAreaTriggerUnattachData(packet);
        }

        [Parser(Opcode.SMSG_AREA_TRIGGER_FORCE_SET_POSITION_AND_FACING, ClientBranch.WotLK, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAreaTriggerForceSetPositionAndFacing(Packet packet)
        {
            packet.ReadPackedGuid128("TriggerGUID");
            packet.ReadPackedGuid128("Unused_1100");
            packet.ReadVector3("Position");
            packet.ReadSingle("Facing");
            ReadAreaTriggerUnattachData(packet);
        }

        [Parser(Opcode.SMSG_AREA_TRIGGER_PLAY_SPELL_VISUAL, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleAreaTriggerPlaySpellVisual(Packet packet)
        {
            // Field names from the TrinityCore AreaTriggerPlaySpellVisual packet
            // (AreaTriggerGUID + SpellVisualID); wire shape proven by binary
            // disassembly at all 12 bounds (0x28FE in 3.4.0-3.4.3, 0x3D0004 in
            // 3.4.4-3.4.5).
            packet.ReadPackedGuid128("AreaTriggerGUID");
            packet.ReadUInt32("SpellVisualID");
        }

        [Parser(Opcode.SMSG_AREA_TRIGGER_UPDATE_DECAL_PROPERTIES, ClientBranch.WotLK, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAreaTriggerUpdateDecalProperties(Packet packet)
        {
            // Binary case at 0x3D0005 in 3.4.4/3.4.5 reads a single
            // PackedGuid128 (3.4.4 case [addr]; identical reads at both
            // bounds of each patch). No TrinityCore/WPP struct exists (TC
            // master: UNKNOWN_OPCODE); the field name follows the module's
            // area trigger family convention (TriggerGUID) and the role is
            // unproven.
            packet.ReadPackedGuid128("TriggerGUID");
        }
    }
}
