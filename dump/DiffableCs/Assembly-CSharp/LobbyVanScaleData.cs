//Type is in global namespace

[CreateAssetMenu(fileName = "LobbyVanScaleData", menuName = "Rilisoft/SO/LobbyVanScaleData")]
internal sealed class LobbyVanScaleData : ScriptableObject
{
	internal sealed class LobbyDataEntry
	{
		[SerializeField]
		internal string lobbyName; //Field offset: 0x10
		[Header("Default Scale")]
		[SerializeField]
		internal Vector3 defaultVanScale; //Field offset: 0x18
		[SerializeField]
		internal Vector3 defaultHeaderScale; //Field offset: 0x24
		[SerializeField]
		private List<VanDataEntry> vanOverrides; //Field offset: 0x30
		private Dictionary<string, VanDataEntry> _vanOverridesDict; //Field offset: 0x38

		internal Dictionary<string, VanDataEntry> VanOverridesDict
		{
			 get { } //Length: 43
		}

		public LobbyDataEntry() { }

		internal Dictionary<string, VanDataEntry> get_VanOverridesDict() { }

		internal void 七万丒丈与丗丅不上() { }

	}

	internal sealed class VanDataEntry
	{
		[SerializeField]
		internal string vanName; //Field offset: 0x10
		[Header("Override Scale")]
		[SerializeField]
		internal Vector3 vanScale; //Field offset: 0x18
		[SerializeField]
		internal Vector3 headerScale; //Field offset: 0x24
		[Header("Override Offset")]
		[SerializeField]
		internal Vector3 vanOffset; //Field offset: 0x30
		[SerializeField]
		internal Vector3 headerOffset; //Field offset: 0x3C

		public VanDataEntry() { }

	}

	private static LobbyVanScaleData _instance; //Field offset: 0x0
	[SerializeField]
	private List<LobbyDataEntry> scaleData; //Field offset: 0x18
	private Dictionary<string, LobbyDataEntry> _scaleDataDict; //Field offset: 0x20

	internal static LobbyVanScaleData Instance
	{
		 get { } //Length: 206
	}

	internal Dictionary<string, LobbyDataEntry> ScaleDataDict
	{
		 get { } //Length: 43
	}

	public LobbyVanScaleData() { }

	internal static LobbyVanScaleData get_Instance() { }

	internal Dictionary<string, LobbyDataEntry> get_ScaleDataDict() { }

	private void 七万丒丈与丗丅不上() { }

	internal static Vector3 丄丈丂丏丗丝丞东专(string 丙丝丄上丝丞上丗丌, string 不上丝东丒丆丘丛丌) { }

	internal static Vector3 丆七丆丐一丙丁丛业(string 丙丝丄上丝丞上丗丌, string 不上丝东丒丆丘丛丌) { }

	internal static Vector3 万七丄丏丞与与世上(string 丙丝丄上丝丞上丗丌, string 不上丝东丒丆丘丛丌) { }

	internal static Vector3 丗专下七丏丘丟丙专(string 丙丝丄上丝丞上丗丌, string 不上丝东丒丆丘丛丌) { }

}
