namespace PGCompany.DeviceAttestation;

internal abstract class 三丞与下丕万丅丛丞 : 丄丅七且业下丒丗下
{
	[CompilerGenerated]
	private struct 七丟丗东且丆丄丆丘 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"timedOut", "result"})]
		public AsyncUniTaskMethodBuilder<ValueTuple`2<Boolean, T>> <>t__builder; //Field offset: 0x0
		public UniTask<T> task; //Field offset: 0x0
		public string timeoutLogMessage; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<Boolean, T>> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丐丐丕丁专丙一丟丁 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<丈丛丟丘丕丅丐丙世> <>t__builder; //Field offset: 0x8
		public 三丞与下丕万丅丛丞 <>4__this; //Field offset: 0x40
		public bool forceRefresh; //Field offset: 0x48
		private string <tag>5__2; //Field offset: 0x50
		private 丈丛丟丘丕丅丐丙世 <result>5__3; //Field offset: 0x58
		private int <delayMilliseconds>5__4; //Field offset: 0x80
		private Awaiter<Int32> <>u__1; //Field offset: 0x88
		private int <attempt>5__5; //Field offset: 0x98
		private Awaiter<丈丛丟丘丕丅丐丙世> <>u__2; //Field offset: 0xA0
		private Awaiter <>u__3; //Field offset: 0xD8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	protected const int 丛丆丞丆专丕东丗万; //Field offset: 0x0
	private const int 一世上且丛丐丘且丅; //Field offset: 0x0
	private const int 丕丟且且丘丌丄丌丁; //Field offset: 0x0
	private const int 丛丝丏万丈不丕丄专; //Field offset: 0x0

	protected 三丞与下丕万丅丛丞() { }

	protected override UniTask 万业上丘丅丂业丞丕() { }

	protected abstract UniTask<丈丛丟丘丕丅丐丙世> 丌专丆丝不丟三且七(bool 丅丝丄与丞丙丂万丒) { }

	[AsyncStateMachine(typeof(丐丐丕丁专丙一丟丁))]
	public override UniTask<丈丛丟丘丕丅丐丙世> 丙业丛七与丝三业丒(bool 丅丝丄与丞丙丂万丒) { }

	[AsyncStateMachine(typeof(七丟丗东且丆丄丆丘))]
	protected static UniTask<ValueTuple`2<Boolean, T>> 丞上丟万丁丝丐不东(UniTask<T> 丗三丞丑丐业与丄丐, string 丈丙丒丂丂丄一丈丌) { }

	protected static 丈丛丟丘丕丅丐丙世 丟一下不丗丏丙业丆(Exception 一一丅丌三丐丄丗与) { }

}
