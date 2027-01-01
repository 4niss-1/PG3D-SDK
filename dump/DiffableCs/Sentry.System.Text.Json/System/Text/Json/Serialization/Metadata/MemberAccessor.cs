namespace System.Text.Json.Serialization.Metadata;

internal abstract class MemberAccessor
{

	protected MemberAccessor() { }

	public abstract Action<TCollection, object> CreateAddMethodDelegate() { }

	public abstract Func<object, TProperty> CreateFieldGetter(FieldInfo fieldInfo) { }

	public abstract Action<object, TProperty> CreateFieldSetter(FieldInfo fieldInfo) { }

	[RequiresDynamicCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	[RequiresUnreferencedCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	public abstract Func<IEnumerable<KeyValuePair<TKey, TValue>>, TCollection> CreateImmutableDictionaryCreateRangeDelegate() { }

	[RequiresDynamicCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	[RequiresUnreferencedCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	public abstract Func<IEnumerable<TElement>, TCollection> CreateImmutableEnumerableCreateRangeDelegate() { }

	public abstract Func<object[], T> CreateParameterizedConstructor(ConstructorInfo constructor) { }

	public abstract ParameterizedConstructorDelegate<T, TArg0, TArg1, TArg2, TArg3> CreateParameterizedConstructor(ConstructorInfo constructor) { }

	public abstract Func<object> CreateParameterlessConstructor(Type type, ConstructorInfo constructorInfo) { }

	public abstract Func<object, TProperty> CreatePropertyGetter(PropertyInfo propertyInfo) { }

	public abstract Action<object, TProperty> CreatePropertySetter(PropertyInfo propertyInfo) { }

}
