namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
public class ObservableCollection`1 : INotifyCollectionChanged, INotifyPropertyChanged
{
	private sealed class SimpleMonitor : IDisposable
	{
		internal int _busyCount; //Field offset: 0x0
		internal ObservableCollection<T> _collection; //Field offset: 0x0

		public SimpleMonitor(ObservableCollection<T> collection) { }

		public void Dispose() { }

	}

	private SimpleMonitor<T> _monitor; //Field offset: 0x0
	private int _blockReentrancyCount; //Field offset: 0x0
	[CompilerGenerated]
	private NotifyCollectionChangedEventHandler CollectionChanged; //Field offset: 0x0
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x0

	public virtual event NotifyCollectionChangedEventHandler CollectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	protected virtual event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	private event PropertyChangedEventHandler System.ComponentModel.INotifyPropertyChanged.PropertyChanged
	{
		 add { } //Length: 20
		 remove { } //Length: 20
	}

	public ObservableCollection`1() { }

	[CompilerGenerated]
	public virtual void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	protected virtual void add_PropertyChanged(PropertyChangedEventHandler value) { }

	protected void CheckReentrancy() { }

	protected override void ClearItems() { }

	private SimpleMonitor<T> EnsureMonitorInitialized() { }

	protected override void InsertItem(int index, T item) { }

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	private void OnCollectionChanged(NotifyCollectionChangedAction action, object oldItem, object newItem, int index) { }

	private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index) { }

	private void OnCollectionReset() { }

	private void OnCountPropertyChanged() { }

	[OnDeserialized]
	private void OnDeserialized(StreamingContext context) { }

	private void OnIndexerPropertyChanged() { }

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e) { }

	[OnSerializing]
	private void OnSerializing(StreamingContext context) { }

	[CompilerGenerated]
	public virtual void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	protected virtual void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	protected override void RemoveItem(int index) { }

	protected override void SetItem(int index, T item) { }

	private void System.ComponentModel.INotifyPropertyChanged.add_PropertyChanged(PropertyChangedEventHandler value) { }

	private void System.ComponentModel.INotifyPropertyChanged.remove_PropertyChanged(PropertyChangedEventHandler value) { }

}
