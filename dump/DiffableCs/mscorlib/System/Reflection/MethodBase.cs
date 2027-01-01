namespace System.Reflection;

public abstract class MethodBase : MemberInfo
{

	public abstract MethodAttributes Attributes
	{
		 get { } //Length: 0
	}

	public virtual CallingConventions CallingConvention
	{
		 get { } //Length: 6
	}

	public virtual bool ContainsGenericParameters
	{
		 get { } //Length: 3
	}

	public bool IsAbstract
	{
		 get { } //Length: 36
	}

	public bool IsAssembly
	{
		 get { } //Length: 36
	}

	public bool IsConstructor
	{
		 get { } //Length: 149
	}

	public bool IsFamily
	{
		 get { } //Length: 35
	}

	public bool IsFamilyAndAssembly
	{
		 get { } //Length: 35
	}

	public bool IsFamilyOrAssembly
	{
		 get { } //Length: 36
	}

	public virtual bool IsGenericMethod
	{
		 get { } //Length: 3
	}

	public virtual bool IsGenericMethodDefinition
	{
		 get { } //Length: 3
	}

	public bool IsPrivate
	{
		 get { } //Length: 35
	}

	public bool IsPublic
	{
		 get { } //Length: 36
	}

	public virtual bool IsSecurityCritical
	{
		 get { } //Length: 39
	}

	public bool IsSpecialName
	{
		 get { } //Length: 36
	}

	public bool IsStatic
	{
		 get { } //Length: 33
	}

	public bool IsVirtual
	{
		 get { } //Length: 33
	}

	public abstract RuntimeMethodHandle MethodHandle
	{
		 get { } //Length: 0
	}

	public virtual MethodImplAttributes MethodImplementationFlags
	{
		 get { } //Length: 20
	}

	protected MethodBase() { }

	internal static string ConstructParameters(Type[] parameterTypes, CallingConventions callingConvention, bool serialization) { }

	public override bool Equals(object obj) { }

	internal virtual string FormatNameAndSig(bool serialization) { }

	public abstract MethodAttributes get_Attributes() { }

	public virtual CallingConventions get_CallingConvention() { }

	public virtual bool get_ContainsGenericParameters() { }

	public bool get_IsAbstract() { }

	public bool get_IsAssembly() { }

	public bool get_IsConstructor() { }

	public bool get_IsFamily() { }

	public bool get_IsFamilyAndAssembly() { }

	public bool get_IsFamilyOrAssembly() { }

	public virtual bool get_IsGenericMethod() { }

	public virtual bool get_IsGenericMethodDefinition() { }

	public bool get_IsPrivate() { }

	public bool get_IsPublic() { }

	public virtual bool get_IsSecurityCritical() { }

	public bool get_IsSpecialName() { }

	public bool get_IsStatic() { }

	public bool get_IsVirtual() { }

	public abstract RuntimeMethodHandle get_MethodHandle() { }

	public virtual MethodImplAttributes get_MethodImplementationFlags() { }

	public virtual Type[] GetGenericArguments() { }

	public override int GetHashCode() { }

	public virtual MethodBody GetMethodBody() { }

	public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle) { }

	[ComVisible(False)]
	public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle, RuntimeTypeHandle declaringType) { }

	public abstract MethodImplAttributes GetMethodImplementationFlags() { }

	public abstract ParameterInfo[] GetParameters() { }

	internal virtual int GetParametersCount() { }

	internal virtual ParameterInfo[] GetParametersInternal() { }

	internal virtual ParameterInfo[] GetParametersNoCopy() { }

	internal virtual Type[] GetParameterTypes() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public object Invoke(object obj, object[] parameters) { }

	public abstract object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	public static bool op_Equality(MethodBase left, MethodBase right) { }

	public static bool op_Inequality(MethodBase left, MethodBase right) { }

}
