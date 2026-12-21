//Type is in global namespace

[CreateAssetMenu(fileName = "LobbyVanScaleData", menuName = "Rilisoft/SO/LobbyVanScaleData")]
internal sealed class LobbyVanScaleData : ScriptableObject
{
	public sealed class LobbyDataEntry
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
		private Dictionary<String, VanDataEntry> _vanOverridesDict; //Field offset: 0x38

		internal Dictionary<String, VanDataEntry> VanOverridesDict
		{
			internal get { } //Length: 43
		}

		public LobbyDataEntry() { }

		internal Dictionary<String, VanDataEntry> get_VanOverridesDict() { }

		internal void 丄丁一丒一丅业丝丒() { }

	}

	public sealed class VanDataEntry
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
	private Dictionary<String, LobbyDataEntry> _scaleDataDict; //Field offset: 0x20

	internal static LobbyVanScaleData Instance
	{
		internal get { } //Length: 206
	}

	internal Dictionary<String, LobbyDataEntry> ScaleDataDict
	{
		internal get { } //Length: 43
	}

	public LobbyVanScaleData() { }

	internal static LobbyVanScaleData get_Instance() { }

	internal Dictionary<String, LobbyDataEntry> get_ScaleDataDict() { }

	private void 丄丁一丒一丅业丝丒() { }

	internal static Vector3 不下丂丂丟丙世下丌(string 丙不一东丌丙丆下七, string 下丙丕丟丂丅丏丒丐) { }

	internal static Vector3 丘业丙三丂世丞丛丒(string 丙不一东丌丙丆下七, string 下丙丕丟丂丅丏丒丐) { }

	internal static Vector3 业丒丑丞丑丐丆丐丅(string 丙不一东丌丙丆下七, string 下丙丕丟丂丅丏丒丐) { }

	internal static Vector3 丝三与丙丞丄七丝与(string 丙不一东丌丙丆下七, string 下丙丕丟丂丅丏丒丐) { }

}
