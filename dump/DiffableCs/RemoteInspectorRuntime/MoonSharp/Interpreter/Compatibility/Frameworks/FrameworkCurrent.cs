namespace MoonSharp.Interpreter.Compatibility.Frameworks;

internal class FrameworkCurrent : FrameworkClrBase
{

	public FrameworkCurrent() { }

	public override Type GetInterface(Type type, string name) { }

	public override Type GetTypeInfoFromType(Type t) { }

	public override bool IsDbNull(object o) { }

	public override bool StringContainsChar(string str, char chr) { }

}
