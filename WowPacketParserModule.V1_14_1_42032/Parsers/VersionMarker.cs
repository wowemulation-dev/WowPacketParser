// WoW Classic Era 1.14.1 (42032) module.
//
// The 42032 opcode table is binary-verified in
// WowPacketParser/Enums/Version/V1_14_1_42032/Opcodes.cs.
// Packet parsers are inherited from V1_14_0_40618 through the fallback chain
// (FallbackVersionDefiningBuild(V1_14_1_42032) == V1_14_0_40618), because the
// builder read sequences are 99.8% identical between the two builds. Add a
// [Parser(Opcode.X)] override here only where a 42032 builder demonstrably
// differs from its 1.14.0 counterpart.
namespace WowPacketParserModule.V1_14_1_42032.Parsers
{
    internal static class VersionMarker
    {
    }
}
