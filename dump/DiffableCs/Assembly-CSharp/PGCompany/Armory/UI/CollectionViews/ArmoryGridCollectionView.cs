namespace PGCompany.Armory.UI.CollectionViews;

internal class ArmoryGridCollectionView : PGBehaviour, 一丗与丘丈丞世丐且
{
	[CompilerGenerated]
	private Action<七丛专丕丙且丌业丂> 丁丅丙丑上丏丏丛三; //Field offset: 0x50
	[SerializeField]
	private UIWidget _gridHolder; //Field offset: 0x58
	[SerializeField]
	private EndlessScroll _gridScroll; //Field offset: 0x60
	[SerializeField]
	private List<WeaponsScrollSettings> weaponsScrollSettings; //Field offset: 0x68
	[SerializeField]
	private List<WeaponSetsScrollSettings> weaponSetsScrollSettings; //Field offset: 0x70
	private IReadOnlyList<七丛专丕丙且丌业丂> 且且丅丄丈不三丐丐; //Field offset: 0x78
	private 七丛专丕丙且丌业丂 丛三丈三与东丕丆丒; //Field offset: 0x80
	[CompilerGenerated]
	private bool <丄丗世万下丂且丂丒>k__BackingField; //Field offset: 0x88
	private WeaponsScrollSettings 丈万业专丞丁专七下; //Field offset: 0x90
	private WeaponsScrollSettings 丌丑上一丑万丆丂丗; //Field offset: 0x98
	[SerializeField]
	public List<UIRect> weaponRectsToUpdate; //Field offset: 0xA0

	public override event Action<七丛专丕丙且丌业丂> 丁丅丙丑上丏丏丛三
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override bool 丙丄丄丈丌下丂丄世
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ArmoryGridCollectionView() { }

	[CompilerGenerated]
	public override void add_Selected(Action<七丛专丕丙且丌业丂> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override bool get_CanSelectPositions() { }

	public WeaponsScrollSettings GetWeaponsUISettings() { }

	[CompilerGenerated]
	public override void remove_Selected(Action<七丛专丕丙且丌业丂> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void set_CanSelectPositions(bool 丒丂丐丘丂三丅丐丕) { }

	public override void Setup(IReadOnlyList<七丛专丕丙且丌业丂> 丛世七丏上丁丁东丆, int 丙丆专三丂专丅丞丏) { }

	public void UpdateWeaponRects() { }

	private void 丌丅丈东丒丝与世丗(int 丟与万万一且丆丒丒) { }

	private void 专丐世且丞丄丈丝丂(WeaponsScrollSettings 三东丄三一且丈专丄) { }

	private void 专专下东丙丏三丙丌(EndlessScrollCell 世上丑丅丛七丏七丂) { }

}
