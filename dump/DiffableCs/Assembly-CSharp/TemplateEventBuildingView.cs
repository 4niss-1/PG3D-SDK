//Type is in global namespace

internal sealed class TemplateEventBuildingView : PGBehaviour
{
	public sealed class TemplateEventBuildingProgressEntry
	{
		public string name; //Field offset: 0x10
		public List<GameObject> objectList; //Field offset: 0x18

		public TemplateEventBuildingProgressEntry() { }

	}

	internal enum 丄丅丈丛丌不丘丘丛 : int
	{
		None = 0,
		Sequential = 1,
		Accumulative = 2,
		UnlockProgress = 3,
	}

	[CompilerGenerated]
	private sealed class 三一丟丗业丐丑丒丐
	{
		public 上丛丐不丗三世与丑 tag; //Field offset: 0x10
		public 世上丒业丏丅丏丂丑 lockParams; //Field offset: 0x18

		public 三一丟丗业丐丑丒丐() { }

		internal bool 与万丟丆三丌丑三丌(丌丞丂丕丘丌万不丆 x) { }

	}

	[SerializeField]
	private List<TemplateEventBuildingProgressEntry> buildingProgressEntries; //Field offset: 0x50
	[SerializeField]
	private 丄丅丈丛丌不丘丘丛 buildingType; //Field offset: 0x58
	private 一丄与丒丐丌丆万丅 业丁丈丅丑七业丙且; //Field offset: 0x60

	internal 一丄与丒丐丌丆万丅 世丙丄丄丈业不丄丄
	{
		internal get { } //Length: 5
	}

	public TemplateEventBuildingView() { }

	private void OnEnable() { }

	private void 丒丝专下专丐丛丛专() { }

	internal void 丘丅业丅不丑丟丗丟(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专) { }

	internal 一丄与丒丐丌丆万丅 丞丆丝丛丗业丙不丑() { }

}
