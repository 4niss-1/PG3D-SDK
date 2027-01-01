//Type is in global namespace

internal sealed class HatchPetView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丙七业丌丌丟丙丐丆
	{
		public bool animationDone; //Field offset: 0x10
		public bool resultReady; //Field offset: 0x11
		public HatchPetView <>4__this; //Field offset: 0x18
		public Action showResult; //Field offset: 0x20

		public 丙七业丌丌丟丙丐丆() { }

		internal void 丅东丄丘下丅丞丈丆() { }

		internal void 与丞万万与上丈不丘(丗丟丙丁与下丈且丘 result) { }

		internal void 东丙丆丑丛丈不丝且() { }

	}

	[CompilerGenerated]
	private Action 万丌东专丌三七丈东; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丏七丟专丄丂与三丝; //Field offset: 0x58
	[CompilerGenerated]
	private Action 东三丛一丝业丛七上; //Field offset: 0x60
	[CompilerGenerated]
	private Action 丛七丛丄专丌丞丕丒; //Field offset: 0x68
	[CompilerGenerated]
	private Action 丂丕丝丟丏丈且丈丂; //Field offset: 0x70
	[CompilerGenerated]
	private Action 丘丑丂丂一下丄丑丞; //Field offset: 0x78
	private 丕专丞丅丞丟丞与丂 世丟丄丏上丗万丅三; //Field offset: 0x80
	private 丗丟丙丁与下丈且丘 丌丅上丈东丙丙东且; //Field offset: 0x88
	private 与且业下丐丟丝丁丘 丙上丄业七与丄业丆; //Field offset: 0x90
	private 丅万丟丂丆丙且一丂 丑三丗且丙与丐丆不; //Field offset: 0x98
	[SerializeField]
	private GameObject trainingHintAccept; //Field offset: 0xD8
	[Header("Common")]
	[SerializeField]
	private HatchEggUI hatchEggUI; //Field offset: 0xE0
	[SerializeField]
	private EggHatchResultView eggHatchResultView; //Field offset: 0xE8
	[SerializeField]
	private GameObject eggViewHolder; //Field offset: 0xF0
	[SerializeField]
	private GameObject petViewHolder; //Field offset: 0xF8
	[Header("Egg View Settins")]
	[SerializeField]
	private GameObject hatchButton; //Field offset: 0x100
	[SerializeField]
	private InventoryItemView eggItemView; //Field offset: 0x108
	[SerializeField]
	private HatchingEggRefsHolder eggExample; //Field offset: 0x110
	[SerializeField]
	private float hatchEggAnimDuration; //Field offset: 0x118
	[Header("Pet View Settins")]
	[SerializeField]
	private GameObject upgradeButton; //Field offset: 0x120
	[SerializeField]
	private Transform petObjectHolder; //Field offset: 0x128
	[SerializeField]
	private UIInput petNameInput; //Field offset: 0x130
	[SerializeField]
	private InventoryItemView petItemView; //Field offset: 0x138
	[SerializeField]
	private InventoryItemView upagradePrice; //Field offset: 0x140
	[SerializeField]
	private InventoryItemView compensationItemView; //Field offset: 0x148
	[SerializeField]
	private GameObject titleHolder; //Field offset: 0x150
	[SerializeField]
	private UILabel titleLabel; //Field offset: 0x158
	[SerializeField]
	private UILabel rareLabel; //Field offset: 0x160
	[SerializeField]
	private ProgressBarView upgradeBar_OldView; //Field offset: 0x168
	[SerializeField]
	private ProgressBarView upgradeBar_NewValue; //Field offset: 0x170
	[SerializeField]
	private UILabel curLvlLabel; //Field offset: 0x178
	[SerializeField]
	private UILabel nexLvlLabel; //Field offset: 0x180
	[SerializeField]
	private UILabel newPointCountLabel; //Field offset: 0x188
	[SerializeField]
	private GameObject upgradeParticles; //Field offset: 0x190
	[SerializeField]
	private List<GameObject> enableOnMaxLevel; //Field offset: 0x198
	[SerializeField]
	private List<GameObject> disableOnMaxLevel; //Field offset: 0x1A0
	[SerializeField]
	private List<GameObject> enableIfCanUpgrade; //Field offset: 0x1A8
	[SerializeField]
	private List<GameObject> disableIfCanUpgrade; //Field offset: 0x1B0
	private bool 丆丟一丐三丒一丆丂; //Field offset: 0x1B8
	private HatchingEggRefsHolder 丘七丈丂且不丁丄丄; //Field offset: 0x1C0
	private GameObject 丑世上丗万七丛七丘; //Field offset: 0x1C8
	public AnimationCoroutineRunner petProfileAnimationRunner; //Field offset: 0x1D0

	internal event Action 丂丕丝丟丏丈且丈丂
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action 万丌东专丌三七丈东
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action 丏七丟专丄丂与三丝
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action 丘丑丂丂一下丄丑丞
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action 丛七丛丄专丌丞丕丒
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action 东三丛一丝业丛七上
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public 丅万丟丂丆丙且一丂 一丆丙一丕丅丄七不
	{
		 get { } //Length: 47
	}

	public 丗丟丙丁与下丈且丘 上丂丆不三丐丌丐上
	{
		 get { } //Length: 8
	}

	public 丕专丞丅丞丟丞与丂 丕专丞丅丞丟丞与丂
	{
		 get { } //Length: 8
	}

	public 与且业下丐丟丝丁丘 丟丌丄一且丕丗万丁
	{
		 get { } //Length: 8
	}

	public HatchPetView() { }

	public 与且业下丐丟丝丁丘 get_CurrentPetItem() { }

	public 丅万丟丂丆丙且一丂 get_CurrentPetParams() { }

	public 丗丟丙丁与下丈且丘 get_HatchResult() { }

	public 丕专丞丅丞丟丞与丂 get_ItemEgg() { }

	public void U_CollectPet() { }

	public void U_Hatch() { }

	public void U_HatchEnd() { }

	public void U_UpgradePet() { }

	[CompilerGenerated]
	internal void 一东丈丌东七丟丆七(Action 丁丗世下七丒丑丏丒) { }

	private void 丁丙丛丘丗丈三丟丅(丅万丟丂丆丙且一丂 丞不丙不丞丌下丟丂) { }

	private void 丂丄丂丐丐丞丗一丏() { }

	[CompilerGenerated]
	internal void 丂世丄丕丂三不丅下(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丄七丒丅专丗三丕丈(Action 丁丗世下七丒丑丏丒) { }

	internal void 丅丞与业世七丂万丂(丕专丞丅丞丟丞与丂 丗丛丌一丒专丞不丂) { }

	[CompilerGenerated]
	internal void 丆丞丁东七丂丛丛丕(Action 丁丗世下七丒丑丏丒) { }

	private void 万下不世丌下丙一与() { }

	[CompilerGenerated]
	internal void 丈丌丈丂七业丒丛丐(Action 丁丗世下七丒丑丏丒) { }

	private void 三丂万丌一与丒丝世() { }

	[CompilerGenerated]
	internal void 不丗丌丄丕丆丗丗丂(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 与万丈丘丁且丞丏东(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丐下上丑丑丛丒丞业(Action 丁丗世下七丒丑丏丒) { }

	private void 丒不下专不丘三丞丗(GameObject 丑丆业丌丕下下丕丘) { }

	private void 专丙丈世万业丄上一() { }

	internal void 丕三丁不丗丏东丕丂(与丑丅丑且丈丕丟丑 三丄丞丐丐丗丛与万) { }

	[CompilerGenerated]
	internal void 世丐一丈丂东丕丛专(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 东一万一与丕丁三三(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丝丄专万一丒丆上丏(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丝丅丏丑丅丟业丐丛(Action 丁丗世下七丒丑丏丒) { }

}
