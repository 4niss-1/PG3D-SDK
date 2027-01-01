namespace PGCompany.DeviceAttestation;

internal abstract class 丒三丛与世丆专且丒 : 与不丏丒不丛且丁丛
{
	[CompilerGenerated]
	private struct 一丂丛三丗丈世东丂 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<丐下上丛丅丄丆丕丕> <>t__builder; //Field offset: 0x8
		public 丒三丛与世丆专且丒 <>4__this; //Field offset: 0x40
		public bool forceRefresh; //Field offset: 0x48
		private string <tag>5__2; //Field offset: 0x50
		private 丐下上丛丅丄丆丕丕 <result>5__3; //Field offset: 0x58
		private int <delayMilliseconds>5__4; //Field offset: 0x80
		private Awaiter<int> <>u__1; //Field offset: 0x88
		private int <attempt>5__5; //Field offset: 0x98
		private Awaiter<丐下上丛丅丄丆丕丕> <>u__2; //Field offset: 0xA0
		private Awaiter <>u__3; //Field offset: 0xD8

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丝丈丏上丟丞丟丙丌 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"timedOut", "result"})]
		public AsyncUniTaskMethodBuilder<ValueTuple<bool, T>> <>t__builder; //Field offset: 0x0
		public UniTask<T> task; //Field offset: 0x0
		public string timeoutLogMessage; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<bool, T>> <>u__1; //Field offset: 0x0

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	protected const int 丐不万东世专丐丌丐; //Field offset: 0x0
	private const int 丐丝丅万丒上丆丞且; //Field offset: 0x0
	private const int 专丂丆东丟丗丕一丒; //Field offset: 0x0
	private const int 丌东丙丁与业与丒丙; //Field offset: 0x0

	protected 丒三丛与世丆专且丒() { }

	protected static 丐下上丛丅丄丆丕丕 一丛与上且丝丏丏丒(Exception 下丐丅丗丞三丁丗业) { }

	protected abstract UniTask<丐下上丛丅丄丆丕丕> 丅丕下业丄万上东不(bool 丙丏丁与丆专丕与丒) { }

	[AsyncStateMachine(typeof(丝丈丏上丟丞丟丙丌))]
	protected static UniTask<ValueTuple<bool, T>> 丏东丒丞丈丕东丞丆(UniTask<T> 世丝丐丌丄三不丌丁, string 三三丗三丟丘丄一丆) { }

	[AsyncStateMachine(typeof(一丂丛三丗丈世东丂))]
	public UniTask<丐下上丛丅丄丆丕丕> 丟丈丙丑世丂丗丑丆(bool 丙丏丁与丆专丕与丒) { }

	protected virtual UniTask 丟丕丙东丐世丐不万() { }

}
