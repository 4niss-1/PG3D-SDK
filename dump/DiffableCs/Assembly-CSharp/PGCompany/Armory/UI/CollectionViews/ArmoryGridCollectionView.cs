namespace PGCompany.Armory.UI.CollectionViews;

internal class ArmoryGridCollectionView : PGBehaviour, 丕丕下专丟业丄丈丞
{
	[CompilerGenerated]
	private Action<丟丞且一丞丒业一丕> 一丕世丌丆丂丝丆世; //Field offset: 0x50
	[SerializeField]
	private UIWidget _gridHolder; //Field offset: 0x58
	[SerializeField]
	private EndlessScroll _gridScroll; //Field offset: 0x60
	[SerializeField]
	private List<WeaponsScrollSettings> weaponsScrollSettings; //Field offset: 0x68
	[SerializeField]
	private List<WeaponSetsScrollSettings> weaponSetsScrollSettings; //Field offset: 0x70
	private IReadOnlyList<丟丞且一丞丒业一丕> 丟丅丌丛万丏丟丗丛; //Field offset: 0x78
	private 丟丞且一丞丒业一丕 三丒专丛丕丏丑一丘; //Field offset: 0x80
	[CompilerGenerated]
	private bool <丐东下丈丞丑上一丐>k__BackingField; //Field offset: 0x88
	private WeaponsScrollSettings 不业下丄丞丐与业丙; //Field offset: 0x90
	private WeaponsScrollSettings 且业丒丁丏东且丄丝; //Field offset: 0x98
	[SerializeField]
	public List<UIRect> weaponRectsToUpdate; //Field offset: 0xA0

	public event Action<丟丞且一丞丒业一丕> 一丕世丌丆丂丝丆世
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public bool 丙东丏三下丈东丝丛
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ArmoryGridCollectionView() { }

	[CompilerGenerated]
	public void add_Selected(Action<丟丞且一丞丒业一丕> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public bool get_CanSelectPositions() { }

	public WeaponsScrollSettings GetWeaponsUISettings() { }

	[CompilerGenerated]
	public void remove_Selected(Action<丟丞且一丞丒业一丕> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_CanSelectPositions(bool 丁丗世下七丒丑丏丒) { }

	public void Setup(IReadOnlyList<丟丞且一丞丒业一丕> 丟丌业丂丆世丕业丞, int 业丄一丅不且世丄丌) { }

	public void UpdateWeaponRects() { }

	private void 三丅七丆三丕丝丁丂(WeaponsScrollSettings 丙丈三丘丄与丙丁东) { }

	private void 丌丅一上丘丂丐丞丅(int 丒丑丙丒一丁丄世不) { }

	private void 丛上丁丐丒业丑丄丄(EndlessScrollCell 世丘丂且丄丗一七世) { }

}
