namespace UnityEngine.AddressableAssets;

public class AssetReferenceT`1 : AssetReference
{

	public AssetReferenceT`1(string guid) { }

	public virtual AsyncOperationHandle<TObject> LoadAssetAsync() { }

	public override bool ValidateAsset(Object obj) { }

	public override bool ValidateAsset(string mainAssetPath) { }

}
