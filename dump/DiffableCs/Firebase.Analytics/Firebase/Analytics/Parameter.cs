namespace Firebase.Analytics;

public class Parameter : IDisposable
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private object <Value>k__BackingField; //Field offset: 0x18

	internal string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal object Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Parameter(string parameterName, string parameterValue) { }

	public Parameter(string parameterName, double parameterValue) { }

	[Obsolete("No longer needed, will be removed in the future.")]
	public void Dispose() { }

	[CompilerGenerated]
	internal string get_Name() { }

	[CompilerGenerated]
	internal object get_Value() { }

	[CompilerGenerated]
	internal void set_Name(string value) { }

	[CompilerGenerated]
	internal void set_Value(object value) { }

}
