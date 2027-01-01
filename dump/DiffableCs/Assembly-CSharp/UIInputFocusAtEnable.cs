//Type is in global namespace

[RequireComponent(typeof(UIInput))]
public class UIInputFocusAtEnable : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丏丙丕丛一专七丞丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIInputFocusAtEnable <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__2; //Field offset: 0x28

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
		public 丏丙丕丛一专七丞丏(int <>1__state) { }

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

	private const float 与丐且一一丈丅三丌; //Field offset: 0x0
	private bool 专丅丏下丗丗丘丅丁; //Field offset: 0x20
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private UIInput _input; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Применить только один раз")]
	private bool _onlyOnce; //Field offset: 0x30

	public UIInputFocusAtEnable() { }

	private void Awake() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丏丙丕丛一专七丞丏))]
	private IEnumerator 七丄丂丐丁七丗丆丞() { }

}
