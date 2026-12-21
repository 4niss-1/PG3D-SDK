//Type is in global namespace

internal sealed class ClanBuildingView : PGBehaviour
{
	internal enum 丐丘东丆丌丏丞且丗 : int
	{
		None = 0,
		NotBuilt = 1,
		Building = 2,
		Built = 3,
		NeedUpgrade = 4,
		BuildingLocked = 5,
	}

	[SerializeField]
	private InventoryItemView buildingItemView; //Field offset: 0x50
	[SerializeField]
	private WidgetLayoutConstrained widgetLayoutConstrained; //Field offset: 0x58
	[SerializeField]
	private ClanBuildingInfoBunner buildingInfoBunner; //Field offset: 0x60
	[SerializeField]
	private ClanBuildingCunstructionBunner cunstructionBunner; //Field offset: 0x68
	[SerializeField]
	private UILabel notBuilt_Label; //Field offset: 0x70
	[SerializeField]
	private UILabel building_Label; //Field offset: 0x78
	[SerializeField]
	private UISprite building_Bar; //Field offset: 0x80
	[SerializeField]
	private UILabel built_Label; //Field offset: 0x88
	[SerializeField]
	private UISprite built_Bar; //Field offset: 0x90
	[SerializeField]
	private UILabel needUpgrade_Label; //Field offset: 0x98
	[SerializeField]
	private UILabel buildingLocked_Label; //Field offset: 0xA0
	[SerializeField]
	private GameObject getPartsButton; //Field offset: 0xA8
	[SerializeField]
	private ClanBuildingEnterButton enterButton; //Field offset: 0xB0
	[SerializeField]
	private GameObject startBuildButton; //Field offset: 0xB8
	[SerializeField]
	private GameObject speedUpBuildButton; //Field offset: 0xC0
	[SerializeField]
	private ClanBuildingGraphicView buildingGraphicView; //Field offset: 0xC8
	[SerializeField]
	private GameObject state_notBuilt; //Field offset: 0xD0
	[SerializeField]
	private GameObject state_building; //Field offset: 0xD8
	[SerializeField]
	private GameObject state_built; //Field offset: 0xE0
	[SerializeField]
	private GameObject state_needUpgrade; //Field offset: 0xE8
	[SerializeField]
	private GameObject state_buildingLocked; //Field offset: 0xF0
	internal 东七丗专丌丟丛丅丐 丒丆丗万不丙丛丒丘; //Field offset: 0xF8
	private 丐丘东丆丌丏丞且丗 下万丏丘丕丌三一不; //Field offset: 0x100
	private 丐丘东丆丌丏丞且丗 世丅丕丏丕上丞且下; //Field offset: 0x104

	public ClanBuildingView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GetPartsButtonPressed() { }

	public void U_ShowBuildingInfoBunner() { }

	public void U_SpeedUpBuildButtonPressed() { }

	public void U_StartBuildButtonPressed() { }

	public void UpdateView() { }

	private void 丂与丄专不世世不丐() { }

	private void 三丅丁丘不丕不专丞(int 三丙丅丅与且丏上不) { }

	private void 上丙丗丟丘不丄丕丕(int 三丙丅丅与且丏上不) { }

	private void 丏丏下丘世七世丌丛() { }

	private void 丏丒丁与丈三专东丕() { }

	private void 专丈丕一丝世丌且丙() { }

	private void 世丑丗丛万丐丒丑万() { }

	internal void 丘丅业丅不丑丟丗丟(东七丗专丌丟丛丅丐 丕丆丅一不丗专三上) { }

	private 丐丘东丆丌丏丞且丗 丘与上万丞丅丟专下() { }

	[CompilerGenerated]
	private bool 丛丁万下世丛不丌七(东七丗专丌丟丛丅丐 丈不丝下丈与业丏丒) { }

	private void 丛七丑下丌丌三丑万() { }

}
