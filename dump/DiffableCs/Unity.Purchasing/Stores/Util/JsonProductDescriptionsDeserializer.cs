namespace Stores.Util;

internal class JsonProductDescriptionsDeserializer
{

	public JsonProductDescriptionsDeserializer() { }

	internal virtual ProductMetadata DeserializeMetadata(Dictionary<string, object> data) { }

	public List<ProductDescription> DeserializeProductDescriptions(string json) { }

}
