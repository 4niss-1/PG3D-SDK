//Type is in global namespace

public class ClanTankBuildBase : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanTankPlaceableItemPoint, Boolean> <>9__17_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 下专丑下一丑丞上东(ClanTankPlaceableItemPoint x) { }

	}

	[CompilerGenerated]
	private sealed class 丞下丌世业丂丄丙丑
	{
		public string category; //Field offset: 0x10
		public string subcategory; //Field offset: 0x18

		public 丞下丌世业丂丄丙丑() { }

		internal bool 丞丛丕丆专且丅上丏(ClanTankPlaceableItemPoint x) { }

	}

	public static ClanTankBuildBase instance; //Field offset: 0x0
	public List<ClanTankPlaceableItemPoint> itemPoints; //Field offset: 0x50
	public ClanTankPlaceableItemPoint selectedItemPoint; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丗上丑万一一丄上丟; //Field offset: 0x60
	public bool clickOnPointEnabled; //Field offset: 0x68
	private 三丑丏丑丕丅丕与不 业丗与东丁丞丗一与; //Field offset: 0x70
	private readonly List<ClanTankEquipInfo> 且万丟三丗丐丙丑下; //Field offset: 0x78

	internal event Action 丗上丑万一一丄上丟
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public ClanTankBuildBase() { }

	private void Awake() { }

	[ContextMenu("CollectItemPints")]
	public void CollectItemPints() { }

	public ClanTankPlaceableItemPoint GetNearestPlaceableItemPoint(Vector3 丅业丘丝丂且世丘下) { }

	public ClanTankPlaceableItemPoint GetPlaceablePointById(int 丄丂丞世专上丏业丌) { }

	private void OnDestroy() { }

	public void OnSelectItemPoint(ClanTankPlaceableItemPoint 且东丏丆丛丌与业万) { }

	private void Start() { }

	public void UpdateView() { }

	private void 丂丂下丆丟丈七万上() { }

	[CompilerGenerated]
	internal void 七丟丁丄专下丙丄万(Action 丒丂丐丘丂三丅丐丕) { }

	private void 万丕丁专七丐丞丈丌() { }

	private void 丈丆丄丈三丈丒三上(PlaceableItemSettings 业丏丆丐三七丗丑丌) { }

	private void 不丁丗丈丑丕万丝丏(string 丌丌下一丒不丒丌业, string 三一丗与丒丘丞东丁) { }

	[CompilerGenerated]
	internal void 不七丅专专七万丝且(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 丕丑丛不丏丑不丆丌(List<ClanTankEquipInfo> 业丑丞世丝丟丞丂丕) { }

	private void 世丐丑三丛世丛丈下() { }

	private void 丞东不丑丒丄上世且(int 丈丐丑丌丕丒丏丂与) { }

}
