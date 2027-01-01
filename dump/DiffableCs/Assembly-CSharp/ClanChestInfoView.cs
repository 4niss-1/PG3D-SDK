//Type is in global namespace

public class ClanChestInfoView : PGBehaviour, 丏丆丑且一三不丌丂, 丛与丆丘世丅丌丛丄
{
	[CompilerGenerated]
	private sealed class 丁上丙且丅丛丙上上 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private WaitForSeconds <waitUpdateTimerCoroutine>5__2; //Field offset: 0x20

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
		public 丁上丙且丅丛丙上上(int <>1__state) { }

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

	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x50
	private Vector4 丐不丙与丐业一与丆; //Field offset: 0x58
	private 丛业丕与世丄丈丏丄 上丂丝丑且专三丒不; //Field offset: 0x68
	[CompilerGenerated]
	private Action 丏丝丛丕七不上一丞; //Field offset: 0x70
	[SerializeField]
	private UIBasicSprite _chestTexture; //Field offset: 0x78
	[SerializeField]
	private List<GameObject> _progressObjects; //Field offset: 0x80
	[SerializeField]
	private List<UIBasicSprite> _progressSprites; //Field offset: 0x88
	[SerializeField]
	private List<UILabel> _progressLabels; //Field offset: 0x90
	[SerializeField]
	private List<UILabel> _headerLabels; //Field offset: 0x98
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0xA0
	[SerializeField]
	private UIWrapContent _wrap; //Field offset: 0xA8
	[SerializeField]
	private GameObject _medalsLeftObject; //Field offset: 0xB0
	[SerializeField]
	private UILabel _medalsLeftLabel; //Field offset: 0xB8
	[SerializeField]
	private GameObject _chestOpenedObject; //Field offset: 0xC0
	[Header(">>> parts count labels <<<")]
	[SerializeField]
	private UITable _guaranteedRarityTable; //Field offset: 0xC8
	[SerializeField]
	private UITable _randomRarityTable; //Field offset: 0xD0

	public event Action 丏丝丛丕七不上一丞
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 丕三与丂丂万下丏丝
	{
		 get { } //Length: 35
	}

	public ClanChestInfoView() { }

	[CompilerGenerated]
	public void add_OnClose(Action 丁丗世下七丒丑丏丒) { }

	public bool get___InterfaceEnabled() { }

	public void Hide() { }

	public void HideWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnClose(Action 丁丗世下七丒丑丏丒) { }

	public void Show(丛业丕与世丄丈丏丄 丁丕丐丕丗丞三丝丁) { }

	public void ShowWindow() { }

	public void U_BackRequest() { }

	[IteratorStateMachine(typeof(丁上丙且丅丛丙上上))]
	private IEnumerator 七丁丙不下丄丆丂三() { }

	private void 丆一专丝丒丗丄世一() { }

}
