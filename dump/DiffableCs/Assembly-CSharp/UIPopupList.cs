//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Popup List")]
[ExecuteInEditMode]
public class UIPopupList : UIWidgetContainer
{
	[CompilerGenerated]
	private sealed class 下且业上丟一三丘不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIPopupList <>4__this; //Field offset: 0x20
		private TweenPosition <tp>5__2; //Field offset: 0x28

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
		public 下且业上丟一三丘不(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丌丌丟东丝三东丈丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIPopupList <>4__this; //Field offset: 0x20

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
		public 丌丌丟东丝三东丈丅(int <>1__state) { }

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

	internal enum 与丆世上下一世东不 : int
	{
		ClickOrTap = 0,
		RightClick = 1,
		DoubleClick = 2,
		Manual = 3,
	}

	internal enum 且专丐丄丆丈上丙丈 : int
	{
		Auto = 0,
		Above = 1,
		Below = 2,
	}

	internal sealed class 丘世专丙丗七丟丈下 : MulticastDelegate
	{

		public 丘世专丙丗七丟丈下(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(string 东万丝丗东丏七丅丆, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(string 东万丝丗东丏七丅丆) { }

	}

	public static UIPopupList current; //Field offset: 0x0
	private const float 丑一丁上下丏世丌一; //Field offset: 0x0
	private static GameObject 丁七丒丈丝不丟丁万; //Field offset: 0x8
	private static float 下七丗丈丂万与丁不; //Field offset: 0x10
	public UIAtlas atlas; //Field offset: 0x20
	public UIFont bitmapFont; //Field offset: 0x28
	public Font trueTypeFont; //Field offset: 0x30
	public int fontSize; //Field offset: 0x38
	public FontStyle fontStyle; //Field offset: 0x3C
	public string backgroundSprite; //Field offset: 0x40
	public string highlightSprite; //Field offset: 0x48
	public 且专丐丄丆丈上丙丈 position; //Field offset: 0x50
	public 丑丂丑一上丛下丕丟 alignment; //Field offset: 0x54
	public List<String> items; //Field offset: 0x58
	public List<Object> itemData; //Field offset: 0x60
	public Vector2 padding; //Field offset: 0x68
	public Color textColor; //Field offset: 0x70
	public Color backgroundColor; //Field offset: 0x80
	public Color highlightColor; //Field offset: 0x90
	public bool isAnimated; //Field offset: 0xA0
	public bool isLocalized; //Field offset: 0xA1
	public bool separatePanel; //Field offset: 0xA2
	public 与丆世上下一世东不 openOn; //Field offset: 0xA4
	public List<EventDelegate> onChange; //Field offset: 0xA8
	[HideInInspector]
	[SerializeField]
	protected string mSelectedItem; //Field offset: 0xB0
	[HideInInspector]
	[SerializeField]
	protected UIPanel mPanel; //Field offset: 0xB8
	[HideInInspector]
	[SerializeField]
	protected UISprite mBackground; //Field offset: 0xC0
	[HideInInspector]
	[SerializeField]
	protected UISprite mHighlight; //Field offset: 0xC8
	[HideInInspector]
	[SerializeField]
	protected UILabel mHighlightedLabel; //Field offset: 0xD0
	[HideInInspector]
	[SerializeField]
	protected List<UILabel> mLabelList; //Field offset: 0xD8
	[HideInInspector]
	[SerializeField]
	protected float mBgBorder; //Field offset: 0xE0
	protected GameObject 与丙不丈世丁业丌丘; //Field offset: 0xE8
	protected int 丌万丞丝丑丒丂丄一; //Field offset: 0xF0
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0xF8
	[HideInInspector]
	[SerializeField]
	private string functionName; //Field offset: 0x100
	[HideInInspector]
	[SerializeField]
	private float textScale; //Field offset: 0x108
	[HideInInspector]
	[SerializeField]
	private UIFont font; //Field offset: 0x110
	[HideInInspector]
	[SerializeField]
	private UILabel textLabel; //Field offset: 0x118
	private 丘世专丙丗七丟丈下 上与丝上丒丂且业丘; //Field offset: 0x120
	protected bool 丁东七丆丟丁七丂丐; //Field offset: 0x128
	protected bool 业世三丄且一七丕上; //Field offset: 0x129
	protected bool 丈丌丑丘与一丄东丄; //Field offset: 0x12A
	public GameObject source; //Field offset: 0x130

	private int 丄不丘世三丆世丙丂
	{
		private get { } //Length: 170
	}

	public static bool 丆七丂丑丟世万丄丈
	{
		 get { } //Length: 219
	}

	[Obsolete("Use EventDelegate.Add(popup.onChange, YourCallback) instead, and UIPopupList.current.value to determine the state")]
	public 丘世专丙丗七丟丈下 上丂东丛丌下丛丑世
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	[Obsolete("Use 'value' instead")]
	public string 丑丁丂且东且上丗丗
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public override string 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 8
		 set { } //Length: 59
	}

	public bool 丗丙丒不丄丐丁丙下
	{
		 get { } //Length: 243
	}

	private float 丙丐丁丛丆丂三丒与
	{
		private get { } //Length: 208
	}

	public override object 业丑丞世丝丟丞丂丕
	{
		 get { } //Length: 140
	}

	private bool 业丝丝丟丏丄三丒丞
	{
		private get { } //Length: 144
	}

	public object 东丏丙丟丌万丌丄业
	{
		 get { } //Length: 173
		 set { } //Length: 361
	}

	public UIPopupList() { }

	public override void AddItem(string 丁业丞万丌丄丘丕上, object 业丑丞世丝丟丞丂丕) { }

	public override void AddItem(string 丁业丞万丌丄丘丕上) { }

	public override void Clear() { }

	public static void Close() { }

	[IteratorStateMachine(typeof(丌丌丟东丝三东丈丅))]
	private IEnumerator CloseIfUnselected() { }

	public override void CloseSelf() { }

	public object get_ambigiousFont() { }

	public override object get_data() { }

	public bool get_isColliderEnabled() { }

	public static bool get_isOpen() { }

	public 丘世专丙丗七丟丈下 get_onSelectionChange() { }

	public string get_selection() { }

	public override string get_value() { }

	protected override void OnClick() { }

	protected override void OnDisable() { }

	protected override void OnDoubleClick() { }

	protected override void OnEnable() { }

	protected override void OnKey(KeyCode 一且丂业丕万且丆与) { }

	protected override void OnSelect(bool 万不三万丈东丙丏丗) { }

	protected override void OnValidate() { }

	public override void RemoveItem(string 丁业丞万丌丄丘丕上) { }

	public override void RemoveItemByData(object 业丑丞世丝丟丞丂丕) { }

	public void set_ambigiousFont(object 丒丂丐丘丂三丅丐丕) { }

	public void set_onSelectionChange(丘世专丙丗七丟丈下 丒丂丐丘丂三丅丐丕) { }

	public void set_selection(string 丒丂丐丘丂三丅丐丕) { }

	public override void set_value(string 丒丂丐丘丂三丅丐丕) { }

	public override void Show() { }

	protected override void Start() { }

	[IteratorStateMachine(typeof(下且业上丟一三丘不))]
	protected override IEnumerator UpdateTweenPosition() { }

	private void 一丆丛丞丑世与丂下(UILabel 丛世丟丒丝丄丕丛一, bool 丈丏一丒丑丈丄东丗) { }

	protected override void 一丈世万丈上下七丙(UIWidget 业丑三丂丕丄与下世, bool 不丆丑丌三丛丝业业, float 下丅三丑丅丙丛与世) { }

	protected override void 丄七丗丝与下丄丝丟(GameObject 东丂东下丂与下丂与, bool 丙上下丏且上万丗上) { }

	private bool 丆丂三丟与丏不丝世() { }

	protected override void 不丏不丝不丆七丝丌(UIWidget 业丑三丂丕丄与下世, bool 不丆丑丌三丛丝业业, float 下丅三丑丅丙丛与世) { }

	protected override void 丏丑丛丏丕丄丈下丆(UILabel 丛世丟丒丝丄丕丛一, bool 丈丏一丒丑丈丄东丗) { }

	protected override void 丐业丐丑且丈丗丐三() { }

	protected override void 专一丕丁丏万丟丘且(GameObject 东丂东下丂与下丂与, bool 丘丟七丘一一丏丝业) { }

	private int 丗七三丁丐丘丙三丟() { }

	private void 丗丈丒丄丒丅东丂丈(UIWidget 业丑三丂丕丄与下世, bool 不丆丑丌三丛丝业业, float 下丅三丑丅丙丛与世) { }

	private float 世丁世丒丐丘七专丌() { }

	protected void 丙东丌三一三丗丒丏() { }

	protected override void 业万丌与上上业丗丄(UIWidget 业丑三丂丕丄与下世) { }

	protected override void 业专且业丅丙丞七丐(KeyCode 一且丂业丕万且丆与) { }

	protected override Vector3 东专丘世丄丗上七丆() { }

}
