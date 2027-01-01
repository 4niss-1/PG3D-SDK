//Type is in global namespace

public class MyUIInput : UIInput
{
	[CompilerGenerated]
	private sealed class 丁丈丅丅丁丛丅丟丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MyUIInput <>4__this; //Field offset: 0x20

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
		public 丁丈丅丅丁丛丅丟丛(int <>1__state) { }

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

	internal enum 不专东上丗丈丄丙与
	{
		None = 0,
		Reselect = 1,
		ReopenKeyboard = 2,
	}

	public float heightKeyboard; //Field offset: 0x130
	public Action onKeyboardInter; //Field offset: 0x138
	public Action onKeyboardCancel; //Field offset: 0x140
	public Action onKeyboardVisible; //Field offset: 0x148
	public Action onKeyboardHide; //Field offset: 0x150
	private bool 丅东七一七万丗七七; //Field offset: 0x158
	private UIInputOnGUI 与东万丌业丕丕丘专; //Field offset: 0x160
	private bool 万一丄丂丈丟上丄丝; //Field offset: 0x168

	public MyUIInput() { }

	private void Awake() { }

	public void DeselectInput() { }

	public float GetKeyboardHeight() { }

	private void OnApplicationPause(bool 丗不丝丝丐丑丘丘丝) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected override void OnPress(bool 七丕业不丒丂且丑丘) { }

	protected override void OnSelect(bool 丆下一三世丈丞丆东) { }

	private void Update() { }

	private void 万丙专专上三丈丝丏(DeviceOrientation 丈丈丝且丂万丙丛丅) { }

	private void 上丅丐万不丑丟且丛() { }

	[IteratorStateMachine(typeof(丁丈丅丅丁丛丅丟丛))]
	private IEnumerator 世万丑丏丟丒丛丛丕() { }

	protected void 丘丅丐三专丒丝丗下() { }

	internal static 不专东上丗丈丄丙与 业丒丑七一丝上且东(bool 丅丒上丆丈丂业不丘, bool 丒丈且丗丝专丅专七, bool 万丙丂丟丛丘丟丗三, bool 丑且七丄一丄丈丄丕, bool 丄丁丛丝丅丅一丛万) { }

	private void 东丗丏业丕一丗丛世() { }

	internal static bool 丝丒且丆不三丏丁万(UIInput 下不专东七丕丏丛丈, UIInput 丙丒丑丂丟三丌丟丕) { }

}
