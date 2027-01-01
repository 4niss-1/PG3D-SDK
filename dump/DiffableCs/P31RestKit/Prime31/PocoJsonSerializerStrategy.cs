namespace Prime31;

public class PocoJsonSerializerStrategy : IJsonSerializerStrategy
{
	private static readonly string[] Iso8601Format; //Field offset: 0x0
	internal CacheResolver cacheResolver; //Field offset: 0x10

	private static PocoJsonSerializerStrategy() { }

	public PocoJsonSerializerStrategy() { }

	protected virtual void buildMap(Type type, SafeDictionary<string, MemberMap> memberMaps) { }

	protected virtual object serializeEnum(Enum p) { }

	public virtual bool serializeNonPrimitiveObject(object input, out object output) { }

	protected virtual bool trySerializeKnownTypes(object input, out object output) { }

	protected virtual bool trySerializeUnknownTypes(object input, out object output) { }

}
