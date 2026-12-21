namespace Rilisoft;

public class FortCraftScrollItemView : MonoBehaviour, 丛丝东丈七丁丄上世
{
	[CompilerGenerated]
	private sealed class 东丕丕丗丗丑三专与
	{
		public FortCraftScrollItemView <>4__this; //Field offset: 0x10
		public Action<Boolean> backHandler; //Field offset: 0x18

		public 东丕丕丗丗丑三专与() { }

		internal void 丄丑世丙丑丘丐万丕(bool state) { }

	}

	[CompilerGenerated]
	private sealed class 丞下丙不且丞与万世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortCraftScrollItemView <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 丞下丙不且丞与万世(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private FortCraftController 丒上丁且与丆三丞丙; //Field offset: 0x20
	private bool 丂丆丄丌一业丈丂丕; //Field offset: 0x28
	[SerializeField]
	[丟世世三下一七丆丄]
	private 上丙丄丙丌丂世丌三 _item; //Field offset: 0x30
	[SerializeField]
	[丟世世三下一七丆丄]
	private 丒丛丒丈丈丕丟丑业 _slot; //Field offset: 0x38
	private UIWidget 丆世丂丐一上丌丛丐; //Field offset: 0x40
	private bool 世丂丑丁丗丞丒丁三; //Field offset: 0x48
	[SerializeField]
	private string localKey; //Field offset: 0x50
	[SerializeField]
	private UILabel _labelName; //Field offset: 0x58
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x60
	[SerializeField]
	private PriceView _btnCraft; //Field offset: 0x68
	[SerializeField]
	private PriceView _btnAskCraft; //Field offset: 0x70
	[SerializeField]
	private PriceView _btnSpeedUp; //Field offset: 0x78
	[SerializeField]
	private PriceView _btnPlace; //Field offset: 0x80
	[SerializeField]
	private PriceView _btnRemove; //Field offset: 0x88
	[SerializeField]
	private PriceView _btnBuy; //Field offset: 0x90
	[SerializeField]
	private PriceView _labelPrice; //Field offset: 0x98
	[SerializeField]
	private FortCraftDetailsController _labelPartPrice; //Field offset: 0xA0
	[SerializeField]
	private GameObject _indicatorSelected; //Field offset: 0xA8
	[SerializeField]
	private GameObject _indicatorBought; //Field offset: 0xB0
	[SerializeField]
	private GameObject _indicatorLocked; //Field offset: 0xB8
	[SerializeField]
	private UILabel _indicatorLockedLabel; //Field offset: 0xC0
	[SerializeField]
	private UILabel _labelPlaced; //Field offset: 0xC8
	[SerializeField]
	private UILabel _labelCrafting; //Field offset: 0xD0
	[SerializeField]
	private UILabel _labelCraftTimer; //Field offset: 0xD8
	[SerializeField]
	private GameObject _objNew; //Field offset: 0xE0
	[SerializeField]
	private GameObject _objBuffDescription; //Field offset: 0xE8
	[SerializeField]
	private TextGroup _labelBuffDescription; //Field offset: 0xF0
	[SerializeField]
	private UILabel _craftTimeLabel; //Field offset: 0xF8
	[SerializeField]
	private GameObject _lockerObject; //Field offset: 0x100
	[SerializeField]
	private UISprite _lockerSprite; //Field offset: 0x108
	[SerializeField]
	private UILabel _lockerPointsLabel; //Field offset: 0x110
	[CompilerGenerated]
	private bool <丟三且世与三丂不丏>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private bool <世七丗丂丟三业一丂>k__BackingField; //Field offset: 0x119

	public 丒丛丒丈丈丕丟丑业 丅丘三丅丙与丌丑且
	{
		 get { } //Length: 4
	}

	public override 上丙丄丙丌丂世丌三 上丙丄丙丌丂世丌三
	{
		 get { } //Length: 5
	}

	public override bool 下丄下万丂丁丈丕丅
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override bool 与三丈丅丈丄丟丝丏
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private UIWidget 且丂一丈丐丞丛专丕
	{
		private get { } //Length: 141
	}

	private UIBasicSprite 世丕丁七丞丑丗丐丒
	{
		private get { } //Length: 107
	}

	public FortCraftScrollItemView() { }

	public override 上丙丄丙丌丂世丌三 get_FortItem() { }

	[CompilerGenerated]
	public override bool get_IsCrafting() { }

	[CompilerGenerated]
	public override bool get_IsSelected() { }

	public 丒丛丒丈丈丕丟丑业 get_Slot() { }

	public override void Hide() { }

	public override void Kill() { }

	public override void Kill(bool 世专丟丌丏下七丙丙) { }

	private void OnApplicationPause(bool 丆丕一丕丗不且丟三) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void set_IsCrafting(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void set_IsSelected(bool 丒丂丐丘丂三丅丐丕) { }

	public override void Setup(Transform 丘与与丌丕一丙丂且, FortCraftController 丕丌七丞下丙丞丅丐, 上丙丄丙丌丂世丌三 丂丛且丒且丈上不东, 丒丛丒丈丈丕丟丑业 丞业丄业丅丘丕丈丌) { }

	public override void UpdateView() { }

	private void 丁丁丑上丐下丗丁丝() { }

	private void 丄丏丌丞丁丟与丘上() { }

	private UIWidget 丅丑丗丁丑上丕丅丈() { }

	private void 三丙丞三且专三丗丘() { }

	private void 上丟七丆丑七丘丄与() { }

	private UIBasicSprite 下专丆丙丟丑丈丁且() { }

	private void 丌丒丛上丅丂下不七() { }

	private void 与丕丆丞下丛业专丘() { }

	[CompilerGenerated]
	private bool 丏丆丑丅丕不丞世与(string 且三业与丅一丐丒丝) { }

	private void 丐上与专丑丏丟丌丑() { }

	private void 丑丑丞丈丈丏丗丟与() { }

	private void 丑丕丗业丈丐丆丌与() { }

	private void 且丐东与丑丙不丏丛() { }

	[IteratorStateMachine(typeof(丞下丙不且丞与万世))]
	private IEnumerator 业丆一丞丞不丌丈上() { }

	private void 丛丑丗丈丟丏世七丗() { }

	private void 丝丏丄丙丅且且丗丕() { }

}
