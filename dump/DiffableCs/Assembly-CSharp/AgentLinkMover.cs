//Type is in global namespace

[RequireComponent(typeof(NavMeshAgent))]
public class AgentLinkMover : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丄丌丄与丄丙丐丟丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NavMeshAgent agent; //Field offset: 0x20
		public AnimationCurve curve; //Field offset: 0x28
		public float duration; //Field offset: 0x30
		private Vector3 <startPos>5__2; //Field offset: 0x34
		private Vector3 <endPos>5__3; //Field offset: 0x40
		private float <normalizedTime>5__4; //Field offset: 0x4C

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
		public 丄丌丄与丄丙丐丟丛(int <>1__state) { }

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
	private sealed class 与丂丁丂丞丙丝七丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AgentLinkMover <>4__this; //Field offset: 0x20
		private NavMeshAgent <agent>5__2; //Field offset: 0x28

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
		public 与丂丁丂丞丙丝七丏(int <>1__state) { }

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
	private sealed class 世专东丘丄丄丁丒丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NavMeshAgent agent; //Field offset: 0x20
		public float height; //Field offset: 0x28
		public float duration; //Field offset: 0x2C
		private Vector3 <startPos>5__2; //Field offset: 0x30
		private Vector3 <endPos>5__3; //Field offset: 0x3C
		private float <normalizedTime>5__4; //Field offset: 0x48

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
		public 世专东丘丄丄丁丒丝(int <>1__state) { }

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
	private sealed class 丛一丐东丏丕丏丂下 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NavMeshAgent agent; //Field offset: 0x20
		private Vector3 <endPos>5__2; //Field offset: 0x28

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
		public 丛一丐东丏丕丏丂下(int <>1__state) { }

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
	private AnimationCurve _curve; //Field offset: 0x20
	[SerializeField]
	private float _duration; //Field offset: 0x28
	[SerializeField]
	private 丆丏丅丝丂丘专世上 _moveMethod; //Field offset: 0x2C
	[Header("special parameters")]
	[SerializeField]
	private float _parabolaHeight; //Field offset: 0x30

	public AgentLinkMover() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丄丌丄与丄丙丐丟丛))]
	private IEnumerator 丂专万下世东丏丘丏(NavMeshAgent 东丈丐丕且专丁丗丛, float 不丅七丞与丕丘丙丐, AnimationCurve 世丆丂七丈丅不丅东) { }

	[IteratorStateMachine(typeof(与丂丁丂丞丙丝七丏))]
	private IEnumerator 不丄丘下七且丆丄且() { }

	[IteratorStateMachine(typeof(丛一丐东丏丕丏丂下))]
	private IEnumerator 丐七丑丈世丙丟丝丗(NavMeshAgent 东丈丐丕且专丁丗丛) { }

	[IteratorStateMachine(typeof(世专东丘丄丄丁丒丝))]
	private IEnumerator 丝丏丑丑业丛丞丙专(NavMeshAgent 东丈丐丕且专丁丗丛, float 丁丞丆丐丑不下丑世, float 不丅七丞与丕丘丙丐) { }

}
