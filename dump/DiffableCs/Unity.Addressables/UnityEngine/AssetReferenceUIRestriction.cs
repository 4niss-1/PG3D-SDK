namespace UnityEngine;

[AttributeUsage(384, AllowMultiple = True)]
public class AssetReferenceUIRestriction : Attribute
{

	public AssetReferenceUIRestriction() { }

	public virtual bool ValidateAsset(string path) { }

	public virtual bool ValidateAsset(Object obj) { }

}
