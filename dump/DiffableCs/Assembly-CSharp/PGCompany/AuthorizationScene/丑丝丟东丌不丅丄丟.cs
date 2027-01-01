namespace PGCompany.AuthorizationScene;

internal static class 丑丝丟东丌不丅丄丟
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Task<HashSet<string>>> <>9__4_0; //Field offset: 0x8
		public static Func<float> <>9__4_1; //Field offset: 0x10
		public static Func<float> <>9__4_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal float 三丒丘一丅丄丅丁丑() { }

		internal float 丘丁且业丘下三丄丘() { }

		internal Task<HashSet<string>> 丙东丙丈七丌七不丏() { }

	}

	[CompilerGenerated]
	private sealed class 丂专万且丁七专专与
	{
		public bool refused; //Field offset: 0x10

		public 丂专万且丁七专专与() { }

		internal void 丟丟丙丅丈东丅丝一() { }

	}

	internal enum 七丛世七专且不七七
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
	private sealed class 万丘丘且与东丂丕丞
	{
		public object progressSyncControllerDoSyncSafeLock; //Field offset: 0x10
		public Nullable<东丕不丟上三丛丕上<与东七丛三丆丈专一>> result; //Field offset: 0x18

		public 万丘丘且与东丂丕丞() { }

		internal void 丏丐丑东丅丞万丛丘() { }

		internal void 丕丁丄万业丂丁丕丑(与东七丛三丆丈专一 reason, int errCode) { }

		internal void 丙万丗与一上丆丘一() { }

		internal void 丛丆丈丂丝且一世丐(bool _) { }

	}

	[CompilerGenerated]
	private sealed class 丈专丗丆丒且世丂专 : IEnumerator<Nullable<bool>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Nullable<bool> <>2__current; //Field offset: 0x14
		private 丂专万且丁七专专与 <>8__1; //Field offset: 0x18
		private float <sentAt>5__2; //Field offset: 0x20

		private Nullable<bool> System.Collections.Generic.IEnumerator<System.Boolean?>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 69
		}

		[DebuggerHidden]
		public 丈专丗丆丒且世丂专(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private Nullable<bool> System.Collections.Generic.IEnumerator<System.Boolean?>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 不且丐三一丟世丈专 : IEnumerator<ValueTuple<float, 七丛世七专且不七七>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ValueTuple<float, 七丛世七专且不七七> <>2__current; //Field offset: 0x14
		private IEnumerator<HashSet<string>> <getServerSlotsListCoroutine>5__2; //Field offset: 0x20
		private HashSet<string> <serverSlots>5__3; //Field offset: 0x28
		private Nullable<东丕不丟上三丛丕上<与东七丛三丆丈专一>> <synchronizeSlotsResult>5__4; //Field offset: 0x30
		private IEnumerator <progressDispatch>5__5; //Field offset: 0x50
		private IEnumerator<Nullable<bool>> <resendTailCoroutine>5__6; //Field offset: 0x58
		private Nullable<bool> <resendTailResult>5__7; //Field offset: 0x60
		private int <attempt>5__8; //Field offset: 0x64
		private IEnumerator<Nullable<东丕不丟上三丛丕上<与东七丛三丆丈专一>>> <synchronizeSlotsCoroutine>5__9; //Field offset: 0x68

		private ValueTuple<float, 七丛世七专且不七七> System.Collections.Generic.IEnumerator<(System.Single,PGCompany.AuthorizationScene.EnabledProgressSynchronization.Fail)>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 69
		}

		[DebuggerHidden]
		public 不且丐三一丟世丈专(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private ValueTuple<float, 七丛世七专且不七七> System.Collections.Generic.IEnumerator<(System.Single,PGCompany.AuthorizationScene.EnabledProgressSynchronization.Fail)>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 世丏不丐丆上丝丂且 : IEnumerator<Nullable<东丕不丟上三丛丕上<与东七丛三丆丈专一>>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Nullable<东丕不丟上三丛丕上<与东七丛三丆丈专一>> <>2__current; //Field offset: 0x18
		public HashSet<string> serverSlots; //Field offset: 0x38
		private 万丘丘且与东丂丕丞 <>8__1; //Field offset: 0x40
		private float <sentAt>5__2; //Field offset: 0x48

		private Nullable<东丕不丟上三丛丕上<与东七丛三丆丈专一>> System.Collections.Generic.IEnumerator<PGCompany.OperationResult<Progress.SyncFailedReason>?>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 19
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 78
		}

		[DebuggerHidden]
		public 世丏不丐丆上丝丂且(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private Nullable<东丕不丟上三丛丕上<与东七丛三丆丈专一>> System.Collections.Generic.IEnumerator<PGCompany.OperationResult<Progress.SyncFailedReason>?>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private const int 丅专与丌丙东丄一上; //Field offset: 0x0
	internal const float 世丟丙万丝上丏丝不; //Field offset: 0x0

	[IteratorStateMachine(typeof(世丏不丐丆上丝丂且))]
	internal static IEnumerator<Nullable<东丕不丟上三丛丕上<与东七丛三丆丈专一>>> 七丞丈丏七丌丁丟丛(HashSet<string> 东丘丛不丕丙丏与与) { }

	internal static bool 丄丅丑万且丞不丈丘(float 丁不丘上与丆丒丒丟, float 丛丟下东丝丁万丝上, float 丐丏三下丙东上丏专) { }

	[IteratorStateMachine(typeof(不且丐三一丟世丈专))]
	internal static IEnumerator<ValueTuple<float, 七丛世七专且不七七>> 丌丙丟丂下丕丕丐下() { }

	internal static IEnumerator<HashSet<string>> 世丂丄丈且东丆丒丛() { }

	[IteratorStateMachine(typeof(丈专丗丆丒且世丂专))]
	internal static IEnumerator<Nullable<bool>> 丛丁丄丕丈丘丙与不() { }

}
