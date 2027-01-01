namespace System.Text.Json.Serialization;

internal sealed class IgnoreReferenceResolver : ReferenceResolver
{
	private Stack<ReferenceEqualsWrapper> _stackForCycleDetection; //Field offset: 0x10

	public IgnoreReferenceResolver() { }

	internal override bool ContainsReferenceForCycleDetection(object value) { }

	public override string GetReference(object value, out bool alreadyExists) { }

	internal override void PopReferenceForCycleDetection() { }

	internal override void PushReferenceForCycleDetection(object value) { }

}
