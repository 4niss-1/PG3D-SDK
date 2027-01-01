namespace UnityEngine;

[AttributeUsage(384, AllowMultiple = False)]
public sealed class AssetReferenceUILabelRestriction : AssetReferenceUIRestriction
{
	public string[] m_AllowedLabels; //Field offset: 0x10
	public string m_CachedToString; //Field offset: 0x18

	public AssetReferenceUILabelRestriction(string[] allowedLabels) { }

	public override string ToString() { }

	public override bool ValidateAsset(Object obj) { }

	public override bool ValidateAsset(string path) { }

}
