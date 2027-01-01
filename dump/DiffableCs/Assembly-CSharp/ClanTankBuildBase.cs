//Type is in global namespace

public class ClanTankBuildBase : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanTankPlaceableItemPoint, bool> <>9__17_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丗世三三七丕丅万丅(ClanTankPlaceableItemPoint x) { }

	}

	[CompilerGenerated]
	private sealed class 世业三三业丟一丆下
	{
		public string category; //Field offset: 0x10
		public string subcategory; //Field offset: 0x18

		public 世业三三业丟一丆下() { }

		internal bool 与且丆丌东世与丗万(ClanTankPlaceableItemPoint x) { }

	}

	public static ClanTankBuildBase instance; //Field offset: 0x0
	public List<ClanTankPlaceableItemPoint> itemPoints; //Field offset: 0x50
	public ClanTankPlaceableItemPoint selectedItemPoint; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丞丄专丅丕丁丝丗丏; //Field offset: 0x60
	public bool clickOnPointEnabled; //Field offset: 0x68
	private 七上丒一丒不上丛七 与丝且下丑一专丟丞; //Field offset: 0x70
	private readonly List<ClanTankEquipInfo> 三三丂丕一丄丌一丝; //Field offset: 0x78

	internal event Action 丞丄专丅丕丁丝丗丏
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public ClanTankBuildBase() { }

	private void Awake() { }

	[ContextMenu("CollectItemPints")]
	public void CollectItemPints() { }

	public ClanTankPlaceableItemPoint GetNearestPlaceableItemPoint(Vector3 专丛丝与世世下业丅) { }

	public ClanTankPlaceableItemPoint GetPlaceablePointById(int 与一东专丐丑七不丟) { }

	private void OnDestroy() { }

	public void OnSelectItemPoint(ClanTankPlaceableItemPoint 世上丗专丁丝丙丏丛) { }

	private void Start() { }

	public void UpdateView() { }

	internal void 丅丐丟上丅丂且不丗(List<ClanTankEquipInfo> 七上业丄丙七三丏下) { }

	[CompilerGenerated]
	internal void 丅业七且丄丘丂丌三(Action 丁丗世下七丒丑丏丒) { }

	private void 不丌丏丝东丕丛与丙() { }

	private void 与丕丑东丌丂丝东上(string 万下专三丟丗与丒丗, string 丛世三丙东专丒一丝) { }

	private void 丑丐世上丅上东丗丈() { }

	[CompilerGenerated]
	internal void 丕丐丑世丕专丄世三(Action 丁丗世下七丒丑丏丒) { }

	private void 丘一东丝世东丘丗丕() { }

	private void 东不一丆上丐丌丌丟(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	private void 丟丝丄且下丛且业丐(int 丕丘丆丛丁丛下丈丄) { }

}
