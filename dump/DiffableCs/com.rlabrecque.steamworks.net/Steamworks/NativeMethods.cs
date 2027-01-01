namespace Steamworks;

internal static class NativeMethods
{
	internal const string NativeLibraryName; //Field offset: 0x0
	internal const string NativeLibrary_SDKEncryptedAppTicket; //Field offset: 0x0

	public static int ISteamAppList_GetAppBuildId(nint instancePtr, AppId_t nAppID) { }

	public static int ISteamAppList_GetAppInstallDir(nint instancePtr, AppId_t nAppID, nint pchDirectory, int cchNameMax) { }

	public static int ISteamAppList_GetAppName(nint instancePtr, AppId_t nAppID, nint pchName, int cchNameMax) { }

	public static uint ISteamAppList_GetInstalledApps(nint instancePtr, out AppId_t[] pvecAppID, uint unMaxAppIDs) { }

	public static uint ISteamAppList_GetNumInstalledApps(nint instancePtr) { }

	public static bool ISteamApps_BGetDLCDataByIndex(nint instancePtr, int iDLC, out AppId_t pAppID, out bool pbAvailable, nint pchName, int cchNameBufferSize) { }

	public static bool ISteamApps_BIsAppInstalled(nint instancePtr, AppId_t appID) { }

	public static bool ISteamApps_BIsCybercafe(nint instancePtr) { }

	public static bool ISteamApps_BIsDlcInstalled(nint instancePtr, AppId_t appID) { }

	public static bool ISteamApps_BIsLowViolence(nint instancePtr) { }

	public static bool ISteamApps_BIsSubscribed(nint instancePtr) { }

	public static bool ISteamApps_BIsSubscribedApp(nint instancePtr, AppId_t appID) { }

	public static bool ISteamApps_BIsSubscribedFromFamilySharing(nint instancePtr) { }

	public static bool ISteamApps_BIsSubscribedFromFreeWeekend(nint instancePtr) { }

	public static bool ISteamApps_BIsTimedTrial(nint instancePtr, out uint punSecondsAllowed, out uint punSecondsPlayed) { }

	public static bool ISteamApps_BIsVACBanned(nint instancePtr) { }

	public static int ISteamApps_GetAppBuildId(nint instancePtr) { }

	public static uint ISteamApps_GetAppInstallDir(nint instancePtr, AppId_t appID, nint pchFolder, uint cchFolderBufferSize) { }

	public static ulong ISteamApps_GetAppOwner(nint instancePtr) { }

	public static nint ISteamApps_GetAvailableGameLanguages(nint instancePtr) { }

	public static bool ISteamApps_GetCurrentBetaName(nint instancePtr, nint pchName, int cchNameBufferSize) { }

	public static nint ISteamApps_GetCurrentGameLanguage(nint instancePtr) { }

	public static int ISteamApps_GetDLCCount(nint instancePtr) { }

	public static bool ISteamApps_GetDlcDownloadProgress(nint instancePtr, AppId_t nAppID, out ulong punBytesDownloaded, out ulong punBytesTotal) { }

	public static uint ISteamApps_GetEarliestPurchaseUnixTime(nint instancePtr, AppId_t nAppID) { }

	public static ulong ISteamApps_GetFileDetails(nint instancePtr, UTF8StringHandle pszFileName) { }

	public static uint ISteamApps_GetInstalledDepots(nint instancePtr, AppId_t appID, out DepotId_t[] pvecDepots, uint cMaxDepots) { }

	public static int ISteamApps_GetLaunchCommandLine(nint instancePtr, nint pszCommandLine, int cubCommandLine) { }

	public static nint ISteamApps_GetLaunchQueryParam(nint instancePtr, UTF8StringHandle pchKey) { }

	public static void ISteamApps_InstallDLC(nint instancePtr, AppId_t nAppID) { }

	public static bool ISteamApps_MarkContentCorrupt(nint instancePtr, bool bMissingFilesOnly) { }

	public static void ISteamApps_RequestAllProofOfPurchaseKeys(nint instancePtr) { }

	public static void ISteamApps_RequestAppProofOfPurchaseKey(nint instancePtr, AppId_t nAppID) { }

	public static bool ISteamApps_SetDlcContext(nint instancePtr, AppId_t nAppID) { }

	public static void ISteamApps_UninstallDLC(nint instancePtr, AppId_t nAppID) { }

	public static bool ISteamClient_BReleaseSteamPipe(nint instancePtr, HSteamPipe hSteamPipe) { }

	public static bool ISteamClient_BShutdownIfAllPipesClosed(nint instancePtr) { }

	public static int ISteamClient_ConnectToGlobalUser(nint instancePtr, HSteamPipe hSteamPipe) { }

	public static int ISteamClient_CreateLocalUser(nint instancePtr, out HSteamPipe phSteamPipe, EAccountType eAccountType) { }

	public static int ISteamClient_CreateSteamPipe(nint instancePtr) { }

	public static uint ISteamClient_GetIPCCallCount(nint instancePtr) { }

	public static nint ISteamClient_GetISteamAppList(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamApps(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamController(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamFriends(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamGameSearch(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamGameServer(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamGameServerStats(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamGenericInterface(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamHTMLSurface(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamHTTP(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamInput(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamInventory(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamMatchmaking(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamMatchmakingServers(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamMusic(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamMusicRemote(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamNetworking(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamParentalSettings(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamParties(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamRemotePlay(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamRemoteStorage(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamScreenshots(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamUGC(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamUser(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamUserStats(nint instancePtr, HSteamUser hSteamUser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamUtils(nint instancePtr, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static nint ISteamClient_GetISteamVideo(nint instancePtr, HSteamUser hSteamuser, HSteamPipe hSteamPipe, UTF8StringHandle pchVersion) { }

	public static void ISteamClient_ReleaseUser(nint instancePtr, HSteamPipe hSteamPipe, HSteamUser hUser) { }

	public static void ISteamClient_SetLocalIPBinding(nint instancePtr, ref SteamIPAddress_t unIP, ushort usPort) { }

	public static void ISteamClient_SetWarningMessageHook(nint instancePtr, SteamAPIWarningMessageHook_t pFunction) { }

	public static void ISteamFriends_ActivateGameOverlay(nint instancePtr, UTF8StringHandle pchDialog) { }

	public static void ISteamFriends_ActivateGameOverlayInviteDialog(nint instancePtr, CSteamID steamIDLobby) { }

	public static void ISteamFriends_ActivateGameOverlayInviteDialogConnectString(nint instancePtr, UTF8StringHandle pchConnectString) { }

	public static void ISteamFriends_ActivateGameOverlayRemotePlayTogetherInviteDialog(nint instancePtr, CSteamID steamIDLobby) { }

	public static void ISteamFriends_ActivateGameOverlayToStore(nint instancePtr, AppId_t nAppID, EOverlayToStoreFlag eFlag) { }

	public static void ISteamFriends_ActivateGameOverlayToUser(nint instancePtr, UTF8StringHandle pchDialog, CSteamID steamID) { }

	public static void ISteamFriends_ActivateGameOverlayToWebPage(nint instancePtr, UTF8StringHandle pchURL, EActivateGameOverlayToWebPageMode eMode) { }

	public static bool ISteamFriends_BHasEquippedProfileItem(nint instancePtr, CSteamID steamID, ECommunityProfileItemType itemType) { }

	public static void ISteamFriends_ClearRichPresence(nint instancePtr) { }

	public static bool ISteamFriends_CloseClanChatWindowInSteam(nint instancePtr, CSteamID steamIDClanChat) { }

	public static ulong ISteamFriends_DownloadClanActivityCounts(nint instancePtr, out CSteamID[] psteamIDClans, int cClansToRequest) { }

	public static ulong ISteamFriends_EnumerateFollowingList(nint instancePtr, uint unStartIndex) { }

	public static ulong ISteamFriends_GetChatMemberByIndex(nint instancePtr, CSteamID steamIDClan, int iUser) { }

	public static bool ISteamFriends_GetClanActivityCounts(nint instancePtr, CSteamID steamIDClan, out int pnOnline, out int pnInGame, out int pnChatting) { }

	public static ulong ISteamFriends_GetClanByIndex(nint instancePtr, int iClan) { }

	public static int ISteamFriends_GetClanChatMemberCount(nint instancePtr, CSteamID steamIDClan) { }

	public static int ISteamFriends_GetClanChatMessage(nint instancePtr, CSteamID steamIDClanChat, int iMessage, nint prgchText, int cchTextMax, out EChatEntryType peChatEntryType, out CSteamID psteamidChatter) { }

	public static int ISteamFriends_GetClanCount(nint instancePtr) { }

	public static nint ISteamFriends_GetClanName(nint instancePtr, CSteamID steamIDClan) { }

	public static ulong ISteamFriends_GetClanOfficerByIndex(nint instancePtr, CSteamID steamIDClan, int iOfficer) { }

	public static int ISteamFriends_GetClanOfficerCount(nint instancePtr, CSteamID steamIDClan) { }

	public static ulong ISteamFriends_GetClanOwner(nint instancePtr, CSteamID steamIDClan) { }

	public static nint ISteamFriends_GetClanTag(nint instancePtr, CSteamID steamIDClan) { }

	public static ulong ISteamFriends_GetCoplayFriend(nint instancePtr, int iCoplayFriend) { }

	public static int ISteamFriends_GetCoplayFriendCount(nint instancePtr) { }

	public static ulong ISteamFriends_GetFollowerCount(nint instancePtr, CSteamID steamID) { }

	public static ulong ISteamFriends_GetFriendByIndex(nint instancePtr, int iFriend, EFriendFlags iFriendFlags) { }

	public static uint ISteamFriends_GetFriendCoplayGame(nint instancePtr, CSteamID steamIDFriend) { }

	public static int ISteamFriends_GetFriendCoplayTime(nint instancePtr, CSteamID steamIDFriend) { }

	public static int ISteamFriends_GetFriendCount(nint instancePtr, EFriendFlags iFriendFlags) { }

	public static int ISteamFriends_GetFriendCountFromSource(nint instancePtr, CSteamID steamIDSource) { }

	public static ulong ISteamFriends_GetFriendFromSourceByIndex(nint instancePtr, CSteamID steamIDSource, int iFriend) { }

	public static bool ISteamFriends_GetFriendGamePlayed(nint instancePtr, CSteamID steamIDFriend, out FriendGameInfo_t pFriendGameInfo) { }

	public static int ISteamFriends_GetFriendMessage(nint instancePtr, CSteamID steamIDFriend, int iMessageID, nint pvData, int cubData, out EChatEntryType peChatEntryType) { }

	public static nint ISteamFriends_GetFriendPersonaName(nint instancePtr, CSteamID steamIDFriend) { }

	public static nint ISteamFriends_GetFriendPersonaNameHistory(nint instancePtr, CSteamID steamIDFriend, int iPersonaName) { }

	public static EPersonaState ISteamFriends_GetFriendPersonaState(nint instancePtr, CSteamID steamIDFriend) { }

	public static EFriendRelationship ISteamFriends_GetFriendRelationship(nint instancePtr, CSteamID steamIDFriend) { }

	public static nint ISteamFriends_GetFriendRichPresence(nint instancePtr, CSteamID steamIDFriend, UTF8StringHandle pchKey) { }

	public static nint ISteamFriends_GetFriendRichPresenceKeyByIndex(nint instancePtr, CSteamID steamIDFriend, int iKey) { }

	public static int ISteamFriends_GetFriendRichPresenceKeyCount(nint instancePtr, CSteamID steamIDFriend) { }

	public static int ISteamFriends_GetFriendsGroupCount(nint instancePtr) { }

	public static short ISteamFriends_GetFriendsGroupIDByIndex(nint instancePtr, int iFG) { }

	public static int ISteamFriends_GetFriendsGroupMembersCount(nint instancePtr, FriendsGroupID_t friendsGroupID) { }

	public static void ISteamFriends_GetFriendsGroupMembersList(nint instancePtr, FriendsGroupID_t friendsGroupID, out CSteamID[] pOutSteamIDMembers, int nMembersCount) { }

	public static nint ISteamFriends_GetFriendsGroupName(nint instancePtr, FriendsGroupID_t friendsGroupID) { }

	public static int ISteamFriends_GetFriendSteamLevel(nint instancePtr, CSteamID steamIDFriend) { }

	public static int ISteamFriends_GetLargeFriendAvatar(nint instancePtr, CSteamID steamIDFriend) { }

	public static int ISteamFriends_GetMediumFriendAvatar(nint instancePtr, CSteamID steamIDFriend) { }

	public static int ISteamFriends_GetNumChatsWithUnreadPriorityMessages(nint instancePtr) { }

	public static nint ISteamFriends_GetPersonaName(nint instancePtr) { }

	public static EPersonaState ISteamFriends_GetPersonaState(nint instancePtr) { }

	public static nint ISteamFriends_GetPlayerNickname(nint instancePtr, CSteamID steamIDPlayer) { }

	public static nint ISteamFriends_GetProfileItemPropertyString(nint instancePtr, CSteamID steamID, ECommunityProfileItemType itemType, ECommunityProfileItemProperty prop) { }

	public static uint ISteamFriends_GetProfileItemPropertyUint(nint instancePtr, CSteamID steamID, ECommunityProfileItemType itemType, ECommunityProfileItemProperty prop) { }

	public static int ISteamFriends_GetSmallFriendAvatar(nint instancePtr, CSteamID steamIDFriend) { }

	public static uint ISteamFriends_GetUserRestrictions(nint instancePtr) { }

	public static bool ISteamFriends_HasFriend(nint instancePtr, CSteamID steamIDFriend, EFriendFlags iFriendFlags) { }

	public static bool ISteamFriends_InviteUserToGame(nint instancePtr, CSteamID steamIDFriend, UTF8StringHandle pchConnectString) { }

	public static bool ISteamFriends_IsClanChatAdmin(nint instancePtr, CSteamID steamIDClanChat, CSteamID steamIDUser) { }

	public static bool ISteamFriends_IsClanChatWindowOpenInSteam(nint instancePtr, CSteamID steamIDClanChat) { }

	public static bool ISteamFriends_IsClanOfficialGameGroup(nint instancePtr, CSteamID steamIDClan) { }

	public static bool ISteamFriends_IsClanPublic(nint instancePtr, CSteamID steamIDClan) { }

	public static ulong ISteamFriends_IsFollowing(nint instancePtr, CSteamID steamID) { }

	public static bool ISteamFriends_IsUserInSource(nint instancePtr, CSteamID steamIDUser, CSteamID steamIDSource) { }

	public static ulong ISteamFriends_JoinClanChatRoom(nint instancePtr, CSteamID steamIDClan) { }

	public static bool ISteamFriends_LeaveClanChatRoom(nint instancePtr, CSteamID steamIDClan) { }

	public static bool ISteamFriends_OpenClanChatWindowInSteam(nint instancePtr, CSteamID steamIDClanChat) { }

	public static bool ISteamFriends_RegisterProtocolInOverlayBrowser(nint instancePtr, UTF8StringHandle pchProtocol) { }

	public static bool ISteamFriends_ReplyToFriendMessage(nint instancePtr, CSteamID steamIDFriend, UTF8StringHandle pchMsgToSend) { }

	public static ulong ISteamFriends_RequestClanOfficerList(nint instancePtr, CSteamID steamIDClan) { }

	public static ulong ISteamFriends_RequestEquippedProfileItems(nint instancePtr, CSteamID steamID) { }

	public static void ISteamFriends_RequestFriendRichPresence(nint instancePtr, CSteamID steamIDFriend) { }

	public static bool ISteamFriends_RequestUserInformation(nint instancePtr, CSteamID steamIDUser, bool bRequireNameOnly) { }

	public static bool ISteamFriends_SendClanChatMessage(nint instancePtr, CSteamID steamIDClanChat, UTF8StringHandle pchText) { }

	public static void ISteamFriends_SetInGameVoiceSpeaking(nint instancePtr, CSteamID steamIDUser, bool bSpeaking) { }

	public static bool ISteamFriends_SetListenForFriendsMessages(nint instancePtr, bool bInterceptEnabled) { }

	public static ulong ISteamFriends_SetPersonaName(nint instancePtr, UTF8StringHandle pchPersonaName) { }

	public static void ISteamFriends_SetPlayedWith(nint instancePtr, CSteamID steamIDUserPlayedWith) { }

	public static bool ISteamFriends_SetRichPresence(nint instancePtr, UTF8StringHandle pchKey, UTF8StringHandle pchValue) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_AcceptGame(nint instancePtr) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_AddGameSearchParams(nint instancePtr, UTF8StringHandle pchKeyToFind, UTF8StringHandle pchValuesToFind) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_CancelRequestPlayersForGame(nint instancePtr) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_DeclineGame(nint instancePtr) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_EndGame(nint instancePtr, ulong ullUniqueGameID) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_EndGameSearch(nint instancePtr) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_HostConfirmGameStart(nint instancePtr, ulong ullUniqueGameID) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_RequestPlayersForGame(nint instancePtr, int nPlayerMin, int nPlayerMax, int nMaxTeamSize) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_RetrieveConnectionDetails(nint instancePtr, CSteamID steamIDHost, nint pchConnectionDetails, int cubConnectionDetails) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_SearchForGameSolo(nint instancePtr, int nPlayerMin, int nPlayerMax) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_SearchForGameWithLobby(nint instancePtr, CSteamID steamIDLobby, int nPlayerMin, int nPlayerMax) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_SetConnectionDetails(nint instancePtr, UTF8StringHandle pchConnectionDetails, int cubConnectionDetails) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_SetGameHostParams(nint instancePtr, UTF8StringHandle pchKey, UTF8StringHandle pchValue) { }

	public static EGameSearchErrorCode_t ISteamGameSearch_SubmitPlayerResult(nint instancePtr, ulong ullUniqueGameID, CSteamID steamIDPlayer, EPlayerResult_t EPlayerResult) { }

	public static ulong ISteamGameServer_AssociateWithClan(nint instancePtr, CSteamID steamIDClan) { }

	public static EBeginAuthSessionResult ISteamGameServer_BeginAuthSession(nint instancePtr, byte[] pAuthTicket, int cbAuthTicket, CSteamID steamID) { }

	public static bool ISteamGameServer_BLoggedOn(nint instancePtr) { }

	public static bool ISteamGameServer_BSecure(nint instancePtr) { }

	public static bool ISteamGameServer_BUpdateUserData(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchPlayerName, uint uScore) { }

	public static void ISteamGameServer_CancelAuthTicket(nint instancePtr, HAuthTicket hAuthTicket) { }

	public static void ISteamGameServer_ClearAllKeyValues(nint instancePtr) { }

	public static ulong ISteamGameServer_ComputeNewPlayerCompatibility(nint instancePtr, CSteamID steamIDNewPlayer) { }

	public static ulong ISteamGameServer_CreateUnauthenticatedUserConnection(nint instancePtr) { }

	public static void ISteamGameServer_EndAuthSession(nint instancePtr, CSteamID steamID) { }

	public static uint ISteamGameServer_GetAuthSessionTicket(nint instancePtr, byte[] pTicket, int cbMaxTicket, out uint pcbTicket, ref SteamNetworkingIdentity pSnid) { }

	public static void ISteamGameServer_GetGameplayStats(nint instancePtr) { }

	public static int ISteamGameServer_GetNextOutgoingPacket(nint instancePtr, byte[] pOut, int cbMaxOut, out uint pNetAdr, out ushort pPort) { }

	public static SteamIPAddress_t ISteamGameServer_GetPublicIP(nint instancePtr) { }

	public static ulong ISteamGameServer_GetServerReputation(nint instancePtr) { }

	public static ulong ISteamGameServer_GetSteamID(nint instancePtr) { }

	public static bool ISteamGameServer_HandleIncomingPacket(nint instancePtr, byte[] pData, int cbData, uint srcIP, ushort srcPort) { }

	public static void ISteamGameServer_LogOff(nint instancePtr) { }

	public static void ISteamGameServer_LogOn(nint instancePtr, UTF8StringHandle pszToken) { }

	public static void ISteamGameServer_LogOnAnonymous(nint instancePtr) { }

	public static bool ISteamGameServer_RequestUserGroupStatus(nint instancePtr, CSteamID steamIDUser, CSteamID steamIDGroup) { }

	public static bool ISteamGameServer_SendUserConnectAndAuthenticate_DEPRECATED(nint instancePtr, uint unIPClient, byte[] pvAuthBlob, uint cubAuthBlobSize, out CSteamID pSteamIDUser) { }

	public static void ISteamGameServer_SendUserDisconnect_DEPRECATED(nint instancePtr, CSteamID steamIDUser) { }

	public static void ISteamGameServer_SetAdvertiseServerActive(nint instancePtr, bool bActive) { }

	public static void ISteamGameServer_SetBotPlayerCount(nint instancePtr, int cBotplayers) { }

	public static void ISteamGameServer_SetDedicatedServer(nint instancePtr, bool bDedicated) { }

	public static void ISteamGameServer_SetGameData(nint instancePtr, UTF8StringHandle pchGameData) { }

	public static void ISteamGameServer_SetGameDescription(nint instancePtr, UTF8StringHandle pszGameDescription) { }

	public static void ISteamGameServer_SetGameTags(nint instancePtr, UTF8StringHandle pchGameTags) { }

	public static void ISteamGameServer_SetKeyValue(nint instancePtr, UTF8StringHandle pKey, UTF8StringHandle pValue) { }

	public static void ISteamGameServer_SetMapName(nint instancePtr, UTF8StringHandle pszMapName) { }

	public static void ISteamGameServer_SetMaxPlayerCount(nint instancePtr, int cPlayersMax) { }

	public static void ISteamGameServer_SetModDir(nint instancePtr, UTF8StringHandle pszModDir) { }

	public static void ISteamGameServer_SetPasswordProtected(nint instancePtr, bool bPasswordProtected) { }

	public static void ISteamGameServer_SetProduct(nint instancePtr, UTF8StringHandle pszProduct) { }

	public static void ISteamGameServer_SetRegion(nint instancePtr, UTF8StringHandle pszRegion) { }

	public static void ISteamGameServer_SetServerName(nint instancePtr, UTF8StringHandle pszServerName) { }

	public static void ISteamGameServer_SetSpectatorPort(nint instancePtr, ushort unSpectatorPort) { }

	public static void ISteamGameServer_SetSpectatorServerName(nint instancePtr, UTF8StringHandle pszSpectatorServerName) { }

	public static EUserHasLicenseForAppResult ISteamGameServer_UserHasLicenseForApp(nint instancePtr, CSteamID steamID, AppId_t appID) { }

	public static bool ISteamGameServer_WasRestartRequested(nint instancePtr) { }

	public static bool ISteamGameServerStats_ClearUserAchievement(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName) { }

	public static bool ISteamGameServerStats_GetUserAchievement(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName, out bool pbAchieved) { }

	public static bool ISteamGameServerStats_GetUserStatFloat(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName, out float pData) { }

	public static bool ISteamGameServerStats_GetUserStatInt32(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName, out int pData) { }

	public static ulong ISteamGameServerStats_RequestUserStats(nint instancePtr, CSteamID steamIDUser) { }

	public static bool ISteamGameServerStats_SetUserAchievement(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName) { }

	public static bool ISteamGameServerStats_SetUserStatFloat(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName, float fData) { }

	public static bool ISteamGameServerStats_SetUserStatInt32(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName, int nData) { }

	public static ulong ISteamGameServerStats_StoreUserStats(nint instancePtr, CSteamID steamIDUser) { }

	public static bool ISteamGameServerStats_UpdateUserAvgRateStat(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName, float flCountThisSession, double dSessionLength) { }

	public static void ISteamHTMLSurface_AddHeader(nint instancePtr, HHTMLBrowser unBrowserHandle, UTF8StringHandle pchKey, UTF8StringHandle pchValue) { }

	public static void ISteamHTMLSurface_AllowStartRequest(nint instancePtr, HHTMLBrowser unBrowserHandle, bool bAllowed) { }

	public static void ISteamHTMLSurface_CopyToClipboard(nint instancePtr, HHTMLBrowser unBrowserHandle) { }

	public static ulong ISteamHTMLSurface_CreateBrowser(nint instancePtr, UTF8StringHandle pchUserAgent, UTF8StringHandle pchUserCSS) { }

	public static void ISteamHTMLSurface_ExecuteJavascript(nint instancePtr, HHTMLBrowser unBrowserHandle, UTF8StringHandle pchScript) { }

	public static void ISteamHTMLSurface_FileLoadDialogResponse(nint instancePtr, HHTMLBrowser unBrowserHandle, nint pchSelectedFiles) { }

	public static void ISteamHTMLSurface_Find(nint instancePtr, HHTMLBrowser unBrowserHandle, UTF8StringHandle pchSearchStr, bool bCurrentlyInFind, bool bReverse) { }

	public static void ISteamHTMLSurface_GetLinkAtPosition(nint instancePtr, HHTMLBrowser unBrowserHandle, int x, int y) { }

	public static void ISteamHTMLSurface_GoBack(nint instancePtr, HHTMLBrowser unBrowserHandle) { }

	public static void ISteamHTMLSurface_GoForward(nint instancePtr, HHTMLBrowser unBrowserHandle) { }

	public static bool ISteamHTMLSurface_Init(nint instancePtr) { }

	public static void ISteamHTMLSurface_JSDialogResponse(nint instancePtr, HHTMLBrowser unBrowserHandle, bool bResult) { }

	public static void ISteamHTMLSurface_KeyChar(nint instancePtr, HHTMLBrowser unBrowserHandle, uint cUnicodeChar, EHTMLKeyModifiers eHTMLKeyModifiers) { }

	public static void ISteamHTMLSurface_KeyDown(nint instancePtr, HHTMLBrowser unBrowserHandle, uint nNativeKeyCode, EHTMLKeyModifiers eHTMLKeyModifiers, bool bIsSystemKey) { }

	public static void ISteamHTMLSurface_KeyUp(nint instancePtr, HHTMLBrowser unBrowserHandle, uint nNativeKeyCode, EHTMLKeyModifiers eHTMLKeyModifiers) { }

	public static void ISteamHTMLSurface_LoadURL(nint instancePtr, HHTMLBrowser unBrowserHandle, UTF8StringHandle pchURL, UTF8StringHandle pchPostData) { }

	public static void ISteamHTMLSurface_MouseDoubleClick(nint instancePtr, HHTMLBrowser unBrowserHandle, EHTMLMouseButton eMouseButton) { }

	public static void ISteamHTMLSurface_MouseDown(nint instancePtr, HHTMLBrowser unBrowserHandle, EHTMLMouseButton eMouseButton) { }

	public static void ISteamHTMLSurface_MouseMove(nint instancePtr, HHTMLBrowser unBrowserHandle, int x, int y) { }

	public static void ISteamHTMLSurface_MouseUp(nint instancePtr, HHTMLBrowser unBrowserHandle, EHTMLMouseButton eMouseButton) { }

	public static void ISteamHTMLSurface_MouseWheel(nint instancePtr, HHTMLBrowser unBrowserHandle, int nDelta) { }

	public static void ISteamHTMLSurface_OpenDeveloperTools(nint instancePtr, HHTMLBrowser unBrowserHandle) { }

	public static void ISteamHTMLSurface_PasteFromClipboard(nint instancePtr, HHTMLBrowser unBrowserHandle) { }

	public static void ISteamHTMLSurface_Reload(nint instancePtr, HHTMLBrowser unBrowserHandle) { }

	public static void ISteamHTMLSurface_RemoveBrowser(nint instancePtr, HHTMLBrowser unBrowserHandle) { }

	public static void ISteamHTMLSurface_SetBackgroundMode(nint instancePtr, HHTMLBrowser unBrowserHandle, bool bBackgroundMode) { }

	public static void ISteamHTMLSurface_SetCookie(nint instancePtr, UTF8StringHandle pchHostname, UTF8StringHandle pchKey, UTF8StringHandle pchValue, UTF8StringHandle pchPath, uint nExpires, bool bSecure, bool bHTTPOnly) { }

	public static void ISteamHTMLSurface_SetDPIScalingFactor(nint instancePtr, HHTMLBrowser unBrowserHandle, float flDPIScaling) { }

	public static void ISteamHTMLSurface_SetHorizontalScroll(nint instancePtr, HHTMLBrowser unBrowserHandle, uint nAbsolutePixelScroll) { }

	public static void ISteamHTMLSurface_SetKeyFocus(nint instancePtr, HHTMLBrowser unBrowserHandle, bool bHasKeyFocus) { }

	public static void ISteamHTMLSurface_SetPageScaleFactor(nint instancePtr, HHTMLBrowser unBrowserHandle, float flZoom, int nPointX, int nPointY) { }

	public static void ISteamHTMLSurface_SetSize(nint instancePtr, HHTMLBrowser unBrowserHandle, uint unWidth, uint unHeight) { }

	public static void ISteamHTMLSurface_SetVerticalScroll(nint instancePtr, HHTMLBrowser unBrowserHandle, uint nAbsolutePixelScroll) { }

	public static bool ISteamHTMLSurface_Shutdown(nint instancePtr) { }

	public static void ISteamHTMLSurface_StopFind(nint instancePtr, HHTMLBrowser unBrowserHandle) { }

	public static void ISteamHTMLSurface_StopLoad(nint instancePtr, HHTMLBrowser unBrowserHandle) { }

	public static void ISteamHTMLSurface_ViewSource(nint instancePtr, HHTMLBrowser unBrowserHandle) { }

	public static uint ISteamHTTP_CreateCookieContainer(nint instancePtr, bool bAllowResponsesToModify) { }

	public static uint ISteamHTTP_CreateHTTPRequest(nint instancePtr, EHTTPMethod eHTTPRequestMethod, UTF8StringHandle pchAbsoluteURL) { }

	public static bool ISteamHTTP_DeferHTTPRequest(nint instancePtr, HTTPRequestHandle hRequest) { }

	public static bool ISteamHTTP_GetHTTPDownloadProgressPct(nint instancePtr, HTTPRequestHandle hRequest, out float pflPercentOut) { }

	public static bool ISteamHTTP_GetHTTPRequestWasTimedOut(nint instancePtr, HTTPRequestHandle hRequest, out bool pbWasTimedOut) { }

	public static bool ISteamHTTP_GetHTTPResponseBodyData(nint instancePtr, HTTPRequestHandle hRequest, byte[] pBodyDataBuffer, uint unBufferSize) { }

	public static bool ISteamHTTP_GetHTTPResponseBodySize(nint instancePtr, HTTPRequestHandle hRequest, out uint unBodySize) { }

	public static bool ISteamHTTP_GetHTTPResponseHeaderSize(nint instancePtr, HTTPRequestHandle hRequest, UTF8StringHandle pchHeaderName, out uint unResponseHeaderSize) { }

	public static bool ISteamHTTP_GetHTTPResponseHeaderValue(nint instancePtr, HTTPRequestHandle hRequest, UTF8StringHandle pchHeaderName, byte[] pHeaderValueBuffer, uint unBufferSize) { }

	public static bool ISteamHTTP_GetHTTPStreamingResponseBodyData(nint instancePtr, HTTPRequestHandle hRequest, uint cOffset, byte[] pBodyDataBuffer, uint unBufferSize) { }

	public static bool ISteamHTTP_PrioritizeHTTPRequest(nint instancePtr, HTTPRequestHandle hRequest) { }

	public static bool ISteamHTTP_ReleaseCookieContainer(nint instancePtr, HTTPCookieContainerHandle hCookieContainer) { }

	public static bool ISteamHTTP_ReleaseHTTPRequest(nint instancePtr, HTTPRequestHandle hRequest) { }

	public static bool ISteamHTTP_SendHTTPRequest(nint instancePtr, HTTPRequestHandle hRequest, out SteamAPICall_t pCallHandle) { }

	public static bool ISteamHTTP_SendHTTPRequestAndStreamResponse(nint instancePtr, HTTPRequestHandle hRequest, out SteamAPICall_t pCallHandle) { }

	public static bool ISteamHTTP_SetCookie(nint instancePtr, HTTPCookieContainerHandle hCookieContainer, UTF8StringHandle pchHost, UTF8StringHandle pchUrl, UTF8StringHandle pchCookie) { }

	public static bool ISteamHTTP_SetHTTPRequestAbsoluteTimeoutMS(nint instancePtr, HTTPRequestHandle hRequest, uint unMilliseconds) { }

	public static bool ISteamHTTP_SetHTTPRequestContextValue(nint instancePtr, HTTPRequestHandle hRequest, ulong ulContextValue) { }

	public static bool ISteamHTTP_SetHTTPRequestCookieContainer(nint instancePtr, HTTPRequestHandle hRequest, HTTPCookieContainerHandle hCookieContainer) { }

	public static bool ISteamHTTP_SetHTTPRequestGetOrPostParameter(nint instancePtr, HTTPRequestHandle hRequest, UTF8StringHandle pchParamName, UTF8StringHandle pchParamValue) { }

	public static bool ISteamHTTP_SetHTTPRequestHeaderValue(nint instancePtr, HTTPRequestHandle hRequest, UTF8StringHandle pchHeaderName, UTF8StringHandle pchHeaderValue) { }

	public static bool ISteamHTTP_SetHTTPRequestNetworkActivityTimeout(nint instancePtr, HTTPRequestHandle hRequest, uint unTimeoutSeconds) { }

	public static bool ISteamHTTP_SetHTTPRequestRawPostBody(nint instancePtr, HTTPRequestHandle hRequest, UTF8StringHandle pchContentType, byte[] pubBody, uint unBodyLen) { }

	public static bool ISteamHTTP_SetHTTPRequestRequiresVerifiedCertificate(nint instancePtr, HTTPRequestHandle hRequest, bool bRequireVerifiedCertificate) { }

	public static bool ISteamHTTP_SetHTTPRequestUserAgentInfo(nint instancePtr, HTTPRequestHandle hRequest, UTF8StringHandle pchUserAgentInfo) { }

	public static void ISteamInput_ActivateActionSet(nint instancePtr, InputHandle_t inputHandle, InputActionSetHandle_t actionSetHandle) { }

	public static void ISteamInput_ActivateActionSetLayer(nint instancePtr, InputHandle_t inputHandle, InputActionSetHandle_t actionSetLayerHandle) { }

	public static bool ISteamInput_BNewDataAvailable(nint instancePtr) { }

	public static bool ISteamInput_BWaitForData(nint instancePtr, bool bWaitForever, uint unTimeout) { }

	public static void ISteamInput_DeactivateActionSetLayer(nint instancePtr, InputHandle_t inputHandle, InputActionSetHandle_t actionSetLayerHandle) { }

	public static void ISteamInput_DeactivateAllActionSetLayers(nint instancePtr, InputHandle_t inputHandle) { }

	public static void ISteamInput_EnableActionEventCallbacks(nint instancePtr, SteamInputActionEventCallbackPointer pCallback) { }

	public static void ISteamInput_EnableDeviceCallbacks(nint instancePtr) { }

	public static EInputActionOrigin ISteamInput_GetActionOriginFromXboxOrigin(nint instancePtr, InputHandle_t inputHandle, EXboxOrigin eOrigin) { }

	public static ulong ISteamInput_GetActionSetHandle(nint instancePtr, UTF8StringHandle pszActionSetName) { }

	public static int ISteamInput_GetActiveActionSetLayers(nint instancePtr, InputHandle_t inputHandle, out InputActionSetHandle_t[] handlesOut) { }

	public static InputAnalogActionData_t ISteamInput_GetAnalogActionData(nint instancePtr, InputHandle_t inputHandle, InputAnalogActionHandle_t analogActionHandle) { }

	public static ulong ISteamInput_GetAnalogActionHandle(nint instancePtr, UTF8StringHandle pszActionName) { }

	public static int ISteamInput_GetAnalogActionOrigins(nint instancePtr, InputHandle_t inputHandle, InputActionSetHandle_t actionSetHandle, InputAnalogActionHandle_t analogActionHandle, out EInputActionOrigin[] originsOut) { }

	public static int ISteamInput_GetConnectedControllers(nint instancePtr, out InputHandle_t[] handlesOut) { }

	public static ulong ISteamInput_GetControllerForGamepadIndex(nint instancePtr, int nIndex) { }

	public static ulong ISteamInput_GetCurrentActionSet(nint instancePtr, InputHandle_t inputHandle) { }

	public static bool ISteamInput_GetDeviceBindingRevision(nint instancePtr, InputHandle_t inputHandle, out int pMajor, out int pMinor) { }

	public static InputDigitalActionData_t ISteamInput_GetDigitalActionData(nint instancePtr, InputHandle_t inputHandle, InputDigitalActionHandle_t digitalActionHandle) { }

	public static ulong ISteamInput_GetDigitalActionHandle(nint instancePtr, UTF8StringHandle pszActionName) { }

	public static int ISteamInput_GetDigitalActionOrigins(nint instancePtr, InputHandle_t inputHandle, InputActionSetHandle_t actionSetHandle, InputDigitalActionHandle_t digitalActionHandle, out EInputActionOrigin[] originsOut) { }

	public static int ISteamInput_GetGamepadIndexForController(nint instancePtr, InputHandle_t ulinputHandle) { }

	public static nint ISteamInput_GetGlyphForActionOrigin_Legacy(nint instancePtr, EInputActionOrigin eOrigin) { }

	public static nint ISteamInput_GetGlyphForXboxOrigin(nint instancePtr, EXboxOrigin eOrigin) { }

	public static nint ISteamInput_GetGlyphPNGForActionOrigin(nint instancePtr, EInputActionOrigin eOrigin, ESteamInputGlyphSize eSize, uint unFlags) { }

	public static nint ISteamInput_GetGlyphSVGForActionOrigin(nint instancePtr, EInputActionOrigin eOrigin, uint unFlags) { }

	public static ESteamInputType ISteamInput_GetInputTypeForHandle(nint instancePtr, InputHandle_t inputHandle) { }

	public static InputMotionData_t ISteamInput_GetMotionData(nint instancePtr, InputHandle_t inputHandle) { }

	public static uint ISteamInput_GetRemotePlaySessionID(nint instancePtr, InputHandle_t inputHandle) { }

	public static ushort ISteamInput_GetSessionInputConfigurationSettings(nint instancePtr) { }

	public static nint ISteamInput_GetStringForActionOrigin(nint instancePtr, EInputActionOrigin eOrigin) { }

	public static nint ISteamInput_GetStringForAnalogActionName(nint instancePtr, InputAnalogActionHandle_t eActionHandle) { }

	public static nint ISteamInput_GetStringForDigitalActionName(nint instancePtr, InputDigitalActionHandle_t eActionHandle) { }

	public static nint ISteamInput_GetStringForXboxOrigin(nint instancePtr, EXboxOrigin eOrigin) { }

	public static bool ISteamInput_Init(nint instancePtr, bool bExplicitlyCallRunFrame) { }

	public static void ISteamInput_Legacy_TriggerHapticPulse(nint instancePtr, InputHandle_t inputHandle, ESteamControllerPad eTargetPad, ushort usDurationMicroSec) { }

	public static void ISteamInput_Legacy_TriggerRepeatedHapticPulse(nint instancePtr, InputHandle_t inputHandle, ESteamControllerPad eTargetPad, ushort usDurationMicroSec, ushort usOffMicroSec, ushort unRepeat, uint nFlags) { }

	public static void ISteamInput_RunFrame(nint instancePtr, bool bReservedValue) { }

	public static void ISteamInput_SetDualSenseTriggerEffect(nint instancePtr, InputHandle_t inputHandle, nint pParam) { }

	public static bool ISteamInput_SetInputActionManifestFilePath(nint instancePtr, UTF8StringHandle pchInputActionManifestAbsolutePath) { }

	public static void ISteamInput_SetLEDColor(nint instancePtr, InputHandle_t inputHandle, byte nColorR, byte nColorG, byte nColorB, uint nFlags) { }

	public static bool ISteamInput_ShowBindingPanel(nint instancePtr, InputHandle_t inputHandle) { }

	public static bool ISteamInput_Shutdown(nint instancePtr) { }

	public static void ISteamInput_StopAnalogActionMomentum(nint instancePtr, InputHandle_t inputHandle, InputAnalogActionHandle_t eAction) { }

	public static EInputActionOrigin ISteamInput_TranslateActionOrigin(nint instancePtr, ESteamInputType eDestinationInputType, EInputActionOrigin eSourceOrigin) { }

	public static void ISteamInput_TriggerSimpleHapticEvent(nint instancePtr, InputHandle_t inputHandle, EControllerHapticLocation eHapticLocation, byte nIntensity, char nGainDB, byte nOtherIntensity, char nOtherGainDB) { }

	public static void ISteamInput_TriggerVibration(nint instancePtr, InputHandle_t inputHandle, ushort usLeftSpeed, ushort usRightSpeed) { }

	public static void ISteamInput_TriggerVibrationExtended(nint instancePtr, InputHandle_t inputHandle, ushort usLeftSpeed, ushort usRightSpeed, ushort usLeftTriggerSpeed, ushort usRightTriggerSpeed) { }

	public static bool ISteamInventory_AddPromoItem(nint instancePtr, out SteamInventoryResult_t pResultHandle, SteamItemDef_t itemDef) { }

	public static bool ISteamInventory_AddPromoItems(nint instancePtr, out SteamInventoryResult_t pResultHandle, out SteamItemDef_t[] pArrayItemDefs, uint unArrayLength) { }

	public static bool ISteamInventory_CheckResultSteamID(nint instancePtr, SteamInventoryResult_t resultHandle, CSteamID steamIDExpected) { }

	public static bool ISteamInventory_ConsumeItem(nint instancePtr, out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t itemConsume, uint unQuantity) { }

	public static bool ISteamInventory_DeserializeResult(nint instancePtr, out SteamInventoryResult_t pOutResultHandle, byte[] pBuffer, uint unBufferSize, bool bRESERVED_MUST_BE_FALSE) { }

	public static void ISteamInventory_DestroyResult(nint instancePtr, SteamInventoryResult_t resultHandle) { }

	public static bool ISteamInventory_ExchangeItems(nint instancePtr, out SteamInventoryResult_t pResultHandle, out SteamItemDef_t[] pArrayGenerate, out uint[] punArrayGenerateQuantity, uint unArrayGenerateLength, out SteamItemInstanceID_t[] pArrayDestroy, out uint[] punArrayDestroyQuantity, uint unArrayDestroyLength) { }

	public static bool ISteamInventory_GenerateItems(nint instancePtr, out SteamInventoryResult_t pResultHandle, out SteamItemDef_t[] pArrayItemDefs, out uint[] punArrayQuantity, uint unArrayLength) { }

	public static bool ISteamInventory_GetAllItems(nint instancePtr, out SteamInventoryResult_t pResultHandle) { }

	public static bool ISteamInventory_GetEligiblePromoItemDefinitionIDs(nint instancePtr, CSteamID steamID, out SteamItemDef_t[] pItemDefIDs, ref uint punItemDefIDsArraySize) { }

	public static bool ISteamInventory_GetItemDefinitionIDs(nint instancePtr, out SteamItemDef_t[] pItemDefIDs, ref uint punItemDefIDsArraySize) { }

	public static bool ISteamInventory_GetItemDefinitionProperty(nint instancePtr, SteamItemDef_t iDefinition, UTF8StringHandle pchPropertyName, nint pchValueBuffer, ref uint punValueBufferSizeOut) { }

	public static bool ISteamInventory_GetItemPrice(nint instancePtr, SteamItemDef_t iDefinition, out ulong pCurrentPrice, out ulong pBasePrice) { }

	public static bool ISteamInventory_GetItemsByID(nint instancePtr, out SteamInventoryResult_t pResultHandle, out SteamItemInstanceID_t[] pInstanceIDs, uint unCountInstanceIDs) { }

	public static bool ISteamInventory_GetItemsWithPrices(nint instancePtr, out SteamItemDef_t[] pArrayItemDefs, out ulong[] pCurrentPrices, out ulong[] pBasePrices, uint unArrayLength) { }

	public static uint ISteamInventory_GetNumItemsWithPrices(nint instancePtr) { }

	public static bool ISteamInventory_GetResultItemProperty(nint instancePtr, SteamInventoryResult_t resultHandle, uint unItemIndex, UTF8StringHandle pchPropertyName, nint pchValueBuffer, ref uint punValueBufferSizeOut) { }

	public static bool ISteamInventory_GetResultItems(nint instancePtr, SteamInventoryResult_t resultHandle, out SteamItemDetails_t[] pOutItemsArray, ref uint punOutItemsArraySize) { }

	public static EResult ISteamInventory_GetResultStatus(nint instancePtr, SteamInventoryResult_t resultHandle) { }

	public static uint ISteamInventory_GetResultTimestamp(nint instancePtr, SteamInventoryResult_t resultHandle) { }

	public static bool ISteamInventory_GrantPromoItems(nint instancePtr, out SteamInventoryResult_t pResultHandle) { }

	public static bool ISteamInventory_InspectItem(nint instancePtr, out SteamInventoryResult_t pResultHandle, UTF8StringHandle pchItemToken) { }

	public static bool ISteamInventory_LoadItemDefinitions(nint instancePtr) { }

	public static bool ISteamInventory_RemoveProperty(nint instancePtr, SteamInventoryUpdateHandle_t handle, SteamItemInstanceID_t nItemID, UTF8StringHandle pchPropertyName) { }

	public static ulong ISteamInventory_RequestEligiblePromoItemDefinitionsIDs(nint instancePtr, CSteamID steamID) { }

	public static ulong ISteamInventory_RequestPrices(nint instancePtr) { }

	public static void ISteamInventory_SendItemDropHeartbeat(nint instancePtr) { }

	public static bool ISteamInventory_SerializeResult(nint instancePtr, SteamInventoryResult_t resultHandle, byte[] pOutBuffer, out uint punOutBufferSize) { }

	public static bool ISteamInventory_SetPropertyBool(nint instancePtr, SteamInventoryUpdateHandle_t handle, SteamItemInstanceID_t nItemID, UTF8StringHandle pchPropertyName, bool bValue) { }

	public static bool ISteamInventory_SetPropertyFloat(nint instancePtr, SteamInventoryUpdateHandle_t handle, SteamItemInstanceID_t nItemID, UTF8StringHandle pchPropertyName, float flValue) { }

	public static bool ISteamInventory_SetPropertyInt64(nint instancePtr, SteamInventoryUpdateHandle_t handle, SteamItemInstanceID_t nItemID, UTF8StringHandle pchPropertyName, long nValue) { }

	public static bool ISteamInventory_SetPropertyString(nint instancePtr, SteamInventoryUpdateHandle_t handle, SteamItemInstanceID_t nItemID, UTF8StringHandle pchPropertyName, UTF8StringHandle pchPropertyValue) { }

	public static ulong ISteamInventory_StartPurchase(nint instancePtr, out SteamItemDef_t[] pArrayItemDefs, out uint[] punArrayQuantity, uint unArrayLength) { }

	public static ulong ISteamInventory_StartUpdateProperties(nint instancePtr) { }

	public static bool ISteamInventory_SubmitUpdateProperties(nint instancePtr, SteamInventoryUpdateHandle_t handle, out SteamInventoryResult_t pResultHandle) { }

	public static bool ISteamInventory_TradeItems(nint instancePtr, out SteamInventoryResult_t pResultHandle, CSteamID steamIDTradePartner, out SteamItemInstanceID_t[] pArrayGive, out uint[] pArrayGiveQuantity, uint nArrayGiveLength, out SteamItemInstanceID_t[] pArrayGet, out uint[] pArrayGetQuantity, uint nArrayGetLength) { }

	public static bool ISteamInventory_TransferItemQuantity(nint instancePtr, out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t itemIdSource, uint unQuantity, SteamItemInstanceID_t itemIdDest) { }

	public static bool ISteamInventory_TriggerItemDrop(nint instancePtr, out SteamInventoryResult_t pResultHandle, SteamItemDef_t dropListDefinition) { }

	public static int ISteamMatchmaking_AddFavoriteGame(nint instancePtr, AppId_t nAppID, uint nIP, ushort nConnPort, ushort nQueryPort, uint unFlags, uint rTime32LastPlayedOnServer) { }

	public static void ISteamMatchmaking_AddRequestLobbyListCompatibleMembersFilter(nint instancePtr, CSteamID steamIDLobby) { }

	public static void ISteamMatchmaking_AddRequestLobbyListDistanceFilter(nint instancePtr, ELobbyDistanceFilter eLobbyDistanceFilter) { }

	public static void ISteamMatchmaking_AddRequestLobbyListFilterSlotsAvailable(nint instancePtr, int nSlotsAvailable) { }

	public static void ISteamMatchmaking_AddRequestLobbyListNearValueFilter(nint instancePtr, UTF8StringHandle pchKeyToMatch, int nValueToBeCloseTo) { }

	public static void ISteamMatchmaking_AddRequestLobbyListNumericalFilter(nint instancePtr, UTF8StringHandle pchKeyToMatch, int nValueToMatch, ELobbyComparison eComparisonType) { }

	public static void ISteamMatchmaking_AddRequestLobbyListResultCountFilter(nint instancePtr, int cMaxResults) { }

	public static void ISteamMatchmaking_AddRequestLobbyListStringFilter(nint instancePtr, UTF8StringHandle pchKeyToMatch, UTF8StringHandle pchValueToMatch, ELobbyComparison eComparisonType) { }

	public static ulong ISteamMatchmaking_CreateLobby(nint instancePtr, ELobbyType eLobbyType, int cMaxMembers) { }

	public static bool ISteamMatchmaking_DeleteLobbyData(nint instancePtr, CSteamID steamIDLobby, UTF8StringHandle pchKey) { }

	public static bool ISteamMatchmaking_GetFavoriteGame(nint instancePtr, int iGame, out AppId_t pnAppID, out uint pnIP, out ushort pnConnPort, out ushort pnQueryPort, out uint punFlags, out uint pRTime32LastPlayedOnServer) { }

	public static int ISteamMatchmaking_GetFavoriteGameCount(nint instancePtr) { }

	public static ulong ISteamMatchmaking_GetLobbyByIndex(nint instancePtr, int iLobby) { }

	public static int ISteamMatchmaking_GetLobbyChatEntry(nint instancePtr, CSteamID steamIDLobby, int iChatID, out CSteamID pSteamIDUser, byte[] pvData, int cubData, out EChatEntryType peChatEntryType) { }

	public static nint ISteamMatchmaking_GetLobbyData(nint instancePtr, CSteamID steamIDLobby, UTF8StringHandle pchKey) { }

	public static bool ISteamMatchmaking_GetLobbyDataByIndex(nint instancePtr, CSteamID steamIDLobby, int iLobbyData, nint pchKey, int cchKeyBufferSize, nint pchValue, int cchValueBufferSize) { }

	public static int ISteamMatchmaking_GetLobbyDataCount(nint instancePtr, CSteamID steamIDLobby) { }

	public static bool ISteamMatchmaking_GetLobbyGameServer(nint instancePtr, CSteamID steamIDLobby, out uint punGameServerIP, out ushort punGameServerPort, out CSteamID psteamIDGameServer) { }

	public static ulong ISteamMatchmaking_GetLobbyMemberByIndex(nint instancePtr, CSteamID steamIDLobby, int iMember) { }

	public static nint ISteamMatchmaking_GetLobbyMemberData(nint instancePtr, CSteamID steamIDLobby, CSteamID steamIDUser, UTF8StringHandle pchKey) { }

	public static int ISteamMatchmaking_GetLobbyMemberLimit(nint instancePtr, CSteamID steamIDLobby) { }

	public static ulong ISteamMatchmaking_GetLobbyOwner(nint instancePtr, CSteamID steamIDLobby) { }

	public static int ISteamMatchmaking_GetNumLobbyMembers(nint instancePtr, CSteamID steamIDLobby) { }

	public static bool ISteamMatchmaking_InviteUserToLobby(nint instancePtr, CSteamID steamIDLobby, CSteamID steamIDInvitee) { }

	public static ulong ISteamMatchmaking_JoinLobby(nint instancePtr, CSteamID steamIDLobby) { }

	public static void ISteamMatchmaking_LeaveLobby(nint instancePtr, CSteamID steamIDLobby) { }

	public static bool ISteamMatchmaking_RemoveFavoriteGame(nint instancePtr, AppId_t nAppID, uint nIP, ushort nConnPort, ushort nQueryPort, uint unFlags) { }

	public static bool ISteamMatchmaking_RequestLobbyData(nint instancePtr, CSteamID steamIDLobby) { }

	public static ulong ISteamMatchmaking_RequestLobbyList(nint instancePtr) { }

	public static bool ISteamMatchmaking_SendLobbyChatMsg(nint instancePtr, CSteamID steamIDLobby, byte[] pvMsgBody, int cubMsgBody) { }

	public static bool ISteamMatchmaking_SetLinkedLobby(nint instancePtr, CSteamID steamIDLobby, CSteamID steamIDLobbyDependent) { }

	public static bool ISteamMatchmaking_SetLobbyData(nint instancePtr, CSteamID steamIDLobby, UTF8StringHandle pchKey, UTF8StringHandle pchValue) { }

	public static void ISteamMatchmaking_SetLobbyGameServer(nint instancePtr, CSteamID steamIDLobby, uint unGameServerIP, ushort unGameServerPort, CSteamID steamIDGameServer) { }

	public static bool ISteamMatchmaking_SetLobbyJoinable(nint instancePtr, CSteamID steamIDLobby, bool bLobbyJoinable) { }

	public static void ISteamMatchmaking_SetLobbyMemberData(nint instancePtr, CSteamID steamIDLobby, UTF8StringHandle pchKey, UTF8StringHandle pchValue) { }

	public static bool ISteamMatchmaking_SetLobbyMemberLimit(nint instancePtr, CSteamID steamIDLobby, int cMaxMembers) { }

	public static bool ISteamMatchmaking_SetLobbyOwner(nint instancePtr, CSteamID steamIDLobby, CSteamID steamIDNewOwner) { }

	public static bool ISteamMatchmaking_SetLobbyType(nint instancePtr, CSteamID steamIDLobby, ELobbyType eLobbyType) { }

	public static void ISteamMatchmakingServers_CancelQuery(nint instancePtr, HServerListRequest hRequest) { }

	public static void ISteamMatchmakingServers_CancelServerQuery(nint instancePtr, HServerQuery hServerQuery) { }

	public static int ISteamMatchmakingServers_GetServerCount(nint instancePtr, HServerListRequest hRequest) { }

	public static nint ISteamMatchmakingServers_GetServerDetails(nint instancePtr, HServerListRequest hRequest, int iServer) { }

	public static bool ISteamMatchmakingServers_IsRefreshing(nint instancePtr, HServerListRequest hRequest) { }

	public static int ISteamMatchmakingServers_PingServer(nint instancePtr, uint unIP, ushort usPort, nint pRequestServersResponse) { }

	public static int ISteamMatchmakingServers_PlayerDetails(nint instancePtr, uint unIP, ushort usPort, nint pRequestServersResponse) { }

	public static void ISteamMatchmakingServers_RefreshQuery(nint instancePtr, HServerListRequest hRequest) { }

	public static void ISteamMatchmakingServers_RefreshServer(nint instancePtr, HServerListRequest hRequest, int iServer) { }

	public static void ISteamMatchmakingServers_ReleaseRequest(nint instancePtr, HServerListRequest hServerListRequest) { }

	public static nint ISteamMatchmakingServers_RequestFavoritesServerList(nint instancePtr, AppId_t iApp, nint ppchFilters, uint nFilters, nint pRequestServersResponse) { }

	public static nint ISteamMatchmakingServers_RequestFriendsServerList(nint instancePtr, AppId_t iApp, nint ppchFilters, uint nFilters, nint pRequestServersResponse) { }

	public static nint ISteamMatchmakingServers_RequestHistoryServerList(nint instancePtr, AppId_t iApp, nint ppchFilters, uint nFilters, nint pRequestServersResponse) { }

	public static nint ISteamMatchmakingServers_RequestInternetServerList(nint instancePtr, AppId_t iApp, nint ppchFilters, uint nFilters, nint pRequestServersResponse) { }

	public static nint ISteamMatchmakingServers_RequestLANServerList(nint instancePtr, AppId_t iApp, nint pRequestServersResponse) { }

	public static nint ISteamMatchmakingServers_RequestSpectatorServerList(nint instancePtr, AppId_t iApp, nint ppchFilters, uint nFilters, nint pRequestServersResponse) { }

	public static int ISteamMatchmakingServers_ServerRules(nint instancePtr, uint unIP, ushort usPort, nint pRequestServersResponse) { }

	public static bool ISteamMusic_BIsEnabled(nint instancePtr) { }

	public static bool ISteamMusic_BIsPlaying(nint instancePtr) { }

	public static AudioPlayback_Status ISteamMusic_GetPlaybackStatus(nint instancePtr) { }

	public static float ISteamMusic_GetVolume(nint instancePtr) { }

	public static void ISteamMusic_Pause(nint instancePtr) { }

	public static void ISteamMusic_Play(nint instancePtr) { }

	public static void ISteamMusic_PlayNext(nint instancePtr) { }

	public static void ISteamMusic_PlayPrevious(nint instancePtr) { }

	public static void ISteamMusic_SetVolume(nint instancePtr, float flVolume) { }

	public static bool ISteamMusicRemote_BActivationSuccess(nint instancePtr, bool bValue) { }

	public static bool ISteamMusicRemote_BIsCurrentMusicRemote(nint instancePtr) { }

	public static bool ISteamMusicRemote_CurrentEntryDidChange(nint instancePtr) { }

	public static bool ISteamMusicRemote_CurrentEntryIsAvailable(nint instancePtr, bool bAvailable) { }

	public static bool ISteamMusicRemote_CurrentEntryWillChange(nint instancePtr) { }

	public static bool ISteamMusicRemote_DeregisterSteamMusicRemote(nint instancePtr) { }

	public static bool ISteamMusicRemote_EnableLooped(nint instancePtr, bool bValue) { }

	public static bool ISteamMusicRemote_EnablePlaylists(nint instancePtr, bool bValue) { }

	public static bool ISteamMusicRemote_EnablePlayNext(nint instancePtr, bool bValue) { }

	public static bool ISteamMusicRemote_EnablePlayPrevious(nint instancePtr, bool bValue) { }

	public static bool ISteamMusicRemote_EnableQueue(nint instancePtr, bool bValue) { }

	public static bool ISteamMusicRemote_EnableShuffled(nint instancePtr, bool bValue) { }

	public static bool ISteamMusicRemote_PlaylistDidChange(nint instancePtr) { }

	public static bool ISteamMusicRemote_PlaylistWillChange(nint instancePtr) { }

	public static bool ISteamMusicRemote_QueueDidChange(nint instancePtr) { }

	public static bool ISteamMusicRemote_QueueWillChange(nint instancePtr) { }

	public static bool ISteamMusicRemote_RegisterSteamMusicRemote(nint instancePtr, UTF8StringHandle pchName) { }

	public static bool ISteamMusicRemote_ResetPlaylistEntries(nint instancePtr) { }

	public static bool ISteamMusicRemote_ResetQueueEntries(nint instancePtr) { }

	public static bool ISteamMusicRemote_SetCurrentPlaylistEntry(nint instancePtr, int nID) { }

	public static bool ISteamMusicRemote_SetCurrentQueueEntry(nint instancePtr, int nID) { }

	public static bool ISteamMusicRemote_SetDisplayName(nint instancePtr, UTF8StringHandle pchDisplayName) { }

	public static bool ISteamMusicRemote_SetPlaylistEntry(nint instancePtr, int nID, int nPosition, UTF8StringHandle pchEntryText) { }

	public static bool ISteamMusicRemote_SetPNGIcon_64x64(nint instancePtr, byte[] pvBuffer, uint cbBufferLength) { }

	public static bool ISteamMusicRemote_SetQueueEntry(nint instancePtr, int nID, int nPosition, UTF8StringHandle pchEntryText) { }

	public static bool ISteamMusicRemote_UpdateCurrentEntryCoverArt(nint instancePtr, byte[] pvBuffer, uint cbBufferLength) { }

	public static bool ISteamMusicRemote_UpdateCurrentEntryElapsedSeconds(nint instancePtr, int nValue) { }

	public static bool ISteamMusicRemote_UpdateCurrentEntryText(nint instancePtr, UTF8StringHandle pchText) { }

	public static bool ISteamMusicRemote_UpdateLooped(nint instancePtr, bool bValue) { }

	public static bool ISteamMusicRemote_UpdatePlaybackStatus(nint instancePtr, AudioPlayback_Status nStatus) { }

	public static bool ISteamMusicRemote_UpdateShuffled(nint instancePtr, bool bValue) { }

	public static bool ISteamMusicRemote_UpdateVolume(nint instancePtr, float flValue) { }

	public static bool ISteamNetworking_AcceptP2PSessionWithUser(nint instancePtr, CSteamID steamIDRemote) { }

	public static bool ISteamNetworking_AllowP2PPacketRelay(nint instancePtr, bool bAllow) { }

	public static bool ISteamNetworking_CloseP2PChannelWithUser(nint instancePtr, CSteamID steamIDRemote, int nChannel) { }

	public static bool ISteamNetworking_CloseP2PSessionWithUser(nint instancePtr, CSteamID steamIDRemote) { }

	public static uint ISteamNetworking_CreateConnectionSocket(nint instancePtr, SteamIPAddress_t nIP, ushort nPort, int nTimeoutSec) { }

	public static uint ISteamNetworking_CreateListenSocket(nint instancePtr, int nVirtualP2PPort, SteamIPAddress_t nIP, ushort nPort, bool bAllowUseOfPacketRelay) { }

	public static uint ISteamNetworking_CreateP2PConnectionSocket(nint instancePtr, CSteamID steamIDTarget, int nVirtualPort, int nTimeoutSec, bool bAllowUseOfPacketRelay) { }

	public static bool ISteamNetworking_DestroyListenSocket(nint instancePtr, SNetListenSocket_t hSocket, bool bNotifyRemoteEnd) { }

	public static bool ISteamNetworking_DestroySocket(nint instancePtr, SNetSocket_t hSocket, bool bNotifyRemoteEnd) { }

	public static bool ISteamNetworking_GetListenSocketInfo(nint instancePtr, SNetListenSocket_t hListenSocket, out SteamIPAddress_t pnIP, out ushort pnPort) { }

	public static int ISteamNetworking_GetMaxPacketSize(nint instancePtr, SNetSocket_t hSocket) { }

	public static bool ISteamNetworking_GetP2PSessionState(nint instancePtr, CSteamID steamIDRemote, out P2PSessionState_t pConnectionState) { }

	public static ESNetSocketConnectionType ISteamNetworking_GetSocketConnectionType(nint instancePtr, SNetSocket_t hSocket) { }

	public static bool ISteamNetworking_GetSocketInfo(nint instancePtr, SNetSocket_t hSocket, out CSteamID pSteamIDRemote, out int peSocketStatus, out SteamIPAddress_t punIPRemote, out ushort punPortRemote) { }

	public static bool ISteamNetworking_IsDataAvailable(nint instancePtr, SNetListenSocket_t hListenSocket, out uint pcubMsgSize, out SNetSocket_t phSocket) { }

	public static bool ISteamNetworking_IsDataAvailableOnSocket(nint instancePtr, SNetSocket_t hSocket, out uint pcubMsgSize) { }

	public static bool ISteamNetworking_IsP2PPacketAvailable(nint instancePtr, out uint pcubMsgSize, int nChannel) { }

	public static bool ISteamNetworking_ReadP2PPacket(nint instancePtr, byte[] pubDest, uint cubDest, out uint pcubMsgSize, out CSteamID psteamIDRemote, int nChannel) { }

	public static bool ISteamNetworking_RetrieveData(nint instancePtr, SNetListenSocket_t hListenSocket, byte[] pubDest, uint cubDest, out uint pcubMsgSize, out SNetSocket_t phSocket) { }

	public static bool ISteamNetworking_RetrieveDataFromSocket(nint instancePtr, SNetSocket_t hSocket, byte[] pubDest, uint cubDest, out uint pcubMsgSize) { }

	public static bool ISteamNetworking_SendDataOnSocket(nint instancePtr, SNetSocket_t hSocket, byte[] pubData, uint cubData, bool bReliable) { }

	public static bool ISteamNetworking_SendP2PPacket(nint instancePtr, CSteamID steamIDRemote, byte[] pubData, uint cubData, EP2PSend eP2PSendType, int nChannel) { }

	public static bool ISteamNetworkingMessages_AcceptSessionWithUser(nint instancePtr, ref SteamNetworkingIdentity identityRemote) { }

	public static bool ISteamNetworkingMessages_CloseChannelWithUser(nint instancePtr, ref SteamNetworkingIdentity identityRemote, int nLocalChannel) { }

	public static bool ISteamNetworkingMessages_CloseSessionWithUser(nint instancePtr, ref SteamNetworkingIdentity identityRemote) { }

	public static ESteamNetworkingConnectionState ISteamNetworkingMessages_GetSessionConnectionInfo(nint instancePtr, ref SteamNetworkingIdentity identityRemote, out SteamNetConnectionInfo_t pConnectionInfo, out SteamNetConnectionRealTimeStatus_t pQuickStatus) { }

	public static int ISteamNetworkingMessages_ReceiveMessagesOnChannel(nint instancePtr, int nLocalChannel, out nint[] ppOutMessages, int nMaxMessages) { }

	public static EResult ISteamNetworkingMessages_SendMessageToUser(nint instancePtr, ref SteamNetworkingIdentity identityRemote, nint pubData, uint cubData, int nSendFlags, int nRemoteChannel) { }

	public static EResult ISteamNetworkingSockets_AcceptConnection(nint instancePtr, HSteamNetConnection hConn) { }

	public static bool ISteamNetworkingSockets_BeginAsyncRequestFakeIP(nint instancePtr, int nNumPorts) { }

	public static bool ISteamNetworkingSockets_CloseConnection(nint instancePtr, HSteamNetConnection hPeer, int nReason, UTF8StringHandle pszDebug, bool bEnableLinger) { }

	public static bool ISteamNetworkingSockets_CloseListenSocket(nint instancePtr, HSteamListenSocket hSocket) { }

	public static EResult ISteamNetworkingSockets_ConfigureConnectionLanes(nint instancePtr, HSteamNetConnection hConn, int nNumLanes, out int pLanePriorities, out ushort pLaneWeights) { }

	public static uint ISteamNetworkingSockets_ConnectByIPAddress(nint instancePtr, ref SteamNetworkingIPAddr address, int nOptions, out SteamNetworkingConfigValue_t[] pOptions) { }

	public static uint ISteamNetworkingSockets_ConnectP2P(nint instancePtr, ref SteamNetworkingIdentity identityRemote, int nRemoteVirtualPort, int nOptions, out SteamNetworkingConfigValue_t[] pOptions) { }

	public static uint ISteamNetworkingSockets_ConnectP2PCustomSignaling(nint instancePtr, out ISteamNetworkingConnectionSignaling pSignaling, ref SteamNetworkingIdentity pPeerIdentity, int nRemoteVirtualPort, int nOptions, out SteamNetworkingConfigValue_t[] pOptions) { }

	public static uint ISteamNetworkingSockets_ConnectToHostedDedicatedServer(nint instancePtr, ref SteamNetworkingIdentity identityTarget, int nRemoteVirtualPort, int nOptions, out SteamNetworkingConfigValue_t[] pOptions) { }

	public static nint ISteamNetworkingSockets_CreateFakeUDPPort(nint instancePtr, int idxFakeServerPort) { }

	public static uint ISteamNetworkingSockets_CreateHostedDedicatedServerListenSocket(nint instancePtr, int nLocalVirtualPort, int nOptions, out SteamNetworkingConfigValue_t[] pOptions) { }

	public static uint ISteamNetworkingSockets_CreateListenSocketIP(nint instancePtr, ref SteamNetworkingIPAddr localAddress, int nOptions, out SteamNetworkingConfigValue_t[] pOptions) { }

	public static uint ISteamNetworkingSockets_CreateListenSocketP2P(nint instancePtr, int nLocalVirtualPort, int nOptions, out SteamNetworkingConfigValue_t[] pOptions) { }

	public static uint ISteamNetworkingSockets_CreateListenSocketP2PFakeIP(nint instancePtr, int idxFakePort, int nOptions, out SteamNetworkingConfigValue_t[] pOptions) { }

	public static uint ISteamNetworkingSockets_CreatePollGroup(nint instancePtr) { }

	public static bool ISteamNetworkingSockets_CreateSocketPair(nint instancePtr, out HSteamNetConnection pOutConnection1, out HSteamNetConnection pOutConnection2, bool bUseNetworkLoopback, ref SteamNetworkingIdentity pIdentity1, ref SteamNetworkingIdentity pIdentity2) { }

	public static bool ISteamNetworkingSockets_DestroyPollGroup(nint instancePtr, HSteamNetPollGroup hPollGroup) { }

	public static int ISteamNetworkingSockets_FindRelayAuthTicketForServer(nint instancePtr, ref SteamNetworkingIdentity identityGameServer, int nRemoteVirtualPort, out SteamDatagramRelayAuthTicket pOutParsedTicket) { }

	public static EResult ISteamNetworkingSockets_FlushMessagesOnConnection(nint instancePtr, HSteamNetConnection hConn) { }

	public static ESteamNetworkingAvailability ISteamNetworkingSockets_GetAuthenticationStatus(nint instancePtr, out SteamNetAuthenticationStatus_t pDetails) { }

	public static bool ISteamNetworkingSockets_GetCertificateRequest(nint instancePtr, out int pcbBlob, nint pBlob, out SteamNetworkingErrMsg errMsg) { }

	public static bool ISteamNetworkingSockets_GetConnectionInfo(nint instancePtr, HSteamNetConnection hConn, out SteamNetConnectionInfo_t pInfo) { }

	public static bool ISteamNetworkingSockets_GetConnectionName(nint instancePtr, HSteamNetConnection hPeer, nint pszName, int nMaxLen) { }

	public static EResult ISteamNetworkingSockets_GetConnectionRealTimeStatus(nint instancePtr, HSteamNetConnection hConn, ref SteamNetConnectionRealTimeStatus_t pStatus, int nLanes, ref SteamNetConnectionRealTimeLaneStatus_t pLanes) { }

	public static long ISteamNetworkingSockets_GetConnectionUserData(nint instancePtr, HSteamNetConnection hPeer) { }

	public static int ISteamNetworkingSockets_GetDetailedConnectionStatus(nint instancePtr, HSteamNetConnection hConn, nint pszBuf, int cbBuf) { }

	public static void ISteamNetworkingSockets_GetFakeIP(nint instancePtr, int idxFirstPort, out SteamNetworkingFakeIPResult_t pInfo) { }

	public static EResult ISteamNetworkingSockets_GetGameCoordinatorServerLogin(nint instancePtr, nint pLoginInfo, out int pcbSignedBlob, nint pBlob) { }

	public static EResult ISteamNetworkingSockets_GetHostedDedicatedServerAddress(nint instancePtr, out SteamDatagramHostedAddress pRouting) { }

	public static uint ISteamNetworkingSockets_GetHostedDedicatedServerPOPID(nint instancePtr) { }

	public static ushort ISteamNetworkingSockets_GetHostedDedicatedServerPort(nint instancePtr) { }

	public static bool ISteamNetworkingSockets_GetIdentity(nint instancePtr, out SteamNetworkingIdentity pIdentity) { }

	public static bool ISteamNetworkingSockets_GetListenSocketAddress(nint instancePtr, HSteamListenSocket hSocket, out SteamNetworkingIPAddr address) { }

	public static EResult ISteamNetworkingSockets_GetRemoteFakeIPForConnection(nint instancePtr, HSteamNetConnection hConn, out SteamNetworkingIPAddr pOutAddr) { }

	public static ESteamNetworkingAvailability ISteamNetworkingSockets_InitAuthentication(nint instancePtr) { }

	public static bool ISteamNetworkingSockets_ReceivedP2PCustomSignal(nint instancePtr, nint pMsg, int cbMsg, out ISteamNetworkingSignalingRecvContext pContext) { }

	public static bool ISteamNetworkingSockets_ReceivedRelayAuthTicket(nint instancePtr, nint pvTicket, int cbTicket, out SteamDatagramRelayAuthTicket pOutParsedTicket) { }

	public static int ISteamNetworkingSockets_ReceiveMessagesOnConnection(nint instancePtr, HSteamNetConnection hConn, out nint[] ppOutMessages, int nMaxMessages) { }

	public static int ISteamNetworkingSockets_ReceiveMessagesOnPollGroup(nint instancePtr, HSteamNetPollGroup hPollGroup, out nint[] ppOutMessages, int nMaxMessages) { }

	public static void ISteamNetworkingSockets_ResetIdentity(nint instancePtr, ref SteamNetworkingIdentity pIdentity) { }

	public static void ISteamNetworkingSockets_RunCallbacks(nint instancePtr) { }

	public static void ISteamNetworkingSockets_SendMessages(nint instancePtr, int nMessages, out SteamNetworkingMessage_t[] pMessages, out long[] pOutMessageNumberOrResult) { }

	public static EResult ISteamNetworkingSockets_SendMessageToConnection(nint instancePtr, HSteamNetConnection hConn, nint pData, uint cbData, int nSendFlags, out long pOutMessageNumber) { }

	public static bool ISteamNetworkingSockets_SetCertificate(nint instancePtr, nint pCertificate, int cbCertificate, out SteamNetworkingErrMsg errMsg) { }

	public static void ISteamNetworkingSockets_SetConnectionName(nint instancePtr, HSteamNetConnection hPeer, UTF8StringHandle pszName) { }

	public static bool ISteamNetworkingSockets_SetConnectionPollGroup(nint instancePtr, HSteamNetConnection hConn, HSteamNetPollGroup hPollGroup) { }

	public static bool ISteamNetworkingSockets_SetConnectionUserData(nint instancePtr, HSteamNetConnection hPeer, long nUserData) { }

	public static nint ISteamNetworkingUtils_AllocateMessage(nint instancePtr, int cbAllocateBuffer) { }

	public static bool ISteamNetworkingUtils_CheckPingDataUpToDate(nint instancePtr, float flMaxAgeSeconds) { }

	public static void ISteamNetworkingUtils_ConvertPingLocationToString(nint instancePtr, ref SteamNetworkPingLocation_t location, nint pszBuf, int cchBufSize) { }

	public static int ISteamNetworkingUtils_EstimatePingTimeBetweenTwoLocations(nint instancePtr, ref SteamNetworkPingLocation_t location1, ref SteamNetworkPingLocation_t location2) { }

	public static int ISteamNetworkingUtils_EstimatePingTimeFromLocalHost(nint instancePtr, ref SteamNetworkPingLocation_t remoteLocation) { }

	public static ESteamNetworkingGetConfigValueResult ISteamNetworkingUtils_GetConfigValue(nint instancePtr, ESteamNetworkingConfigValue eValue, ESteamNetworkingConfigScope eScopeType, nint scopeObj, out ESteamNetworkingConfigDataType pOutDataType, nint pResult, ref ulong cbResult) { }

	public static nint ISteamNetworkingUtils_GetConfigValueInfo(nint instancePtr, ESteamNetworkingConfigValue eValue, out ESteamNetworkingConfigDataType pOutDataType, out ESteamNetworkingConfigScope pOutScope) { }

	public static int ISteamNetworkingUtils_GetDirectPingToPOP(nint instancePtr, SteamNetworkingPOPID popID) { }

	public static ESteamNetworkingFakeIPType ISteamNetworkingUtils_GetIPv4FakeIPType(nint instancePtr, uint nIPv4) { }

	public static float ISteamNetworkingUtils_GetLocalPingLocation(nint instancePtr, out SteamNetworkPingLocation_t result) { }

	public static long ISteamNetworkingUtils_GetLocalTimestamp(nint instancePtr) { }

	public static int ISteamNetworkingUtils_GetPingToDataCenter(nint instancePtr, SteamNetworkingPOPID popID, out SteamNetworkingPOPID pViaRelayPoP) { }

	public static int ISteamNetworkingUtils_GetPOPCount(nint instancePtr) { }

	public static int ISteamNetworkingUtils_GetPOPList(nint instancePtr, out SteamNetworkingPOPID list, int nListSz) { }

	public static EResult ISteamNetworkingUtils_GetRealIdentityForFakeIP(nint instancePtr, ref SteamNetworkingIPAddr fakeIP, out SteamNetworkingIdentity pOutRealIdentity) { }

	public static ESteamNetworkingAvailability ISteamNetworkingUtils_GetRelayNetworkStatus(nint instancePtr, out SteamRelayNetworkStatus_t pDetails) { }

	public static void ISteamNetworkingUtils_InitRelayNetworkAccess(nint instancePtr) { }

	public static bool ISteamNetworkingUtils_IsFakeIPv4(nint instancePtr, uint nIPv4) { }

	public static ESteamNetworkingConfigValue ISteamNetworkingUtils_IterateGenericEditableConfigValues(nint instancePtr, ESteamNetworkingConfigValue eCurrent, bool bEnumerateDevVars) { }

	public static bool ISteamNetworkingUtils_ParsePingLocationString(nint instancePtr, UTF8StringHandle pszString, out SteamNetworkPingLocation_t result) { }

	public static bool ISteamNetworkingUtils_SetConfigValue(nint instancePtr, ESteamNetworkingConfigValue eValue, ESteamNetworkingConfigScope eScopeType, nint scopeObj, ESteamNetworkingConfigDataType eDataType, nint pArg) { }

	public static void ISteamNetworkingUtils_SetDebugOutputFunction(nint instancePtr, ESteamNetworkingSocketsDebugOutputType eDetailLevel, FSteamNetworkingSocketsDebugOutput pfnFunc) { }

	public static bool ISteamNetworkingUtils_SteamNetworkingIdentity_ParseString(nint instancePtr, out SteamNetworkingIdentity pIdentity, UTF8StringHandle pszStr) { }

	public static void ISteamNetworkingUtils_SteamNetworkingIdentity_ToString(nint instancePtr, ref SteamNetworkingIdentity identity, nint buf, uint cbBuf) { }

	public static ESteamNetworkingFakeIPType ISteamNetworkingUtils_SteamNetworkingIPAddr_GetFakeIPType(nint instancePtr, ref SteamNetworkingIPAddr addr) { }

	public static bool ISteamNetworkingUtils_SteamNetworkingIPAddr_ParseString(nint instancePtr, out SteamNetworkingIPAddr pAddr, UTF8StringHandle pszStr) { }

	public static void ISteamNetworkingUtils_SteamNetworkingIPAddr_ToString(nint instancePtr, ref SteamNetworkingIPAddr addr, nint buf, uint cbBuf, bool bWithPort) { }

	public static bool ISteamParentalSettings_BIsAppBlocked(nint instancePtr, AppId_t nAppID) { }

	public static bool ISteamParentalSettings_BIsAppInBlockList(nint instancePtr, AppId_t nAppID) { }

	public static bool ISteamParentalSettings_BIsFeatureBlocked(nint instancePtr, EParentalFeature eFeature) { }

	public static bool ISteamParentalSettings_BIsFeatureInBlockList(nint instancePtr, EParentalFeature eFeature) { }

	public static bool ISteamParentalSettings_BIsParentalLockEnabled(nint instancePtr) { }

	public static bool ISteamParentalSettings_BIsParentalLockLocked(nint instancePtr) { }

	public static void ISteamParties_CancelReservation(nint instancePtr, PartyBeaconID_t ulBeacon, CSteamID steamIDUser) { }

	public static ulong ISteamParties_ChangeNumOpenSlots(nint instancePtr, PartyBeaconID_t ulBeacon, uint unOpenSlots) { }

	public static ulong ISteamParties_CreateBeacon(nint instancePtr, uint unOpenSlots, ref SteamPartyBeaconLocation_t pBeaconLocation, UTF8StringHandle pchConnectString, UTF8StringHandle pchMetadata) { }

	public static bool ISteamParties_DestroyBeacon(nint instancePtr, PartyBeaconID_t ulBeacon) { }

	public static bool ISteamParties_GetAvailableBeaconLocations(nint instancePtr, out SteamPartyBeaconLocation_t[] pLocationList, uint uMaxNumLocations) { }

	public static ulong ISteamParties_GetBeaconByIndex(nint instancePtr, uint unIndex) { }

	public static bool ISteamParties_GetBeaconDetails(nint instancePtr, PartyBeaconID_t ulBeaconID, out CSteamID pSteamIDBeaconOwner, out SteamPartyBeaconLocation_t pLocation, nint pchMetadata, int cchMetadata) { }

	public static bool ISteamParties_GetBeaconLocationData(nint instancePtr, SteamPartyBeaconLocation_t BeaconLocation, ESteamPartyBeaconLocationData eData, nint pchDataStringOut, int cchDataStringOut) { }

	public static uint ISteamParties_GetNumActiveBeacons(nint instancePtr) { }

	public static bool ISteamParties_GetNumAvailableBeaconLocations(nint instancePtr, out uint puNumLocations) { }

	public static ulong ISteamParties_JoinParty(nint instancePtr, PartyBeaconID_t ulBeaconID) { }

	public static void ISteamParties_OnReservationCompleted(nint instancePtr, PartyBeaconID_t ulBeacon, CSteamID steamIDUser) { }

	public static bool ISteamRemotePlay_BGetSessionClientResolution(nint instancePtr, RemotePlaySessionID_t unSessionID, out int pnResolutionX, out int pnResolutionY) { }

	public static bool ISteamRemotePlay_BSendRemotePlayTogetherInvite(nint instancePtr, CSteamID steamIDFriend) { }

	public static ESteamDeviceFormFactor ISteamRemotePlay_GetSessionClientFormFactor(nint instancePtr, RemotePlaySessionID_t unSessionID) { }

	public static nint ISteamRemotePlay_GetSessionClientName(nint instancePtr, RemotePlaySessionID_t unSessionID) { }

	public static uint ISteamRemotePlay_GetSessionCount(nint instancePtr) { }

	public static uint ISteamRemotePlay_GetSessionID(nint instancePtr, int iSessionIndex) { }

	public static ulong ISteamRemotePlay_GetSessionSteamID(nint instancePtr, RemotePlaySessionID_t unSessionID) { }

	public static bool ISteamRemoteStorage_BeginFileWriteBatch(nint instancePtr) { }

	public static ulong ISteamRemoteStorage_CommitPublishedFileUpdate(nint instancePtr, PublishedFileUpdateHandle_t updateHandle) { }

	public static ulong ISteamRemoteStorage_CreatePublishedFileUpdateRequest(nint instancePtr, PublishedFileId_t unPublishedFileId) { }

	public static ulong ISteamRemoteStorage_DeletePublishedFile(nint instancePtr, PublishedFileId_t unPublishedFileId) { }

	public static bool ISteamRemoteStorage_EndFileWriteBatch(nint instancePtr) { }

	public static ulong ISteamRemoteStorage_EnumeratePublishedFilesByUserAction(nint instancePtr, EWorkshopFileAction eAction, uint unStartIndex) { }

	public static ulong ISteamRemoteStorage_EnumeratePublishedWorkshopFiles(nint instancePtr, EWorkshopEnumerationType eEnumerationType, uint unStartIndex, uint unCount, uint unDays, nint pTags, nint pUserTags) { }

	public static ulong ISteamRemoteStorage_EnumerateUserPublishedFiles(nint instancePtr, uint unStartIndex) { }

	public static ulong ISteamRemoteStorage_EnumerateUserSharedWorkshopFiles(nint instancePtr, CSteamID steamId, uint unStartIndex, nint pRequiredTags, nint pExcludedTags) { }

	public static ulong ISteamRemoteStorage_EnumerateUserSubscribedFiles(nint instancePtr, uint unStartIndex) { }

	public static bool ISteamRemoteStorage_FileDelete(nint instancePtr, UTF8StringHandle pchFile) { }

	public static bool ISteamRemoteStorage_FileExists(nint instancePtr, UTF8StringHandle pchFile) { }

	public static bool ISteamRemoteStorage_FileForget(nint instancePtr, UTF8StringHandle pchFile) { }

	public static bool ISteamRemoteStorage_FilePersisted(nint instancePtr, UTF8StringHandle pchFile) { }

	public static int ISteamRemoteStorage_FileRead(nint instancePtr, UTF8StringHandle pchFile, byte[] pvData, int cubDataToRead) { }

	public static ulong ISteamRemoteStorage_FileReadAsync(nint instancePtr, UTF8StringHandle pchFile, uint nOffset, uint cubToRead) { }

	public static bool ISteamRemoteStorage_FileReadAsyncComplete(nint instancePtr, SteamAPICall_t hReadCall, byte[] pvBuffer, uint cubToRead) { }

	public static ulong ISteamRemoteStorage_FileShare(nint instancePtr, UTF8StringHandle pchFile) { }

	public static bool ISteamRemoteStorage_FileWrite(nint instancePtr, UTF8StringHandle pchFile, byte[] pvData, int cubData) { }

	public static ulong ISteamRemoteStorage_FileWriteAsync(nint instancePtr, UTF8StringHandle pchFile, byte[] pvData, uint cubData) { }

	public static bool ISteamRemoteStorage_FileWriteStreamCancel(nint instancePtr, UGCFileWriteStreamHandle_t writeHandle) { }

	public static bool ISteamRemoteStorage_FileWriteStreamClose(nint instancePtr, UGCFileWriteStreamHandle_t writeHandle) { }

	public static ulong ISteamRemoteStorage_FileWriteStreamOpen(nint instancePtr, UTF8StringHandle pchFile) { }

	public static bool ISteamRemoteStorage_FileWriteStreamWriteChunk(nint instancePtr, UGCFileWriteStreamHandle_t writeHandle, byte[] pvData, int cubData) { }

	public static int ISteamRemoteStorage_GetCachedUGCCount(nint instancePtr) { }

	public static ulong ISteamRemoteStorage_GetCachedUGCHandle(nint instancePtr, int iCachedContent) { }

	public static int ISteamRemoteStorage_GetFileCount(nint instancePtr) { }

	public static nint ISteamRemoteStorage_GetFileNameAndSize(nint instancePtr, int iFile, out int pnFileSizeInBytes) { }

	public static int ISteamRemoteStorage_GetFileSize(nint instancePtr, UTF8StringHandle pchFile) { }

	public static long ISteamRemoteStorage_GetFileTimestamp(nint instancePtr, UTF8StringHandle pchFile) { }

	public static nint ISteamRemoteStorage_GetLocalFileChange(nint instancePtr, int iFile, out ERemoteStorageLocalFileChange pEChangeType, out ERemoteStorageFilePathType pEFilePathType) { }

	public static int ISteamRemoteStorage_GetLocalFileChangeCount(nint instancePtr) { }

	public static ulong ISteamRemoteStorage_GetPublishedFileDetails(nint instancePtr, PublishedFileId_t unPublishedFileId, uint unMaxSecondsOld) { }

	public static ulong ISteamRemoteStorage_GetPublishedItemVoteDetails(nint instancePtr, PublishedFileId_t unPublishedFileId) { }

	public static bool ISteamRemoteStorage_GetQuota(nint instancePtr, out ulong pnTotalBytes, out ulong puAvailableBytes) { }

	public static ERemoteStoragePlatform ISteamRemoteStorage_GetSyncPlatforms(nint instancePtr, UTF8StringHandle pchFile) { }

	public static bool ISteamRemoteStorage_GetUGCDetails(nint instancePtr, UGCHandle_t hContent, out AppId_t pnAppID, out nint ppchName, out int pnFileSizeInBytes, out CSteamID pSteamIDOwner) { }

	public static bool ISteamRemoteStorage_GetUGCDownloadProgress(nint instancePtr, UGCHandle_t hContent, out int pnBytesDownloaded, out int pnBytesExpected) { }

	public static ulong ISteamRemoteStorage_GetUserPublishedItemVoteDetails(nint instancePtr, PublishedFileId_t unPublishedFileId) { }

	public static bool ISteamRemoteStorage_IsCloudEnabledForAccount(nint instancePtr) { }

	public static bool ISteamRemoteStorage_IsCloudEnabledForApp(nint instancePtr) { }

	public static ulong ISteamRemoteStorage_PublishVideo(nint instancePtr, EWorkshopVideoProvider eVideoProvider, UTF8StringHandle pchVideoAccount, UTF8StringHandle pchVideoIdentifier, UTF8StringHandle pchPreviewFile, AppId_t nConsumerAppId, UTF8StringHandle pchTitle, UTF8StringHandle pchDescription, ERemoteStoragePublishedFileVisibility eVisibility, nint pTags) { }

	public static ulong ISteamRemoteStorage_PublishWorkshopFile(nint instancePtr, UTF8StringHandle pchFile, UTF8StringHandle pchPreviewFile, AppId_t nConsumerAppId, UTF8StringHandle pchTitle, UTF8StringHandle pchDescription, ERemoteStoragePublishedFileVisibility eVisibility, nint pTags, EWorkshopFileType eWorkshopFileType) { }

	public static void ISteamRemoteStorage_SetCloudEnabledForApp(nint instancePtr, bool bEnabled) { }

	public static bool ISteamRemoteStorage_SetSyncPlatforms(nint instancePtr, UTF8StringHandle pchFile, ERemoteStoragePlatform eRemoteStoragePlatform) { }

	public static ulong ISteamRemoteStorage_SetUserPublishedFileAction(nint instancePtr, PublishedFileId_t unPublishedFileId, EWorkshopFileAction eAction) { }

	public static ulong ISteamRemoteStorage_SubscribePublishedFile(nint instancePtr, PublishedFileId_t unPublishedFileId) { }

	public static ulong ISteamRemoteStorage_UGCDownload(nint instancePtr, UGCHandle_t hContent, uint unPriority) { }

	public static ulong ISteamRemoteStorage_UGCDownloadToLocation(nint instancePtr, UGCHandle_t hContent, UTF8StringHandle pchLocation, uint unPriority) { }

	public static int ISteamRemoteStorage_UGCRead(nint instancePtr, UGCHandle_t hContent, byte[] pvData, int cubDataToRead, uint cOffset, EUGCReadAction eAction) { }

	public static ulong ISteamRemoteStorage_UnsubscribePublishedFile(nint instancePtr, PublishedFileId_t unPublishedFileId) { }

	public static bool ISteamRemoteStorage_UpdatePublishedFileDescription(nint instancePtr, PublishedFileUpdateHandle_t updateHandle, UTF8StringHandle pchDescription) { }

	public static bool ISteamRemoteStorage_UpdatePublishedFileFile(nint instancePtr, PublishedFileUpdateHandle_t updateHandle, UTF8StringHandle pchFile) { }

	public static bool ISteamRemoteStorage_UpdatePublishedFilePreviewFile(nint instancePtr, PublishedFileUpdateHandle_t updateHandle, UTF8StringHandle pchPreviewFile) { }

	public static bool ISteamRemoteStorage_UpdatePublishedFileSetChangeDescription(nint instancePtr, PublishedFileUpdateHandle_t updateHandle, UTF8StringHandle pchChangeDescription) { }

	public static bool ISteamRemoteStorage_UpdatePublishedFileTags(nint instancePtr, PublishedFileUpdateHandle_t updateHandle, nint pTags) { }

	public static bool ISteamRemoteStorage_UpdatePublishedFileTitle(nint instancePtr, PublishedFileUpdateHandle_t updateHandle, UTF8StringHandle pchTitle) { }

	public static bool ISteamRemoteStorage_UpdatePublishedFileVisibility(nint instancePtr, PublishedFileUpdateHandle_t updateHandle, ERemoteStoragePublishedFileVisibility eVisibility) { }

	public static ulong ISteamRemoteStorage_UpdateUserPublishedItemVote(nint instancePtr, PublishedFileId_t unPublishedFileId, bool bVoteUp) { }

	public static uint ISteamScreenshots_AddScreenshotToLibrary(nint instancePtr, UTF8StringHandle pchFilename, UTF8StringHandle pchThumbnailFilename, int nWidth, int nHeight) { }

	public static uint ISteamScreenshots_AddVRScreenshotToLibrary(nint instancePtr, EVRScreenshotType eType, UTF8StringHandle pchFilename, UTF8StringHandle pchVRFilename) { }

	public static void ISteamScreenshots_HookScreenshots(nint instancePtr, bool bHook) { }

	public static bool ISteamScreenshots_IsScreenshotsHooked(nint instancePtr) { }

	public static bool ISteamScreenshots_SetLocation(nint instancePtr, ScreenshotHandle hScreenshot, UTF8StringHandle pchLocation) { }

	public static bool ISteamScreenshots_TagPublishedFile(nint instancePtr, ScreenshotHandle hScreenshot, PublishedFileId_t unPublishedFileID) { }

	public static bool ISteamScreenshots_TagUser(nint instancePtr, ScreenshotHandle hScreenshot, CSteamID steamID) { }

	public static void ISteamScreenshots_TriggerScreenshot(nint instancePtr) { }

	public static uint ISteamScreenshots_WriteScreenshot(nint instancePtr, byte[] pubRGB, uint cubRGB, int nWidth, int nHeight) { }

	public static ulong ISteamUGC_AddAppDependency(nint instancePtr, PublishedFileId_t nPublishedFileID, AppId_t nAppID) { }

	public static bool ISteamUGC_AddContentDescriptor(nint instancePtr, UGCUpdateHandle_t handle, EUGCContentDescriptorID descid) { }

	public static ulong ISteamUGC_AddDependency(nint instancePtr, PublishedFileId_t nParentPublishedFileID, PublishedFileId_t nChildPublishedFileID) { }

	public static bool ISteamUGC_AddExcludedTag(nint instancePtr, UGCQueryHandle_t handle, UTF8StringHandle pTagName) { }

	public static bool ISteamUGC_AddItemKeyValueTag(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pchKey, UTF8StringHandle pchValue) { }

	public static bool ISteamUGC_AddItemPreviewFile(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pszPreviewFile, EItemPreviewType type) { }

	public static bool ISteamUGC_AddItemPreviewVideo(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pszVideoID) { }

	public static ulong ISteamUGC_AddItemToFavorites(nint instancePtr, AppId_t nAppId, PublishedFileId_t nPublishedFileID) { }

	public static bool ISteamUGC_AddRequiredKeyValueTag(nint instancePtr, UGCQueryHandle_t handle, UTF8StringHandle pKey, UTF8StringHandle pValue) { }

	public static bool ISteamUGC_AddRequiredTag(nint instancePtr, UGCQueryHandle_t handle, UTF8StringHandle pTagName) { }

	public static bool ISteamUGC_AddRequiredTagGroup(nint instancePtr, UGCQueryHandle_t handle, nint pTagGroups) { }

	public static bool ISteamUGC_BInitWorkshopForGameServer(nint instancePtr, DepotId_t unWorkshopDepotID, UTF8StringHandle pszFolder) { }

	public static ulong ISteamUGC_CreateItem(nint instancePtr, AppId_t nConsumerAppId, EWorkshopFileType eFileType) { }

	public static ulong ISteamUGC_CreateQueryAllUGCRequestCursor(nint instancePtr, EUGCQuery eQueryType, EUGCMatchingUGCType eMatchingeMatchingUGCTypeFileType, AppId_t nCreatorAppID, AppId_t nConsumerAppID, UTF8StringHandle pchCursor) { }

	public static ulong ISteamUGC_CreateQueryAllUGCRequestPage(nint instancePtr, EUGCQuery eQueryType, EUGCMatchingUGCType eMatchingeMatchingUGCTypeFileType, AppId_t nCreatorAppID, AppId_t nConsumerAppID, uint unPage) { }

	public static ulong ISteamUGC_CreateQueryUGCDetailsRequest(nint instancePtr, out PublishedFileId_t[] pvecPublishedFileID, uint unNumPublishedFileIDs) { }

	public static ulong ISteamUGC_CreateQueryUserUGCRequest(nint instancePtr, AccountID_t unAccountID, EUserUGCList eListType, EUGCMatchingUGCType eMatchingUGCType, EUserUGCListSortOrder eSortOrder, AppId_t nCreatorAppID, AppId_t nConsumerAppID, uint unPage) { }

	public static ulong ISteamUGC_DeleteItem(nint instancePtr, PublishedFileId_t nPublishedFileID) { }

	public static bool ISteamUGC_DownloadItem(nint instancePtr, PublishedFileId_t nPublishedFileID, bool bHighPriority) { }

	public static ulong ISteamUGC_GetAppDependencies(nint instancePtr, PublishedFileId_t nPublishedFileID) { }

	public static bool ISteamUGC_GetItemDownloadInfo(nint instancePtr, PublishedFileId_t nPublishedFileID, out ulong punBytesDownloaded, out ulong punBytesTotal) { }

	public static bool ISteamUGC_GetItemInstallInfo(nint instancePtr, PublishedFileId_t nPublishedFileID, out ulong punSizeOnDisk, nint pchFolder, uint cchFolderSize, out uint punTimeStamp) { }

	public static uint ISteamUGC_GetItemState(nint instancePtr, PublishedFileId_t nPublishedFileID) { }

	public static EItemUpdateStatus ISteamUGC_GetItemUpdateProgress(nint instancePtr, UGCUpdateHandle_t handle, out ulong punBytesProcessed, out ulong punBytesTotal) { }

	public static uint ISteamUGC_GetNumSubscribedItems(nint instancePtr) { }

	public static bool ISteamUGC_GetQueryFirstUGCKeyValueTag(nint instancePtr, UGCQueryHandle_t handle, uint index, UTF8StringHandle pchKey, nint pchValue, uint cchValueSize) { }

	public static bool ISteamUGC_GetQueryUGCAdditionalPreview(nint instancePtr, UGCQueryHandle_t handle, uint index, uint previewIndex, nint pchURLOrVideoID, uint cchURLSize, nint pchOriginalFileName, uint cchOriginalFileNameSize, out EItemPreviewType pPreviewType) { }

	public static bool ISteamUGC_GetQueryUGCChildren(nint instancePtr, UGCQueryHandle_t handle, uint index, out PublishedFileId_t[] pvecPublishedFileID, uint cMaxEntries) { }

	public static uint ISteamUGC_GetQueryUGCContentDescriptors(nint instancePtr, UGCQueryHandle_t handle, uint index, out EUGCContentDescriptorID pvecDescriptors, uint cMaxEntries) { }

	public static bool ISteamUGC_GetQueryUGCKeyValueTag(nint instancePtr, UGCQueryHandle_t handle, uint index, uint keyValueTagIndex, nint pchKey, uint cchKeySize, nint pchValue, uint cchValueSize) { }

	public static bool ISteamUGC_GetQueryUGCMetadata(nint instancePtr, UGCQueryHandle_t handle, uint index, nint pchMetadata, uint cchMetadatasize) { }

	public static uint ISteamUGC_GetQueryUGCNumAdditionalPreviews(nint instancePtr, UGCQueryHandle_t handle, uint index) { }

	public static uint ISteamUGC_GetQueryUGCNumKeyValueTags(nint instancePtr, UGCQueryHandle_t handle, uint index) { }

	public static uint ISteamUGC_GetQueryUGCNumTags(nint instancePtr, UGCQueryHandle_t handle, uint index) { }

	public static bool ISteamUGC_GetQueryUGCPreviewURL(nint instancePtr, UGCQueryHandle_t handle, uint index, nint pchURL, uint cchURLSize) { }

	public static bool ISteamUGC_GetQueryUGCResult(nint instancePtr, UGCQueryHandle_t handle, uint index, out SteamUGCDetails_t pDetails) { }

	public static bool ISteamUGC_GetQueryUGCStatistic(nint instancePtr, UGCQueryHandle_t handle, uint index, EItemStatistic eStatType, out ulong pStatValue) { }

	public static bool ISteamUGC_GetQueryUGCTag(nint instancePtr, UGCQueryHandle_t handle, uint index, uint indexTag, nint pchValue, uint cchValueSize) { }

	public static bool ISteamUGC_GetQueryUGCTagDisplayName(nint instancePtr, UGCQueryHandle_t handle, uint index, uint indexTag, nint pchValue, uint cchValueSize) { }

	public static uint ISteamUGC_GetSubscribedItems(nint instancePtr, out PublishedFileId_t[] pvecPublishedFileID, uint cMaxEntries) { }

	public static ulong ISteamUGC_GetUserItemVote(nint instancePtr, PublishedFileId_t nPublishedFileID) { }

	public static ulong ISteamUGC_GetWorkshopEULAStatus(nint instancePtr) { }

	public static bool ISteamUGC_ReleaseQueryUGCRequest(nint instancePtr, UGCQueryHandle_t handle) { }

	public static bool ISteamUGC_RemoveAllItemKeyValueTags(nint instancePtr, UGCUpdateHandle_t handle) { }

	public static ulong ISteamUGC_RemoveAppDependency(nint instancePtr, PublishedFileId_t nPublishedFileID, AppId_t nAppID) { }

	public static bool ISteamUGC_RemoveContentDescriptor(nint instancePtr, UGCUpdateHandle_t handle, EUGCContentDescriptorID descid) { }

	public static ulong ISteamUGC_RemoveDependency(nint instancePtr, PublishedFileId_t nParentPublishedFileID, PublishedFileId_t nChildPublishedFileID) { }

	public static ulong ISteamUGC_RemoveItemFromFavorites(nint instancePtr, AppId_t nAppId, PublishedFileId_t nPublishedFileID) { }

	public static bool ISteamUGC_RemoveItemKeyValueTags(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pchKey) { }

	public static bool ISteamUGC_RemoveItemPreview(nint instancePtr, UGCUpdateHandle_t handle, uint index) { }

	public static ulong ISteamUGC_RequestUGCDetails(nint instancePtr, PublishedFileId_t nPublishedFileID, uint unMaxAgeSeconds) { }

	public static ulong ISteamUGC_SendQueryUGCRequest(nint instancePtr, UGCQueryHandle_t handle) { }

	public static bool ISteamUGC_SetAllowCachedResponse(nint instancePtr, UGCQueryHandle_t handle, uint unMaxAgeSeconds) { }

	public static bool ISteamUGC_SetAllowLegacyUpload(nint instancePtr, UGCUpdateHandle_t handle, bool bAllowLegacyUpload) { }

	public static bool ISteamUGC_SetCloudFileNameFilter(nint instancePtr, UGCQueryHandle_t handle, UTF8StringHandle pMatchCloudFileName) { }

	public static bool ISteamUGC_SetItemContent(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pszContentFolder) { }

	public static bool ISteamUGC_SetItemDescription(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pchDescription) { }

	public static bool ISteamUGC_SetItemMetadata(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pchMetaData) { }

	public static bool ISteamUGC_SetItemPreview(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pszPreviewFile) { }

	public static bool ISteamUGC_SetItemTags(nint instancePtr, UGCUpdateHandle_t updateHandle, nint pTags) { }

	public static bool ISteamUGC_SetItemTitle(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pchTitle) { }

	public static bool ISteamUGC_SetItemUpdateLanguage(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pchLanguage) { }

	public static bool ISteamUGC_SetItemVisibility(nint instancePtr, UGCUpdateHandle_t handle, ERemoteStoragePublishedFileVisibility eVisibility) { }

	public static bool ISteamUGC_SetLanguage(nint instancePtr, UGCQueryHandle_t handle, UTF8StringHandle pchLanguage) { }

	public static bool ISteamUGC_SetMatchAnyTag(nint instancePtr, UGCQueryHandle_t handle, bool bMatchAnyTag) { }

	public static bool ISteamUGC_SetRankedByTrendDays(nint instancePtr, UGCQueryHandle_t handle, uint unDays) { }

	public static bool ISteamUGC_SetReturnAdditionalPreviews(nint instancePtr, UGCQueryHandle_t handle, bool bReturnAdditionalPreviews) { }

	public static bool ISteamUGC_SetReturnChildren(nint instancePtr, UGCQueryHandle_t handle, bool bReturnChildren) { }

	public static bool ISteamUGC_SetReturnKeyValueTags(nint instancePtr, UGCQueryHandle_t handle, bool bReturnKeyValueTags) { }

	public static bool ISteamUGC_SetReturnLongDescription(nint instancePtr, UGCQueryHandle_t handle, bool bReturnLongDescription) { }

	public static bool ISteamUGC_SetReturnMetadata(nint instancePtr, UGCQueryHandle_t handle, bool bReturnMetadata) { }

	public static bool ISteamUGC_SetReturnOnlyIDs(nint instancePtr, UGCQueryHandle_t handle, bool bReturnOnlyIDs) { }

	public static bool ISteamUGC_SetReturnPlaytimeStats(nint instancePtr, UGCQueryHandle_t handle, uint unDays) { }

	public static bool ISteamUGC_SetReturnTotalOnly(nint instancePtr, UGCQueryHandle_t handle, bool bReturnTotalOnly) { }

	public static bool ISteamUGC_SetSearchText(nint instancePtr, UGCQueryHandle_t handle, UTF8StringHandle pSearchText) { }

	public static bool ISteamUGC_SetTimeCreatedDateRange(nint instancePtr, UGCQueryHandle_t handle, uint rtStart, uint rtEnd) { }

	public static bool ISteamUGC_SetTimeUpdatedDateRange(nint instancePtr, UGCQueryHandle_t handle, uint rtStart, uint rtEnd) { }

	public static ulong ISteamUGC_SetUserItemVote(nint instancePtr, PublishedFileId_t nPublishedFileID, bool bVoteUp) { }

	public static bool ISteamUGC_ShowWorkshopEULA(nint instancePtr) { }

	public static ulong ISteamUGC_StartItemUpdate(nint instancePtr, AppId_t nConsumerAppId, PublishedFileId_t nPublishedFileID) { }

	public static ulong ISteamUGC_StartPlaytimeTracking(nint instancePtr, out PublishedFileId_t[] pvecPublishedFileID, uint unNumPublishedFileIDs) { }

	public static ulong ISteamUGC_StopPlaytimeTracking(nint instancePtr, out PublishedFileId_t[] pvecPublishedFileID, uint unNumPublishedFileIDs) { }

	public static ulong ISteamUGC_StopPlaytimeTrackingForAllItems(nint instancePtr) { }

	public static ulong ISteamUGC_SubmitItemUpdate(nint instancePtr, UGCUpdateHandle_t handle, UTF8StringHandle pchChangeNote) { }

	public static ulong ISteamUGC_SubscribeItem(nint instancePtr, PublishedFileId_t nPublishedFileID) { }

	public static void ISteamUGC_SuspendDownloads(nint instancePtr, bool bSuspend) { }

	public static ulong ISteamUGC_UnsubscribeItem(nint instancePtr, PublishedFileId_t nPublishedFileID) { }

	public static bool ISteamUGC_UpdateItemPreviewFile(nint instancePtr, UGCUpdateHandle_t handle, uint index, UTF8StringHandle pszPreviewFile) { }

	public static bool ISteamUGC_UpdateItemPreviewVideo(nint instancePtr, UGCUpdateHandle_t handle, uint index, UTF8StringHandle pszVideoID) { }

	public static void ISteamUser_AdvertiseGame(nint instancePtr, CSteamID steamIDGameServer, uint unIPServer, ushort usPortServer) { }

	public static EBeginAuthSessionResult ISteamUser_BeginAuthSession(nint instancePtr, byte[] pAuthTicket, int cbAuthTicket, CSteamID steamID) { }

	public static bool ISteamUser_BIsBehindNAT(nint instancePtr) { }

	public static bool ISteamUser_BIsPhoneIdentifying(nint instancePtr) { }

	public static bool ISteamUser_BIsPhoneRequiringVerification(nint instancePtr) { }

	public static bool ISteamUser_BIsPhoneVerified(nint instancePtr) { }

	public static bool ISteamUser_BIsTwoFactorEnabled(nint instancePtr) { }

	public static bool ISteamUser_BLoggedOn(nint instancePtr) { }

	public static bool ISteamUser_BSetDurationControlOnlineState(nint instancePtr, EDurationControlOnlineState eNewState) { }

	public static void ISteamUser_CancelAuthTicket(nint instancePtr, HAuthTicket hAuthTicket) { }

	public static EVoiceResult ISteamUser_DecompressVoice(nint instancePtr, byte[] pCompressed, uint cbCompressed, byte[] pDestBuffer, uint cbDestBufferSize, out uint nBytesWritten, uint nDesiredSampleRate) { }

	public static void ISteamUser_EndAuthSession(nint instancePtr, CSteamID steamID) { }

	public static uint ISteamUser_GetAuthSessionTicket(nint instancePtr, byte[] pTicket, int cbMaxTicket, out uint pcbTicket, ref SteamNetworkingIdentity pSteamNetworkingIdentity) { }

	public static uint ISteamUser_GetAuthTicketForWebApi(nint instancePtr, UTF8StringHandle pchIdentity) { }

	public static EVoiceResult ISteamUser_GetAvailableVoice(nint instancePtr, out uint pcbCompressed, nint pcbUncompressed_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated) { }

	public static ulong ISteamUser_GetDurationControl(nint instancePtr) { }

	public static bool ISteamUser_GetEncryptedAppTicket(nint instancePtr, byte[] pTicket, int cbMaxTicket, out uint pcbTicket) { }

	public static int ISteamUser_GetGameBadgeLevel(nint instancePtr, int nSeries, bool bFoil) { }

	public static int ISteamUser_GetHSteamUser(nint instancePtr) { }

	public static ulong ISteamUser_GetMarketEligibility(nint instancePtr) { }

	public static int ISteamUser_GetPlayerSteamLevel(nint instancePtr) { }

	public static ulong ISteamUser_GetSteamID(nint instancePtr) { }

	public static bool ISteamUser_GetUserDataFolder(nint instancePtr, nint pchBuffer, int cubBuffer) { }

	public static EVoiceResult ISteamUser_GetVoice(nint instancePtr, bool bWantCompressed, byte[] pDestBuffer, uint cbDestBufferSize, out uint nBytesWritten, bool bWantUncompressed_Deprecated, nint pUncompressedDestBuffer_Deprecated, uint cbUncompressedDestBufferSize_Deprecated, nint nUncompressBytesWritten_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated) { }

	public static uint ISteamUser_GetVoiceOptimalSampleRate(nint instancePtr) { }

	public static int ISteamUser_InitiateGameConnection_DEPRECATED(nint instancePtr, byte[] pAuthBlob, int cbMaxAuthBlob, CSteamID steamIDGameServer, uint unIPServer, ushort usPortServer, bool bSecure) { }

	public static ulong ISteamUser_RequestEncryptedAppTicket(nint instancePtr, byte[] pDataToInclude, int cbDataToInclude) { }

	public static ulong ISteamUser_RequestStoreAuthURL(nint instancePtr, UTF8StringHandle pchRedirectURL) { }

	public static void ISteamUser_StartVoiceRecording(nint instancePtr) { }

	public static void ISteamUser_StopVoiceRecording(nint instancePtr) { }

	public static void ISteamUser_TerminateGameConnection_DEPRECATED(nint instancePtr, uint unIPServer, ushort usPortServer) { }

	public static void ISteamUser_TrackAppUsageEvent(nint instancePtr, CGameID gameID, int eAppUsageEvent, UTF8StringHandle pchExtraInfo) { }

	public static EUserHasLicenseForAppResult ISteamUser_UserHasLicenseForApp(nint instancePtr, CSteamID steamID, AppId_t appID) { }

	public static ulong ISteamUserStats_AttachLeaderboardUGC(nint instancePtr, SteamLeaderboard_t hSteamLeaderboard, UGCHandle_t hUGC) { }

	public static bool ISteamUserStats_ClearAchievement(nint instancePtr, UTF8StringHandle pchName) { }

	public static ulong ISteamUserStats_DownloadLeaderboardEntries(nint instancePtr, SteamLeaderboard_t hSteamLeaderboard, ELeaderboardDataRequest eLeaderboardDataRequest, int nRangeStart, int nRangeEnd) { }

	public static ulong ISteamUserStats_DownloadLeaderboardEntriesForUsers(nint instancePtr, SteamLeaderboard_t hSteamLeaderboard, out CSteamID[] prgUsers, int cUsers) { }

	public static ulong ISteamUserStats_FindLeaderboard(nint instancePtr, UTF8StringHandle pchLeaderboardName) { }

	public static ulong ISteamUserStats_FindOrCreateLeaderboard(nint instancePtr, UTF8StringHandle pchLeaderboardName, ELeaderboardSortMethod eLeaderboardSortMethod, ELeaderboardDisplayType eLeaderboardDisplayType) { }

	public static bool ISteamUserStats_GetAchievement(nint instancePtr, UTF8StringHandle pchName, out bool pbAchieved) { }

	public static bool ISteamUserStats_GetAchievementAchievedPercent(nint instancePtr, UTF8StringHandle pchName, out float pflPercent) { }

	public static bool ISteamUserStats_GetAchievementAndUnlockTime(nint instancePtr, UTF8StringHandle pchName, out bool pbAchieved, out uint punUnlockTime) { }

	public static nint ISteamUserStats_GetAchievementDisplayAttribute(nint instancePtr, UTF8StringHandle pchName, UTF8StringHandle pchKey) { }

	public static int ISteamUserStats_GetAchievementIcon(nint instancePtr, UTF8StringHandle pchName) { }

	public static nint ISteamUserStats_GetAchievementName(nint instancePtr, uint iAchievement) { }

	public static bool ISteamUserStats_GetAchievementProgressLimitsFloat(nint instancePtr, UTF8StringHandle pchName, out float pfMinProgress, out float pfMaxProgress) { }

	public static bool ISteamUserStats_GetAchievementProgressLimitsInt32(nint instancePtr, UTF8StringHandle pchName, out int pnMinProgress, out int pnMaxProgress) { }

	public static bool ISteamUserStats_GetDownloadedLeaderboardEntry(nint instancePtr, SteamLeaderboardEntries_t hSteamLeaderboardEntries, int index, out LeaderboardEntry_t pLeaderboardEntry, out int[] pDetails, int cDetailsMax) { }

	public static bool ISteamUserStats_GetGlobalStatDouble(nint instancePtr, UTF8StringHandle pchStatName, out double pData) { }

	public static int ISteamUserStats_GetGlobalStatHistoryDouble(nint instancePtr, UTF8StringHandle pchStatName, out double[] pData, uint cubData) { }

	public static int ISteamUserStats_GetGlobalStatHistoryInt64(nint instancePtr, UTF8StringHandle pchStatName, out long[] pData, uint cubData) { }

	public static bool ISteamUserStats_GetGlobalStatInt64(nint instancePtr, UTF8StringHandle pchStatName, out long pData) { }

	public static ELeaderboardDisplayType ISteamUserStats_GetLeaderboardDisplayType(nint instancePtr, SteamLeaderboard_t hSteamLeaderboard) { }

	public static int ISteamUserStats_GetLeaderboardEntryCount(nint instancePtr, SteamLeaderboard_t hSteamLeaderboard) { }

	public static nint ISteamUserStats_GetLeaderboardName(nint instancePtr, SteamLeaderboard_t hSteamLeaderboard) { }

	public static ELeaderboardSortMethod ISteamUserStats_GetLeaderboardSortMethod(nint instancePtr, SteamLeaderboard_t hSteamLeaderboard) { }

	public static int ISteamUserStats_GetMostAchievedAchievementInfo(nint instancePtr, nint pchName, uint unNameBufLen, out float pflPercent, out bool pbAchieved) { }

	public static int ISteamUserStats_GetNextMostAchievedAchievementInfo(nint instancePtr, int iIteratorPrevious, nint pchName, uint unNameBufLen, out float pflPercent, out bool pbAchieved) { }

	public static uint ISteamUserStats_GetNumAchievements(nint instancePtr) { }

	public static ulong ISteamUserStats_GetNumberOfCurrentPlayers(nint instancePtr) { }

	public static bool ISteamUserStats_GetStatFloat(nint instancePtr, UTF8StringHandle pchName, out float pData) { }

	public static bool ISteamUserStats_GetStatInt32(nint instancePtr, UTF8StringHandle pchName, out int pData) { }

	public static bool ISteamUserStats_GetUserAchievement(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName, out bool pbAchieved) { }

	public static bool ISteamUserStats_GetUserAchievementAndUnlockTime(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName, out bool pbAchieved, out uint punUnlockTime) { }

	public static bool ISteamUserStats_GetUserStatFloat(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName, out float pData) { }

	public static bool ISteamUserStats_GetUserStatInt32(nint instancePtr, CSteamID steamIDUser, UTF8StringHandle pchName, out int pData) { }

	public static bool ISteamUserStats_IndicateAchievementProgress(nint instancePtr, UTF8StringHandle pchName, uint nCurProgress, uint nMaxProgress) { }

	public static bool ISteamUserStats_RequestCurrentStats(nint instancePtr) { }

	public static ulong ISteamUserStats_RequestGlobalAchievementPercentages(nint instancePtr) { }

	public static ulong ISteamUserStats_RequestGlobalStats(nint instancePtr, int nHistoryDays) { }

	public static ulong ISteamUserStats_RequestUserStats(nint instancePtr, CSteamID steamIDUser) { }

	public static bool ISteamUserStats_ResetAllStats(nint instancePtr, bool bAchievementsToo) { }

	public static bool ISteamUserStats_SetAchievement(nint instancePtr, UTF8StringHandle pchName) { }

	public static bool ISteamUserStats_SetStatFloat(nint instancePtr, UTF8StringHandle pchName, float fData) { }

	public static bool ISteamUserStats_SetStatInt32(nint instancePtr, UTF8StringHandle pchName, int nData) { }

	public static bool ISteamUserStats_StoreStats(nint instancePtr) { }

	public static bool ISteamUserStats_UpdateAvgRateStat(nint instancePtr, UTF8StringHandle pchName, float flCountThisSession, double dSessionLength) { }

	public static ulong ISteamUserStats_UploadLeaderboardScore(nint instancePtr, SteamLeaderboard_t hSteamLeaderboard, ELeaderboardUploadScoreMethod eLeaderboardUploadScoreMethod, int nScore, out int[] pScoreDetails, int cScoreDetailsCount) { }

	public static bool ISteamUtils_BOverlayNeedsPresent(nint instancePtr) { }

	public static ulong ISteamUtils_CheckFileSignature(nint instancePtr, UTF8StringHandle szFileName) { }

	public static bool ISteamUtils_DismissFloatingGamepadTextInput(nint instancePtr) { }

	public static int ISteamUtils_FilterText(nint instancePtr, ETextFilteringContext eContext, CSteamID sourceSteamID, UTF8StringHandle pchInputMessage, nint pchOutFilteredText, uint nByteSizeOutFilteredText) { }

	public static ESteamAPICallFailure ISteamUtils_GetAPICallFailureReason(nint instancePtr, SteamAPICall_t hSteamAPICall) { }

	public static bool ISteamUtils_GetAPICallResult(nint instancePtr, SteamAPICall_t hSteamAPICall, nint pCallback, int cubCallback, int iCallbackExpected, out bool pbFailed) { }

	public static uint ISteamUtils_GetAppID(nint instancePtr) { }

	public static EUniverse ISteamUtils_GetConnectedUniverse(nint instancePtr) { }

	public static byte ISteamUtils_GetCurrentBatteryPower(nint instancePtr) { }

	public static bool ISteamUtils_GetEnteredGamepadTextInput(nint instancePtr, nint pchText, uint cchText) { }

	public static uint ISteamUtils_GetEnteredGamepadTextLength(nint instancePtr) { }

	public static bool ISteamUtils_GetImageRGBA(nint instancePtr, int iImage, byte[] pubDest, int nDestBufferSize) { }

	public static bool ISteamUtils_GetImageSize(nint instancePtr, int iImage, out uint pnWidth, out uint pnHeight) { }

	public static uint ISteamUtils_GetIPCCallCount(nint instancePtr) { }

	public static nint ISteamUtils_GetIPCountry(nint instancePtr) { }

	public static ESteamIPv6ConnectivityState ISteamUtils_GetIPv6ConnectivityState(nint instancePtr, ESteamIPv6ConnectivityProtocol eProtocol) { }

	public static uint ISteamUtils_GetSecondsSinceAppActive(nint instancePtr) { }

	public static uint ISteamUtils_GetSecondsSinceComputerActive(nint instancePtr) { }

	public static uint ISteamUtils_GetServerRealTime(nint instancePtr) { }

	public static nint ISteamUtils_GetSteamUILanguage(nint instancePtr) { }

	public static bool ISteamUtils_InitFilterText(nint instancePtr, uint unFilterOptions) { }

	public static bool ISteamUtils_IsAPICallCompleted(nint instancePtr, SteamAPICall_t hSteamAPICall, out bool pbFailed) { }

	public static bool ISteamUtils_IsOverlayEnabled(nint instancePtr) { }

	public static bool ISteamUtils_IsSteamChinaLauncher(nint instancePtr) { }

	public static bool ISteamUtils_IsSteamInBigPictureMode(nint instancePtr) { }

	public static bool ISteamUtils_IsSteamRunningInVR(nint instancePtr) { }

	public static bool ISteamUtils_IsSteamRunningOnSteamDeck(nint instancePtr) { }

	public static bool ISteamUtils_IsVRHeadsetStreamingEnabled(nint instancePtr) { }

	public static void ISteamUtils_SetGameLauncherMode(nint instancePtr, bool bLauncherMode) { }

	public static void ISteamUtils_SetOverlayNotificationInset(nint instancePtr, int nHorizontalInset, int nVerticalInset) { }

	public static void ISteamUtils_SetOverlayNotificationPosition(nint instancePtr, ENotificationPosition eNotificationPosition) { }

	public static void ISteamUtils_SetVRHeadsetStreamingEnabled(nint instancePtr, bool bEnabled) { }

	public static void ISteamUtils_SetWarningMessageHook(nint instancePtr, SteamAPIWarningMessageHook_t pFunction) { }

	public static bool ISteamUtils_ShowFloatingGamepadTextInput(nint instancePtr, EFloatingGamepadTextInputMode eKeyboardMode, int nTextFieldXPosition, int nTextFieldYPosition, int nTextFieldWidth, int nTextFieldHeight) { }

	public static bool ISteamUtils_ShowGamepadTextInput(nint instancePtr, EGamepadTextInputMode eInputMode, EGamepadTextInputLineMode eLineInputMode, UTF8StringHandle pchDescription, uint unCharMax, UTF8StringHandle pchExistingText) { }

	public static void ISteamUtils_StartVRDashboard(nint instancePtr) { }

	public static void ISteamVideo_GetOPFSettings(nint instancePtr, AppId_t unVideoAppID) { }

	public static bool ISteamVideo_GetOPFStringForApp(nint instancePtr, AppId_t unVideoAppID, nint pchBuffer, ref int pnBufferSize) { }

	public static void ISteamVideo_GetVideoURL(nint instancePtr, AppId_t unVideoAppID) { }

	public static bool ISteamVideo_IsBroadcasting(nint instancePtr, out int pnNumViewers) { }

	public static int SteamAPI_GetHSteamPipe() { }

	public static int SteamAPI_GetHSteamUser() { }

	public static int SteamAPI_GetSteamInstallPath() { }

	public static bool SteamAPI_Init() { }

	public static bool SteamAPI_IsSteamRunning() { }

	public static void SteamAPI_ISteamNetworkingConnectionSignaling_Release(ref ISteamNetworkingConnectionSignaling self) { }

	public static bool SteamAPI_ISteamNetworkingConnectionSignaling_SendSignal(ref ISteamNetworkingConnectionSignaling self, HSteamNetConnection hConn, ref SteamNetConnectionInfo_t info, nint pMsg, int cbMsg) { }

	public static nint SteamAPI_ISteamNetworkingSignalingRecvContext_OnConnectRequest(ref ISteamNetworkingSignalingRecvContext self, HSteamNetConnection hConn, ref SteamNetworkingIdentity identityPeer, int nLocalVirtualPort) { }

	public static void SteamAPI_ISteamNetworkingSignalingRecvContext_SendRejectionSignal(ref ISteamNetworkingSignalingRecvContext self, ref SteamNetworkingIdentity identityPeer, nint pMsg, int cbMsg) { }

	public static void SteamAPI_ManualDispatch_FreeLastCallback(HSteamPipe hSteamPipe) { }

	public static bool SteamAPI_ManualDispatch_GetAPICallResult(HSteamPipe hSteamPipe, SteamAPICall_t hSteamAPICall, nint pCallback, int cubCallback, int iCallbackExpected, out bool pbFailed) { }

	public static bool SteamAPI_ManualDispatch_GetNextCallback(HSteamPipe hSteamPipe, nint pCallbackMsg) { }

	public static void SteamAPI_ManualDispatch_Init() { }

	public static void SteamAPI_ManualDispatch_RunFrame(HSteamPipe hSteamPipe) { }

	public static void SteamAPI_RegisterCallback(nint pCallback, int iCallback) { }

	public static void SteamAPI_RegisterCallResult(nint pCallback, ulong hAPICall) { }

	public static void SteamAPI_ReleaseCurrentThreadMemory() { }

	public static bool SteamAPI_RestartAppIfNecessary(AppId_t unOwnAppID) { }

	public static void SteamAPI_RunCallbacks() { }

	public static void SteamAPI_SetBreakpadAppID(uint unAppID) { }

	public static void SteamAPI_SetMiniDumpComment(UTF8StringHandle pchMsg) { }

	public static void SteamAPI_SetTryCatchCallbacks(bool bTryCatchCallbacks) { }

	public static void SteamAPI_Shutdown() { }

	public static void SteamAPI_SteamNetworkingIdentity_Clear(ref SteamNetworkingIdentity self) { }

	public static ESteamNetworkingFakeIPType SteamAPI_SteamNetworkingIdentity_GetFakeIPType(ref SteamNetworkingIdentity self) { }

	public static nint SteamAPI_SteamNetworkingIdentity_GetGenericBytes(ref SteamNetworkingIdentity self, out int cbLen) { }

	public static nint SteamAPI_SteamNetworkingIdentity_GetGenericString(ref SteamNetworkingIdentity self) { }

	public static nint SteamAPI_SteamNetworkingIdentity_GetIPAddr(ref SteamNetworkingIdentity self) { }

	public static uint SteamAPI_SteamNetworkingIdentity_GetIPv4(ref SteamNetworkingIdentity self) { }

	public static ulong SteamAPI_SteamNetworkingIdentity_GetPSNID(ref SteamNetworkingIdentity self) { }

	public static ulong SteamAPI_SteamNetworkingIdentity_GetStadiaID(ref SteamNetworkingIdentity self) { }

	public static ulong SteamAPI_SteamNetworkingIdentity_GetSteamID(ref SteamNetworkingIdentity self) { }

	public static ulong SteamAPI_SteamNetworkingIdentity_GetSteamID64(ref SteamNetworkingIdentity self) { }

	public static nint SteamAPI_SteamNetworkingIdentity_GetXboxPairwiseID(ref SteamNetworkingIdentity self) { }

	public static bool SteamAPI_SteamNetworkingIdentity_IsEqualTo(ref SteamNetworkingIdentity self, ref SteamNetworkingIdentity x) { }

	public static bool SteamAPI_SteamNetworkingIdentity_IsFakeIP(ref SteamNetworkingIdentity self) { }

	public static bool SteamAPI_SteamNetworkingIdentity_IsInvalid(ref SteamNetworkingIdentity self) { }

	public static bool SteamAPI_SteamNetworkingIdentity_IsLocalHost(ref SteamNetworkingIdentity self) { }

	public static bool SteamAPI_SteamNetworkingIdentity_ParseString(ref SteamNetworkingIdentity self, UTF8StringHandle pszStr) { }

	public static bool SteamAPI_SteamNetworkingIdentity_SetGenericBytes(ref SteamNetworkingIdentity self, out byte[] data, uint cbLen) { }

	public static bool SteamAPI_SteamNetworkingIdentity_SetGenericString(ref SteamNetworkingIdentity self, UTF8StringHandle pszString) { }

	public static nint SteamAPI_SteamNetworkingIdentity_SetIPAddr(ref SteamNetworkingIdentity self, ref SteamNetworkingIPAddr addr) { }

	public static void SteamAPI_SteamNetworkingIdentity_SetIPv4Addr(ref SteamNetworkingIdentity self, uint nIPv4, ushort nPort) { }

	public static void SteamAPI_SteamNetworkingIdentity_SetLocalHost(ref SteamNetworkingIdentity self) { }

	public static void SteamAPI_SteamNetworkingIdentity_SetPSNID(ref SteamNetworkingIdentity self, ulong id) { }

	public static void SteamAPI_SteamNetworkingIdentity_SetStadiaID(ref SteamNetworkingIdentity self, ulong id) { }

	public static void SteamAPI_SteamNetworkingIdentity_SetSteamID(ref SteamNetworkingIdentity self, ulong steamID) { }

	public static void SteamAPI_SteamNetworkingIdentity_SetSteamID64(ref SteamNetworkingIdentity self, ulong steamID) { }

	public static bool SteamAPI_SteamNetworkingIdentity_SetXboxPairwiseID(ref SteamNetworkingIdentity self, UTF8StringHandle pszString) { }

	public static void SteamAPI_SteamNetworkingIdentity_ToString(ref SteamNetworkingIdentity self, nint buf, uint cbBuf) { }

	public static void SteamAPI_SteamNetworkingIPAddr_Clear(ref SteamNetworkingIPAddr self) { }

	public static ESteamNetworkingFakeIPType SteamAPI_SteamNetworkingIPAddr_GetFakeIPType(ref SteamNetworkingIPAddr self) { }

	public static uint SteamAPI_SteamNetworkingIPAddr_GetIPv4(ref SteamNetworkingIPAddr self) { }

	public static bool SteamAPI_SteamNetworkingIPAddr_IsEqualTo(ref SteamNetworkingIPAddr self, ref SteamNetworkingIPAddr x) { }

	public static bool SteamAPI_SteamNetworkingIPAddr_IsFakeIP(ref SteamNetworkingIPAddr self) { }

	public static bool SteamAPI_SteamNetworkingIPAddr_IsIPv4(ref SteamNetworkingIPAddr self) { }

	public static bool SteamAPI_SteamNetworkingIPAddr_IsIPv6AllZeros(ref SteamNetworkingIPAddr self) { }

	public static bool SteamAPI_SteamNetworkingIPAddr_IsLocalHost(ref SteamNetworkingIPAddr self) { }

	public static bool SteamAPI_SteamNetworkingIPAddr_ParseString(ref SteamNetworkingIPAddr self, UTF8StringHandle pszStr) { }

	public static void SteamAPI_SteamNetworkingIPAddr_SetIPv4(ref SteamNetworkingIPAddr self, uint nIP, ushort nPort) { }

	public static void SteamAPI_SteamNetworkingIPAddr_SetIPv6(ref SteamNetworkingIPAddr self, out byte[] ipv6, ushort nPort) { }

	public static void SteamAPI_SteamNetworkingIPAddr_SetIPv6LocalHost(ref SteamNetworkingIPAddr self, ushort nPort) { }

	public static void SteamAPI_SteamNetworkingIPAddr_ToString(ref SteamNetworkingIPAddr self, nint buf, uint cbBuf, bool bWithPort) { }

	public static void SteamAPI_SteamNetworkingMessage_t_Release(nint self) { }

	public static void SteamAPI_UnregisterCallback(nint pCallback) { }

	public static void SteamAPI_UnregisterCallResult(nint pCallback, ulong hAPICall) { }

	public static void SteamAPI_UseBreakpadCrashHandler(UTF8StringHandle pchVersion, UTF8StringHandle pchDate, UTF8StringHandle pchTime, bool bFullMemoryDumps, nint pvContext, nint m_pfnPreMinidumpCallback) { }

	public static void SteamAPI_WriteMiniDump(uint uStructuredExceptionCode, nint pvExceptionInfo, uint uBuildID) { }

	public static nint SteamClient() { }

	public static bool SteamEncryptedAppTicket_BDecryptTicket(out byte[] rgubTicketEncrypted, uint cubTicketEncrypted, out byte[] rgubTicketDecrypted, ref uint pcubTicketDecrypted, byte[] rgubKey, int cubKey) { }

	public static bool SteamEncryptedAppTicket_BIsLicenseBorrowed(out byte[] rgubTicketDecrypted, uint cubTicketDecrypted) { }

	public static bool SteamEncryptedAppTicket_BIsLicenseTemporary(out byte[] rgubTicketDecrypted, uint cubTicketDecrypted) { }

	public static bool SteamEncryptedAppTicket_BIsTicketForApp(out byte[] rgubTicketDecrypted, uint cubTicketDecrypted, AppId_t nAppID) { }

	public static bool SteamEncryptedAppTicket_BIsTicketSigned(out byte[] rgubTicketDecrypted, uint cubTicketDecrypted, out byte[] pubRSAKey, uint cubRSAKey) { }

	public static bool SteamEncryptedAppTicket_BUserIsVacBanned(out byte[] rgubTicketDecrypted, uint cubTicketDecrypted) { }

	public static bool SteamEncryptedAppTicket_BUserOwnsAppInTicket(out byte[] rgubTicketDecrypted, uint cubTicketDecrypted, AppId_t nAppID) { }

	public static uint SteamEncryptedAppTicket_GetTicketAppID(out byte[] rgubTicketDecrypted, uint cubTicketDecrypted) { }

	public static uint SteamEncryptedAppTicket_GetTicketIssueTime(out byte[] rgubTicketDecrypted, uint cubTicketDecrypted) { }

	public static void SteamEncryptedAppTicket_GetTicketSteamID(out byte[] rgubTicketDecrypted, uint cubTicketDecrypted, out CSteamID psteamID) { }

	public static nint SteamEncryptedAppTicket_GetUserVariableData(out byte[] rgubTicketDecrypted, uint cubTicketDecrypted, out uint pcubUserData) { }

	public static bool SteamGameServer_BSecure() { }

	public static int SteamGameServer_GetHSteamPipe() { }

	public static int SteamGameServer_GetHSteamUser() { }

	public static ulong SteamGameServer_GetSteamID() { }

	public static void SteamGameServer_ReleaseCurrentThreadMemory() { }

	public static void SteamGameServer_RunCallbacks() { }

	public static void SteamGameServer_Shutdown() { }

	public static nint SteamGameServerClient() { }

	public static nint SteamInternal_ContextInit(nint pContextInitData) { }

	public static nint SteamInternal_CreateInterface(UTF8StringHandle ver) { }

	public static nint SteamInternal_FindOrCreateGameServerInterface(HSteamUser hSteamUser, UTF8StringHandle pszVersion) { }

	public static nint SteamInternal_FindOrCreateUserInterface(HSteamUser hSteamUser, UTF8StringHandle pszVersion) { }

	public static bool SteamInternal_GameServer_Init(uint unIP, ushort usPort, ushort usGamePort, ushort usQueryPort, EServerMode eServerMode, UTF8StringHandle pchVersionString) { }

}
