namespace Steamworks;

internal static class CSteamGameServerAPIContext
{
	private static nint m_pSteamClient; //Field offset: 0x0
	private static nint m_pSteamGameServer; //Field offset: 0x8
	private static nint m_pSteamUtils; //Field offset: 0x10
	private static nint m_pSteamNetworking; //Field offset: 0x18
	private static nint m_pSteamGameServerStats; //Field offset: 0x20
	private static nint m_pSteamHTTP; //Field offset: 0x28
	private static nint m_pSteamInventory; //Field offset: 0x30
	private static nint m_pSteamUGC; //Field offset: 0x38
	private static nint m_pSteamNetworkingUtils; //Field offset: 0x40
	private static nint m_pSteamNetworkingSockets; //Field offset: 0x48
	private static nint m_pSteamNetworkingMessages; //Field offset: 0x50

	internal static void Clear() { }

	internal static nint GetSteamClient() { }

	internal static nint GetSteamGameServer() { }

	internal static nint GetSteamGameServerStats() { }

	internal static nint GetSteamHTTP() { }

	internal static nint GetSteamInventory() { }

	internal static nint GetSteamNetworking() { }

	internal static nint GetSteamNetworkingMessages() { }

	internal static nint GetSteamNetworkingSockets() { }

	internal static nint GetSteamNetworkingUtils() { }

	internal static nint GetSteamUGC() { }

	internal static nint GetSteamUtils() { }

	internal static bool Init() { }

}
