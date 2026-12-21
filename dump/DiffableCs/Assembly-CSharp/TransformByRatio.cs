//Type is in global namespace

internal sealed class TransformByRatio : PGBehaviour
{
	private struct RatioSettings
	{
		public 东丐丐世丅上丐丒丌 aspectRatio; //Field offset: 0x0
		public Vector3 position; //Field offset: 0x4

	}

	[CompilerGenerated]
	private sealed class 丅丗七丁丏三丂丏丕
	{
		public 东丐丐世丅上丐丒丌 ratio; //Field offset: 0x10

		public 丅丗七丁丏三丂丏丕() { }

		internal bool 上丆万丕丄不三丕三(RatioSettings x) { }

		internal bool 丘丏且三业下丄专丅(RatioSettings x) { }

	}

	[SerializeField]
	private List<RatioSettings> _settings; //Field offset: 0x50

	public TransformByRatio() { }

	private void OnEnable() { }

}
