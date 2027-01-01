namespace MoonSharp.Interpreter.Compatibility.Frameworks;

internal abstract class FrameworkClrBase : FrameworkReflectionBase
{
	private BindingFlags BINDINGFLAGS_MEMBER; //Field offset: 0x10
	private BindingFlags BINDINGFLAGS_INNERCLASS; //Field offset: 0x14

	protected FrameworkClrBase() { }

	public override MethodInfo GetAddMethod(EventInfo ei) { }

	public override Type[] GetAssemblyTypes(Assembly asm) { }

	public override ConstructorInfo[] GetConstructors(Type type) { }

	public override EventInfo[] GetEvents(Type type) { }

	public override FieldInfo[] GetFields(Type type) { }

	public override Type[] GetGenericArguments(Type type) { }

	public override MethodInfo GetGetMethod(PropertyInfo pi) { }

	public override Type[] GetInterfaces(Type t) { }

	public override MethodInfo GetMethod(Type type, string name) { }

	public override MethodInfo GetMethod(Type resourcesType, string name, Type[] types) { }

	public override MethodInfo[] GetMethods(Type type) { }

	public override Type[] GetNestedTypes(Type type) { }

	public override PropertyInfo[] GetProperties(Type type) { }

	public override PropertyInfo GetProperty(Type type, string name) { }

	public override MethodInfo GetRemoveMethod(EventInfo ei) { }

	public override MethodInfo GetSetMethod(PropertyInfo pi) { }

	public override bool IsAssignableFrom(Type current, Type toCompare) { }

	public override bool IsInstanceOfType(Type t, object o) { }

}
