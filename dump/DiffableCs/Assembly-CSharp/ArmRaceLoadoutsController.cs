//Type is in global namespace

internal sealed class ArmRaceLoadoutsController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丄丅丌丐丗下一丄上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ArmRaceLoadoutsController <>4__this; //Field offset: 0x20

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
		public 丄丅丌丐丗下一丄上(int <>1__state) { }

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
	private sealed class 丗丂丞专东丞一三丟
	{
		public string preset; //Field offset: 0x10

		public 丗丂丞专东丞一三丟() { }

		internal bool 七丌丒丘一上丒丂丌(三万上丟上世丙与丁 l) { }

	}

	public int weaponId; //Field offset: 0x50
	public int killCountOnCurrentLevel; //Field offset: 0x54
	public float timeBetweenLoadouts; //Field offset: 0x58
	public 丞丟东丕丞下一丛丘 curWeapon; //Field offset: 0x60
	public 三万上丟上世丙与丁 selectedLoadout; //Field offset: 0x68
	private string 专一丐专丏丝丏东丅; //Field offset: 0x70
	private int 丟不业业一世万丁且; //Field offset: 0x78
	private WeaponContainer 丁丒丕丌丄丝丙七上; //Field offset: 0x80
	internal float 丙丙丌与丑专专业丞; //Field offset: 0x88
	internal float 专世上世不丗不丘丛; //Field offset: 0x8C
	public Action movedToNextLevel; //Field offset: 0x90
	public Action addedKill; //Field offset: 0x98

	public 丑丕丗丌丑上丏丘七 三丁丛丙丆丟七丕七
	{
		 get { } //Length: 116
	}

	public bool 三东下万丅丛下丏七
	{
		 get { } //Length: 77
	}

	public int 丗三丄丙丝丕与丕丕
	{
		 get { } //Length: 6
	}

	public int 东丒丛东丌丁丕丆丂
	{
		 get { } //Length: 79
	}

	public bool 丞世丘世且丛丞世业
	{
		 get { } //Length: 106
	}

	public ArmRaceLoadoutsController() { }

	private void Awake() { }

	public void CheckKillWithWeapon(string 丕丘专丝万丟丂丐丟) { }

	public int get_CurrentLevel() { }

	public 丑丕丗丌丑上丏丘七 get_CurrentWeapon() { }

	public bool get_HasWinnerLevel() { }

	public bool get_isFinalLoadout() { }

	public int get_MaxLevel() { }

	public int GetLevelOfWeapon(string 丕丘专丝万丟丂丐丟) { }

	public void GiveLoadoutWeapon(int 丅丐丝与一丌丛丑丒) { }

	public int LoadoutNumberInList(丑丕丗丌丑上丏丘七 专一丅东丏东丅丘与) { }

	private void Start() { }

	public void StartActions() { }

	private static string 一世丑丒丁丞丗世丁(string 与丐丒丒与专上丕东) { }

	private string 丂丛丟丟专丆与丌下() { }

	private void 万丑专一丑丈丘丐丏(int 专一丅东丏东丅丘与) { }

	internal bool 万专丕三专丆丐专丛() { }

	internal static string 三丟丗丄业七上业丙() { }

	internal static bool 下丑丐三丈七丐不且(string 一丟丘丅专丂丈丒万, string 丁世专万与丈万丑丙, int 不丞丙七世丌三三丆, string 三丙丕丟丁丗丘丙下, int 丞上丆丘丏下七丑不) { }

	private void 丐丘与丑丆业丆丐丒() { }

	internal static 三万上丟上世丙与丁 丒丄七丕东丑东丘世(string 一丁上丗不一丂不与) { }

	private int 专与丑丐丝丟丛丐不(int 且丈丕丙七且丒丙东) { }

	internal static string 丕丝业丘一业丆七丁(string 专七七三丟丌丛上丝, string 丏丆丙丂东丑三三业) { }

	private static string 世业丛上上丛丟下丞(string 丐业三三丛丙丗丁丟) { }

	private void 东丑三下丑丄世万丒() { }

	[IteratorStateMachine(typeof(丄丅丌丐丗下一丄上))]
	private IEnumerator 丟不丛与丙丟东丂丘() { }

}
