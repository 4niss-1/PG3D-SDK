namespace Photon;

public class PunBehaviour : MonoBehaviour, 下丆丑业丅与丏丘专
{

	public PunBehaviour() { }

	public virtual void OnConnectedToMaster() { }

	public virtual void OnConnectedToPhoton() { }

	public virtual void OnConnectionFail(DisconnectCause cause) { }

	public virtual void OnCreatedRoom() { }

	public virtual void OnCustomAuthenticationFailed(string debugMessage) { }

	public virtual void OnCustomAuthenticationResponse(Dictionary<string, object> data) { }

	public virtual void OnDisconnectedFromPhoton() { }

	public virtual void OnFailedToConnectToPhoton(DisconnectCause cause) { }

	public virtual void OnJoinedLobby() { }

	public virtual void OnJoinedRoom() { }

	public virtual void OnLeftLobby() { }

	public virtual void OnLeftRoom() { }

	public virtual void OnLobbyStatisticsUpdate() { }

	public virtual void OnMasterClientSwitched(东丌不丁万万万丒七 newMasterClient) { }

	public virtual void OnOwnershipRequest(object[] viewAndPlayer) { }

	public virtual void OnOwnershipTransfered(object[] viewAndPlayers) { }

	public virtual void OnPhotonCreateRoomFailed(object[] codeAndMsg) { }

	public virtual void OnPhotonCustomRoomPropertiesChanged(Hashtable propertiesThatChanged) { }

	public virtual void OnPhotonInstantiate(丆一三丑丞业专丈丒 info) { }

	public virtual void OnPhotonJoinRoomFailed(object[] codeAndMsg) { }

	public virtual void OnPhotonMaxCccuReached() { }

	public virtual void OnPhotonPlayerActivityChanged(东丌不丁万万万丒七 otherPlayer) { }

	public virtual void OnPhotonPlayerConnected(东丌不丁万万万丒七 newPlayer) { }

	public virtual void OnPhotonPlayerDisconnected(东丌不丁万万万丒七 otherPlayer) { }

	public virtual void OnPhotonPlayerPropertiesChanged(object[] playerAndUpdatedProps) { }

	public virtual void OnPhotonRandomJoinFailed(object[] codeAndMsg) { }

	public virtual void OnReceivedRoomListUpdate() { }

	public virtual void OnUpdatedFriendList() { }

	public virtual void OnWebRpcResponse(OperationResponse response) { }

}
