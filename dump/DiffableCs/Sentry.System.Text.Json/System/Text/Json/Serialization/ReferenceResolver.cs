namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal abstract class ReferenceResolver
{

	protected ReferenceResolver() { }

	internal virtual bool ContainsReferenceForCycleDetection(object value) { }

	public abstract string GetReference(object value, out bool alreadyExists) { }

	internal virtual void PopReferenceForCycleDetection() { }

	internal virtual void PushReferenceForCycleDetection(object value) { }

}
