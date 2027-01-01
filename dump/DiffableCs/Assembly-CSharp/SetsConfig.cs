//Type is in global namespace

[CreateAssetMenu(fileName = "SetsConfig", menuName = "ScriptableObjects/SetsConfig", order = 2)]
internal sealed class SetsConfig : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SetsSettings, float> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float 丝万与丄丌三丌丌丐(SetsSettings x) { }

	}

	private static SetsConfig _instance; //Field offset: 0x0
	[SerializeField]
	internal List<SetsSettings> listSetSettings; //Field offset: 0x18
	[SerializeField]
	internal Dictionary<string, SetsSettings> dictionarySetSettings; //Field offset: 0x20

	internal static SetsConfig Instance
	{
		 get { } //Length: 383
	}

	public SetsConfig() { }

	internal static SetsConfig get_Instance() { }

	private void 七万丒丈与丗丅不上() { }

	public void 丆丞万万专丗丙丄三() { }

	public void 下一三丑丟丝丄不丗() { }

}
