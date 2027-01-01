namespace ExitGames.UtilityScripts;

public class PlayerRoomIndexing : PunBehaviour
{
	public delegate RoomIndexingChanged
	{

		public RoomIndexingChanged(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke() { }

	}

	public static PlayerRoomIndexing instance; //Field offset: 0x0
	public const string RoomPlayerIndexedProp; //Field offset: 0x0
	public RoomIndexingChanged OnRoomIndexingChanged; //Field offset: 0x28
	private int[] _playerIds; //Field offset: 0x30
	private object _indexes; //Field offset: 0x38
	private Dictionary<int, int> _indexesLUT; //Field offset: 0x40
	private List<bool> _indexesPool; //Field offset: 0x48
	private 东丌不丁万万万丒七 _p; //Field offset: 0x50

	public int[] PlayerIds
	{
		 get { } //Length: 5
	}

	public PlayerRoomIndexing() { }

	private void AssignIndex(东丌不丁万万万丒七 player) { }

	public void Awake() { }

	public int[] get_PlayerIds() { }

	public int GetRoomIndex(东丌不丁万万万丒七 player) { }

	public override void OnJoinedRoom() { }

	public override void OnLeftRoom() { }

	public override void OnMasterClientSwitched(东丌不丁万万万丒七 newMasterClient) { }

	public override void OnPhotonCustomRoomPropertiesChanged(Hashtable propertiesThatChanged) { }

	public override void OnPhotonPlayerConnected(东丌不丁万万万丒七 newPlayer) { }

	public override void OnPhotonPlayerDisconnected(东丌不丁万万万丒七 otherPlayer) { }

	private void RefreshData() { }

	private void SanitizeIndexing(bool forceIndexing = false) { }

	private void UnAssignIndex(东丌不丁万万万丒七 player) { }

}
