namespace PGCompany.Campaign._5Chapter;

public class CampaignBuildAreaLabel : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UILabel> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 万丛丄上专丌丕丛丞(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丅业丈丞丁丗丗万丅
	{
		public int count; //Field offset: 0x10
		public int needCount; //Field offset: 0x14

		public 丅业丈丞丁丗丗万丅() { }

		internal void 一与世专丆东上丄专(UILabel x) { }

		internal void 丟七丛上丌丁丏与上(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 三一丟丗业丐丑丒丐
	{
		public string nameKey; //Field offset: 0x10

		public 三一丟丗业丐丑丒丐() { }

		internal void 丟专业业丏不三丙七(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丝七与与丟丟丝丕丟
	{
		public string levelName; //Field offset: 0x10
		public int level; //Field offset: 0x18

		public 丝七与与丟丟丝丕丟() { }

		internal void 丕丏且丒丄下上丑丘(UILabel x) { }

	}

	[SerializeField]
	private GameObject attackLabels; //Field offset: 0x50
	[SerializeField]
	private GameObject defenseLabels; //Field offset: 0x58
	[SerializeField]
	private List<UILabel> resourcesCount; //Field offset: 0x60
	[SerializeField]
	private List<UILabel> needResourcesCount; //Field offset: 0x68
	[SerializeField]
	private List<UILabel> currentLevel; //Field offset: 0x70
	[SerializeField]
	private List<UILabel> maxLevel; //Field offset: 0x78
	[SerializeField]
	private List<UILabel> buildingName; //Field offset: 0x80
	[SerializeField]
	private string levelKey; //Field offset: 0x88

	public CampaignBuildAreaLabel() { }

	public void SetMaxLevel() { }

	public void Setup(丄丄丅丑专丕万丂一 丈与丄丂业丅丞不一, string 丈专丕丙上东丐世丁) { }

	public void UpdateLevel(int 丈丐丑丌丕丒丏丂与) { }

	public void UpdateResourcesCount(int 世丟下丝万丆丂且与, int 上万不丞世丕丘丛丞) { }

}
