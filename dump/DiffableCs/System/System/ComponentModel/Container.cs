namespace System.ComponentModel;

public class Container : IContainer, IDisposable
{
	private class Site : ISite, IServiceProvider
	{
		private IComponent component; //Field offset: 0x10
		private Container container; //Field offset: 0x18
		private string name; //Field offset: 0x20

		public IComponent Component
		{
			 get { } //Length: 5
		}

		public IContainer Container
		{
			 get { } //Length: 5
		}

		public bool DesignMode
		{
			 get { } //Length: 3
		}

		public string Name
		{
			 get { } //Length: 5
			 set { } //Length: 114
		}

		internal Site(IComponent component, Container container, string name) { }

		public IComponent get_Component() { }

		public IContainer get_Container() { }

		public bool get_DesignMode() { }

		public string get_Name() { }

		public object GetService(Type service) { }

		public void set_Name(string value) { }

	}

	private ISite[] sites; //Field offset: 0x10
	private int siteCount; //Field offset: 0x18
	private ComponentCollection components; //Field offset: 0x20
	private ContainerFilterService filter; //Field offset: 0x28
	private bool checkedFilter; //Field offset: 0x30
	private object syncObj; //Field offset: 0x38

	public virtual ComponentCollection Components
	{
		 get { } //Length: 952
	}

	public Container() { }

	public virtual void Add(IComponent component) { }

	public virtual void Add(IComponent component, string name) { }

	protected virtual ISite CreateSite(IComponent component, string name) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public virtual ComponentCollection get_Components() { }

	protected virtual object GetService(Type service) { }

	public virtual void Remove(IComponent component) { }

	private void Remove(IComponent component, bool preserveSite) { }

	protected void RemoveWithoutUnsiting(IComponent component) { }

	protected virtual void ValidateName(IComponent component, string name) { }

}
