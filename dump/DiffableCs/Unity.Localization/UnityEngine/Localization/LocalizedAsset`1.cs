namespace UnityEngine.Localization;

[UxmlObject]
public class LocalizedAsset`1 : LocalizedAssetBase, IDisposable
{
	public delegate ChangeHandler
	{

		public ChangeHandler(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(TObject value, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(TObject value) { }

	}

	private class ConvertToObjectOperation
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<TObject> <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal ConvertToObjectOperation<TObject> <.cctor>b__7_0() { }

		}

		public static readonly ObjectPool<ConvertToObjectOperation<TObject>> Pool; //Field offset: 0x0
		private AsyncOperationHandle<TObject> m_Operation; //Field offset: 0x0

		private static ConvertToObjectOperation() { }

		public ConvertToObjectOperation() { }

		protected override void Destroy() { }

		protected override void Execute() { }

		public void Init(AsyncOperationHandle<TObject> operation) { }

		private void OnCompleted(AsyncOperationHandle<TObject> op) { }

	}

	[CompilerGenerated]
	public class UxmlSerializedData : UxmlSerializedData
	{

		public UxmlSerializedData() { }

		public override object CreateInstance() { }

	}

	private CallbackArray<ChangeHandler<TObject>> m_ChangeHandler; //Field offset: 0x0
	private Action<Locale> m_SelectedLocaleChanged; //Field offset: 0x0
	private Action<AsyncOperationHandle<TObject>> m_AutomaticLoadingCompleted; //Field offset: 0x0
	private AsyncOperationHandle<TObject> m_PreviousLoadingOperation; //Field offset: 0x0
	[CompilerGenerated]
	private AsyncOperationHandle<TObject> <CurrentLoadingOperationHandle>k__BackingField; //Field offset: 0x0
	private TObject m_CurrentValue; //Field offset: 0x0

	public event ChangeHandler<TObject> AssetChanged
	{
		 add { } //Length: 427
		 remove { } //Length: 100
	}

	public AsyncOperationHandle<TObject> CurrentLoadingOperationHandle
	{
		[CompilerGenerated]
		 get { } //Length: 27
		[CompilerGenerated]
		internal set { } //Length: 37
	}

	internal override bool ForceSynchronous
	{
		 get { } //Length: 106
	}

	public bool HasChangeHandler
	{
		 get { } //Length: 11
	}

	public override bool WaitForCompletion
	{
		 set { } //Length: 271
	}

	public LocalizedAsset`1() { }

	public void add_AssetChanged(ChangeHandler<TObject> value) { }

	protected virtual BindingResult ApplyDataBindingValue(in BindingContext context, TObject value) { }

	private void AutomaticLoadingCompleted(AsyncOperationHandle<TObject> loadOperation) { }

	protected override void Cleanup() { }

	private void ClearLoadingOperation(AsyncOperationHandle<TObject> operationHandle) { }

	internal void ClearLoadingOperation() { }

	private void ClearPreviousLoadingOperation() { }

	protected override void Finalize() { }

	protected internal override void ForceUpdate() { }

	[CompilerGenerated]
	public AsyncOperationHandle<TObject> get_CurrentLoadingOperationHandle() { }

	internal override bool get_ForceSynchronous() { }

	public bool get_HasChangeHandler() { }

	private void HandleLocaleChange(Locale locale) { }

	protected override void Initialize() { }

	private void InvokeChangeHandler(TObject value) { }

	public TObject LoadAsset() { }

	public override AsyncOperationHandle<Object> LoadAssetAsObjectAsync() { }

	public override AsyncOperationHandle<T> LoadAssetAsync() { }

	public AsyncOperationHandle<TObject> LoadAssetAsync() { }

	public void remove_AssetChanged(ChangeHandler<TObject> value) { }

	protected override void Reset() { }

	[CompilerGenerated]
	internal void set_CurrentLoadingOperationHandle(AsyncOperationHandle<TObject> value) { }

	public override void set_WaitForCompletion(bool value) { }

	internal BindingResult SetDataBindingValue(in BindingContext context, T value) { }

	private void System.IDisposable.Dispose() { }

	protected override BindingResult Update(in BindingContext context) { }

	private void UpdateBindingValue(TObject value) { }

}
