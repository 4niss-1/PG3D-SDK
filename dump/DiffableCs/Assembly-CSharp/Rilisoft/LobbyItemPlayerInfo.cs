namespace Rilisoft;

public class LobbyItemPlayerInfo : ISerializationCallbackReceiver
{
	private 丝且世丝丐业丏丂丟 _craftStarted; //Field offset: 0x10
	[SerializeField]
	private long CraftStarted; //Field offset: 0x18
	[SerializeField]
	public string InfoId; //Field offset: 0x20
	[SerializeField]
	public bool IsCrafted; //Field offset: 0x28
	[SerializeField]
	public bool IsCraftedAndNotShown; //Field offset: 0x29
	[SerializeField]
	public bool IsEquiped; //Field offset: 0x2A
	[FormerlySerializedAs("IsNew")]
	[Obsolete("Используй свойтво!!!")]
	[SerializeField]
	private bool _isNew; //Field offset: 0x2B
	[SerializeField]
	public List<LobbyItemPlayerLockerInfo> Lockers; //Field offset: 0x30

	public int CraftStartedTime
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public bool isNew
	{
		 get { } //Length: 5
		 set { } //Length: 115
	}

	public LobbyItemPlayerInfo() { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	public int get_CraftStartedTime() { }

	public bool get_isNew() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public void set_CraftStartedTime(int 丁丗世下七丒丑丏丒) { }

	public void set_isNew(bool 丁丗世下七丒丑丏丒) { }

	public void 丕丘七不丏业丘丕世(LobbyItemPlayerInfo 下丛一世丛不七世丙) { }

}
