namespace ExitGames.UtilityScripts;

public class PlayerRoomIndexing : PunBehaviour
{
	internal sealed class RoomIndexingChanged : MulticastDelegate
	{

		public RoomIndexingChanged(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	public static PlayerRoomIndexing instance; //Field offset: 0x0
	public const string RoomPlayerIndexedProp; //Field offset: 0x0
	public RoomIndexingChanged OnRoomIndexingChanged; //Field offset: 0x28
	private Int32[] _playerIds; //Field offset: 0x30
	private object _indexes; //Field offset: 0x38
	private Dictionary<Int32, Int32> _indexesLUT; //Field offset: 0x40
	private List<Boolean> _indexesPool; //Field offset: 0x48
	private 万不丝丐丝丘丈且丌 _p; //Field offset: 0x50

	public Int32[] PlayerIds
	{
		 get { } //Length: 5
	}

	public PlayerRoomIndexing() { }

	private void AssignIndex(万不丝丐丝丘丈且丌 player) { }

	public void Awake() { }

	public Int32[] get_PlayerIds() { }

	public int GetRoomIndex(万不丝丐丝丘丈且丌 player) { }

	public virtual void OnJoinedRoom() { }

	public virtual void OnLeftRoom() { }

	public virtual void OnMasterClientSwitched(万不丝丐丝丘丈且丌 newMasterClient) { }

	public virtual void OnPhotonCustomRoomPropertiesChanged(Hashtable propertiesThatChanged) { }

	public virtual void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 newPlayer) { }

	public virtual void OnPhotonPlayerDisconnected(万不丝丐丝丘丈且丌 otherPlayer) { }

	private void RefreshData() { }

	private void SanitizeIndexing(bool forceIndexing = false) { }

	private void UnAssignIndex(万不丝丐丝丘丈且丌 player) { }

}
