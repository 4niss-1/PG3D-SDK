//Type is in global namespace

public class ConnectAndJoinRandom : MonoBehaviour
{
	public bool AutoConnect; //Field offset: 0x28
	public byte Version; //Field offset: 0x29
	private bool 丗丞丘丆下且不丒上; //Field offset: 0x2A

	public ConnectAndJoinRandom() { }

	public virtual void OnConnectedToMaster() { }

	public virtual void OnFailedToConnectToPhoton(DisconnectCause 丞丅丞丞且丛东七丝) { }

	public virtual void OnJoinedLobby() { }

	public void OnJoinedRoom() { }

	public virtual void OnPhotonRandomJoinFailed() { }

	public virtual void Start() { }

	public virtual void Update() { }

}
