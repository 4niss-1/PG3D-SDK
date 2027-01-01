//Type is in global namespace

public class BtnCategory : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<上丐东丑三上丞一丐, bool> <>9__57_0; //Field offset: 0x8
		public static Func<上丐东丑三上丞一丐, bool> <>9__58_0; //Field offset: 0x10
		public static Func<上丐东丑三上丞一丐, bool> <>9__59_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 七七七不下丗下丏丗(上丐东丑三上丞一丐 x) { }

		internal bool 丒丐丗专丁与丌东丛(上丐东丑三上丞一丐 x) { }

		internal bool 丟三丙丄东一丐东丛(上丐东丑三上丞一丐 x) { }

	}

	[CompilerGenerated]
	private sealed class 丏丝丕且丞东丅上三 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BtnCategory <>4__this; //Field offset: 0x20
		public bool isButtonPressed; //Field offset: 0x28
		public bool instant; //Field offset: 0x29
		private float <animationTimer>5__2; //Field offset: 0x2C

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
		public 丏丝丕且丞东丅上三(int <>1__state) { }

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

	private bool 丛上下一丄业七丐丕; //Field offset: 0x20
	public Transform[] holdScale; //Field offset: 0x28
	public GameObject lockSprite; //Field offset: 0x30
	public UISprite normalState; //Field offset: 0x38
	public bool UsePressedStateColorFromGui; //Field offset: 0x40
	public UISprite pressedState; //Field offset: 0x48
	public UITweener btnAnimation; //Field offset: 0x50
	public GameObject mapEvent; //Field offset: 0x58
	public GameObject mapTournamentEvent; //Field offset: 0x60
	public CategoryButtonsController btnController; //Field offset: 0x68
	public bool isPressed; //Field offset: 0x70
	public bool isDefault; //Field offset: 0x71
	private Color 丘业丁丄丅丏丏不三; //Field offset: 0x74
	private Color 东丅丒丌丞与与世一; //Field offset: 0x84
	private Color 丘丈不丕且万丛丙丒; //Field offset: 0x94
	[HideInInspector]
	public float animTime; //Field offset: 0xA4
	public string btnName; //Field offset: 0xA8
	[HideInInspector]
	public bool wasPressed; //Field offset: 0xB0
	private bool 丂丒世丛不一与丞丙; //Field offset: 0xB1
	[CompilerGenerated]
	private EventHandler 下丕丑丑业且一丛丘; //Field offset: 0xB8
	[SerializeField]
	public List<BtnCategoryDependent> _dependents; //Field offset: 0xC0
	[SerializeField]
	public GameObject _silverShield; //Field offset: 0xC8
	[SerializeField]
	public GameObject _goldenShield; //Field offset: 0xD0
	[SerializeField]
	private UILabel[] _doubleRewardLabels; //Field offset: 0xD8
	[SerializeField]
	private 三丌业丏专七丘三丕 _gameMode; //Field offset: 0xE0
	[SerializeField]
	internal UIGrid gridIndicators; //Field offset: 0xE8
	[SerializeField]
	internal GameModeUnlocks unlocksController; //Field offset: 0xF0
	[SerializeField]
	private CategoryHint hint; //Field offset: 0xF8
	private NewDayWatcher 且丟三丈业丐七不世; //Field offset: 0x100

	public event EventHandler 下丕丑丑业且一丛丘
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal 三丌业丏专七丘三丕 三丌业丏专七丘三丕
	{
		 get { } //Length: 7
	}

	public bool 不上不三七丙丒丌不
	{
		 get { } //Length: 5
		 set { } //Length: 130
	}

	public bool 专丏且丞三下丐丝丗
	{
		 get { } //Length: 8
	}

	private NewDayWatcher 丕七丞下专下丂丑丄
	{
		 get { } //Length: 317
	}

	public BtnCategory() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丁丗世下七丒丑丏丒) { }

	public bool get_IsAnimationPlayed() { }

	public bool get_isEnable() { }

	public void OnClick() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPress(bool 丅丒上丆丈丂业不丘) { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丁丗世下七丒丑丏丒) { }

	public void set_isEnable(bool 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丏丝丕且丞东丅上三))]
	public IEnumerator SetButtonPressed(bool 丞丛丄万丌东丏丝上, bool 丝七丐丄一丒丐下业 = false) { }

	private void Start() { }

	private bool 丂丒丘丝专丛丟三丛() { }

	private void 七万丟丌世与丐丅丄(三丌业丏专七丘三丕[] 丂丘不七丛丕七业丂) { }

	private void 丄七丛专丞丏且三丂(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	internal void 丆丁丙东丄万丗丕丄() { }

	private NewDayWatcher 万丕且丂丕万且丄不() { }

	private void 不丂与丑不且丌丑上(float 丛万丝丝世丘业万丂) { }

	internal bool 丏丄丈丘丛丆三万丘() { }

	private void 丏丝丏丝业下东丅丂(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	internal void 丒丄一东不与东丙且() { }

	internal void 且且丏丝丕七七丈丟() { }

	private void 业丐丞下丗且丗丒丘() { }

	internal 三丌业丏专七丘三丕 东丄不丕三东万与丆() { }

	private void 丞三东专丒业丄丝丌(三丌业丏专七丘三丕[] 丂丘不七丛丕七业丂) { }

	private void 丞东丗丁万上丕专丙() { }

	private void 丟万万丕七世七丕且() { }

}
