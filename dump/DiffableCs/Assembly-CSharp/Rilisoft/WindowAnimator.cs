namespace Rilisoft;

public class WindowAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丂丈丄丒丛丘丏专世 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WindowAnimator <>4__this; //Field offset: 0x20
		public bool playForward; //Field offset: 0x28
		private float <tick>5__2; //Field offset: 0x2C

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
		public 丂丈丄丒丛丘丏专世(int <>1__state) { }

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
	private sealed class 丌丌丏丕丟且一业丂 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WindowAnimator <>4__this; //Field offset: 0x20
		public Vector3 from; //Field offset: 0x28
		public Vector3 to; //Field offset: 0x34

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
		public 丌丌丏丕丟且一业丂(int <>1__state) { }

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
	private sealed class 丙丈业丒不丕丌丂丆
	{
		public bool isPlaying; //Field offset: 0x10

		public 丙丈业丒不丕丌丂丆() { }

		internal void 丆丐万丙万丏万东丐(GameObject o) { }

	}

	public enum 丛东丌丁丂丁丞丟丘
	{
		Forward = 0,
		Backward = 1,
	}

	private Coroutine 与一丕丒专丞丏丐世; //Field offset: 0x20
	private Coroutine 丙丒业上与丝上专下; //Field offset: 0x28
	private 一丐丙丂一丛丟万且[] 丄丟且丒一丒丅丅上; //Field offset: 0x30
	[CompilerGenerated]
	private 丛东丌丁丂丁丞丟丘 <下七丟世东丈一丝丁>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <丘万丕东丕丞上世丟>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private Action<bool, 丛东丌丁丂丁丞丟丘> 丗东丙丑东丞丑丑不; //Field offset: 0x40
	[SerializeField]
	private float _animationTime; //Field offset: 0x48
	[SerializeField]
	private AnimationCurve _scaleCurve; //Field offset: 0x50
	private GameObject[] 丆丗丞专东丐丆业丅; //Field offset: 0x58

	public event Action<bool, 丛东丌丁丂丁丞丟丘> 丗东丙丑东丞丑丑不
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public float 下丄专丈世与一丕丛
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public 丛东丌丁丂丁丞丟丘 丌丅丒七丏丙丁下丒
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool 丛世业一丅万不丘万
	{
		 get { } //Length: 9
	}

	public WindowAnimator() { }

	[CompilerGenerated]
	public void add_OnAnimationStateChanged(Action<bool, 丛东丌丁丂丁丞丟丘> 丁丗世下七丒丑丏丒) { }

	public void Animate(Vector3 下丛丏且丒丕丄丒丕, 丛东丌丁丂丁丞丟丘 丅七七万业业丌丑丑, bool 业丟丗一丏丝丐下专 = false) { }

	public void Animate(Vector3 丑丗丛专东丐下专丐, Vector3 下丛丏且丒丕丄丒丕, 丛东丌丁丂丁丞丟丘 丅七七万业业丌丑丑, bool 业丟丗一丏丝丐下专 = false) { }

	public bool get_AnimationPlaying() { }

	[CompilerGenerated]
	public 丛东丌丁丂丁丞丟丘 get_Direction() { }

	[CompilerGenerated]
	public float get_PlayProgress() { }

	private void OnDisable() { }

	[CompilerGenerated]
	public void remove_OnAnimationStateChanged(Action<bool, 丛东丌丁丂丁丞丟丘> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丅丆与不与丏丘三丏(float 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丂丈丄丒丛丘丏专世))]
	private IEnumerator 丅业上丅丐一丆丄与(bool 丐不丘丄七不不世与) { }

	private void 丆丌丙丑丗万丌丕丗(bool 丐丐东丐丐丂不丈丑) { }

	[IteratorStateMachine(typeof(丌丌丏丕丟且一业丂))]
	private IEnumerator 丈东丏丕七专七万丕(Vector3 丑丗丛专东丐下专丐, Vector3 下丛丏且丒丕丄丒丕) { }

	[CompilerGenerated]
	private void 下丌丐与丗丑丝丁东(丛东丌丁丂丁丞丟丘 丁丗世下七丒丑丏丒) { }

}
