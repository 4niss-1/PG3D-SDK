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

		internal void 上万丒丗丅丌丌万丛(InventoryItemView x) { }

	}

	[CompilerGenerated]
	private sealed class 专丝丂丑丆丄丐一丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanLootBoxRewardUI <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28
		private Enumerator<InventoryItemView> <>7__wrap2; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 专丝丂丑丆丄丐一丙(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丝一丆丅丟不东一() { }

	}

	[CompilerGenerated]
	private sealed class 业丂丟三丏丘丈丑丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanLootBoxRewardUI <>4__this; //Field offset: 0x20
		private List<七丗丛丁丗与三不万> <allRewardList>5__2; //Field offset: 0x28
		private Enumerator<List<七丗丛丁丗与三不万>> <>7__wrap2; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 业丂丟三丏丘丈丑丕(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丝一丆丅丟不东一() { }

	}

	internal static bool 一业丗专丈与丞业丏; //Field offset: 0x0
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
	private ModuleChestAnimationController 丂丐上业丄丗东丗丗; //Field offset: 0xD8
	private List<InventoryItemView> 丏丛丛业丘与世丝丂; //Field offset: 0xE0
	private int 丘丒万不丝丞世丞丐; //Field offset: 0xE8
	private 丈丑丐丘丘万下丆丈 丅且丝丁丅丑丗丕丆; //Field offset: 0xF0
	private Coroutine 丌丄且丆丛专业专丕; //Field offset: 0xF8
	private bool 且丞上丐丆与丘丏丛; //Field offset: 0x100
	private 丅丂丈丄丆丟专丟万 与七丒丈丘不万不丑; //Field offset: 0x104
	private Dictionary<Int32, List`1<Int32>> 丌业上丕专下丒丈丌; //Field offset: 0x110
	private IDisposable 丙七丄丄丈丑丐丕万; //Field offset: 0x118
	private List<InventoryItemView> 丞丄丐丙丒丅世一丞; //Field offset: 0x120
	private AudioClip 丒下丏丗下丂丄丅业; //Field offset: 0x128

	private AudioClip 丑丘东丟丟丝丐业东
	{
		private get { } //Length: 202
	}

	private AudioClip 丙丈三七丑丘专丙丁
	{
		private get { } //Length: 100
	}

	public ClanLootBoxRewardUI() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void U_Hide() { }

	private bool 七丏丅业不丕上丘丂(OfferItem 与且一丞丌丞丗且万) { }

	[IteratorStateMachine(typeof(业丂丟三丏丘丈丑丕))]
	private IEnumerator 丄东丈丒东丙丞三丟() { }

	internal Dictionary<String, 七丗丛丁丗与三不万> 丅丕丑丏丙丙丑专丟(List<七丗丛丁丗与三不万> 丂丅丞一与丆丏丏七) { }

	private void 丈三三丅三与业世丗() { }

	private AudioClip 与上与丟丐丟丈丅一() { }

	[IteratorStateMachine(typeof(专丝丂丑丆丄丐一丙))]
	private IEnumerator 丏丁丌业上丒三业丆() { }

	private void 丏上一丐专东专丆丅() { }

	protected virtual void 丒丝专下专丐丛丛专() { }

	private bool 世丟世丐下丁丛丌一(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	internal virtual void 丘丅业丅不丑丟丗丟(丗丕一万三丘丏丄丕 丐不丝东丟七且不业, List<七丗丛丁丗与三不万> 丂丅丞一与丆丏丏七, object 业丑丞世丝丟丞丂丕) { }

	internal void 丘丅业丅不丑丟丗丟(丈丑丐丘丘万下丆丈 丂不丘丗丂丈业七丕, List<七丗丛丁丗与三不万> 丂丅丞一与丆丏丏七) { }

	private void 丘丌丏丕下万丘上不() { }

	private AudioClip 丘丒丛丐丞丞且东丛() { }

	private void 丙丒丝丝上丞丈且丒() { }

	[CompilerGenerated]
	private void 丞丄一世丞丘丄专上() { }

}
