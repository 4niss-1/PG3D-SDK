//Type is in global namespace

internal sealed class TransformByRatio : PGBehaviour
{
	private struct RatioSettings
	{
		public 丁下丙下丏丒丏丑丗 aspectRatio; //Field offset: 0x0
		public Vector3 position; //Field offset: 0x4

	}

	[CompilerGenerated]
	private sealed class 丞且上丒丐丒丄丗下
	{
		public 丁下丙下丏丒丏丑丗 ratio; //Field offset: 0x10

		public 丞且上丒丐丒丄丗下() { }

		internal bool 万东丆上丆三丒丆丁(RatioSettings x) { }

		internal bool 丛七世丌丛专万三丏(RatioSettings x) { }

	}

	[SerializeField]
	private List<RatioSettings> _settings; //Field offset: 0x50

	public TransformByRatio() { }

	private void OnEnable() { }

}
