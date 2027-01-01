namespace UnityEngine.InputSystem.Utilities;

internal struct TypeTable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InternedString, string> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <get_names>b__2_0(InternedString x) { }

	}

	public Dictionary<InternedString, Type> table; //Field offset: 0x0
	private InputManager m_Manager; //Field offset: 0x8

	public IEnumerable<InternedString> internedNames
	{
		 get { } //Length: 67
	}

	public IEnumerable<string> names
	{
		 get { } //Length: 320
	}

	public void AddTypeRegistration(string name, Type type) { }

	public InternedString FindNameForType(Type type) { }

	public IEnumerable<InternedString> get_internedNames() { }

	public IEnumerable<string> get_names() { }

	public void Initialize(InputManager manager) { }

	public Type LookupTypeRegistration(string name) { }

	private Type TryLookupTypeRegistration(InternedString internedName) { }

}
