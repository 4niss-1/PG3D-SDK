namespace PGCompany.PGP_Port.Inapps.XsollaModule;

internal class 且丂丑丘东丅上丄丛 : 七丌且万丂七与世丆
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__34_0; //Field offset: 0x8
		public static Func<StoreItem, ProductDescription> <>9__34_1; //Field offset: 0x10
		public static Func<Boolean> <>9__39_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal ProductDescription 不上下业丑丄业丙七(StoreItem x) { }

		internal bool 丏丆三业丅丏丅丛丗() { }

		internal bool 且丈丙且七与丞丄丗() { }

	}

	[CompilerGenerated]
	private sealed class 三且世丆丑世丂丁丏
	{
		public int currentOffset; //Field offset: 0x10
		public List<StoreItem> catalogItems; //Field offset: 0x18

		public 三且世丆丑世丂丁丏() { }

		internal void 丏丟丟丝业丗东丒丄(Action<Nullable`1<专丌七东丘不业上下<List`1<StoreItem>>>> setResult, Action markResponseReceived, Action<Error> onError) { }

	}

	[CompilerGenerated]
	private sealed class 与丂丄业上丛三上专
	{
		public Nullable<专丌七东丘不业上下<T>> result; //Field offset: 0x0
		public bool responseReceived; //Field offset: 0x0
		public bool shouldRequestToken; //Field offset: 0x0
		public bool shouldFailOnUncriticalErrors; //Field offset: 0x0

		public 与丂丄业上丛三上专() { }

		internal void 丅上丒万上万丈上下(Error error) { }

		internal void 丆丁上丟丆且丗丑上(Nullable<专丌七东丘不业上下<T>> newResultValue) { }

		internal void 不七丞丂下丝业丒丄() { }

	}

	[CompilerGenerated]
	private struct 专不不丘丝丟丅丐不 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<专丌七东丘不业上下<T>> <>t__builder; //Field offset: 0x0
		public bool shouldFailOnUncriticalErrors; //Field offset: 0x0
		private 与丂丄业上丛三上专<T> <>8__1; //Field offset: 0x0
		public Action<Action`1<Nullable`1<专丌七东丘不业上下<T>>>, Action, Action`1<Error>> request; //Field offset: 0x0
		private Action<Nullable`1<专丌七东丘不业上下<T>>> <setResult>5__2; //Field offset: 0x0
		private Action <markResponseReceived>5__3; //Field offset: 0x0
		private Action<Error> <onError>5__4; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丗丘与丌且丕丛丑丟
	{
		public bool responseReceived; //Field offset: 0x10
		public bool shouldRequestToken; //Field offset: 0x11

		public 丗丘与丌且丕丛丑丟() { }

		internal void 丌丝丕丝丏丏丗丒丕(Dictionary<String, Object> response, Dictionary<Object, Object> request, List<Byte[]> attachments) { }

		internal bool 丐专与丒三万丟丞七() { }

	}

	[CompilerGenerated]
	private struct 且丅不丌下丞东与丘 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public 且丂丑丘东丅上丄丛 <>4__this; //Field offset: 0x10
		public ProductDefinition product; //Field offset: 0x18
		private 丟丞丏丟丘一丙三丐 <>8__1; //Field offset: 0x20
		private Awaiter<专丌七东丘不业上下<String>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 世上丅丏丟三丄丙丗
	{
		public Action markResponseReceived; //Field offset: 0x10
		public Action<Nullable`1<专丌七东丘不业上下<List`1<StoreItem>>>> setResult; //Field offset: 0x18
		public 三且世丆丑世丂丁丏 CS$<>8__locals1; //Field offset: 0x20

		public 世上丅丏丟三丄丙丗() { }

		internal void 三丝东上丆七丘丘丐(StoreItems catalogItemsPage) { }

	}

	[CompilerGenerated]
	private struct 业丂东上世丙万丏丌 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		private 丗丘与丌且丕丛丑丟 <>8__1; //Field offset: 0x18
		private 业一一一丈世不七不 <webSocketCallback>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丛丈东业丒上业丕丈
	{
		public Action markResponseReceived; //Field offset: 0x10
		public Action<Nullable`1<专丌七东丘不业上下<String>>> setResult; //Field offset: 0x18

		public 丛丈东业丒上业丕丈() { }

		internal void 丙丘丞丛七丘丘丌丙(OrderStatus orderStatus) { }

	}

	[CompilerGenerated]
	private struct 丝丌丘丁三丝丗丈丏 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public 且丂丑丘东丅上丄丛 <>4__this; //Field offset: 0x10
		private Awaiter <>u__1; //Field offset: 0x18
		private Awaiter<专丌七东丘不业上下<List<StoreItem>>> <>u__2; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丝丞丟丐丏世与丟下 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<专丌七东丘不业上下<List`1<StoreItem>>> <>t__builder; //Field offset: 0x8
		private Awaiter<专丌七东丘不业上下<List<StoreItem>>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丟丞丏丟丘一丙三丐
	{
		public 且丂丑丘东丅上丄丛 <>4__this; //Field offset: 0x10
		public string productId; //Field offset: 0x18
		public Action<BrowserCloseInfo> <>9__2; //Field offset: 0x20

		public 丟丞丏丟丘一丙三丐() { }

		internal void 丄丌万丙丗丌东丞丆(Action<Nullable`1<专丌七东丘不业上下<String>>> setResult, Action markResponseReceived, Action<Error> onError) { }

		internal void 丞丆丑不丏业丄下丌(BrowserCloseInfo closeInfo) { }

	}

	[CompilerGenerated]
	private static Nullable<Boolean> <丈万丁上不丕上丟丂>k__BackingField; //Field offset: 0x0
	private const string 丌且丅业不且丗丆丄; //Field offset: 0x0
	public static Dictionary<String, Dictionary`2<String, String>> 丂不下不东丞一丂不; //Field offset: 0x8
	[CompilerGenerated]
	private static bool <业丗且下东丂七丙且>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<String> <上三丒万业丘丛丏丄>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <专丟专且一丕一丒丗>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private ProductDefinition <丐丆丆不与且丅丝丕>k__BackingField; //Field offset: 0x80

	private ProductDefinition 丂丛丂一丌丛丛丏丑
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	private bool 丄与丏世不丗丅丘丟
	{
		private get { } //Length: 12
	}

	internal virtual string 丆丞且下丛丈专丈丟
	{
		internal get { } //Length: 44
	}

	internal static bool 丏丁丅上丗业丑丞丆
	{
		internal get { } //Length: 88
	}

	private bool 专三下上丌丆下东世
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static Nullable<Boolean> 专丞下且丁丞丈万丂
	{
		[CompilerGenerated]
		private get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 84
	}

	private HashSet<String> 世丈丙三丗丘丈丞丆
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private static bool 世下丆世丗三下与一
	{
		[CompilerGenerated]
		private get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	private static 且丂丑丘东丅上丄丛() { }

	public 且丂丑丘东丅上丄丛() { }

	[CompilerGenerated]
	private static Nullable<Boolean> 一丛不丘不业丌丟丅() { }

	protected virtual void 丂东业丛丈丗丂丒一(ProductDefinition 丕上丙丆丒与丌丑丆, string 丟且东东丝丄万丙丂) { }

	[CompilerGenerated]
	private void 七下丞且丅丈丕丈丙(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private HashSet<String> 七丐丒丝丐丘与与万() { }

	private void 丅丆不三专专丂丄丝() { }

	private void 丆三丙东上丘丗万丗(bool 七丟丄一三丆与丏不) { }

	private static void 万一一丘丛万一丌丈() { }

	[CompilerGenerated]
	private static void 万丒丛丅丁丏丑丅丂(Nullable<Boolean> 丒丂丐丘丂三丅丐丕) { }

	protected virtual void 万世丆丛丑丗世与三(ReadOnlyCollection<ProductDefinition> 业丕且丝下东三丌丄) { }

	[AsyncStateMachine(typeof(业丂东上世丙万丏丌))]
	private static UniTask 丈业不丞丂丑万一不() { }

	[AsyncStateMachine(typeof(专不不丘丝丟丅丐不))]
	private static UniTask<专丌七东丘不业上下<T>> 三丟丄丁丙丞三丒丒(Action<Action`1<Nullable`1<专丌七东丘不业上下<T>>>, Action, Action`1<Error>> 丝不丟丘丌丌业丏丆, bool 下七丂丈专丁丐上三 = false) { }

	protected virtual void 下丙万三丛一丄与丛(ProductDefinition 丕上丙丆丒与丌丑丆, string 丟丏专丒一丙丘三丌) { }

	[CompilerGenerated]
	private bool 不丕丂丅丁三上丝丆() { }

	[CompilerGenerated]
	private static bool 不业且专丄东丒丆一() { }

	private void 丑上且与丛与丐业三(object 丈丌与东不丁丌丏东, 不丄丟丐丙丘丈丕丟 世与丄不丕上世丄丆) { }

	[AsyncStateMachine(typeof(丝丌丘丁三丝丗丈丏))]
	private UniTaskVoid 丑丘万三丕丒不丑丝() { }

	private void 丑丝世丈专丗业丐丂(bool 一丂丏不丑专丞丐丞) { }

	private void 专上丅丌丕丛七丈丟(Dictionary<String, Object> 专丂业七三万东三且, Dictionary<Object, Object> 丝不丟丘丌丌业丏丆, List<Byte[]> 下丟业丕丞万丒三丂) { }

	private void 丗丂丈与丈丌丄丞丒() { }

	[CompilerGenerated]
	private static void 丗三丁三丈世丘一丁(bool 丒丂丐丘丂三丅丐丕) { }

	internal virtual string 世丟丁七丛丁丁丕丘() { }

	[CompilerGenerated]
	private ProductDefinition 丘专上丛丟丅丄业丅() { }

	[AsyncStateMachine(typeof(丝丞丟丐丏世与丟下))]
	private UniTask<专丌七东丘不业上下<List`1<StoreItem>>> 丘专且上丑丄丅丁丞() { }

	private bool 丙丄世丐且丕丌丒世() { }

	[AsyncStateMachine(typeof(且丅不丌下丞东与丘))]
	private UniTaskVoid 东上下丛丗专万与丝(ProductDefinition 丕上丙丆丒与丌丑丆) { }

	internal static bool 丞丞丈上万丆万下与() { }

	[CompilerGenerated]
	private void 丟丅丁丌丛一丅丝丛(ProductDefinition 丒丂丐丘丂三丅丐丕) { }

}
