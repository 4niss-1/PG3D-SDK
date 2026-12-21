//Type is in global namespace

public class CharacterSelectionView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UITexture> <>9__53_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 七丁丏丏一丞与且丒(UITexture x) { }

	}

	[CompilerGenerated]
	private sealed class 一丂七丛上丐丕丑丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CharacterSelectionView <>4__this; //Field offset: 0x20
		private Task<String> <task>5__2; //Field offset: 0x28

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
		public 一丂七丛上丐丕丑丏(int <>1__state) { }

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
	private sealed class 丘丂丑七丗丘丞丁丄
	{
		public 东丟丝一丑丘丄丅丐 data; //Field offset: 0x10

		public 丘丂丑七丗丘丞丁丄() { }

		internal void 丂丙丄与世不上丒丏(UITexture x) { }

	}

	private static Color 与丝丗丒一丁万丐丙; //Field offset: 0x0
	private static Color 丁专专丂丛丟与丈万; //Field offset: 0x10
	private static Color 与丛丂一丘丟丏七丗; //Field offset: 0x20
	[SerializeField]
	private CharacterInterfaceV2 _character; //Field offset: 0x20
	[SerializeField]
	private UILabel[] _levelLabel; //Field offset: 0x28
	[SerializeField]
	private UILabel[] _nameLabel; //Field offset: 0x30
	[SerializeField]
	private UILabel[] _clanNameLabel; //Field offset: 0x38
	[SerializeField]
	private UITexture[] _clanTexture; //Field offset: 0x40
	[SerializeField]
	private UILabel[] _coinsLabel; //Field offset: 0x48
	[SerializeField]
	private UILabel[] _gemsLabel; //Field offset: 0x50
	[SerializeField]
	private UILabel _needLevelLabel; //Field offset: 0x58
	[SerializeField]
	private UILabel[] _createCharacterPriceLabel; //Field offset: 0x60
	[SerializeField]
	private UILabel[] _createCharacterRealPriceLabel; //Field offset: 0x68
	[SerializeField]
	private UILabel[] _buyStateLabel; //Field offset: 0x70
	[SerializeField]
	[Space(10)]
	private GameObject _selectedState; //Field offset: 0x78
	[SerializeField]
	private GameObject _loadingState; //Field offset: 0x80
	[SerializeField]
	private GameObject _loadedState; //Field offset: 0x88
	[SerializeField]
	private GameObject _emptyState; //Field offset: 0x90
	[SerializeField]
	private GameObject _lockedState; //Field offset: 0x98
	[SerializeField]
	private GameObject _unlockedState; //Field offset: 0xA0
	[SerializeField]
	[Space(10)]
	private List<GameObject> _currencyPriceButton; //Field offset: 0xA8
	[SerializeField]
	private GameObject[] _realPriceButton; //Field offset: 0xB0
	[SerializeField]
	private GameObject[] _currencyPriceDisabledButton; //Field offset: 0xB8
	[SerializeField]
	private GameObject[] _realPriceDisabledButton; //Field offset: 0xC0
	private string 与丏丛一不丆七丅丞; //Field offset: 0xC8
	private string 丒丟七业世丂丟丗丕; //Field offset: 0xD0
	private Texture2D 丘三下业丌丑七丌万; //Field offset: 0xD8
	private string 丁三不不丒丂万与三; //Field offset: 0xE0
	private string 丂下丆丑丘且下不丘; //Field offset: 0xE8
	private Color 与丂一不丟三丌丞丗; //Field offset: 0xF0
	private bool 下丆与丘丁一丕丙且; //Field offset: 0x100
	private Coroutine 丌丟丈七一丝三一专; //Field offset: 0x108
	private SelectableButton 丗丑不丏丛丆丝丟丈; //Field offset: 0x110
	[CompilerGenerated]
	private int <丁一不专丙丌上业东>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private Transform <丁不一丒丝业世丅万>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private GameObject <丟丗丄丗丞丐万丂丒>k__BackingField; //Field offset: 0x128

	internal string 下丐丙丒丂丑丄丟丗
	{
		internal get { } //Length: 8
	}

	internal int 丌丝丗上丙丗三丈一
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal GameObject 丏业丁丕丙丂丏丆丈
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal SelectableButton 业且丒丅不丄丈下丌
	{
		internal get { } //Length: 153
	}

	internal string 丝不与丑丗丞丙丆丆
	{
		internal get { } //Length: 8
	}

	internal Transform 丟丆一下丞丐丅丝丈
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	private static CharacterSelectionView() { }

	public CharacterSelectionView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_CreateCharacter() { }

	public void U_RemoveCharacter() { }

	public void U_Select() { }

	public void U_Unlock() { }

	internal void 丁万丝丝万丂丏丙丅() { }

	internal void 丅丗丞丐业丁丁丘下(下丟丛丗丐丈丒专丛 丆万七丑三下与专丝, Dictionary<String, Object> 丂东世万丅丟世丏七) { }

	internal void 丈丌丒丝世丞一丒丆() { }

	internal SelectableButton 三丟东不不且丁丏丈() { }

	internal void 下丈东一丄丙业下下() { }

	internal void 丌东下三丟丏世与丒(丘东丏不丟七丌一一 丈丞丁丐丂上丑丁专, int 三丑三丕丐丛与丛专, bool 丆丌丞丈丞下三与丈) { }

	internal void 不丒丙一丗下七丛丞(丘东丏不丟七丌一一 丈丞丁丐丂上丑丁专, int 三丑三丕丐丛与丛专, int 专丁丅东丝丞七不与) { }

	private void 与丁下且万专七专丅() { }

	internal string 与丏万一上三丈上一() { }

	internal void 丐丈丝万且丝丌且上() { }

	[CompilerGenerated]
	internal void 丐下丁丌丏东业丟丘(GameObject 丒丂丐丘丂三丅丐丕) { }

	private void 丑丕且丒丕下丛东且() { }

	private void 丒丞三丒丆七丅丗专() { }

	[CompilerGenerated]
	internal void 专丝丐丑与丄世下丟(Transform 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal int 且丞东上丘丑丈丁丕() { }

	[IteratorStateMachine(typeof(一丂七丛上丐丕丑丏))]
	private IEnumerator 丕丄下上丘下丕东丗() { }

	[CompilerGenerated]
	internal GameObject 世东且一丘丑万世丑() { }

	private string 丙七丘世丕业东上世(int 三丑三丕丐丛与丛专) { }

	internal string 东丂丑丁丕丂丐上丞() { }

	private void 东专一丕丁丆万丂上() { }

	internal void 丝丗丄丒一丕不丄业() { }

	[CompilerGenerated]
	internal void 丝世丁丏丆且七三丘(int 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal Transform 丞丆丘世丝不丐丙丕() { }

}
