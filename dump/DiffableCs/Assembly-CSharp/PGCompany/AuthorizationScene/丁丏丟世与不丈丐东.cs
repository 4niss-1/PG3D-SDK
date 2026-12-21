namespace PGCompany.AuthorizationScene;

internal static class 丁丏丟世与不丈丐东
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Task`1<HashSet`1<String>>> <>9__4_0; //Field offset: 0x8
		public static Func<Single> <>9__4_1; //Field offset: 0x10
		public static Func<Single> <>9__4_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal Task<HashSet`1<String>> 七丐丄丄丛丏与万丁() { }

		internal float 世下七且业丟一丐丏() { }

		internal float 丙丄丁一丂不丁且丂() { }

	}

	[CompilerGenerated]
	private sealed class 丂上丆丝丌万七丅丁 : IEnumerator<ValueTuple`2<Single, 丄与与丌下丛丕丆东>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ValueTuple<Single, 丄与与丌下丛丕丆东> <>2__current; //Field offset: 0x14
		private IEnumerator<HashSet`1<String>> <getServerSlotsListCoroutine>5__2; //Field offset: 0x20
		private HashSet<String> <serverSlots>5__3; //Field offset: 0x28
		private Nullable<专丌七东丘不业上下<丛业丟丌丈不七丐丗>> <synchronizeSlotsResult>5__4; //Field offset: 0x30
		private IEnumerator <progressDispatch>5__5; //Field offset: 0x50
		private IEnumerator<Nullable`1<Boolean>> <resendTailCoroutine>5__6; //Field offset: 0x58
		private Nullable<Boolean> <resendTailResult>5__7; //Field offset: 0x60
		private int <attempt>5__8; //Field offset: 0x64
		private IEnumerator<Nullable`1<专丌七东丘不业上下<丛业丟丌丈不七丐丗>>> <synchronizeSlotsCoroutine>5__9; //Field offset: 0x68

		private override ValueTuple<Single, 丄与与丌下丛丕丆东> System.Collections.Generic.IEnumerator<(System.Single,PGCompany.AuthorizationScene.EnabledProgressSynchronization.Fail)>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public 丂上丆丝丌万七丅丁(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override ValueTuple<Single, 丄与与丌下丛丕丆东> System.Collections.Generic.IEnumerator<(System.Single,PGCompany.AuthorizationScene.EnabledProgressSynchronization.Fail)>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 七丁一下三丑丐丆丅
	{
		public object progressSyncControllerDoSyncSafeLock; //Field offset: 0x10
		public Nullable<专丌七东丘不业上下<丛业丟丌丈不七丐丗>> result; //Field offset: 0x18

		public 七丁一下三丑丐丆丅() { }

		internal void 万一丑丞丑丅丞业丘() { }

		internal void 丈丁丆丄丞丘丄丁丂() { }

		internal void 丕丁七业丌且丂丄丟(bool _) { }

		internal void 丙丞三丄丕一丐丕丙(丛业丟丌丈不七丐丗 reason, int errCode) { }

	}

	public enum 丄与与丌下丛丕丆东 : int
	{
		None = 0,
		Other = 1,
		ServerVersionIsGreater = 2,
		ProgressDisabled = 3,
		RequestContainsNotExistingSlot = 4,
		ProgressNotCreated = 5,
		SyncTimeout = 6,
	}

	[CompilerGenerated]
	private sealed class 丅丗丙丗专丘三下丕
	{
		public bool refused; //Field offset: 0x10

		public 丅丗丙丗专丘三下丕() { }

		internal void 上下不丞七丈丄丈七() { }

	}

	[CompilerGenerated]
	private sealed class 丌且丐丗三与丗丝丘 : IEnumerator<Nullable`1<Boolean>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Nullable<Boolean> <>2__current; //Field offset: 0x14
		private 丅丗丙丗专丘三下丕 <>8__1; //Field offset: 0x18
		private float <sentAt>5__2; //Field offset: 0x20

		private override Nullable<Boolean> System.Collections.Generic.IEnumerator<System.Boolean?>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public 丌且丐丗三与丗丝丘(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override Nullable<Boolean> System.Collections.Generic.IEnumerator<System.Boolean?>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 且丌七且丐丌专且丙 : IEnumerator<Nullable`1<专丌七东丘不业上下<丛业丟丌丈不七丐丗>>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Nullable<专丌七东丘不业上下<丛业丟丌丈不七丐丗>> <>2__current; //Field offset: 0x18
		public HashSet<String> serverSlots; //Field offset: 0x38
		private 七丁一下三丑丐丆丅 <>8__1; //Field offset: 0x40
		private float <sentAt>5__2; //Field offset: 0x48

		private override Nullable<专丌七东丘不业上下<丛业丟丌丈不七丐丗>> System.Collections.Generic.IEnumerator<PGCompany.OperationResult<Progress.SyncFailedReason>?>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 19
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 78
		}

		[DebuggerHidden]
		public 且丌七且丐丌专且丙(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override Nullable<专丌七东丘不业上下<丛业丟丌丈不七丐丗>> System.Collections.Generic.IEnumerator<PGCompany.OperationResult<Progress.SyncFailedReason>?>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private const int 与一专上七丝丗丕万; //Field offset: 0x0
	internal const float 丟业丙丅下三七万万; //Field offset: 0x0

	[IteratorStateMachine(typeof(丌且丐丗三与丗丝丘))]
	internal static IEnumerator<Nullable`1<Boolean>> 丁丒一丝丑丁丁七丝() { }

	internal static IEnumerator<HashSet`1<String>> 万丙丑丝东丞丗丏丗() { }

	[IteratorStateMachine(typeof(且丌七且丐丌专且丙))]
	internal static IEnumerator<Nullable`1<专丌七东丘不业上下<丛业丟丌丈不七丐丗>>> 上丟下三丈三丄下世(HashSet<String> 与丘且七三丂丂东三) { }

	internal static bool 专上七丝丘一丒丝丙(float 丞丒丐且不与不三丘, float 丁丕一业丙专丑丒丘, float 丙且与且下与丗丞不) { }

	[IteratorStateMachine(typeof(丂上丆丝丌万七丅丁))]
	internal static IEnumerator<ValueTuple`2<Single, 丄与与丌下丛丕丆东>> 丙丏七丆与业丆丏一() { }

}
