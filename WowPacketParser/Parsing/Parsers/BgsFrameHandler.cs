// SPDX-License-Identifier: AGPL-3.0-only

using System;
using System.Collections.Generic;
using Google.Protobuf;
using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    /// <summary>
    /// Service hashes for the WoW Classic BGS dialects. Values from
    /// tavern's descriptor-verified table (tavern-bgs/src/service_hash.rs);
    /// the FNV-1a hashes of the bnet.protocol.* service descriptor names.
    /// Kept separate from WowPacketParser.Enums.ServiceHash, which carries
    /// the retail numbering (its ReportServiceV2 differs from the Classic
    /// v2 report hash).
    /// </summary>
    public static class ClassicServiceHash
    {
        // v1 game client (1.13.0-1.15.8, plus 2.5.3/3.4.3/4.4.2/5.5.3).
        public const uint ConnectionService = 0x65446991;
        public const uint AuthenticationServer = 0x0DECFC01;
        public const uint AuthenticationListener = 0x71240E35;
        public const uint AccountService = 0x62DA0891;
        public const uint AccountNotify = 0x54DFDA17;
        public const uint ChallengeNotify = 0xBBDA171F;
        public const uint UserManagerService = 0x3E19268A;
        public const uint UserManagerNotify = 0xBC872C22;
        public const uint FriendsService = 0xA3DDB1BD;
        public const uint FriendsNotify = 0x6F259A13;
        public const uint PresenceService = 0xFA0796FF;
        public const uint PresenceListener = 0x890AB85F;
        public const uint ReportService = 0x7CAF61C9;
        public const uint GameUtilitiesService = 0x3FC1274D;
        public const uint ResourcesService = 0xECBE75BA;
        public const uint ClubMembershipService = 0x94B94786;
        public const uint ClubMembershipListener = 0x2B34597B;

        // v2 game client (1.15.9+, 1.60.1.x, 5.5.4+) and desktop app.
        public const uint AuthenticationServiceV2 = 0xC02F8216;
        public const uint AuthenticationListenerV2 = 0x9DA8116B;
        public const uint AccountServiceV2 = 0x22DC2464;
        public const uint GameUtilitiesServiceV2 = 0x5DBB51C2;
        public const uint SessionServiceV2 = 0x7B37D770;
        public const uint SessionListenerV2 = 0xBCA72135;
        public const uint FriendsServiceV2 = 0x5869BE8C;
        public const uint FriendsListenerV2 = 0xDBC01A89;
        public const uint PresenceServiceV2 = 0x138D200C;
        public const uint PresenceListenerV2 = 0xF4729709;
        public const uint WhisperServiceV2 = 0xFEE1AA14;
        public const uint WhisperListenerV2 = 0x62615E21;
        public const uint NotificationServiceV2 = 0xF8E1EB98;
        public const uint BlockListServiceV2 = 0x8E8F5FB0;
        public const uint BlockListListenerV2 = 0xB5DD8A75;
        public const uint ReportServiceV2 = 0xC341E463;
    }

    /// <summary>
    /// Decodes BGS RPC frames from the WoW Classic-era clients (BGS v1 and
    /// v2 dialects). Frame wire format (verified against tavern's
    /// descriptor-verified implementation and the client FileDescriptorProto
    /// extractions): 2-byte big-endian header length, serialized
    /// bgs.protocol.Header, then the optional protobuf message body.
    /// <para>
    /// The method map below covers the services tavern serves; entries are
    /// keyed on (service hash, method id) from tavern's
    /// tavern-bgs/src/method_id.rs. Request vs response is selected by
    /// Header.is_response. Services/methods without a descriptor-verified
    /// message in the proto fall through to a hex dump.
    /// </para>
    /// </summary>
    public static class BgsFrameHandler
    {
        private static readonly Dictionary<(uint ServiceHash, uint MethodId), (MessageParser Request, MessageParser Response)> MethodParsers = new()
        {
            // --- ConnectionService (0x65446991) — v1 and v2 identical ---
            { (ClassicServiceHash.ConnectionService, 1u), (Bgs.Protocol.ConnectRequest.Parser, Bgs.Protocol.ConnectResponse.Parser) },
            { (ClassicServiceHash.ConnectionService, 2u), (Bgs.Protocol.BindRequest.Parser, Bgs.Protocol.BindResponse.Parser) },
            // Echo (3): tavern echoes the body verbatim, no typed shape.
            { (ClassicServiceHash.ConnectionService, 3u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.NoData.Parser) },
            // KeepAlive (5): empty request and response.
            { (ClassicServiceHash.ConnectionService, 5u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.NoData.Parser) },
            // RequestDisconnect (7): tavern answers it like KeepAlive and
            // never decodes the request body.
            { (ClassicServiceHash.ConnectionService, 7u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.NoData.Parser) },
            // ForceDisconnect (4) and Encrypt (6): no tavern handler and no
            // message in the proto — hex fallback.

            // --- AuthenticationService v1 (0x0DECFC01, "AuthenticationServer") ---
            { (ClassicServiceHash.AuthenticationServer, 1u), (Bgs.Protocol.LogonRequest.Parser, Bgs.Protocol.NoData.Parser) },
            // GenerateSSOToken (5).
            { (ClassicServiceHash.AuthenticationServer, 5u), (Bgs.Protocol.GenerateSSOTokenRequest.Parser, Bgs.Protocol.GenerateSSOTokenResponse.Parser) },
            // SelectGameAccount (6, deprecated — the 1.13.2 client never
            // dispatches it; kept for proto accuracy).
            { (ClassicServiceHash.AuthenticationServer, 6u), (Bgs.Protocol.SelectGameAccountRequest.Parser, Bgs.Protocol.NoData.Parser) },
            // VerifyWebCredentials (7).
            { (ClassicServiceHash.AuthenticationServer, 7u), (Bgs.Protocol.VerifyWebCredentialsRequest.Parser, Bgs.Protocol.NoData.Parser) },
            // GenerateWebCredentials (8).
            { (ClassicServiceHash.AuthenticationServer, 8u), (Bgs.Protocol.GenerateWebCredentialsRequest.Parser, Bgs.Protocol.GenerateWebCredentialsResponse.Parser) },
            // LogonUpdate (10): tavern no-ops it.
            { (ClassicServiceHash.AuthenticationServer, 10u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.NoData.Parser) },

            // --- AuthenticationListener v1 (0x71240E35) — server pushes ---
            // OnLogonComplete (5).
            { (ClassicServiceHash.AuthenticationListener, 5u), (Bgs.Protocol.LogonResult.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            // OnLogonQueueUpdate (12).
            { (ClassicServiceHash.AuthenticationListener, 12u), (Bgs.Protocol.LogonQueueUpdateRequest.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            // OnLogonQueueEnd (13): NoData body.
            { (ClassicServiceHash.AuthenticationListener, 13u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            // OnGameAccountSelected (14).
            { (ClassicServiceHash.AuthenticationListener, 14u), (Bgs.Protocol.GameAccountSelectedRequest.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            // OnServerStateChange (4), OnMemModuleLoad (6), OnLogonUpdate (10),
            // OnVersionInfoUpdated (11): canonical ids from the 1.13.2
            // descriptor, but no message in the proto — hex fallback.

            // --- AuthenticationService v2 (0xC02F8216) ---
            { (ClassicServiceHash.AuthenticationServiceV2, 1u), (Bgs.Protocol.LogonRequestV2.Parser, Bgs.Protocol.NoData.Parser) },
            // VerifyAuthToken (2).
            { (ClassicServiceHash.AuthenticationServiceV2, 2u), (Bgs.Protocol.VerifyAuthTokenRequest.Parser, Bgs.Protocol.NoData.Parser) },
            // GenerateAuthToken (3).
            { (ClassicServiceHash.AuthenticationServiceV2, 3u), (Bgs.Protocol.GenerateAuthTokenRequest.Parser, Bgs.Protocol.GenerateAuthTokenResponse.Parser) },

            // --- AuthenticationListener v2 (0x9DA8116B) — server pushes ---
            // OnLogonComplete (1).
            { (ClassicServiceHash.AuthenticationListenerV2, 1u), (Bgs.Protocol.LogonCompleteNotification.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            // OnLogonQueueUpdate (2).
            { (ClassicServiceHash.AuthenticationListenerV2, 2u), (Bgs.Protocol.LogonQueueUpdateNotification.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            // OnLogonQueueEnd (3): NoData body (v1's LogonQueueUpdateRequest
            // does not apply).
            { (ClassicServiceHash.AuthenticationListenerV2, 3u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            // OnExternalChallenge (4).
            { (ClassicServiceHash.AuthenticationListenerV2, 4u), (Bgs.Protocol.ExternalChallengeNotification.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },

            // --- AccountService v1 (0x62DA0891) ---
            // ResolveAccount (13): tavern never decodes the request and the
            // proto carries no ResolveAccountRequest.
            { (ClassicServiceHash.AccountService, 13u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.ResolveAccountResponse.Parser) },
            // IsIgrAddress (15, 1.13.2-1.14.3 only).
            { (ClassicServiceHash.AccountService, 15u), (Bgs.Protocol.IsIgrAddressRequest.Parser, Bgs.Protocol.NoData.Parser) },
            // Subscribe (25) / Unsubscribe (26): no message in the proto —
            // hex fallback.
            { (ClassicServiceHash.AccountService, 30u), (Bgs.Protocol.GetAccountStateRequest.Parser, Bgs.Protocol.GetAccountStateResponse.Parser) },
            { (ClassicServiceHash.AccountService, 31u), (Bgs.Protocol.GetGameAccountStateRequest.Parser, Bgs.Protocol.GetGameAccountStateResponse.Parser) },
            // GetLicenses (32): no request message in the proto.
            { (ClassicServiceHash.AccountService, 32u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.GetLicensesResponse.Parser) },
            // GetGameTimeRemainingInfo (33): no request message in the proto.
            { (ClassicServiceHash.AccountService, 33u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.GetGameTimeRemainingInfoResponse.Parser) },
            { (ClassicServiceHash.AccountService, 34u), (Bgs.Protocol.GetGameSessionInfoRequest.Parser, Bgs.Protocol.GetGameSessionInfoResponse.Parser) },
            { (ClassicServiceHash.AccountService, 35u), (Bgs.Protocol.GetCAISInfoRequest.Parser, Bgs.Protocol.GetCAISInfoResponse.Parser) },
            // GetAuthorizedData (37): tavern serves the v2 response shape;
            // no v1 request message in the proto.
            { (ClassicServiceHash.AccountService, 37u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.GetAuthorizedDataResponse.Parser) },
            // GetSignedAccountState (44): no v1 request message in the proto.
            { (ClassicServiceHash.AccountService, 44u), (Bgs.Protocol.NoData.Parser, Bgs.Protocol.GetSignedAccountStateResponse.Parser) },
            // GetAccountInfo (45, 1.14.4+ only).
            { (ClassicServiceHash.AccountService, 45u), (Bgs.Protocol.GetAccountInfoRequest.Parser, Bgs.Protocol.GetAccountInfoResponse.Parser) },
            // GetAccountPlatformRestrictions (46, 1.14.4+ only).
            { (ClassicServiceHash.AccountService, 46u), (Bgs.Protocol.GetAccountPlatformRestrictionsRequest.Parser, Bgs.Protocol.GetAccountPlatformRestrictionsResponse.Parser) },

            // --- AccountService v2 (0x22DC2464) — distinct numbering ---
            { (ClassicServiceHash.AccountServiceV2, 1u), (Bgs.Protocol.GetSignedAccountStateRequest.Parser, Bgs.Protocol.GetSignedAccountStateResponse.Parser) },
            // GetAuthorizedData (99, 1.60.1.70245+ only).
            { (ClassicServiceHash.AccountServiceV2, 99u), (Bgs.Protocol.GetAuthorizedDataRequest.Parser, Bgs.Protocol.GetAuthorizedDataResponse.Parser) },
            { (ClassicServiceHash.AccountServiceV2, 101u), (Bgs.Protocol.GetAccountInfoRequestV2.Parser, Bgs.Protocol.GetAccountInfoResponseV2.Parser) },
            { (ClassicServiceHash.AccountServiceV2, 103u), (Bgs.Protocol.GetOptInsRequest.Parser, Bgs.Protocol.GetOptInsResponse.Parser) },
            { (ClassicServiceHash.AccountServiceV2, 104u), (Bgs.Protocol.GetRestrictionRequest.Parser, Bgs.Protocol.GetRestrictionResponse.Parser) },
            { (ClassicServiceHash.AccountServiceV2, 105u), (Bgs.Protocol.GetSecurityStatusRequest.Parser, Bgs.Protocol.GetSecurityStatusResponse.Parser) },
            { (ClassicServiceHash.AccountServiceV2, 106u), (Bgs.Protocol.GetCAISRequest.Parser, Bgs.Protocol.GetCAISResponse.Parser) },
            { (ClassicServiceHash.AccountServiceV2, 107u), (Bgs.Protocol.GetParentalControlRequest.Parser, Bgs.Protocol.GetParentalControlResponse.Parser) },
            { (ClassicServiceHash.AccountServiceV2, 108u), (Bgs.Protocol.GetGameAccountLinksRequest.Parser, Bgs.Protocol.GetGameAccountLinksResponse.Parser) },
            { (ClassicServiceHash.AccountServiceV2, 201u), (Bgs.Protocol.GetGameAccountInfoRequest.Parser, Bgs.Protocol.GetGameAccountInfoResponse.Parser) },
            { (ClassicServiceHash.AccountServiceV2, 203u), (Bgs.Protocol.GetGameAccountRestrictionRequest.Parser, Bgs.Protocol.GetGameAccountRestrictionResponse.Parser) },

            // --- GameUtilities v1 (0x3FC1274D) ---
            { (ClassicServiceHash.GameUtilitiesService, 1u), (Bgs.Protocol.ClientRequest.Parser, Bgs.Protocol.ClientResponse.Parser) },
            // GetPlayerVariables (3) and GetAchievementsFile (9): no message
            // in the proto — hex fallback.
            // GetAllValuesForAttribute (10, 1.14.0+), RegisterUtilities (11),
            // UnregisterUtilities (12, NO_RESPONSE).
            { (ClassicServiceHash.GameUtilitiesService, 10u), (Bgs.Protocol.GetAllValuesForAttributeRequest.Parser, Bgs.Protocol.GetAllValuesForAttributeResponse.Parser) },
            { (ClassicServiceHash.GameUtilitiesService, 11u), (Bgs.Protocol.RegisterUtilitiesRequest.Parser, Bgs.Protocol.RegisterUtilitiesResponse.Parser) },
            { (ClassicServiceHash.GameUtilitiesService, 12u), (Bgs.Protocol.UnregisterUtilitiesRequest.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },

            // --- GameUtilities v2 (0x5DBB51C2) — exactly two methods ---
            // ProcessTask (1): realm commands travel here in v2 instead of
            // ProcessClientRequest.
            { (ClassicServiceHash.GameUtilitiesServiceV2, 1u), (Bgs.Protocol.ProcessTaskRequest.Parser, Bgs.Protocol.ProcessTaskResponse.Parser) },
            { (ClassicServiceHash.GameUtilitiesServiceV2, 2u), (Bgs.Protocol.GetAllValuesForAttributeRequestV2.Parser, Bgs.Protocol.GetAllValuesForAttributeResponseV2.Parser) },

            // --- Resources v1 (0xECBE75BA) ---
            // GetTitleIcons (2, 1.14.4+ only). GetContentHandle (1) has no
            // request message in the proto and no tavern handler — hex.
            { (ClassicServiceHash.ResourcesService, 2u), (Bgs.Protocol.GetTitleIconsRequest.Parser, Bgs.Protocol.GetTitleIconsResponse.Parser) },

            // --- SessionService v2 (0x7B37D770) — desktop app only ---
            { (ClassicServiceHash.SessionServiceV2, 1u), (Bgs.Protocol.CreateSessionRequest.Parser, Bgs.Protocol.CreateSessionResponse.Parser) },
            { (ClassicServiceHash.SessionServiceV2, 2u), (Bgs.Protocol.RestoreSessionRequest.Parser, Bgs.Protocol.RestoreSessionResponse.Parser) },
            // DestroySession (3): NoData response.
            { (ClassicServiceHash.SessionServiceV2, 3u), (Bgs.Protocol.DestroySessionRequest.Parser, Bgs.Protocol.NoData.Parser) },
            { (ClassicServiceHash.SessionServiceV2, 4u), (Bgs.Protocol.GetSignedSessionStateRequest.Parser, Bgs.Protocol.GetSignedSessionStateResponse.Parser) },
            { (ClassicServiceHash.SessionServiceV2, 5u), (Bgs.Protocol.GetSessionStateRequest.Parser, Bgs.Protocol.GetSessionStateResponse.Parser) },
            // MarkSessionAlive (6): NoData response.
            { (ClassicServiceHash.SessionServiceV2, 6u), (Bgs.Protocol.MarkSessionAliveRequest.Parser, Bgs.Protocol.NoData.Parser) },

            // --- SessionListener v2 (0xBCA72135) — desktop pushes (S→C) ---
            // Method ids verified in the bna 2.50.6 session_listener.proto;
            // there is no method 3.
            { (ClassicServiceHash.SessionListenerV2, 1u), (Bgs.Protocol.SessionCreatedNotification.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            { (ClassicServiceHash.SessionListenerV2, 2u), (Bgs.Protocol.SessionDestroyedNotification.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            { (ClassicServiceHash.SessionListenerV2, 4u), (Bgs.Protocol.SessionGameTimeWarningNotification.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            { (ClassicServiceHash.SessionListenerV2, 5u), (Bgs.Protocol.SessionQueueUpdatedNotification.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
            { (ClassicServiceHash.SessionListenerV2, 6u), (Bgs.Protocol.SessionQueueEndNotification.Parser, Bgs.Protocol.NO_RESPONSE.Parser) },
        };

        /// <summary>
        /// Parses one BGS RPC frame out of a BN-direction packet. Sets
        /// <see cref="ParsedStatus.Success"/> on a clean decode, otherwise
        /// falls back to a hex dump with <see cref="ParsedStatus.NotParsed"/>.
        /// </summary>
        public static void ParseBgsFrame(Packet packet)
        {
            try
            {
                // 2-byte big-endian header length.
                if (packet.Length < 2)
                {
                    packet.AsHex();
                    packet.Status = ParsedStatus.NotParsed;
                    return;
                }

                var lenBytes = packet.ReadBytes(2);
                var headerLength = (lenBytes[0] << 8) | lenBytes[1];

                if (headerLength == 0 || headerLength > packet.Length - 2)
                {
                    packet.WriteLine($"BGS frame: implausible header length {headerLength}");
                    packet.AsHex();
                    packet.Status = ParsedStatus.NotParsed;
                    return;
                }

                var headerBytes = packet.ReadBytes(headerLength);

                Bgs.Protocol.Header header;
                try
                {
                    header = Bgs.Protocol.Header.Parser.ParseFrom(headerBytes);
                }
                catch (InvalidProtocolBufferException ex)
                {
                    packet.WriteLine($"BGS frame: undecodable Header ({ex.Message})");
                    packet.AddValue("Header", Convert.ToHexString(headerBytes));
                    packet.AsHex();
                    packet.Status = ParsedStatus.NotParsed;
                    return;
                }

                var serviceHash = header.ServiceHash;
                var methodId = header.MethodId;
                packet.WriteLine($"BGS: service 0x{serviceHash:X8} method {methodId} " +
                    (header.IsResponse ? "response" : "request") +
                    $" status {header.Status} token {header.Token}");

                packet.AddValue("ServiceId", header.ServiceId);
                packet.AddValue("MethodId", methodId);
                packet.AddValue("Token", header.Token);
                packet.AddValue("ServiceHash", "0x" + serviceHash.ToString("X8"));
                packet.AddValue("IsResponse", header.IsResponse);
                if (header.HasObjectId)
                    packet.AddValue("ObjectId", header.ObjectId);
                if (header.HasStatus && header.Status != 0)
                    packet.AddValue("Status", header.Status);
                if (!string.IsNullOrEmpty(header.ClientId))
                    packet.AddValue("ClientId", header.ClientId);

                var body = packet.ReadToEnd();

                var key = (serviceHash, methodId);
                if (!MethodParsers.TryGetValue(key, out var parsers))
                {
                    packet.AddValue("Message", "(no descriptor-verified message for this service/method)");
                    if (body.Length > 0)
                        packet.AddValue("Body", Convert.ToHexString(body));
                    packet.Status = ParsedStatus.NotParsed;
                    return;
                }

                var parser = header.IsResponse ? parsers.Response : parsers.Request;
                packet.AddValue("Message", GetParserName(parser));

                if (body.Length == 0 || parser == Bgs.Protocol.NO_RESPONSE.Parser || parser == Bgs.Protocol.NoData.Parser)
                {
                    // Empty body or empty-message type: the map entry is the
                    // information; nothing to decode.
                    packet.Status = ParsedStatus.Success;
                    return;
                }

                try
                {
                    var msg = parser.ParseFrom(body);
                    packet.AddValue("Body", msg.ToString());
                    packet.Status = ParsedStatus.Success;
                }
                catch (InvalidProtocolBufferException ex)
                {
                    packet.WriteLine($"BGS frame: body does not decode as {GetParserName(parser)} ({ex.Message})");
                    packet.AddValue("Body", Convert.ToHexString(body));
                    packet.Status = ParsedStatus.NotParsed;
                }
            }
            catch (Exception ex)
            {
                packet.WriteLine(ex.GetType().ToString());
                packet.WriteLine(ex.Message);
                packet.Status = ParsedStatus.WithErrors;
            }
        }

        /// <summary>
        /// Short message type name for output, e.g.
        /// "Bgs.Protocol.ConnectRequest" becomes "ConnectRequest".
        /// </summary>
        public static string GetParserName(MessageParser parser)
        {
            if (parser == null)
                return string.Empty;

            var type = parser.GetType();
            if (!type.IsGenericType || type.GetGenericArguments().Length == 0)
                return string.Empty;

            return type.GetGenericArguments()[0].Name;
        }
    }
}
