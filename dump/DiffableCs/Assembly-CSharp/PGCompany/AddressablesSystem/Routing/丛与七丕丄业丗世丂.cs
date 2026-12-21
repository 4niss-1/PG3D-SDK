namespace PGCompany.AddressablesSystem.Routing;

internal static class 丛与七丕丄业丗世丂
{
	[CompilerGenerated]
	private sealed class 一且业一三丞专丈上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public IEnumerable<String> paths; //Field offset: 0x20
		public Func<String, Boolean> isMigratedEarlyLocal; //Field offset: 0x28
		public Func<Double> now; //Field offset: 0x30
		public Action<Action`1<Boolean>> initializeAsync; //Field offset: 0x38
		public Action<String> log; //Field offset: 0x40
		private 七丁一下三丑丐丆丅 <>8__1; //Field offset: 0x48
		public Action onInitFailed; //Field offset: 0x50
		public 三七丏丒一三丌上业 route; //Field offset: 0x58
		public 丈世丘上丏丗丑七下 loadAsync; //Field offset: 0x60
		public double loadCeilingSeconds; //Field offset: 0x68
		private List<String> <requested>5__2; //Field offset: 0x70
		private int <initFrames>5__3; //Field offset: 0x78
		private 业丌丆丘丛三丅专三 <initTime>5__4; //Field offset: 0x80
		private List<String> <addresses>5__5; //Field offset: 0x88
		private int <loadFrames>5__6; //Field offset: 0x90
		private 业丌丆丘丛三丅专三 <loadTime>5__7; //Field offset: 0x98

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
		public 一且业一三丞专丈上(int <>1__state) { }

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
	private sealed class 七丁一下三丑丐丆丅
	{
		public Nullable<Boolean> initialized; //Field offset: 0x10
		public int pending; //Field offset: 0x14
		public int arrived; //Field offset: 0x18

		public 七丁一下三丑丐丆丅() { }

		internal void 丐与丁与丆三丐丗一(bool ready) { }

	}

	public sealed class 丈世丘上丏丗丑七下 : MulticastDelegate
	{

		public 丈世丘上丏丗丑七下(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(string 业丑业丅丂且专丗丈, Action<Boolean> 丒与丙与丛丌与丛一, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(string 业丑业丅丂且专丗丈, Action<Boolean> 丒与丙与丛丌与丛一) { }

	}

	public sealed class 三七丏丒一三丌上业 : MulticastDelegate
	{

		public 三七丏丒一三丌上业(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(string 与丐丒丒与专上丕东, out string 业丑业丅丂且专丗丈, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override bool EndInvoke(out string 业丑业丅丂且专丗丈, IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override bool Invoke(string 与丐丒丒与专上丕东, out string 业丑业丅丂且专丗丈) { }

	}

	[CompilerGenerated]
	private sealed class 下丅丒丌丕丑丞丂东
	{
		public bool answered; //Field offset: 0x10
		public 七丁一下三丑丐丆丅 CS$<>8__locals1; //Field offset: 0x18

		public 下丅丒丌丕丑丞丂东() { }

		internal void 丏三一丒三不丑丅上(bool ok) { }

	}

	private sealed class 业丌丆丘丛三丅专三
	{
		private readonly Func<Double> 不七丂业与业一专丟; //Field offset: 0x10
		private double 丌业丞丟不世丛丕三; //Field offset: 0x18
		private double 一三专万丈丒丂丙丐; //Field offset: 0x20

		internal 业丌丆丘丛三丅专三(Func<Double> 丞丒丐且不与不三丘) { }

		internal double 丂丘丟一丂且丆上东() { }

	}

	internal const double 丈丁丝不丄丁专业丄; //Field offset: 0x0
	internal const double 七且一丑丈丑丄万丆; //Field offset: 0x0
	internal const double 万一丆一业丌丅丞与; //Field offset: 0x0
	internal const double 丌丌丞丟三业丗东且; //Field offset: 0x0

	[IteratorStateMachine(typeof(一且业一三丞专丈上))]
	internal static IEnumerator 丝万丕七丂丗丑丑丆(IEnumerable<String> 丈丆与三三东丞丛万, Func<String, Boolean> 不丈下不丂东万丁且, Action<Action`1<Boolean>> 丂丁丄丈丕丗丒且世, Action 丌丙丆丟丛且一丆且, 三七丏丒一三丌上业 与丘丏三且丒丑丑丞, 丈世丘上丏丗丑七下 三丙不上专丂丂丈丝, Action<String> 业丝丕万丆丙丘丝丐, Func<Double> 丞丒丐且不与不三丘, double 丝丌一下丄丐丘丒万 = 10) { }

}
