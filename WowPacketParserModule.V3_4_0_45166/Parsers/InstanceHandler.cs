using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class InstanceHandler
    {
        [Parser(Opcode.SMSG_BOSS_KILL, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBossKill(Packet packet)
        {
            packet.ReadUInt32("DungeonEncounterID");
        }

        [Parser(Opcode.CMSG_SAVE_CUF_PROFILES, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.SMSG_LOAD_CUF_PROFILES, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleCUFProfiles(Packet packet)
        {
            var count = packet.ReadUInt32("Count");

            for (int i = 0; i < count; ++i)
            {
                packet.ResetBitReader();

                var strlen = packet.ReadBits(7);
                packet.ReadBit("KeepGroupsTogether", i);

                packet.ReadBit("DisplayPets", i);
                packet.ReadBit("DisplayMainTankAndAssist", i);
                packet.ReadBit("DisplayOnlyDispellableDebuffs", i);
                packet.ReadBit("DisplayPowerBar", i);
                packet.ReadBit("DisplayBorder", i);
                packet.ReadBit("UseClassColors", i);
                packet.ReadBit("DisplayNonBossDebuffs", i);
                packet.ReadBit("HorizontalGroups", i);

                packet.ReadBit("DynamicPosition", i);
                packet.ReadBit("Locked", i);
                packet.ReadBit("Shown", i);
                packet.ReadBit("AutoActivate2Players", i);
                packet.ReadBit("AutoActivate3Players", i);
                packet.ReadBit("AutoActivate5Players", i);
                packet.ReadBit("AutoActivate10Players", i);
                packet.ReadBit("AutoActivate15Players", i);

                packet.ReadBit("AutoActivate20Players", i);
                packet.ReadBit("AutoActivate40Players", i);
                packet.ReadBit("AutoActivatePvP", i);
                packet.ReadBit("AutoActivatePvE", i);

                packet.ReadInt16("FrameHeight", i);
                packet.ReadInt16("FrameWidth", i);

                packet.ReadByte("SortBy", i);
                packet.ReadByte("HealthText", i);
                packet.ReadByte("TopPoint", i);
                packet.ReadByte("BottomPoint", i);
                packet.ReadByte("LeftPoint", i);

                packet.ReadInt16("TopOffset", i);
                packet.ReadInt16("BottomOffset", i);
                packet.ReadInt16("LeftOffset", i);

                packet.ReadWoWString("Name", strlen, i);
            }
        }

        [Parser(Opcode.SMSG_INSTANCE_INFO, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceInfo(Packet packet)
        {
            var int16 = packet.ReadInt32("LocksCount");
            for (int i = 0; i < int16; i++)
            {
                packet.ReadInt32<MapId>("MapID", i);
                packet.ReadInt32<DifficultyId>("DifficultyID", i);
                packet.ReadInt64("InstanceID", i);
                packet.ReadInt32("TimeRemaining", i);
                packet.ReadInt32("Completed_mask", i);

                packet.ResetBitReader();
                packet.ReadBit("Locked", i);
                packet.ReadBit("Extended", i);
            }
        }

        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_CHANGE_PRIORITY, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_ENGAGE_UNIT, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceEncounterChangePriority(Packet packet)
        {
            packet.ReadPackedGuid128("Unit");
            packet.ReadByte("TargetFramePriority");
        }

        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_DISENGAGE_UNIT, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceEncounterDisengageUnit(Packet packet)
        {
            packet.ReadPackedGuid128("Unit");
        }

        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_GAIN_COMBAT_RESURRECTION_CHARGE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceEncounterGainCombatResurrectionCharge(Packet packet)
        {
            packet.ReadInt32("InCombatResCount");
            packet.ReadUInt32("CombatResChargeRecovery");
        }

        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_OBJECTIVE_COMPLETE, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_OBJECTIVE_START, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceEncounterObjectiveComplete(Packet packet)
        {
            packet.ReadInt32("ObjectiveID");
        }

        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_OBJECTIVE_UPDATE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceEncounterObjectiveUpdate(Packet packet)
        {
            packet.ReadInt32("ObjectiveID");
            packet.ReadInt32("ProgressAmount");
        }

        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_START, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceEncounterStart(Packet packet)
        {
            packet.ReadInt32("InCombatResCount");
            packet.ReadInt32("MaxInCombatResCount");
            packet.ReadInt32("CombatResChargeRecovery");
            packet.ReadInt32("NextCombatResChargeTime");

            packet.ResetBitReader();
            packet.ReadBit("InProgress");
        }

        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_TIMER_START, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceEncounterTimerStart(Packet packet)
        {
            packet.ReadInt32("TimeRemaining");
        }

        [Parser(Opcode.SMSG_INSTANCE_RESET, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceReset(Packet packet)
        {
            packet.ReadInt32<MapId>("MapID");
        }

        [Parser(Opcode.SMSG_INSTANCE_RESET_FAILED, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceResetFailed(Packet packet)
        {
            packet.ReadInt32<MapId>("MapID");
            packet.ReadBits("ResetFailedReason", 2);
        }

        [Parser(Opcode.SMSG_INSTANCE_SAVE_CREATED, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceSaveCreated(Packet packet)
        {
            packet.ReadBit("Gm");
        }

        [Parser(Opcode.SMSG_PENDING_RAID_LOCK, ClientVersionBuild.V3_4_4_59817)]
        public static void HandlePendingRaidLock(Packet packet)
        {
            packet.ReadInt32("TimeUntilLock");
            packet.ReadUInt32("CompletedMask");
            packet.ReadBit("Extending");
            packet.ReadBit("WarningOnly");
        }

        [Parser(Opcode.SMSG_RAID_DIFFICULTY_SET, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_SET_RAID_DIFFICULTY, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleSetRaidDifficulty(Packet packet)
        {
            packet.ReadInt32<DifficultyId>("DifficultyID");
            packet.ReadByte("Legacy");
        }

        [Parser(Opcode.SMSG_RAID_INSTANCE_MESSAGE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleRaidInstanceMessage(Packet packet)
        {
            packet.ReadInt32("Type");
            packet.ReadUInt32<MapId>("MapID");
            packet.ReadUInt32("DifficultyID");
            packet.ReadInt32("TimeLeft");
            uint messageLen = packet.ReadBits(8);

            packet.ReadBit("Locked");
            packet.ReadBit("Extended");
            packet.ReadWoWString("Message", messageLen);
        }

        [Parser(Opcode.SMSG_SET_DUNGEON_DIFFICULTY, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_SET_DUNGEON_DIFFICULTY, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleSetDungeonDifficulty(Packet packet)
        {
            packet.ReadInt32<DifficultyId>("DifficultyID");
        }

        [Parser(Opcode.SMSG_UPDATE_INSTANCE_OWNERSHIP, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleUpdateInstanceOwnership(Packet packet)
        {
            packet.ReadInt32("IOwnInstance");
        }

        [Parser(Opcode.SMSG_UPDATE_LAST_INSTANCE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleUpdateLastInstance(Packet packet)
        {
            packet.ReadInt32<MapId>("MapID");
        }

        [Parser(Opcode.CMSG_INSTANCE_LOCK_RESPONSE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceLockResponse(Packet packet)
        {
            packet.ReadBool("Accept");
        }

        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_END, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_IN_COMBAT_RESURRECTION, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_PHASE_SHIFT_CHANGED, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.SMSG_RESET_FAILED_NOTIFY, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_RESET_INSTANCES, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleInstanceZero(Packet packet)
        {
        }

        [Parser(Opcode.SMSG_INSTANCE_GROUP_SIZE_CHANGED, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleInstanceGroupSizeChanged(Packet packet)
        {
            packet.ReadToEnd();
        }

        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_UPDATE_ALLOW_RELEASE_IN_PROGRESS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleInstanceEncounterUpdateAllowReleaseInProgress(Packet packet)
        {
            packet.ReadBit("ReleaseAllowed");
        }

        [Parser(Opcode.SMSG_INSTANCE_ENCOUNTER_UPDATE_SUPPRESS_RELEASE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleInstanceEncounterUpdateSuppressRelease(Packet packet)
        {
            packet.ReadBit("ReleaseSuppressed");
        }

        [Parser(Opcode.SMSG_ENCOUNTER_END, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleEncounterEnd(Packet packet)
        {
            packet.ReadInt32("EncounterID");
            packet.ReadInt32<DifficultyId>("DifficultyID");
            packet.ReadInt32("GroupSize");
            packet.ReadUInt32("Time");
            packet.ReadBit("Success");
        }

        private static void ReadEncounterStartNested50(Packet packet, params object[] idx)
        {
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            var count1 = packet.ReadUInt32("Count1", idx);
            var count2 = packet.ReadUInt32("Count2", idx);
            var count3 = packet.ReadUInt32("Count3", idx);
            for (var i = 0u; i < count1; ++i)
                packet.ReadUInt32("Value1", idx, i);
            for (var i = 0u; i < count2; ++i)
                packet.ReadUInt32("Value2", idx, i);
            for (var i = 0u; i < count3; ++i)
                ReadEncounterStartNested50(packet, idx, "Nested", i);
        }

        private static void ReadEncounterStartElement(Packet packet, bool early, bool modern, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadByte("UnkByte", idx);
            var count1 = packet.ReadUInt32("Count1", idx);
            var count2 = packet.ReadUInt32("Count2", idx);
            var count3 = packet.ReadUInt32("Count3", idx);
            for (var i = 0; i < 5; ++i)
                packet.ReadUInt32("UnkUInt32", idx, i);
            var count4 = packet.ReadUInt32("Count4", idx);
            var count5 = packet.ReadUInt32("Count5", idx);
            for (var i = 0u; i < count4; ++i)
                packet.ReadUInt32("Value4", idx, i);
            for (var i = 0u; i < count5; ++i)
                packet.ReadUInt32("Value5", idx, i);
            var count6 = packet.ReadUInt32("Count6", idx);
            var count7 = 0u;
            if (!early)
                count7 = packet.ReadUInt32("Count7", idx);
            for (var i = 0u; i < count1; ++i)
                packet.ReadUInt32("Value1", idx, i);
            for (var i = 0u; i < count2; ++i)
                packet.ReadUInt32("Value2", idx, i);
            for (var i = 0u; i < count3; ++i)
            {
                packet.ReadPackedGuid128("Guid", idx, i);
                packet.ReadUInt32("UnkUInt32", idx, i);
                if (modern)
                    packet.ReadUInt32("UnkUInt32_2", idx, i);
            }
            if (!early)
            {
                for (var i = 0u; i < count7; ++i)
                    packet.ReadUInt32("Value7", idx, i);
            }
            for (var i = 0u; i < count6; ++i)
                ReadEncounterStartNested50(packet, idx, "Nested", i);

            var flags = packet.ReadByte("Flags", idx);
            var hasBranchA = (flags & 0x80) != 0;
            var hasBranchB = (flags & 0x40) != 0;
            if (hasBranchA)
            {
                var branchACount1 = packet.ReadUInt32("BranchACount1", idx);
                var branchACount2 = packet.ReadUInt32("BranchACount2", idx);
                for (var i = 0u; i < branchACount1; ++i)
                {
                    packet.ReadUInt32("BranchAValue1", idx, i);
                    packet.ReadUInt16("BranchAValue2", idx, i);
                    packet.ReadByte("BranchAValue3", idx, i);
                }
                for (var i = 0u; i < branchACount2; ++i)
                {
                    packet.ReadUInt32("BranchAValue4", idx, i);
                    packet.ReadByte("BranchAValue5", idx, i);
                    packet.ReadByte("BranchAValue6", idx, i);
                }
            }
            if (hasBranchB)
            {
                packet.ReadUInt32("BranchBField1", idx);
                packet.ReadUInt32("BranchBField2", idx);
                var branchBCount1 = packet.ReadUInt32("BranchBCount1", idx);
                var branchBCount2 = packet.ReadUInt32("BranchBCount2", idx);
                var branchBCount3 = packet.ReadUInt32("BranchBCount3", idx);
                for (var i = 0u; i < branchBCount1; ++i)
                    packet.ReadUInt32("BranchBValue1", idx, i);
                for (var i = 0u; i < branchBCount2; ++i)
                {
                    packet.ReadUInt32("BranchBValue2_1", idx, i);
                    packet.ReadUInt32("BranchBValue2_2", idx, i);
                }
                for (var i = 0u; i < branchBCount3; ++i)
                {
                    packet.ReadUInt32("BranchBValue3_1", idx, i);
                    packet.ReadUInt32("BranchBValue3_2", idx, i);
                    packet.ReadUInt32("BranchBValue3_3", idx, i);
                }
            }
        }

        [Parser(Opcode.SMSG_ENCOUNTER_START, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleEncounterStart(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt32("UnkUInt32_3");
            var count = packet.ReadUInt32("EntryCount");
            var early = !ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_0_45854);
            var modern = ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817);
            for (var i = 0u; i < count; ++i)
                ReadEncounterStartElement(packet, early, modern, i);
        }
    }
}
