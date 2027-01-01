namespace System.ComponentModel;

public class NestedContainer : Container, INestedContainer, IContainer, IDisposable
{
	private class Site : INestedSite, ISite, IServiceProvider
	{
		private string _name; //Field offset: 0x10
		[CompilerGenerated]
		private readonly IComponent <Component>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly IContainer <Container>k__BackingField; //Field offset: 0x20

		public IComponent Component
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public IContainer Container
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public bool DesignMode
		{
			 get { } //Length: 213
		}

		public string FullName
		{
			 get { } //Length: 261
		}

		public string Name
		{
			 get { } //Length: 5
			 set { } //Length: 189
		}

		internal Site(IComponent component, NestedContainer container, string name) { }

		[CompilerGenerated]
		public IComponent get_Component() { }

		[CompilerGenerated]
		public IContainer get_Container() { }

		public bool get_DesignMode() { }

		public string get_FullName() { }

		public string get_Name() { }

		public object GetService(Type service) { }

		public void set_Name(string value) { }

	}

	[CompilerGenerated]
	private readonly IComponent <Owner>k__BackingField; //Field offset: 0x40

	public IComponent Owner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected virtual string OwnerName
	{
		 get { } //Length: 223
	}

	public NestedContainer(IComponent owner) { }

	protected override ISite CreateSite(IComponent component, string name) { }

	protected override void Dispose(bool disposing) { }

	[CompilerGenerated]
	public IComponent get_Owner() { }

	protected virtual string get_OwnerName() { }

	protected override object GetService(Type service) { }

	private void OnOwnerDisposed(object sender, EventArgs e) { }

}
