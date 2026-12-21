//Type is in global namespace

public class CategoryButtonsController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 上丄丄与业且丟与业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CategoryButtonsController <>4__this; //Field offset: 0x20
		private float <animationTimer>5__2; //Field offset: 0x28
		private BtnCategory <currentButton>5__3; //Field offset: 0x30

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
		public 上丄丄与业且丟与业(int <>1__state) { }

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
		public string btnName; //Field offset: 0x10

		public 丗丂丞专东丞一三丟() { }

		internal void 一丝不且丛丂丈丘丕(BtnCategory b) { }

	}

	public bool isConnectScene; //Field offset: 0x20
	public BtnCategory[] buttons; //Field offset: 0x28
	public float scaleMultypler; //Field offset: 0x30
	public float animTime; //Field offset: 0x34
	public UITable buttonsTable; //Field offset: 0x38
	public UITable buttonsTableSecond; //Field offset: 0x40
	public string currentBtnName; //Field offset: 0x48
	internal Action 一与丙业丞业不丆丟; //Field offset: 0x50
	private List<Action`1<BtnCategory>> 丌世丞丈丄丛万专丅; //Field offset: 0x58

	public List<Action`1<BtnCategory>> 丕丙下丏丆专丕丈丞
	{
		 get { } //Length: 122
	}

	public CategoryButtonsController() { }

	public void BtnClicked(string 丌且七丟万上且业下, bool 丈丏一丒丑丈丄东丗 = false) { }

	public List<Action`1<BtnCategory>> get_actions() { }

	private void Start() { }

	[IteratorStateMachine(typeof(上丄丄与业且丟与业))]
	private IEnumerator 丈丌丁七丂丛丄下丌() { }

	internal void 丌丂专下丄丞丗丆丘(string 丌且七丟万上且业下) { }

	[CompilerGenerated]
	private bool 东万一丗丈且上丛不(BtnCategory 世与专丘丅东丆丟丈) { }

}
