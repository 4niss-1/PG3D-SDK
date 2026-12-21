//Type is in global namespace

[RequireComponent(typeof(NavMeshAgent))]
public class AgentLinkMover : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 一丗丐上丆且丟上丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NavMeshAgent agent; //Field offset: 0x20
		private Vector3 <endPos>5__2; //Field offset: 0x28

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
		public 一丗丐上丆且丟上丛(int <>1__state) { }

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
	private sealed class 丑丆丆且七丞丞丅丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AgentLinkMover <>4__this; //Field offset: 0x20
		private NavMeshAgent <agent>5__2; //Field offset: 0x28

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
		public 丑丆丆且七丞丞丅丑(int <>1__state) { }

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
	private sealed class 且与丕丒丞丌世与丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NavMeshAgent agent; //Field offset: 0x20
		public float height; //Field offset: 0x28
		public float duration; //Field offset: 0x2C
		private Vector3 <startPos>5__2; //Field offset: 0x30
		private Vector3 <endPos>5__3; //Field offset: 0x3C
		private float <normalizedTime>5__4; //Field offset: 0x48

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
		public 且与丕丒丞丌世与丘(int <>1__state) { }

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
	private sealed class 丞不丐丏丐丑丙丟丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NavMeshAgent agent; //Field offset: 0x20
		public AnimationCurve curve; //Field offset: 0x28
		public float duration; //Field offset: 0x30
		private Vector3 <startPos>5__2; //Field offset: 0x34
		private Vector3 <endPos>5__3; //Field offset: 0x40
		private float <normalizedTime>5__4; //Field offset: 0x4C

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
		public 丞不丐丏丐丑丙丟丄(int <>1__state) { }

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

	[SerializeField]
	private AnimationCurve _curve; //Field offset: 0x20
	[SerializeField]
	private float _duration; //Field offset: 0x28
	[SerializeField]
	private 丕上东业世丑丁丐丞 _moveMethod; //Field offset: 0x2C
	[Header("special parameters")]
	[SerializeField]
	private float _parabolaHeight; //Field offset: 0x30

	public AgentLinkMover() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丑丆丆且七丞丞丅丑))]
	private IEnumerator 上万东三丌丗丞丙世() { }

	[IteratorStateMachine(typeof(且与丕丒丞丌世与丘))]
	private IEnumerator 丌丘丙上东丆丏丑丕(NavMeshAgent 不丁丙丘丟丟丏三丌, float 丗丕丒丏业丐三丗丟, float 上丆丈丗且丝丙丞七) { }

	[IteratorStateMachine(typeof(一丗丐上丆且丟上丛))]
	private IEnumerator 丗且丑丛丛七下丒丐(NavMeshAgent 不丁丙丘丟丟丏三丌) { }

	[IteratorStateMachine(typeof(丞不丐丏丐丑丙丟丄))]
	private IEnumerator 东三丙丑丟丗丛下丆(NavMeshAgent 不丁丙丘丟丟丏三丌, float 上丆丈丗且丝丙丞七, AnimationCurve 丏丂不丁不一下丏丛) { }

}
