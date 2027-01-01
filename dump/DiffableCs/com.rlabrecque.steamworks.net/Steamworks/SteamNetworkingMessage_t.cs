namespace Steamworks;

public struct SteamNetworkingMessage_t
{
	public nint m_pData; //Field offset: 0x0
	public int m_cbSize; //Field offset: 0x8
	public HSteamNetConnection m_conn; //Field offset: 0xC
	public SteamNetworkingIdentity m_identityPeer; //Field offset: 0x10
	public long m_nConnUserData; //Field offset: 0x20
	public SteamNetworkingMicroseconds m_usecTimeReceived; //Field offset: 0x28
	public long m_nMessageNumber; //Field offset: 0x30
	public nint m_pfnFreeData; //Field offset: 0x38
	internal nint m_pfnRelease; //Field offset: 0x40
	public int m_nChannel; //Field offset: 0x48
	public int m_nFlags; //Field offset: 0x4C
	public long m_nUserData; //Field offset: 0x50
	public ushort m_idxLane; //Field offset: 0x58
	public ushort _pad1__; //Field offset: 0x5A

	public static SteamNetworkingMessage_t FromIntPtr(nint pointer) { }

	public static void Release(nint pointer) { }

	public void Release() { }

}
