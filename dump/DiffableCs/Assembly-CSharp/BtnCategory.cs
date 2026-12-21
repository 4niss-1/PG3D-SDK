//Type is in global namespace

public class BtnCategory : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<一且下丅丙丂一丒丕, Boolean> <>9__57_0; //Field offset: 0x8
		public static Func<一且下丅丙丂一丒丕, Boolean> <>9__58_0; //Field offset: 0x10
		public static Func<一且下丅丙丂一丒丕, Boolean> <>9__59_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丂丄万上七丌世且丛(一且下丅丙丂一丒丕 x) { }

		internal bool 上上一丗世丘丅丈丆(一且下丅丙丂一丒丕 x) { }

		internal bool 下丗丝与不丘丝丅万(一且下丅丙丂一丒丕 x) { }

	}

	[CompilerGenerated]
	private sealed class 丝下丝丄丄与七丛万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BtnCategory <>4__this; //Field offset: 0x20
		public bool isButtonPressed; //Field offset: 0x28
		public bool instant; //Field offset: 0x29
		private float <animationTimer>5__2; //Field offset: 0x2C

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
		public 丝下丝丄丄与七丛万(int <>1__state) { }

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

	private bool 丆且丌丈丁丐下一业; //Field offset: 0x20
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
	private Color 丑丄丌丝丂万丗不与; //Field offset: 0x74
	private Color 下丛东三丅一丕上丆; //Field offset: 0x84
	private Color 丈上丒丟丏与丞下丆; //Field offset: 0x94
	[HideInInspector]
	public float animTime; //Field offset: 0xA4
	public string btnName; //Field offset: 0xA8
	[HideInInspector]
	public bool wasPressed; //Field offset: 0xB0
	private bool 一丘丂不丄丂三业且; //Field offset: 0xB1
	[CompilerGenerated]
	private EventHandler 业丑丄东丄不丞丅丕; //Field offset: 0xB8
	[SerializeField]
	public List<BtnCategoryDependent> _dependents; //Field offset: 0xC0
	[SerializeField]
	public GameObject _silverShield; //Field offset: 0xC8
	[SerializeField]
	public GameObject _goldenShield; //Field offset: 0xD0
	[SerializeField]
	private UILabel[] _doubleRewardLabels; //Field offset: 0xD8
	[SerializeField]
	private 丅丐不丈丐下丒丝丈 _gameMode; //Field offset: 0xE0
	[SerializeField]
	internal UIGrid gridIndicators; //Field offset: 0xE8
	[SerializeField]
	internal GameModeUnlocks unlocksController; //Field offset: 0xF0
	[SerializeField]
	private CategoryHint hint; //Field offset: 0xF8
	private NewDayWatcher 丝丐丐与丞丘丅丅万; //Field offset: 0x100

	public event EventHandler 业丑丄东丄不丞丅丕
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal 丅丐不丈丐下丒丝丈 丅丐不丈丐下丒丝丈
	{
		internal get { } //Length: 7
	}

	private NewDayWatcher 丆丑丌丅丙丛丄丄丆
	{
		private get { } //Length: 317
	}

	public bool 三业丟且丟丙丟丙一
	{
		 get { } //Length: 8
	}

	public bool 丏一丝丙丄丒丟下不
	{
		 get { } //Length: 5
		 set { } //Length: 130
	}

	public BtnCategory() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丒丂丐丘丂三丅丐丕) { }

	public bool get_IsAnimationPlayed() { }

	public bool get_isEnable() { }

	public void OnClick() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPress(bool 东丕与丒丅不丟丈上) { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丒丂丐丘丂三丅丐丕) { }

	public void set_isEnable(bool 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丝下丝丄丄与七丛万))]
	public IEnumerator SetButtonPressed(bool 丗专万与丕丂丂丂丟, bool 丈丏一丒丑丈丄东丗 = false) { }

	private void Start() { }

	private void 一万一丕丒丐丁不且(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	internal void 丆丛丂丝丙下与丒一() { }

	private void 万丌丌丛丞且丟世丛(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private bool 三东七丞丕专下丆不() { }

	private void 上且丂东丛丈丛专丁() { }

	private void 下丂丑七丏丄丈丝丌() { }

	internal void 丒丅世丛丑与丈丈丆() { }

	internal 丅丐不丈丐下丒丝丈 且专丟丅下与不丈丁() { }

	internal void 丕上丐丝不丅丆丐丘() { }

	private NewDayWatcher 丙丝丈丗世丕三丝且() { }

	private void 业丂丝丐世上丈丑丂(丅丐不丈丐下丒丝丈[] 丛丕丛丙丕丑丕专丒) { }

	private void 业不一业七万丏丐丂(float 丕丆丏不与丟丟丈专) { }

	private void 丝丘丂丛不丈下丌世(丅丐不丈丐下丒丝丈[] 丛丕丛丙丕丑丕专丒) { }

	private void 丞丁丘不丈上丞世一() { }

	internal bool 丟丕丕丅丘丑世丐东() { }

}
