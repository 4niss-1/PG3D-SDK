//Type is in global namespace

internal class LootBoxUI_Listener : PGBehaviour
{
	[SerializeField]
	protected LootBoxRewardsView lootBoxView; //Field offset: 0x50
	[SerializeField]
	private Transform chestPoint; //Field offset: 0x58
	[SerializeField]
	private GameObject chestCamera; //Field offset: 0x60
	[SerializeField]
	protected List<GameObject> enableOnOpenChest; //Field offset: 0x68
	[SerializeField]
	protected List<GameObject> disableOnOpenChest; //Field offset: 0x70
	[SerializeField]
	private string historyKey; //Field offset: 0x78
	[SerializeField]
	protected GameObject DropItemsHistoryButton; //Field offset: 0x80
	[SerializeField]
	protected ItemHistoryView DropItemsHistoryView; //Field offset: 0x88
	[SerializeField]
	private SimpleBunner HintPanel; //Field offset: 0x90
	protected ModuleChestAnimationController 三丂丄丄丒下且丏丞; //Field offset: 0x98
	protected IDisposable 丏上七万与丒丄丂丌; //Field offset: 0xA0
	private 丁专丙丕丕丅下丑东 丆三不丗世与丏丒丄; //Field offset: 0xA8
	[SerializeField]
	private float chestMoveParam; //Field offset: 0xB0
	[SerializeField]
	private Vector3 chestPosition_Normal; //Field offset: 0xB4
	[SerializeField]
	private Vector3 chestPosition_Animation; //Field offset: 0xC0

	internal 丁专丙丕丕丅下丑东 丙丟三与丙丄丟丈世
	{
		 get { } //Length: 8
	}

	public LootBoxUI_Listener() { }

	public virtual void HideDropItemsHistoryView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void ShowDropItemsHistoryView() { }

	public virtual void U_HideHintPanel() { }

	public virtual void U_OpenChest() { }

	public virtual void U_ShowHintPanel() { }

	protected virtual void Update() { }

	protected void 丂丐上七专不丘专丕() { }

	protected void 丅世丁丌丁丑丄丝且() { }

	protected virtual void 丈不丅七七丒不一专() { }

	internal virtual void 三丆与专丅丅丒丁且() { }

	protected virtual void 三丏七不丝丛丙东七() { }

	protected virtual void 三业万丝下上不丐丙() { }

	internal 丁专丙丕丕丅下丑东 丌与东丒丘七一丕专() { }

	protected virtual void 丐丛丈万丁丁丐世东() { }

	protected virtual void 丒丁东万丄万丑且丆() { }

	protected virtual void 丒丛丄丙万丁丕丗丌() { }

	protected virtual void 专下丙丑丕丝一丘丆() { }

	protected virtual void 且丟丛丄三丌七丛丟() { }

	private ModuleChestAnimationController 丙丟上丟丅丗丕世丁(丗丘专业丞丗丅丕与 丅丗一丑丗下且丘一) { }

}
