//Type is in global namespace

public class MyUIInput : UIInput
{
	public enum 丁丆丁丐下丝下且丕 : int
	{
		None = 0,
		Reselect = 1,
		ReopenKeyboard = 2,
	}

	[CompilerGenerated]
	private sealed class 不丟丅丏丝七丑丄丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MyUIInput <>4__this; //Field offset: 0x20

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
		public 不丟丅丏丝七丑丄丗(int <>1__state) { }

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

	public float heightKeyboard; //Field offset: 0x130
	public Action onKeyboardInter; //Field offset: 0x138
	public Action onKeyboardCancel; //Field offset: 0x140
	public Action onKeyboardVisible; //Field offset: 0x148
	public Action onKeyboardHide; //Field offset: 0x150
	private bool 三丑与下丙丐丈丂丈; //Field offset: 0x158
	private UIInputOnGUI 丒丕万丒丏一丁丂丗; //Field offset: 0x160
	private bool 七丁丒丅东丈不丅专; //Field offset: 0x168

	public MyUIInput() { }

	private void Awake() { }

	public void DeselectInput() { }

	public float GetKeyboardHeight() { }

	private void OnApplicationPause(bool 丆丕一丕丗不且丟三) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected virtual void OnPress(bool 丘丟七丘一一丏丝业) { }

	protected virtual void OnSelect(bool 万不三万丈东丙丏丗) { }

	private void Update() { }

	internal static bool 丂丌世丁丌丒一三丞(UIInput 三且丙东丘东与世丂, UIInput 丁丈丒丌丐专丈专下) { }

	[IteratorStateMachine(typeof(不丟丅丏丝七丑丄丗))]
	private IEnumerator 三丌不世丞丛三专且() { }

	private void 丑丞丑丄丙丁且丙不() { }

	private void 丑丟丘不丘专丏丕丙(DeviceOrientation 丝丗与不丕七丝丕丛) { }

	private void 丘丒下丂丈丒且丑东() { }

	internal static 丁丆丁丐下丝下且丕 丙丙丙且东丁七丄丌(bool 东丕与丒丅不丟丈上, bool 上下丒丂丏七丒万三, bool 丁不丌七丝丗丅丕上, bool 万丛丞丐丐丐丙丕万, bool 与三丕丙丈丑丑丆三) { }

	protected void 丝丂丗且不不丑专下() { }

}
