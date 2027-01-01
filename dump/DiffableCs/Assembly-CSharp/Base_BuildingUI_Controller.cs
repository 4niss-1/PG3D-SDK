//Type is in global namespace

public class Base_BuildingUI_Controller : PGBehaviour
{
	public static Base_BuildingUI_Controller instance; //Field offset: 0x0
	[CompilerGenerated]
	private Action 七丁丑丅丌丆丗丕丕; //Field offset: 0x50
	public Base_BuildingUI buildingUI; //Field offset: 0x58
	internal bool 丞丑业丅世丆丟丒下; //Field offset: 0x60
	internal bool 且与丂东丑丝丛专丘; //Field offset: 0x61
	private GameObject 丂丈下上三丌一与丕; //Field offset: 0x68
	private ConnectionControl 专万专一且三七丐丁; //Field offset: 0x70

	internal event Action 七丁丑丅丌丆丗丕丕
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	protected ConnectionControl 丘丏专丛丏丛丗下丆
	{
		 get { } //Length: 613
	}

	public Base_BuildingUI_Controller() { }

	protected virtual void Awake() { }

	public virtual void DEV_DecreaseMaxEnergy() { }

	public virtual void DEV_IncreaseMaxEnergy() { }

	public virtual int GetCurrentEnergy() { }

	public virtual float GetCurrentEnergyMagnifier(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	public virtual int GetCurrentItemEnergy(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	public virtual int GetInstalledItemsCount(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	public virtual int GetMaxEnegrgy() { }

	public virtual int GetPreviousItemEnergy(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	public virtual bool IsItemInfoUIShown() { }

	public virtual void OnBackButton() { }

	public virtual void OnClick(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	protected virtual void OnDestroy() { }

	public virtual void OnItemUpgrade() { }

	public virtual void OnUpdateBuild() { }

	public virtual void PlaceButtonPressed(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	public virtual bool PlacedOnSelected(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	public virtual void RemoveButtonPressed(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	protected virtual void Start() { }

	public virtual void TestConnect() { }

	public virtual void ToggleItemInfoUI(PlaceableItemSettings 丁东东一专业丐丘丆, bool 业专丅专丂丙丘丁丐) { }

	public virtual bool UpgradeItem(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	[CompilerGenerated]
	internal void 丁丅丞丐丌丅丝业一(Action 丁丗世下七丒丑丏丒) { }

	internal virtual bool 三不丛丄世丟与东且(string 丄丛丏世丛丂且且丈) { }

	protected virtual void 三丐丙丛三丁丗丗丞() { }

	protected ConnectionControl 丌丒丏下丌丕东丐丞() { }

	protected virtual void 与丕丑东丌丂丝东上() { }

	private void 与丛上与业丁不丟丆(七一丟丌丝丟丝专丐 丛且丈丕丅上下世不) { }

	protected void 丏丌下丛丅一丕一上(string 万下专三丟丗与丒丗, string 丛世三丙东专丒一丝) { }

	protected virtual void 专专丗丑七丒世一不() { }

	internal virtual void 且丘且丄万三丏丞世() { }

	[CompilerGenerated]
	internal void 世丙丈丘丅丗三丛下(Action 丁丗世下七丒丑丏丒) { }

	internal virtual 七上丒一丒不上丛七 东且下三丞丈丏丑丐() { }

}
