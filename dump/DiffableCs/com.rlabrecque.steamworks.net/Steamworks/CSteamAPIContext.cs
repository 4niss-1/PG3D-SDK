namespace Steamworks;

internal static class CSteamAPIContext
{
	private static nint m_pSteamClient; //Field offset: 0x0
	private static nint m_pSteamUser; //Field offset: 0x8
	private static nint m_pSteamFriends; //Field offset: 0x10
	private static nint m_pSteamUtils; //Field offset: 0x18
	private static nint m_pSteamMatchmaking; //Field offset: 0x20
	private static nint m_pSteamUserStats; //Field offset: 0x28
	private static nint m_pSteamApps; //Field offset: 0x30
	private static nint m_pSteamMatchmakingServers; //Field offset: 0x38
	private static nint m_pSteamNetworking; //Field offset: 0x40
	private static nint m_pSteamRemoteStorage; //Field offset: 0x48
	private static nint m_pSteamScreenshots; //Field offset: 0x50
	private static nint m_pSteamGameSearch; //Field offset: 0x58
	private static nint m_pSteamHTTP; //Field offset: 0x60
	private static nint m_pController; //Field offset: 0x68
	private static nint m_pSteamUGC; //Field offset: 0x70
	private static nint m_pSteamAppList; //Field offset: 0x78
	private static nint m_pSteamMusic; //Field offset: 0x80
	private static nint m_pSteamMusicRemote; //Field offset: 0x88
	private static nint m_pSteamHTMLSurface; //Field offset: 0x90
	private static nint m_pSteamInventory; //Field offset: 0x98
	private static nint m_pSteamVideo; //Field offset: 0xA0
	private static nint m_pSteamParentalSettings; //Field offset: 0xA8
	private static nint m_pSteamInput; //Field offset: 0xB0
	private static nint m_pSteamParties; //Field offset: 0xB8
	private static nint m_pSteamRemotePlay; //Field offset: 0xC0
	private static nint m_pSteamNetworkingUtils; //Field offset: 0xC8
	private static nint m_pSteamNetworkingSockets; //Field offset: 0xD0
	private static nint m_pSteamNetworkingMessages; //Field offset: 0xD8

	internal static void Clear() { }

	internal static nint GetSteamAppList() { }

	internal static nint GetSteamApps() { }

	internal static nint GetSteamClient() { }

	internal static nint GetSteamController() { }

	internal static nint GetSteamFriends() { }

	internal static nint GetSteamGameSearch() { }

	internal static nint GetSteamHTMLSurface() { }

	internal static nint GetSteamHTTP() { }

	internal static nint GetSteamInput() { }

	internal static nint GetSteamInventory() { }

	internal static nint GetSteamMatchmaking() { }

	internal static nint GetSteamMatchmakingServers() { }

	internal static nint GetSteamMusic() { }

	internal static nint GetSteamMusicRemote() { }

	internal static nint GetSteamNetworking() { }

	internal static nint GetSteamNetworkingMessages() { }

	internal static nint GetSteamNetworkingSockets() { }

	internal static nint GetSteamNetworkingUtils() { }

	internal static nint GetSteamParentalSettings() { }

	internal static nint GetSteamParties() { }

	internal static nint GetSteamRemotePlay() { }

	internal static nint GetSteamRemoteStorage() { }

	internal static nint GetSteamScreenshots() { }

	internal static nint GetSteamUGC() { }

	internal static nint GetSteamUser() { }

	internal static nint GetSteamUserStats() { }

	internal static nint GetSteamUtils() { }

	internal static nint GetSteamVideo() { }

	internal static bool Init() { }

}
