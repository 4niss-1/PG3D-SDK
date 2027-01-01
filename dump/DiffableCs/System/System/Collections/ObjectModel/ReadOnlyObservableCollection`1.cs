namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
public class ReadOnlyObservableCollection`1 : INotifyCollectionChanged, INotifyPropertyChanged
{
	[CompilerGenerated]
	private NotifyCollectionChangedEventHandler CollectionChanged; //Field offset: 0x0
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x0

	protected virtual event NotifyCollectionChangedEventHandler CollectionChanged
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

	private event NotifyCollectionChangedEventHandler System.Collections.Specialized.INotifyCollectionChanged.CollectionChanged
	{
		 add { } //Length: 20
		 remove { } //Length: 20
	}

	private event PropertyChangedEventHandler System.ComponentModel.INotifyPropertyChanged.PropertyChanged
	{
		 add { } //Length: 20
		 remove { } //Length: 20
	}

	public ReadOnlyObservableCollection`1(ObservableCollection<T> list) { }

	[CompilerGenerated]
	protected virtual void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	protected virtual void add_PropertyChanged(PropertyChangedEventHandler value) { }

	private void HandleCollectionChanged(object sender, NotifyCollectionChangedEventArgs e) { }

	private void HandlePropertyChanged(object sender, PropertyChangedEventArgs e) { }

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs args) { }

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs args) { }

	[CompilerGenerated]
	protected virtual void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	protected virtual void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	private void System.Collections.Specialized.INotifyCollectionChanged.add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	private void System.Collections.Specialized.INotifyCollectionChanged.remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	private void System.ComponentModel.INotifyPropertyChanged.add_PropertyChanged(PropertyChangedEventHandler value) { }

	private void System.ComponentModel.INotifyPropertyChanged.remove_PropertyChanged(PropertyChangedEventHandler value) { }

}
