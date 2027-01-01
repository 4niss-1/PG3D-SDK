namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal class ExpressionReflectionDelegateFactory : ReflectionDelegateFactory
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0`1
	{
		[Nullable(0)]
		public Type type; //Field offset: 0x0

		public <>c__DisplayClass7_0`1() { }

		[NullableContext(0)]
		internal T <CreateDefaultConstructor>b__0() { }

		[NullableContext(0)]
		internal T <CreateDefaultConstructor>b__1() { }

	}

	[Nullable(0)]
	private class ByRefParameter
	{
		public Expression Value; //Field offset: 0x10
		public ParameterExpression Variable; //Field offset: 0x18
		public bool IsOut; //Field offset: 0x20

		public ByRefParameter(Expression value, ParameterExpression variable, bool isOut) { }

	}

	private static readonly ExpressionReflectionDelegateFactory _instance; //Field offset: 0x0

	internal static ReflectionDelegateFactory Instance
	{
		 get { } //Length: 78
	}

	private static ExpressionReflectionDelegateFactory() { }

	public ExpressionReflectionDelegateFactory() { }

	private Expression BuildMethodCall(MethodBase method, Type type, ParameterExpression targetParameterExpression, ParameterExpression argsParameterExpression) { }

	public override Func<T> CreateDefaultConstructor(Type type) { }

	public override Func<T, object> CreateGet(PropertyInfo propertyInfo) { }

	public override Func<T, object> CreateGet(FieldInfo fieldInfo) { }

	public override MethodCall<T, object> CreateMethodCall(MethodBase method) { }

	public override ObjectConstructor<object> CreateParameterizedConstructor(MethodBase method) { }

	public override Action<T, object> CreateSet(FieldInfo fieldInfo) { }

	public override Action<T, object> CreateSet(PropertyInfo propertyInfo) { }

	private Expression EnsureCastExpression(Expression expression, Type targetType, bool allowWidening = false) { }

	internal static ReflectionDelegateFactory get_Instance() { }

}
