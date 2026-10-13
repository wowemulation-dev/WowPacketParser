using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class SpellCooldownHandler
    {
        // SMSG_SPELL_CATEGORY_COOLDOWN (0x2C17) — binary-verified 2026-10-11
        // (1.14.0.40618, builder 0x1424d0ca0, no sub-calls). No WPP parser
        // exists in any module, and TrinityCore marks the opcode
        // STATUS_UNHANDLED, so the field names are unknown; the read sequence
        // (u32, u32, u32, u8 bit7) is verified from the client.
        [Parser(Opcode.SMSG_SPELL_CATEGORY_COOLDOWN)]
        public static void HandleSpellCategoryCooldown(Packet packet)
        {
            packet.ReadUInt32("Category");
            packet.ReadUInt32("Unk1");
            packet.ReadUInt32("Unk2");

            packet.ResetBitReader();
            packet.ReadBit("Unk3");
        }
    }
}
