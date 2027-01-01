namespace PGCompany.AddressablesSystem.Routing;

internal static class 丄且丈三丑丛专三不
{
	[CompilerGenerated]
	private sealed class 万丘丘且与东丂丕丞
	{
		public Nullable<bool> initialized; //Field offset: 0x10
		public int pending; //Field offset: 0x14
		public int arrived; //Field offset: 0x18

		public 万丘丘且与东丂丕丞() { }

		internal void 下与丒丒不丄万丙丆(bool ready) { }

	}

	internal delegate 万丛不上丟丄丑丕丘
	{

		public 万丛不上丟丄丑丕丘(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(string 丟丞万且万丁丏不不, out string 一丆丕丂下七且世七, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual bool EndInvoke(out string 一丆丕丂下七且世七, IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual bool Invoke(string 丟丞万且万丁丏不不, out string 一丆丕丂下七且世七) { }

	}

	internal delegate 上丐丕与万丟七丘丁
	{

		public 上丐丕与万丟七丘丁(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(string 一丆丕丂下七且世七, Action<bool> 丕丛东丏东且丑丐丘, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(string 一丆丕丂下七且世七, Action<bool> 丕丛东丏东且丑丐丘) { }

	}

	[CompilerGenerated]
	private sealed class 丌七丄东丏上丏丏业 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public IEnumerable<string> paths; //Field offset: 0x20
		public Func<string, bool> isMigratedEarlyLocal; //Field offset: 0x28
		public Func<double> now; //Field offset: 0x30
		public Action<Action<bool>> initializeAsync; //Field offset: 0x38
		public Action<string> log; //Field offset: 0x40
		private 万丘丘且与东丂丕丞 <>8__1; //Field offset: 0x48
		public Action onInitFailed; //Field offset: 0x50
		public 万丛不上丟丄丑丕丘 route; //Field offset: 0x58
		public 上丐丕与万丟七丘丁 loadAsync; //Field offset: 0x60
		public double loadCeilingSeconds; //Field offset: 0x68
		private List<string> <requested>5__2; //Field offset: 0x70
		private int <initFrames>5__3; //Field offset: 0x78
		private 丐丅丁丅丘丝七丙丗 <initTime>5__4; //Field offset: 0x80
		private List<string> <addresses>5__5; //Field offset: 0x88
		private int <loadFrames>5__6; //Field offset: 0x90
		private 丐丅丁丅丘丝七丙丗 <loadTime>5__7; //Field offset: 0x98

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
		public 丌七丄东丏上丏丏业(int <>1__state) { }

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

	private sealed class 丐丅丁丅丘丝七丙丗
	{
		private readonly Func<double> 丞且万丞三丈丏丈万; //Field offset: 0x10
		private double 东专七丐与三丝丟丁; //Field offset: 0x18
		private double 丁丞一丑丕丑上丘专; //Field offset: 0x20

		internal 丐丅丁丅丘丝七丙丗(Func<double> 丁不丘上与丆丒丒丟) { }

		internal double 专丄丈丛丛丙一丗丂() { }

	}

	[CompilerGenerated]
	private sealed class 丑丗丁丟丟丗丐丟丝
	{
		public bool answered; //Field offset: 0x10
		public 万丘丘且与东丂丕丞 CS$<>8__locals1; //Field offset: 0x18

		public 丑丗丁丟丟丗丐丟丝() { }

		internal void 下丘丗下丙且万专不(bool ok) { }

	}

	internal const double 丑丘丗且丅上丟丝万; //Field offset: 0x0
	internal const double 万丌丗七三丛丁丟世; //Field offset: 0x0
	internal const double 丁丁东丈与丒丈丗丐; //Field offset: 0x0
	internal const double 与丅丐丂丛下丏丛丆; //Field offset: 0x0

	[IteratorStateMachine(typeof(丌七丄东丏上丏丏业))]
	internal static IEnumerator 上业下丗业且万东丕(IEnumerable<string> 世东丘丆丕丌丞与上, Func<string, bool> 丒丈丗专丝丟丅万丏, Action<Action<bool>> 丆丄丏丟丌上与业丞, Action 丂丕丆丕丙且丞丘丗, 万丛不上丟丄丑丕丘 且专与丕丘丁与万万, 上丐丕与万丟七丘丁 且丗丘丟丛丁丝万不, Action<string> 下丙不丞一上七一丟, Func<double> 丁不丘上与丆丒丒丟, double 专一一丘且世丁丈世 = 10) { }

}
