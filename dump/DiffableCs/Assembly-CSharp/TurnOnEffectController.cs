//Type is in global namespace

public class TurnOnEffectController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丈丘丁丕专丘且丄丗 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurnOnEffectController <>4__this; //Field offset: 0x20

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
		public 丈丘丁丕专丘且丄丗(int <>1__state) { }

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

	[SerializeField]
	private List<GameObject> effect; //Field offset: 0x20
	[SerializeField]
	private float timeRemainingInSeconds; //Field offset: 0x28
	[Header("TuerOff by Click")]
	[SerializeField]
	private bool turnOffByClick; //Field offset: 0x2C
	[Header("TuerOff by timer")]
	[SerializeField]
	private bool turnOffByTime; //Field offset: 0x2D

	public TurnOnEffectController() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丈丘丁丕专丘且丄丗))]
	private IEnumerator 万丘丁专丕万丑丝丐() { }

	private void 丐丒丑丅丛丑丙专丗() { }

}
