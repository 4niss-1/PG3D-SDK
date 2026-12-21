namespace Rilisoft;

public class WindowAnimator : MonoBehaviour
{
	internal enum 丄丌三丟专丗丁丄东 : int
	{
		Forward = 0,
		Backward = 1,
	}

	[CompilerGenerated]
	private sealed class 丈丘丆丕丌世丘丝东
	{
		public bool isPlaying; //Field offset: 0x10

		public 丈丘丆丕丌世丘丝东() { }

		internal void 丈丗万丏东与专丑三(GameObject o) { }

	}

	[CompilerGenerated]
	private sealed class 丕三丘与丟丈丈丈东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WindowAnimator <>4__this; //Field offset: 0x20
		public Vector3 from; //Field offset: 0x28
		public Vector3 to; //Field offset: 0x34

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
		public 丕三丘与丟丈丈丈东(int <>1__state) { }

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
	private sealed class 丛丁丒丕丞丝丄丞世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WindowAnimator <>4__this; //Field offset: 0x20
		public bool playForward; //Field offset: 0x28
		private float <tick>5__2; //Field offset: 0x2C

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
		public 丛丁丒丕丞丝丄丞世(int <>1__state) { }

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

	private Coroutine 丟丂丛丐丄业业三东; //Field offset: 0x20
	private Coroutine 丙下与且东丏丟且丑; //Field offset: 0x28
	private 丒丝丗丕下专丞丘丄[] 丏业且世一丟与丈丞; //Field offset: 0x30
	[CompilerGenerated]
	private 丄丌三丟专丗丁丄东 <丂七丐丏丈丈丈丛丑>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <且专丟丄不丟下东丗>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private Action<Boolean, 丄丌三丟专丗丁丄东> 丁丄丕下丕丄丁丛上; //Field offset: 0x40
	[SerializeField]
	private float _animationTime; //Field offset: 0x48
	[SerializeField]
	private AnimationCurve _scaleCurve; //Field offset: 0x50
	private GameObject[] 七东丂东丈丙专丏丏; //Field offset: 0x58

	public event Action<Boolean, 丄丌三丟专丗丁丄东> 丁丄丕下丕丄丁丛上
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public private float 丁上丁丌丒丙上丟丂
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public bool 七丐丘丑丐丁丅丆丐
	{
		 get { } //Length: 9
	}

	public private 丄丌三丟专丗丁丄东 东丂丁丏专且上丙与
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public WindowAnimator() { }

	[CompilerGenerated]
	public void add_OnAnimationStateChanged(Action<Boolean, 丄丌三丟专丗丁丄东> 丒丂丐丘丂三丅丐丕) { }

	public void Animate(Vector3 丟丛上丗三丒丗丘丁, 丄丌三丟专丗丁丄东 三与丙丘丕上丝业丅, bool 丙下专丑丐丘三丌三 = false) { }

	public void Animate(Vector3 丘丞丏下且丛丒上丈, Vector3 丟丛上丗三丒丗丘丁, 丄丌三丟专丗丁丄东 三与丙丘丕上丝业丅, bool 丙下专丑丐丘三丌三 = false) { }

	public bool get_AnimationPlaying() { }

	[CompilerGenerated]
	public 丄丌三丟专丗丁丄东 get_Direction() { }

	[CompilerGenerated]
	public float get_PlayProgress() { }

	private void OnDisable() { }

	[CompilerGenerated]
	public void remove_OnAnimationStateChanged(Action<Boolean, 丄丌三丟专丗丁丄东> 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丕三丘与丟丈丈丈东))]
	private IEnumerator 丂丝丏丅丙丞与丘七(Vector3 丘丞丏下且丛丒上丈, Vector3 丟丛上丗三丒丗丘丁) { }

	private void 七东丗七万世万丐下(bool 丏丈丌丘丛丏丘专且) { }

	[IteratorStateMachine(typeof(丛丁丒丕丞丝丄丞世))]
	private IEnumerator 丗不丕丟丁丄世上丙(bool 三丏丁不丟丁丑丞丝) { }

	[CompilerGenerated]
	private void 丕七丆一丝丑业与与(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 东下丘丂下丘丆丂丑(丄丌三丟专丗丁丄东 丒丂丐丘丂三丅丐丕) { }

}
