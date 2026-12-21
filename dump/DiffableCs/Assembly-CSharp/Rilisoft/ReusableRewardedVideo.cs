namespace Rilisoft;

[DisallowMultipleComponent]
internal sealed class ReusableRewardedVideo : MonoBehaviour
{
	private enum 一丅丞丘世与东丆丒 : int
	{
		None = 0,
		Start = 1,
		Watch = 2,
		Update = 3,
		Proceed = 4,
		Close = 5,
		GetConsent = 6,
	}

	private sealed class 三上丌东与丌三丌一 : 丞丂丕丄丆业丗专世
	{
		private const string 不丒丘万三丏丏上丆; //Field offset: 0x0
		private const float 万丛丛且与一且丐丙; //Field offset: 0x0
		private float 丕上且丒且不丘丆丁; //Field offset: 0x18

		public 三上丌东与丌三丌一(ReusableRewardedVideo 下下丞三丘且东且丕) { }

		private static bool 丁丅且丐丌丑丏东东() { }

		public virtual void 丅丑丞丗丅丙丕丂丑(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 丏丁上丙丘东丌丌丕, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual void 下丁且世上七丏一且(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 不业丁丏丞丕丏丆丆, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual 丐丁与丙丘丏丏丐且<一丅丞丘世与东丆丒> 丕丁丘丂丗专丛丘丅(一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

	}

	private sealed class 下丁丑丗专东丁丄且 : 丞丂丕丄丆业丗专世
	{

		public 下丁丑丗专东丁丄且(ReusableRewardedVideo 下下丞三丘且东且丕) { }

		public virtual void 丅丑丞丗丅丙丕丂丑(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 丏丁上丙丘东丌丌丕, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual void 下丁且世上七丏一且(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 不业丁丏丞丕丏丆丆, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual 丐丁与丙丘丏丏丐且<一丅丞丘世与东丆丒> 丕丁丘丂丗专丛丘丅(一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

	}

	private sealed class 下丄业一世业丏丙世 : 丞丂丕丄丆业丗专世
	{

		internal 下丄业一世业丏丙世(ReusableRewardedVideo 下下丞三丘且东且丕) { }

		public virtual 丐丁与丙丘丏丏丐且<一丅丞丘世与东丆丒> 丕丁丘丂丗专丛丘丅(一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

	}

	private sealed class 丏丙丏丘万三且专丟 : 丞丂丕丄丆业丗专世
	{
		private const string 不丒丘万三丏丏上丆; //Field offset: 0x0

		public 丏丙丏丘万三且专丟(ReusableRewardedVideo 下下丞三丘且东且丕) { }

		private 与丑丕丂丐丑万丝丌 丄七丙丑丞丐七丒丈(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 不业丁丏丞丕丏丆丆) { }

		public virtual void 丅丑丞丗丅丙丕丂丑(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 丏丁上丙丘东丌丌丕, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual void 下丁且世上七丏一且(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 不业丁丏丞丕丏丆丆, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual 丐丁与丙丘丏丏丐且<一丅丞丘世与东丆丒> 丕丁丘丂丗专丛丘丅(一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

	}

	private sealed class 丐与下丙与丄丌三丐 : 丞丂丕丄丆业丗专世
	{
		[CompilerGenerated]
		private struct 世上丒丟与丛丞丘一 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public 丐与下丙与丄丌三丐 <>4__this; //Field offset: 0x18
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			private TaskAwaiter<丈丂丄丟专丌三丟丆> <>u__1; //Field offset: 0x20
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			private TaskAwaiter<ConsentForm> <>u__2; //Field offset: 0x28
			private TaskAwaiter<ConsentStatus> <>u__3; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private const string 不丒丘万三丏丏上丆; //Field offset: 0x0

		internal 丐与下丙与丄丌三丐(ReusableRewardedVideo 下下丞三丘且东且丕) { }

		public virtual void 丅丑丞丗丅丙丕丂丑(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 丏丁上丙丘东丌丌丕, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		[AsyncStateMachine(typeof(世上丒丟与丛丞丘一))]
		[CompilerGenerated]
		private UniTask 丈不七不丄东东丗丂() { }

		public virtual void 下丁且世上七丏一且(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 不业丁丏丞丕丏丆丆, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual 丐丁与丙丘丏丏丐且<一丅丞丘世与东丆丒> 丕丁丘丂丗专丛丘丅(一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

	}

	private sealed class 丒万上不丏丌万丆不 : 丞丂丕丄丆业丗专世
	{
		[CompilerGenerated]
		private sealed class 一丆丞丁业丗丈丆专
		{
			public Task<String> f; //Field offset: 0x10

			public 一丆丞丁业丗丈丆专() { }

			internal bool 一业丙不业丐丕丙丒() { }

		}

		[CompilerGenerated]
		private sealed class 丅丗丙丗专丘三下丕
		{
			private sealed class <<EnterAppLovin>g__WaitThenSetResultCoroutine|3>d : IEnumerator<Object>, IEnumerator, IDisposable
			{
				private int <>1__state; //Field offset: 0x10
				private object <>2__current; //Field offset: 0x18
				public 丅丗丙丗专丘三下丕 <>4__this; //Field offset: 0x20
				private float <end>5__2; //Field offset: 0x28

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
				public <<EnterAppLovin>g__WaitThenSetResultCoroutine|3>d(int <>1__state) { }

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

			public Task<Boolean> userEarnedRewardFuture; //Field offset: 0x10
			public 丒万上不丏丌万丆不 <>4__this; //Field offset: 0x18
			public TaskCompletionSource<Boolean> userEarnedRewardPromise; //Field offset: 0x20

			public 丅丗丙丗专丘三下丕() { }

			internal void 一不下与一三业丈东(string _, ErrorInfo errorInfo, AdInfo adInfo) { }

			[IteratorStateMachine(typeof(<<EnterAppLovin>g__WaitThenSetResultCoroutine|3>d))]
			internal IEnumerator 丄丝丄丁七丘一七且() { }

			internal void 丈东丗丛不丄万丌丐(string _, AdInfo adInfo) { }

			internal void 且不丐丈一与三且丙(string placementName, string _, Reward reward, AdInfo adInfo) { }

		}

		[CompilerGenerated]
		private sealed class 丈万东专丁一上三与 : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private object <>2__current; //Field offset: 0x18
			public 丒万上不丏丌万丆不 <>4__this; //Field offset: 0x20
			private 一丆丞丁业丗丈丆专 <>8__1; //Field offset: 0x28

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
			public 丈万东专丁一上三与(int <>1__state) { }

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
		private sealed class 丘丁七业业丆丂丄丘 : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private object <>2__current; //Field offset: 0x18
			public 丒万上不丏丌万丆不 <>4__this; //Field offset: 0x20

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
			public 丘丁七业业丆丂丄丘(int <>1__state) { }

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
		private sealed class 丞丄丝业世丕东丌下 : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private object <>2__current; //Field offset: 0x18
			public 丒万上不丏丌万丆不 <>4__this; //Field offset: 0x20
			public bool watched; //Field offset: 0x28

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
			public 丞丄丝业世丕东丌下(int <>1__state) { }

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
		private sealed class 丞丅丟丛上丁专业丒
		{
			public string placementName; //Field offset: 0x10
			public 丅丗丙丗专丘三下丕 CS$<>8__locals1; //Field offset: 0x18

			public 丞丅丟丛上丁专业丒() { }

			internal void 丘丁世丑与一丏与丗(string adUnitId, Reward reward, AdInfo adInfo) { }

		}

		private const string 不丒丘万三丏丏上丆; //Field offset: 0x0
		private readonly TaskCompletionSource<String> 下业丝东七丝丂丈丅; //Field offset: 0x18

		internal Task<String> 丒三丕七世丌丟丟丘
		{
			internal get { } //Length: 61
		}

		public 丒万上不丏丌万丆不(ReusableRewardedVideo 下下丞三丘且东且丕) { }

		private void 丂丟丙万东东丞下丟(一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗, bool 丞丌丌万不七丁丅丘) { }

		public virtual void 丅丑丞丗丅丙丕丂丑(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 丏丁上丙丘东丌丌丕, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		private void 丆丘丟丌丝丏丘丂世(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 不业丁丏丞丕丏丆丆, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		internal Task<String> 丆丞丘上上丆专丁丕() { }

		[IteratorStateMachine(typeof(丘丁七业业丆丂丄丘))]
		private IEnumerator 三一丞丐丙丟三丑丆() { }

		public virtual void 下丁且世上七丏一且(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 不业丁丏丞丕丏丆丆, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual 丐丁与丙丘丏丏丐且<一丅丞丘世与东丆丒> 丕丁丘丂丗专丛丘丅(一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		[IteratorStateMachine(typeof(丞丄丝业世丕东丌下))]
		private IEnumerator 业下丘万丟丁东丗丅(bool 丞丌丌万不七丁丅丘) { }

		[IteratorStateMachine(typeof(丈万东专丁一上三与))]
		private IEnumerator 丛一丟与丛丌丗丟丞() { }

	}

	private sealed class 且丕丑不七上丘万丘 : 丞丂丕丄丆业丗专世
	{
		private readonly string 七丗七丒丝且丆丗丅; //Field offset: 0x18

		public 且丕丑不七上丘万丘(ReusableRewardedVideo 下下丞三丘且东且丕, string 丅丞下下下专下丏丕) { }

		public virtual void 丅丑丞丗丅丙丕丂丑(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 丏丁上丙丘东丌丌丕, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual void 下丁且世上七丏一且(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 不业丁丏丞丕丏丆丆, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual 丐丁与丙丘丏丏丐且<一丅丞丘世与东丆丒> 丕丁丘丂丗专丛丘丅(一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

	}

	private sealed class 丛丑一下丏丘丁丒七 : 丞丂丕丄丆业丗专世
	{
		private const string 不丒丘万三丏丏上丆; //Field offset: 0x0

		internal 丛丑一下丏丘丁丒七(ReusableRewardedVideo 下下丞三丘且东且丕) { }

		public virtual void 丅丑丞丗丅丙丕丂丑(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 丏丁上丙丘东丌丌丕, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual void 下丁且世上七丏一且(丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 不业丁丏丞丕丏丆丆, 一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

		public virtual 丐丁与丙丘丏丏丐且<一丅丞丘世与东丆丒> 丕丁丘丂丗专丛丘丅(一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

	}

	private abstract class 丞丂丕丄丆业丗专世 : 丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒>
	{
		[CompilerGenerated]
		private readonly ReusableRewardedVideo <丏丐丙专丘丂上丒万>k__BackingField; //Field offset: 0x10

		protected ReusableRewardedVideo 业三下丁不丌丏且东
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		protected 丞丂丕丄丆业丗专世(ReusableRewardedVideo 下下丞三丘且东且丕) { }

		[CompilerGenerated]
		protected ReusableRewardedVideo 丝丏丏丟丟丂丆丂丂() { }

	}

	[CompilerGenerated]
	private static EventHandler 丙与三丅东一丑丙丈; //Field offset: 0x0
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x20
	private 丆一丗丈丁丝上丙业<一丅丞丘世与东丆丒> 世不丕丁丟丑且且丅; //Field offset: 0x28
	private string 丏且丌上且丛一三丞; //Field offset: 0x30
	[CompilerGenerated]
	private DateTime <丙丟丏三丝业丗丞丝>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <丙且专丗丈丌丕丒丌>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <丗丅丌东万上三万丒>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	private EventHandler<与丑丕丂丐丑万丝丌> 丕七业丆东丏丑丆专; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler 丘丈丞丛丐丂与丟且; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler 业丌东七丄一七丈万; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler 丙丘丈丗世丈一东丛; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler<Task`1<String>> 丌一下丞三业丛世且; //Field offset: 0x68
	[CompilerGenerated]
	private EventHandler<Task`1<String>> 丂与丐丝丒丌世且与; //Field offset: 0x70
	[CompilerGenerated]
	private EventHandler 丘不丏丝丈丛上丅专; //Field offset: 0x78
	[CompilerGenerated]
	private EventHandler 上丂上与丙丌丏与丅; //Field offset: 0x80
	[CompilerGenerated]
	private EventHandler 丙丛三丛丗丌丟丆且; //Field offset: 0x88
	[CompilerGenerated]
	private EventHandler 下丘丕万丕丒丁丏三; //Field offset: 0x90
	[CompilerGenerated]
	private EventHandler 丏丂且丌丄东不丘上; //Field offset: 0x98
	[SerializeField]
	private GameObject _windowBlocker; //Field offset: 0xA0
	[SerializeField]
	private GameObject _readyToWatchPanel; //Field offset: 0xA8
	[SerializeField]
	private GameObject _waitingPanel; //Field offset: 0xB0
	[SerializeField]
	private GameObject _watchingPanel; //Field offset: 0xB8
	[SerializeField]
	private GameObject _failurePanel; //Field offset: 0xC0
	[SerializeField]
	private GameObject _rewardPanel; //Field offset: 0xC8
	[SerializeField]
	private GameObject _simulateButton; //Field offset: 0xD0
	[SerializeField]
	private UITexture _loadingSpinner; //Field offset: 0xD8
	[SerializeField]
	private TargetsAdsPolicyBanner _policyBanner; //Field offset: 0xE0
	[SerializeField]
	private UILabel[] _rewardCountCaption; //Field offset: 0xE8
	[SerializeField]
	private UILabel[] _getRewardCountCaption; //Field offset: 0xF0
	[SerializeField]
	private UILabel[] _getRewardButtonLabel; //Field offset: 0xF8
	[SerializeField]
	private UILabel[] _readyToWatchTitle; //Field offset: 0x100

	public event EventHandler<Task`1<String>> 丂与丐丝丒丌世且与
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler 上丂上与丙丌丏与丅
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event EventHandler 下丘丕万丕丒丁丏三
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event EventHandler<Task`1<String>> 丌一下丞三业丛世且
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler 丏丂且丌丄东不丘上
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event EventHandler<与丑丕丂丐丑万丝丌> 丕七业丆东丏丑丆专
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler 丘丈丞丛丐丂与丟且
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler 丘不丏丝丈丛上丅专
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public static event EventHandler 丙与三丅东一丑丙丈
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event EventHandler 丙丘丈丗世丈一东丛
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler 丙丛三丛丗丌丟丆且
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event EventHandler 业丌东七丄一七丈万
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	private static CultureInfo 丂丗丙丐三丟丂丑与
	{
		private get { } //Length: 64
	}

	private static bool 七丘丒丙丄东与丞丛
	{
		private get { } //Length: 64
	}

	private bool 丅与不三丁业丐丈丑
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal DateTime 不丏丗三丂丅丗丛七
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	internal string 丑丐丐三世下丐丐丆
	{
		internal get { } //Length: 27
	}

	private bool 且丐丞业丕丑且丗丂
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private ReusableRewardedVideo() { }

	[CompilerGenerated]
	public void add_AdClosedCompletely(EventHandler<Task`1<String>> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_AdWatchedSuccessfully(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public static void add_AdWatchedSuccessfullyStatic(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_DiscardConsent(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_DiscardWatching(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_EnterIdle(EventHandler<与丑丕丂丐丑万丝丌> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_EnterWatching(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_ExitIdle(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_ExitReward(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_ExitWatching(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_ExitWatchingWithResult(EventHandler<Task`1<String>> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_Show(EventHandler 丒丂丐丘丂三丅丐丕) { }

	private void Awake() { }

	public void OnClose() { }

	private void OnDisable() { }

	public void OnGetRewardClicked() { }

	public void OnSimulateButtonClicked() { }

	public void OnWatchButtonClicked() { }

	[CompilerGenerated]
	public void remove_AdClosedCompletely(EventHandler<Task`1<String>> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_AdWatchedSuccessfully(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public static void remove_AdWatchedSuccessfullyStatic(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_DiscardConsent(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_DiscardWatching(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_EnterIdle(EventHandler<与丑丕丂丐丑万丝丌> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_EnterWatching(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_ExitIdle(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_ExitReward(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_ExitWatching(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_ExitWatchingWithResult(EventHandler<Task`1<String>> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_Show(EventHandler 丒丂丐丘丂三丅丐丕) { }

	private void Update() { }

	private static CultureInfo 一上丆丄七业万一七() { }

	internal void 丁一下丒丄上专上丘() { }

	internal void 丁丆不丏专三丁万七(DateTime 丒丕东不不丂丒丄丁, bool 东丛丆丘七专丐业丁, bool 丄上丆丌丕专丂丕丘) { }

	private void 丁丌丂一丁东业丁丞(EventArgs 世与丄不丕上世丄丆) { }

	internal void 丁东丐丁丒专丂丈丒() { }

	private void 丅且丈丈丛丙丗世丝(EventArgs 世与丄不丕上世丄丆) { }

	private void 丅丛东万丞丅丑丗丟(一丅丞丘世与东丆丒 丕丑专丄丑丈不一丗) { }

	[CompilerGenerated]
	private void 丅丞丝世丌丘丒丅七(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private bool 万与丒业丏丂丄丆上() { }

	private void 丈丗丆丝一丌下且丆(Task<String> 世与丄不丕上世丄丆) { }

	[CompilerGenerated]
	internal DateTime 丈丞丙三丆丂丒丝丂() { }

	internal string 上丅丛丛万丝专丏丅() { }

	private static bool 上不世且丆世丟丌丘() { }

	internal void 下丅丁业不丒上丒丁(string 丒丂丐丘丂三丅丐丕) { }

	internal void 下丛且万与丂一丂丄(string 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private bool 不丆业丈丁丛丑上不() { }

	internal void 不与丆七七不三上上(float 上上丁万丂业丌丁丆) { }

	private void 不世丐世不七与三三(EventArgs 世与丄不丕上世丄丆) { }

	internal void 不丙丅丏丌丗丈世丒(string 丒丂丐丘丂三丅丐丕) { }

	private void 与不上丐与丐丛丑丅() { }

	private void 与丕丂丝万与丒下业(EventArgs 世与丄不丕上世丄丆) { }

	internal void 丐且与丐丑业丕丘丒() { }

	internal void 丑一丒与东且不东丈() { }

	private void 丑丙丈丒丆丄丌下且() { }

	[CompilerGenerated]
	private void 专丙下丈七丑业东不(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丗丅一丅丘丕业丘丑() { }

	private void 且丈世丅且丆与丄不(Task<String> 世与丄不丕上世丄丆) { }

	[CompilerGenerated]
	private void 丘三下丁丟丞丌丕东(DateTime 丒丂丐丘丂三丅丐丕) { }

	internal bool 丙丈丕丏下丈丒丅丄(string 业万东专丞七下丏丛) { }

	private void 丙丛东丁不丝与丙丆(EventArgs 世与丄不丕上世丄丆) { }

	private static void 丙东丝丟丂丞业丂丄(string 与丏丂万一丌不万丂) { }

	private void 东丄丏丟丝万丐丄丝(与丑丕丂丐丑万丝丌 世与丄不丕上世丄丆) { }

	private void 丝丙专业万丏不丒丏(EventArgs 世与丄不丕上世丄丆) { }

	internal void 丟丐上丅丙下且丅丝(string 丒丂丐丘丂三丅丐丕) { }

}
