//Type is in global namespace

internal sealed class HatchPetView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 且专丏世丁万丂丝丏
	{
		public bool animationDone; //Field offset: 0x10
		public bool resultReady; //Field offset: 0x11
		public HatchPetView <>4__this; //Field offset: 0x18
		public Action showResult; //Field offset: 0x20

		public 且专丏世丁万丂丝丏() { }

		internal void 与丂万丏丅丞万世业() { }

		internal void 丙丒丙丕丄丏丐丒丅(与丞丗一丛丘上丂丞 result) { }

		internal void 丟丁丘丘世下上世不() { }

	}

	[CompilerGenerated]
	private Action 丞丁丁上三不专东丕; //Field offset: 0x50
	[CompilerGenerated]
	private Action 下上丗丄不丝丏丁丁; //Field offset: 0x58
	[CompilerGenerated]
	private Action 与七东丙丞专丞丝万; //Field offset: 0x60
	[CompilerGenerated]
	private Action 丅丅丑且下丝与万丟; //Field offset: 0x68
	[CompilerGenerated]
	private Action 东上世业丂且东丗七; //Field offset: 0x70
	[CompilerGenerated]
	private Action 丈与丒东世东丆丆丈; //Field offset: 0x78
	private 不三不丑丐丕与万世 上丝丕下丛丄丑万万; //Field offset: 0x80
	private 与丞丗一丛丘上丂丞 丝东不业丅东丌东下; //Field offset: 0x88
	private 丗丑丝丗丕与下丒万 丕丝丟七丕上且专一; //Field offset: 0x90
	private 七丗丛丁丗与三不万 丄丂丒丏丌丂丄丌专; //Field offset: 0x98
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
	private bool 且丂丁丘丑丈三三丂; //Field offset: 0x1B8
	private HatchingEggRefsHolder 万丒丑丄万丐三上丏; //Field offset: 0x1C0
	private GameObject 丞专专东一三万丐不; //Field offset: 0x1C8
	public AnimationCoroutineRunner petProfileAnimationRunner; //Field offset: 0x1D0

	internal event Action 丅丅丑且下丝与万丟
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丈与丒东世东丆丆丈
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 下上丗丄不丝丏丁丁
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 与七东丙丞专丞丝万
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 东上世业丂且东丗七
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丞丁丁上三不专东丕
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public 与丞丗一丛丘上丂丞 丈不且丅丄丞丅七丛
	{
		 get { } //Length: 8
	}

	public 不三不丑丐丕与万世 不三不丑丐丕与万世
	{
		 get { } //Length: 8
	}

	public 丗丑丝丗丕与下丒万 丏丌丌丒世且丙丌丈
	{
		 get { } //Length: 8
	}

	public 七丗丛丁丗与三不万 且丌丒丐丕一且丗丛
	{
		 get { } //Length: 47
	}

	public HatchPetView() { }

	public 丗丑丝丗丕与下丒万 get_CurrentPetItem() { }

	public 七丗丛丁丗与三不万 get_CurrentPetParams() { }

	public 与丞丗一丛丘上丂丞 get_HatchResult() { }

	public 不三不丑丐丕与万世 get_ItemEgg() { }

	public void U_CollectPet() { }

	public void U_Hatch() { }

	public void U_HatchEnd() { }

	public void U_UpgradePet() { }

	private void 丂万七丆且不下丄丕(七丗丛丁丗与三不万 丒专丆丑丗丏丗丌丐) { }

	private void 丂丌丈上一七丞万丈() { }

	[CompilerGenerated]
	internal void 丆与丐业丟丙丁丂专(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丆丐丙丕丅丟丝东丄(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 万不丌上东丏丗丝三(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 三丅丑丑丞丈丏万丏(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 不丛丏丑丅丗丛丗下(Action 丒丂丐丘丂三丅丐丕) { }

	private void 与丛一丌与丝丏丅丝() { }

	private void 与丛丆万丕丁丒丝三(GameObject 丞丘业丂与丄丂世上) { }

	[CompilerGenerated]
	internal void 丐一丏不世业丅丝东(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丐丕丕丏丑丙七丅丞(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丑不东丒与丒丈业下(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丑东万七丏丟丂东丆() { }

	private void 专丟丁世丒丟丄与专() { }

	internal void 丘丁丐丑丐下丄丌万(丄丅丑丌上丌丟三七 一三丟世丆丒丄上丝) { }

	internal void 丘丅业丅不丑丟丗丟(不三不丑丐丕与万世 丛专丝丝且丕七东丞) { }

	[CompilerGenerated]
	internal void 丛专三丛丗专丗丗丛(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 东不丗丏不七不丑丌(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丝七丑丈丒丈万丐丒(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丞丒丕丗专专世三且(Action 丒丂丐丘丂三丅丐丕) { }

}
