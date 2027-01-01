namespace ExitGames.Client.Photon.Chat;

public class ChatPeer : PhotonPeer
{
	public const string NameServerHost; //Field offset: 0x0
	public const string NameServerHttp; //Field offset: 0x0
	private static readonly Dictionary<ConnectionProtocol, int> ProtocolToNameServerPort; //Field offset: 0x0

	internal virtual bool IsProtocolSecure
	{
		 get { } //Length: 21
	}

	public string NameServerAddress
	{
		 get { } //Length: 404
	}

	private static ChatPeer() { }

	public ChatPeer(IPhotonPeerListener listener, ConnectionProtocol protocol) { }

	public bool AuthenticateOnNameServer(string appId, string appVersion, string region, AuthenticationValues authValues) { }

	[Conditional("UNITY")]
	private void ConfigUnitySockets() { }

	public bool Connect() { }

	internal virtual bool get_IsProtocolSecure() { }

	public string get_NameServerAddress() { }

	private string GetNameServerAddress() { }

}
