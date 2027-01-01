//Type is in global namespace

internal sealed class ControlSizeController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UISprite, bool> <>9__22_0; //Field offset: 0x8
		public static Func<UISprite, bool> <>9__22_1; //Field offset: 0x10
		public static Func<UISprite, int> <>9__39_0; //Field offset: 0x18
		public static Func<UISprite, bool> <>9__44_0; //Field offset: 0x20
		public static Func<UISprite, bool> <>9__50_0; //Field offset: 0x28
		public static Func<UIBasicSprite, bool> <>9__50_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 万丅丏丅丑丐业东七(UISprite b) { }

		internal bool 丏七丅专上下丒丐丑(UISprite j) { }

		internal bool 专丄世丝东世丁丂丕(UIBasicSprite sp) { }

		internal bool 丕专丈丒丟不一丄一(UISprite j) { }

		internal bool 东万七丝丝丄业且三(UISprite b) { }

		internal int 东丛丒专丆丁世专丄(UISprite s) { }

	}

	[CompilerGenerated]
	private sealed class 上七丗丗丐世三且业 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ControlSizeController <>4__this; //Field offset: 0x20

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
		public 上七丗丗丐世三且业(int <>1__state) { }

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
	private sealed class 丙丈业丒不丕丌丂丆
	{
		public ControlSizeController <>4__this; //Field offset: 0x10
		public ControlSize cs; //Field offset: 0x18

		public 丙丈业丒不丕丌丂丆() { }

		internal 丈丂丐丄不业丐三丑 丈丝丕丞丌丆丌丏丐(UISprite j) { }

		internal bool 业丅丒业丁业丗丌丏(float w) { }

	}

	internal const string 下一丁丆世七一丑丅; //Field offset: 0x0
	[CompilerGenerated]
	private static ControlSizeController <专且丈且下下丏上丂>k__BackingField; //Field offset: 0x0
	internal const string 丂丕不与万万丆一三; //Field offset: 0x0
	private float 丞东不且丛一不七三; //Field offset: 0x20
	private float 七丘三不丟丄世与上; //Field offset: 0x24
	private readonly float 下丅三万不东丟丌丏; //Field offset: 0x28
	private readonly float 丙七七且丙丈世下丟; //Field offset: 0x2C
	public UISprite _currentSprite; //Field offset: 0x30
	private List<丈丂丐丄不业丐三丑> 下丄世丄丆与丄丝丈; //Field offset: 0x38
	private UISprite[] 业丒与丑丒丆丛丆丛; //Field offset: 0x40
	private float 上下七丝三三上丙丂; //Field offset: 0x48
	private bool[] 丛丒丆丟丗丏丁丙一; //Field offset: 0x50
	public UISprite _brMap; //Field offset: 0x58
	public UISprite _weaponPanel; //Field offset: 0x60
	public UISprite[] _weaponPanelSprites; //Field offset: 0x68
	internal 世丞下与丆丛丁世丕 丂丂丐万丞丕丐与且; //Field offset: 0x70
	internal 丟专东一丅业丕三下 丙丛万世丞万丌丞丗; //Field offset: 0x78
	public ControlSizeView view; //Field offset: 0x80
	private Coroutine 丄丕与与丘丄丏且丕; //Field offset: 0x88

	internal static ControlSizeController 丞丙丞丈东丝丛丅专
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		 set { } //Length: 81
	}

	public ControlSizeController() { }

	private void Awake() { }

	public void CheckAllButtonsForCollision() { }

	public bool CheckBRMapCollision(UISprite 上丂丘世丙世丐丈上, Vector3 丘丘丒下且七下丄丁, int 丟专七且丂丛丞专丌, out Vector2 丞丟丝丞一万世一丄) { }

	public bool CheckBRMapCollision(UISprite 上丂丘世丙世丐丈上, Vector3 丘丘丒下且七下丄丁, int 丟专七且丂丛丞专丌) { }

	public bool CheckWeaponPanelCollision(UISprite 上丂丘世丙世丐丈上, Vector3 丘丘丒下且七下丄丁, int 丟专七且丂丛丞专丌, bool 七丅丐丝丌世业业丕 = false) { }

	public bool CheckWeaponPanelCollision(UISprite 上丂丘世丙世丐丈上, Vector3 丘丘丒下且七下丄丁, int 丟专七且丂丛丞专丌, out Vector2 丞丟丝丞一万世一丄, bool 七丅丐丝丌世业业丕 = false) { }

	public void HandleAlphaSliderChanged(UISlider 业丞丒丌丗丈丐丆上) { }

	public void HandleCancelButton() { }

	public void HandleControlButton(UISprite 丅且丘业且下上丘与, UISlider 业丞丒丌丗丈丐丆上) { }

	public void HandleDefaultButton() { }

	public void HandleSaveButton() { }

	public void HandleSizeSliderChanged(UISlider 业丞丒丌丗丈丐丆上) { }

	private void OnDestroy() { }

	public void SaveControlSize() { }

	private void 丂丛且丕丛且丈丐且() { }

	private bool 丅东丌且丞丌丗不七(UISprite 上丂丘世丙世丐丈上, Vector2 丘丘丒下且七下丄丁, int 丟专七且丂丛丞专丌, out Vector2 丐丅下丁与丛丝丑丗, bool 万丝不丞丑业丝丅丕 = false) { }

	private void 上丗丑丟世与世丑不(UISprite 丅且丘业且下上丘与) { }

	private void 下丙上丘与且万东丆(UISlider 业丞丒丌丗丈丐丆上, bool 东丈丞丐专丄丘且丟 = false) { }

	private void 丌丈业上三七一丆丑(UISprite 丅且丘业且下上丘与, float 丕丘三丌七丒丄三丌) { }

	private float 丌专丂丞一世丂丗不(float 东丞丗下不丒丘丏不, float 丌丛丘业丁丅丑丂丈) { }

	private bool 与丈丄且东东上丗丅(ButtonJoystickAdjust 东丄且上丆丟且丆丒, 丈丂丐丄不业丐三丑 丟三丏且丕世丆上三) { }

	internal void 与丌丄东不丑业一世() { }

	private float 与丐东一丙丗三丑丑(UISprite 丟丝丛上丑不丛丒业) { }

	[CompilerGenerated]
	internal static ControlSizeController 与丟丏丏丌丛丟专丝() { }

	[CompilerGenerated]
	internal static void 丑下丟东丌丟丕丝丑(ControlSizeController 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private float 丑世万丕丘不世丂世(UISprite 世丙丂丟丂丂丌七专) { }

	internal static void 专丌丈专专丄世且七(bool 丆丗丑不丝丙丝丆丄, Action 丕世一且丂世丐丕万 = null) { }

	private void 丕丄丄业丙丙万七专(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private bool 业七丂与丂丕丆丏丛(UISprite 上丂丘世丙世丐丈上, Vector2 丘丘丒下且七下丄丁, int 丟专七且丂丛丞专丌, out Vector2 丝不丕丒专丅丆三三, bool 万丝不丞丑业丝丅丕 = false, bool 七丅丐丝丌世业业丕 = false, int 丞万且丏丌丙丄丌三 = 0, int 业丂专且业丈丁丏丌 = 0) { }

	private bool 业七丂与丂丕丆丏丛(UISprite 上丂丘世丙世丐丈上, Vector2 丘丘丒下且七下丄丁, int 丟专七且丂丛丞专丌, bool 七丅丐丝丌世业业丕 = false, int 丞万且丏丌丙丄丌三 = 0, int 业丂专且业丈丁丏丌 = 0) { }

	private bool 业七丂与丂丕丆丏丛(UISprite 上丂丘世丙世丐丈上, Vector2 丘丘丒下且七下丄丁, int 丟专七且丂丛丞专丌) { }

	[IteratorStateMachine(typeof(上七丗丗丐世三且业))]
	private IEnumerator 丝丁丝丑不丐万丐丘() { }

}
