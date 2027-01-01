//Type is in global namespace

internal sealed class TemplateEventBuildingView : PGBehaviour
{
	internal sealed class TemplateEventBuildingProgressEntry
	{
		public string name; //Field offset: 0x10
		public List<GameObject> objectList; //Field offset: 0x18

		public TemplateEventBuildingProgressEntry() { }

	}

	public enum 丐东丁专丕丏上丞丄
	{
		None = 0,
		Sequential = 1,
		Accumulative = 2,
		UnlockProgress = 3,
	}

	[CompilerGenerated]
	private sealed class 丒一丁万万丐丟丕丟
	{
		public 丒丒下东上业丄丌不 tag; //Field offset: 0x10
		public 专丞专丐丙上丗上丑 lockParams; //Field offset: 0x18

		public 丒一丁万万丐丟丕丟() { }

		internal bool 业七世丝丐丄丈且且(与专丙七东且丞丐东 x) { }

	}

	[SerializeField]
	private List<TemplateEventBuildingProgressEntry> buildingProgressEntries; //Field offset: 0x50
	[SerializeField]
	private 丐东丁专丕丏上丞丄 buildingType; //Field offset: 0x58
	private 专世世丛丁丘丞丂丐 下且丒丈丕丑丆丝万; //Field offset: 0x60

	internal 专世世丛丁丘丞丂丐 东丐丄丂七丘丛丝丏
	{
		 get { } //Length: 5
	}

	public TemplateEventBuildingView() { }

	private void OnEnable() { }

	internal void 丅丞与业世七丂万丂(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙) { }

	private void 丆一专丝丒丗丄世一() { }

	internal 专世世丛丁丘丞丂丐 丙丌丁丐与丄丘丘一() { }

}
