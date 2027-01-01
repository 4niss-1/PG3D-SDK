namespace MoonSharp.Interpreter.Compatibility.Frameworks;

internal abstract class FrameworkReflectionBase : FrameworkBase
{

	protected FrameworkReflectionBase() { }

	public override Assembly GetAssembly(Type t) { }

	public override Type GetBaseType(Type t) { }

	public override Attribute[] GetCustomAttributes(Type t, bool inherit) { }

	public override Attribute[] GetCustomAttributes(Type t, Type at, bool inherit) { }

	public abstract Type GetTypeInfoFromType(Type t) { }

	public override bool IsAbstract(Type t) { }

	public override bool IsEnum(Type t) { }

	public override bool IsGenericType(Type t) { }

	public override bool IsGenericTypeDefinition(Type t) { }

	public override bool IsInterface(Type t) { }

	public override bool IsNestedPublic(Type t) { }

	public override bool IsValueType(Type t) { }

}
