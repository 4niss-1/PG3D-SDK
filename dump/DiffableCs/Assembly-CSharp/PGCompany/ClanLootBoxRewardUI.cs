namespace PGCompany;

internal sealed class ClanLootBoxRewardUI : StorePromotionRewardUIAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<InventoryItemView> <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 与丄上且三业一专丄(InventoryItemView x) { }

	}

	[CompilerGenerated]
	private sealed class 专丅丏丕上丕丆丏丂 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanLootBoxRewardUI <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28
		private Enumerator<InventoryItemView> <>7__wrap2; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 专丅丏丕上丕丆丏丂(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	[CompilerGenerated]
	private sealed class 丝万下专东丗东七丟 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanLootBoxRewardUI <>4__this; //Field offset: 0x20
		private List<丅万丟丂丆丙且一丂> <allRewardList>5__2; //Field offset: 0x28
		private Enumerator<List<丅万丟丂丆丙且一丂>> <>7__wrap2; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丝万下专东丗东七丟(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	internal static bool 丐丞丌丐丝与业丁七; //Field offset: 0x0
	[SerializeField]
	private UILabel _titleLabel; //Field offset: 0x68
	[SerializeField]
	private UITable _itemTable; //Field offset: 0x70
	[SerializeField]
	private InventoryItemView _itemView; //Field offset: 0x78
	[SerializeField]
	private float animateRewardDelay; //Field offset: 0x80
	[SerializeField]
	private PositionHolder positionHolder; //Field offset: 0x88
	[SerializeField]
	private GameObject _bgSuperchest; //Field offset: 0x90
	[SerializeField]
	private GameObject button_collect; //Field offset: 0x98
	[SerializeField]
	private Transform chestObjectHolder; //Field offset: 0xA0
	[SerializeField]
	private Transform rewardAnimationStartPoint; //Field offset: 0xA8
	[SerializeField]
	private GameObject tapToCloseLabel; //Field offset: 0xB0
	[Header("DynamicUI")]
	[SerializeField]
	private GameObject window_processReward; //Field offset: 0xB8
	[SerializeField]
	private ClanLootBoxMultiRewardContainer window_multiRewardResult; //Field offset: 0xC0
	[SerializeField]
	private ClanLootBoxCraftWeaponWindow window_CraftableWeapon; //Field offset: 0xC8
	[Header("Multi Open Animation Speed Scaler")]
	[SerializeField]
	private float multiOpenSpeedScale; //Field offset: 0xD0
	private ModuleChestAnimationController 三丂丄丄丒下且丏丞; //Field offset: 0xD8
	private List<InventoryItemView> 丆丟丘丂丝丛丌丁丕; //Field offset: 0xE0
	private int 丝丈丕丐丈丘丑丅丐; //Field offset: 0xE8
	private 丞万丌丌丐丂丐世专 不专万丘丞丘世丞世; //Field offset: 0xF0
	private Coroutine 丄丁丘三一丅丕丄丏; //Field offset: 0xF8
	private bool 且业不且下丄丙东专; //Field offset: 0x100
	private 丝且世丝丐业丏丂丟 上丛下丛丛七丑与丏; //Field offset: 0x104
	private Dictionary<int, List<int>> 丂丝丕丐专丂丛丟一; //Field offset: 0x110
	private IDisposable 上专上丗丄一世丞专; //Field offset: 0x118
	private List<InventoryItemView> 上丑丒且丘丝三丐与; //Field offset: 0x120
	private AudioClip 丑丅丝丆七丏东丈不; //Field offset: 0x128

	private AudioClip 丁上丘丄不丙世丞丄
	{
		 get { } //Length: 100
	}

	private AudioClip 上与丕丁丆丂丏丗丑
	{
		 get { } //Length: 202
	}

	public ClanLootBoxRewardUI() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override void U_Hide() { }

	[IteratorStateMachine(typeof(丝万下专东丗东七丟))]
	private IEnumerator 丄丙丕丄丒不丝上业() { }

	internal void 丅丞与业世七丂万丂(丞万丌丌丐丂丐世专 丗丛丞丅与世丆丟丞, List<丅万丟丂丆丙且一丂> 下丘世丝丝丄且丁丁) { }

	internal override void 丅丞与业世七丂万丂(丅丌与丙丏一丞丙专 丄上一万三与三世七, List<丅万丟丂丆丙且一丂> 下丘世丝丝丄且丁丁, object 七上业丄丙七三丏下) { }

	private bool 丅丟丆丐丕丏丈丅与(OfferItem 丞上丒丛丟丄丛丅且) { }

	protected override void 丆一专丝丒丗丄世一() { }

	private bool 丆专七丗上丈业下丗(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	private void 丆业上三丐丟丅一专() { }

	internal Dictionary<string, 丅万丟丂丆丙且一丂> 与丑丛丂丆丒丝上丘(List<丅万丟丂丆丙且一丂> 下丘世丝丝丄且丁丁) { }

	[CompilerGenerated]
	private void 丏丏三世专丑万丐丛() { }

	private void 丑丝丄丞丞丑丌不与() { }

	private AudioClip 丒丙丘丗丕丅丟丆丌() { }

	private void 专下万丄业业上不丄() { }

	[IteratorStateMachine(typeof(专丅丏丕上丕丆丏丂))]
	private IEnumerator 专丑丂上与一丅丟丅() { }

	private AudioClip 丙一不丒东丄下丑丗() { }

	private void 丛丘下上且与一三丒() { }

}
