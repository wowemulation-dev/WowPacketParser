using WowPacketParser.Misc;

namespace WowPacketParserModule.V5_5_0_61735.Parsers
{
    internal static class ProtocolStateChecks
    {
        public static bool IsTargetStateBuild()
        {
            switch ((int)ClientVersion.Build)
            {
                case 68808: // 1.15.9
                case 68940:
                case 69547:
                case 69722:
                case 68502: // 2.5.6
                case 68749:
                case 68775:
                case 68941:
                case 69110:
                case 69546:
                case 69795:
                case 70006:
                case 67849: // 5.5.4
                case 67969:
                case 68016:
                case 68042:
                case 68077:
                case 68159:
                case 68317:
                case 68571:
                case 68716:
                case 68806:
                case 69032:
                case 69078:
                case 69155:
                case 69383:
                case 69585:
                case 70032: // WPP 5.5.4 representative build
                case 70449:
                case 70469:
                case 70531:
                    return true;
                default:
                    return false;
            }
        }

        public static bool UsesPre1158ClassicSchemas()
        {
            return ClientVersion.Branch == ClientBranch.Classic && (int)ClientVersion.Build < 63829;
        }

        public static bool UsesPost553PacketSchemas()
        {
            if (IsTargetStateBuild())
                return true;

            var build = (int)ClientVersion.Build;
            if (ClientVersion.Branch == ClientBranch.Classic && build >= 63829)
                return true;
            if (ClientVersion.Branch == ClientBranch.MoP && build >= 64802)
                return true;
            return false;
        }

        private static bool UsesMoPOrClassic1158Schemas()
        {
            if (IsTargetStateBuild())
                return true;

            var build = (int)ClientVersion.Build;
            if (ClientVersion.Branch == ClientBranch.MoP)
                return true;
            if (ClientVersion.Branch == ClientBranch.Classic && build >= 63829)
                return true;
            return false;
        }

        public static bool UsesUpdateCharacterFlagsGuid()
        {
            return UsesMoPOrClassic1158Schemas();
        }

        public static bool UsesExpandedTradeSkillSchema()
        {
            return UsesMoPOrClassic1158Schemas();
        }
    }
}
