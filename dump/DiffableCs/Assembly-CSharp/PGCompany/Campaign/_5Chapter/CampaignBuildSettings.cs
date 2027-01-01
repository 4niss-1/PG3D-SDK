namespace PGCompany.Campaign._5Chapter;

[CreateAssetMenu(fileName = "CampaignBuildSettings", menuName = "ScriptableObjects/CampaignBuildSettings")]
public class CampaignBuildSettings : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CampaignBuildingData, int> <>9__1_1; //Field offset: 0x8
		public static Func<CampaignBuildingData, int> <>9__2_1; //Field offset: 0x10
		public static Func<CampaignBuildDifficultyGroup, bool> <>9__6_0; //Field offset: 0x18
		public static Func<CampaignBuildDifficultyGroup, 丗丈丞丁丕丈丌不丅> <>9__6_1; //Field offset: 0x20
		public static Comparison<CampaignBuildingData> <>9__7_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal 丗丈丞丁丕丈丌不丅 丁丑丈与丏丘世东丆(CampaignBuildDifficultyGroup x) { }

		internal int 丂丑丐丄丌丏丘一丁(CampaignBuildingData b) { }

		internal int 且一丗与三丄丏丑丝(CampaignBuildingData x) { }

		internal int 世丏东上丕丗丟丙丏(CampaignBuildingData left, CampaignBuildingData right) { }

		internal bool 丘三丗万丟丙与丘丐(CampaignBuildDifficultyGroup x) { }

	}

	[CompilerGenerated]
	private sealed class 丂丟丌丏三丈丈丌业
	{
		public 与丘丕丂丙不丒丆上 buildType; //Field offset: 0x10
		public int currentLevel; //Field offset: 0x14

		public 丂丟丌丏三丈丈丌业() { }

		internal bool 不丁丑东不丒丌世丘(CampaignBuildingData b) { }

	}

	[CompilerGenerated]
	private sealed class 丙下且七丞一丛丏丄
	{
		public int difficultyIndex; //Field offset: 0x10

		public 丙下且七丞一丛丏丄() { }

		internal bool 丝三业下丈丐丌丗丗(CampaignBuildDifficultyGroup x) { }

	}

	[CompilerGenerated]
	private sealed class 丞且上丒丐丒丄丗下
	{
		public 与丘丕丂丙不丒丆上 buildType; //Field offset: 0x10

		public 丞且上丒丐丒丄丗下() { }

		internal bool 不丑与丞下且丕丗丛(CampaignBuildingData x) { }

	}

	public List<CampaignBuildDifficultyGroup> DifficultyGroups; //Field offset: 0x18

	public CampaignBuildSettings() { }

	public bool 一专丛丌万丛且丘丈(与丘丕丂丙不丒丆上 三丂专丝万丘丌上丛, int 与一下业丄专丆下下, out CampaignBuildingData 世丑与丒世万丘丏丁) { }

	public int 七一丌一丈丙且三丈(与丘丕丂丙不丒丆上 三丂专丝万丘丌上丛) { }

	private void 三三三万丗且丝丞丌() { }

	private static int 不且专丄丐专丂七丅() { }

	private static void 丐丟丈丑丆七与丗丐(List<CampaignBuildingData> 丞一与丐丏丕丏专万) { }

	public List<CampaignBuildingData> 丑丟东丁丘且下丒丁(int 世丁丏丄业丒丙与丐) { }

	public List<CampaignBuildingData> 丒且丄丛丏业万东三() { }

}
