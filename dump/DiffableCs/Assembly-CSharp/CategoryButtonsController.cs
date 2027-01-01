//Type is in global namespace

public class CategoryButtonsController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 三丂丈万万万丁三万
	{
		public string btnName; //Field offset: 0x10

		public 三丂丈万万万丁三万() { }

		internal void 丂丂丏丙丆万丅丅丝(BtnCategory b) { }

	}

	[CompilerGenerated]
	private sealed class 且丆世丑丈丗丕丆世 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CategoryButtonsController <>4__this; //Field offset: 0x20
		private float <animationTimer>5__2; //Field offset: 0x28
		private BtnCategory <currentButton>5__3; //Field offset: 0x30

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
		public 且丆世丑丈丗丕丆世(int <>1__state) { }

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

	public bool isConnectScene; //Field offset: 0x20
	public BtnCategory[] buttons; //Field offset: 0x28
	public float scaleMultypler; //Field offset: 0x30
	public float animTime; //Field offset: 0x34
	public UITable buttonsTable; //Field offset: 0x38
	public UITable buttonsTableSecond; //Field offset: 0x40
	public string currentBtnName; //Field offset: 0x48
	internal Action 世丄丅万丞丄万丄丌; //Field offset: 0x50
	private List<Action<BtnCategory>> 且丆不一丏丄丐丛丄; //Field offset: 0x58

	public List<Action<BtnCategory>> 丗东丈丕业三与丕丛
	{
		 get { } //Length: 122
	}

	public CategoryButtonsController() { }

	public void BtnClicked(string 丘东东丂且丒且丄丁, bool 丝七丐丄一丒丐下业 = false) { }

	public List<Action<BtnCategory>> get_actions() { }

	private void Start() { }

	[IteratorStateMachine(typeof(且丆世丑丈丗丕丆世))]
	private IEnumerator 丈且丁且丆丂丌东专() { }

	[CompilerGenerated]
	private bool 上且下业一且丁丄丁(BtnCategory 丒三下丝业三业丅丆) { }

	internal void 业一万丞丐丘下丞丞(string 丘东东丂且丒且丄丁) { }

}
