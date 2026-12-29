using System;
using System.Collections.Generic;
using System.Reflection;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Parsing
{
    public static class BattlenetHandler
    {
        private static Dictionary<BattlenetPacketHeader, Action<BattlenetPacket>> LoadDefaultBattlenetHandlers()
        {
            return LoadBattlenetHandlers(new Dictionary<BattlenetPacketHeader, Action<BattlenetPacket>>(), Assembly.GetExecutingAssembly());
        }

        public static void LoadBattlenetHandlers(Assembly asm)
        {
            BattlenetHandlers.Clear();
            LoadBattlenetHandlers(BattlenetHandlers, asm);
        }

        private static Dictionary<BattlenetPacketHeader, Action<BattlenetPacket>> LoadBattlenetHandlers(Dictionary<BattlenetPacketHeader, Action<BattlenetPacket>> handlers, Assembly asm)
        {
            foreach (var type in asm.GetTypes())
                foreach (var methodInfo in type.GetMethods())
                    foreach (var msgAttr in (BattlenetParserAttribute[])methodInfo.GetCustomAttributes(typeof(BattlenetParserAttribute), false))
                        handlers.Add(msgAttr.Header, (Action<BattlenetPacket>)Delegate.CreateDelegate(typeof(Action<BattlenetPacket>), methodInfo));

            return handlers;
        }

        private static readonly Dictionary<BattlenetPacketHeader, Action<BattlenetPacket>> BattlenetHandlers = LoadDefaultBattlenetHandlers();

        public static void ParseBattlenet(Packet packet)
        {
            // WoW Classic-era BN traffic is BGS RPC frames (the v1/v2
            // dialects tavern serves), not the legacy bit-packed BNB
            // protocol BattlenetPacket decodes. Route the Classic build
            // families to the protobuf frame decoder; everything else keeps
            // the legacy path (WotLK-era BNB, retail in-game BNET rides
            // CMSG/SMSG opcodes and never lands here).
            var build = ClientVersion.Build;
            if (ClientVersion.IsClassicClientVersionBuild(build) ||
                ClientVersion.IsMoPClassicClientVersionBuild(build) ||
                ClientVersion.IsForeverClientVersionBuild(build))
            {
                BgsFrameHandler.ParseBgsFrame(packet);
                return;
            }

            try
            {
                var bnetPacket = new BattlenetPacket(packet);
                Action<BattlenetPacket> handler;

                bnetPacket.Stream.WriteLine(bnetPacket.GetHeader());

                if (BattlenetHandlers.TryGetValue(bnetPacket.Header, out handler))
                {
                    handler(bnetPacket);
                    packet.Status = ParsedStatus.Success;
                }
                else
                {
                    packet.AsHex();
                    packet.Status = ParsedStatus.NotParsed;
                }
            }
            catch (Exception ex)
            {
                packet.WriteLine(ex.GetType().ToString());
                packet.WriteLine(ex.Message);
                packet.WriteLine(ex.StackTrace);

                packet.Status = ParsedStatus.WithErrors;
            }
        }
    }
}
