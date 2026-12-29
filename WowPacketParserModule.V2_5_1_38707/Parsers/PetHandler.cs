using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V2_5_1_38835.Parsers
{
    public static class PetHandler
    {
        public static void ReadPetStableInfo(Packet packet, params object[] indexes)
        {
            packet.ReadUInt32("PetSlot", indexes);
            packet.ReadUInt32("PetNumber", indexes);
            packet.ReadUInt32("CreatureID", indexes);
            packet.ReadUInt32("DisplayID", indexes);
            packet.ReadByte("ExperienceLevel", indexes);
            packet.ReadByte("PetFlags", indexes);

            packet.ResetBitReader();

            var len = packet.ReadBits(8);
            packet.ReadWoWString("PetName", len, indexes);
        }

        public static void ReadPetFlags(Packet packet, params object[] idx)
        {
            var petModeFlag = packet.ReadUInt16();
            var reactState = packet.ReadByte();
            var flag = petModeFlag >> 16;
            var commandState = (petModeFlag & flag);

            packet.AddValue("ReactState", (ReactState)reactState, idx);
            packet.AddValue("CommandState", (CommandState)commandState, idx);
            packet.AddValue("Flag", flag, idx);
        }

        [Parser(Opcode.SMSG_PET_ACTION_SOUND, ClientBranch.TBC, ClientVersionBuild.V2_5_1_38598, ClientVersionBuild.V2_5_5_64796)]
        public static void HandlePetSound(Packet packet)
        {
            packet.ReadPackedGuid128("UnitGUID");
            packet.ReadInt32("Action");
        }

        [Parser(Opcode.SMSG_PET_LEARNED_SPELLS, ClientBranch.TBC, ClientVersionBuild.V2_5_1_38598, ClientVersionBuild.V2_5_5_64796)]
        [Parser(Opcode.SMSG_PET_UNLEARNED_SPELLS, ClientBranch.TBC, ClientVersionBuild.V2_5_1_38598, ClientVersionBuild.V2_5_5_64796)]
        public static void HandlePetSpellsLearnedRemoved(Packet packet)
        {
            var count = packet.ReadUInt32("Spell Count");

            for (var i = 0; i < count; ++i)
                packet.ReadInt32<SpellId>("Spell ID", i);
        }

        [Parser(Opcode.SMSG_PET_MODE, ClientBranch.TBC, ClientVersionBuild.V2_5_1_38598, ClientVersionBuild.V2_5_5_64796)]
        public static void HandlePetMode(Packet packet)
        {
            packet.ReadPackedGuid128("PetGUID");
            ReadPetFlags(packet, "PetModeAndOrders");
        }

        public static void ReadPetRenameData(Packet packet)
        {
            packet.ReadPackedGuid128("PetGUID");
            packet.ReadInt32("PetNumber");

            packet.ResetBitReader();
            var nameLength = packet.ReadBits(8);
            var hasDeclinedNames = packet.ReadBit("HasDeclinedNames");
            if (hasDeclinedNames)
            {
                var count = new int[5];
                for (var i = 0; i < 5; ++i)
                    count[i] = (int)packet.ReadBits(7);

                for (var i = 0; i < 5; ++i)
                    packet.ReadWoWString("DeclinedNames", count[i], i);
            }
            packet.ReadWoWString("NewName", nameLength);
        }

        [Parser(Opcode.SMSG_PET_NAME_INVALID, ClientBranch.TBC, ClientVersionBuild.V2_5_1_38598, ClientVersionBuild.V2_5_5_64796)]
        public static void HandlePetNameInvalid(Packet packet)
        {
            packet.ReadByte("Result");
            ReadPetRenameData(packet);
        }

        [Parser(Opcode.SMSG_PET_STABLE_LIST)]
        public static void HandlePetStableList(Packet packet)
        {
            packet.ReadPackedGuid128("StableMaster");
            var petCount = packet.ReadInt32("PetCount");
            packet.ReadByte("NumStableSlots");

            for (int i = 0; i < petCount; i++)
                ReadPetStableInfo(packet, i, "PetStableInfo");
        }
    }
}