//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Popup List")]
[ExecuteInEditMode]
public class UIPopupList : UIWidgetContainer
{
	[CompilerGenerated]
	private sealed class 丆丂业上万丞丅丕丑 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIPopupList <>4__this; //Field offset: 0x20
		private TweenPosition <tp>5__2; //Field offset: 0x28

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
		public 丆丂业上万丞丅丕丑(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丌不丛与丕丗丌丁丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIPopupList <>4__this; //Field offset: 0x20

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
		public 丌不丛与丕丗丌丁丝(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum 专丂下不三丛专七上
	{
		Auto = 0,
		Above = 1,
		Below = 2,
	}

	public delegate 世丄丟下丈丌丌丒丐
	{

		public 世丄丟下丈丌丌丒丐(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(string 丝丁万丒七丄丈七丙, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(string 丝丁万丒七丄丈七丙) { }

	}

	public enum 东丐丑丌丁丞丙不丁
	{
		ClickOrTap = 0,
		RightClick = 1,
		DoubleClick = 2,
		Manual = 3,
	}

	public static UIPopupList current; //Field offset: 0x0
	private const float 丌七一三专丒丙专丞; //Field offset: 0x0
	private static GameObject 与丂万丌丟丄下七东; //Field offset: 0x8
	private static float 丞一且丌丘三丅丗且; //Field offset: 0x10
	public UIAtlas atlas; //Field offset: 0x20
	public UIFont bitmapFont; //Field offset: 0x28
	public Font trueTypeFont; //Field offset: 0x30
	public int fontSize; //Field offset: 0x38
	public FontStyle fontStyle; //Field offset: 0x3C
	public string backgroundSprite; //Field offset: 0x40
	public string highlightSprite; //Field offset: 0x48
	public 专丂下不三丛专七上 position; //Field offset: 0x50
	public 丄万丘专丕世三丙东 alignment; //Field offset: 0x54
	public List<string> items; //Field offset: 0x58
	public List<object> itemData; //Field offset: 0x60
	public Vector2 padding; //Field offset: 0x68
	public Color textColor; //Field offset: 0x70
	public Color backgroundColor; //Field offset: 0x80
	public Color highlightColor; //Field offset: 0x90
	public bool isAnimated; //Field offset: 0xA0
	public bool isLocalized; //Field offset: 0xA1
	public bool separatePanel; //Field offset: 0xA2
	public 东丐丑丌丁丞丙不丁 openOn; //Field offset: 0xA4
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
	protected GameObject 且丘万上下上丌一东; //Field offset: 0xE8
	protected int 丘上丅且丂丌丛一丒; //Field offset: 0xF0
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
	private 世丄丟下丈丌丌丒丐 且丏东丟丕丝与丅丒; //Field offset: 0x120
	protected bool 与丏丟一世丘丙丄丙; //Field offset: 0x128
	protected bool 且丑丘万丕万丆丞与; //Field offset: 0x129
	protected bool 丈不丄不丈丌丄丆丄; //Field offset: 0x12A
	public GameObject source; //Field offset: 0x130

	public virtual string 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 8
		 set { } //Length: 59
	}

	public virtual object 七上业丄丙七三丏下
	{
		 get { } //Length: 140
	}

	private bool 丄丁丛丐不丑丛一专
	{
		 get { } //Length: 144
	}

	public bool 丅丐丟丙丞下七丅丗
	{
		 get { } //Length: 243
	}

	public Object 下与上业丐不七丘丈
	{
		 get { } //Length: 173
		 set { } //Length: 361
	}

	private float 丑不丕丌丘丄七一一
	{
		 get { } //Length: 208
	}

	public static bool 丑丙丅专丒丆丅上丘
	{
		 get { } //Length: 219
	}

	[Obsolete("Use EventDelegate.Add(popup.onChange, YourCallback) instead, and UIPopupList.current.value to determine the state")]
	public 世丄丟下丈丌丌丒丐 且丛三世丕丙世丄专
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	private int 业丈丈三上且丟丛万
	{
		 get { } //Length: 170
	}

	[Obsolete("Use 'value' instead")]
	public string 业世丌丞丐丗丛丅丘
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public UIPopupList() { }

	public virtual void AddItem(string 丄七丏丝万万丈三且, object 七上业丄丙七三丏下) { }

	public virtual void AddItem(string 丄七丏丝万万丈三且) { }

	public virtual void Clear() { }

	public static void Close() { }

	[IteratorStateMachine(typeof(丌不丛与丕丗丌丁丝))]
	private IEnumerator CloseIfUnselected() { }

	public virtual void CloseSelf() { }

	public Object get_ambigiousFont() { }

	public virtual object get_data() { }

	public bool get_isColliderEnabled() { }

	public static bool get_isOpen() { }

	public 世丄丟下丈丌丌丒丐 get_onSelectionChange() { }

	public string get_selection() { }

	public virtual string get_value() { }

	protected virtual void OnClick() { }

	protected virtual void OnDisable() { }

	protected virtual void OnDoubleClick() { }

	protected virtual void OnEnable() { }

	protected virtual void OnKey(KeyCode 丈丟丐与三丕丈万七) { }

	protected virtual void OnSelect(bool 丆下一三世丈丞丆东) { }

	protected virtual void OnValidate() { }

	public virtual void RemoveItem(string 丄七丏丝万万丈三且) { }

	public virtual void RemoveItemByData(object 七上业丄丙七三丏下) { }

	public void set_ambigiousFont(Object 丁丗世下七丒丑丏丒) { }

	public void set_onSelectionChange(世丄丟下丈丌丌丒丐 丁丗世下七丒丑丏丒) { }

	public void set_selection(string 丁丗世下七丒丑丏丒) { }

	public virtual void set_value(string 丁丗世下七丒丑丏丒) { }

	public virtual void Show() { }

	protected virtual void Start() { }

	[IteratorStateMachine(typeof(丆丂业上万丞丅丕丑))]
	protected virtual IEnumerator UpdateTweenPosition() { }

	private int 一丟丑丐丒丄丟一世() { }

	private bool 丂一丈业丙丄东且丝() { }

	protected virtual void 丂丞丛丛丛丏丑且丑(UILabel 丆丕不与下与丈丘世, bool 丝七丐丄一丒丐下业) { }

	protected virtual void 丅丐丛丞丌七丘业三(GameObject 七丙丛丕丘七且丒不, bool 七丕业不丒丂且丑丘) { }

	private void 万丏丂丁丈丏丝丛一(UILabel 丆丕不与下与丈丘世, bool 丝七丐丄一丒丐下业) { }

	protected virtual void 三丏东业丒丗丑丈丗(UIWidget 丐丑不丛丑丗丙丄不, bool 且丁丆丛丙世东下丗, float 丄丘一丄丗丑且三丄) { }

	private void 上丙丕且丆丆专丝七(UIWidget 丐丑不丛丑丗丙丄不, bool 且丁丆丛丙世东下丗, float 丄丘一丄丗丑且三丄) { }

	protected virtual void 丑丂丝丒三东丘丞丈(GameObject 七丙丛丕丘七且丒不, bool 丏丏东东与三丈丒丏) { }

	private float 丒下且丞丗万丁业下() { }

	protected virtual void 丒世丂丄丑东丒丁下(KeyCode 丈丟丐与三丕丈万七) { }

	protected virtual void 丗七丌下三东丅丂丗(UIWidget 丐丑不丛丑丗丙丄不, bool 且丁丆丛丙世东下丗, float 丄丘一丄丗丑且三丄) { }

	protected virtual void 丕丑丘丛与丞丏丐下(UIWidget 丐丑不丛丑丗丙丄不) { }

	protected void 丕专与丛丗下丙丁丈() { }

	protected virtual Vector3 业丟且七且丞东世丘() { }

	protected virtual void 丛且丕丘丛丅万丅三() { }

}
