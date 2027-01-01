namespace System.Text.Json.Serialization;

internal sealed class PreserveReferenceResolver : ReferenceResolver
{
	private uint _referenceCount; //Field offset: 0x10
	private readonly Dictionary<string, object> _referenceIdToObjectMap; //Field offset: 0x18
	private readonly Dictionary<object, string> _objectToReferenceIdMap; //Field offset: 0x20

	public PreserveReferenceResolver(bool writing) { }

	public override string GetReference(object value, out bool alreadyExists) { }

}
