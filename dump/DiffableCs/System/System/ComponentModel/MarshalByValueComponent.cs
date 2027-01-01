namespace System.ComponentModel;

[DesignerCategory("Component")]
[TypeConverter(typeof(ComponentConverter))]
public class MarshalByValueComponent : IComponent, IDisposable, IServiceProvider
{
	private static readonly object s_eventDisposed; //Field offset: 0x0
	private ISite _site; //Field offset: 0x10
	private EventHandlerList _events; //Field offset: 0x18

	public event EventHandler Disposed
	{
		 add { } //Length: 207
		 remove { } //Length: 264
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public virtual IContainer Container
	{
		 get { } //Length: 76
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public virtual bool DesignMode
	{
		 get { } //Length: 76
	}

	protected EventHandlerList Events
	{
		 get { } //Length: 106
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public virtual ISite Site
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	private static MarshalByValueComponent() { }

	public MarshalByValueComponent() { }

	public void add_Disposed(EventHandler value) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public virtual IContainer get_Container() { }

	public virtual bool get_DesignMode() { }

	protected EventHandlerList get_Events() { }

	public virtual ISite get_Site() { }

	public virtual object GetService(Type service) { }

	public void remove_Disposed(EventHandler value) { }

	public virtual void set_Site(ISite value) { }

	public override string ToString() { }

}
