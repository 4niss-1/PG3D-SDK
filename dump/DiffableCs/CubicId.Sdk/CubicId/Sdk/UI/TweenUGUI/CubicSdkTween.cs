namespace CubicId.Sdk.UI.TweenUGUI;

public class CubicSdkTween : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Tween>d__25 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CubicSdkTween <>4__this; //Field offset: 0x20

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
		public <Tween>d__25(int <>1__state) { }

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

	[CompilerGenerated]
	private Action onComplete; //Field offset: 0x20
	protected bool _isActive; //Field offset: 0x28
	protected float _timeElapsed; //Field offset: 0x2C
	protected float _delayTimeElapsed; //Field offset: 0x30
	public bool loop; //Field offset: 0x34
	public float _delay; //Field offset: 0x38
	public float _timeOffset; //Field offset: 0x3C
	public float _duration; //Field offset: 0x40
	private bool revers; //Field offset: 0x44
	[SerializeField]
	public AnimationCurve animationCurve; //Field offset: 0x48
	private Coroutine tweenCoroutine; //Field offset: 0x50

	public event Action onComplete
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool IsActive
	{
		 get { } //Length: 5
	}

	public CubicSdkTween() { }

	[CompilerGenerated]
	public void add_onComplete(Action value) { }

	private void Complete() { }

	public bool get_IsActive() { }

	public virtual void GetInitial() { }

	protected virtual void OnUpdate(float value) { }

	[ContextMenu("Play")]
	public void Play() { }

	[ContextMenu("Play Revers")]
	public void PlayRevers() { }

	[CompilerGenerated]
	public void remove_onComplete(Action value) { }

	public virtual void SetFinal() { }

	public virtual void SetInitial() { }

	private void StartTween() { }

	[ContextMenu("Stop")]
	public void Stop() { }

	private void StopTween() { }

	[IteratorStateMachine(typeof(<Tween>d__25))]
	private IEnumerator Tween() { }

}
