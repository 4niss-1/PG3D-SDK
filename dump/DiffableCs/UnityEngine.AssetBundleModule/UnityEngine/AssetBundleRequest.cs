namespace UnityEngine;

[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadAssetOperation.h")]
[RequiredByNativeCode]
public class AssetBundleRequest : ResourceRequest
{
	internal static class BindingsMarshaller
	{

		public static AssetBundleRequest ConvertToManaged(nint ptr) { }

		public static nint ConvertToNative(AssetBundleRequest request) { }

	}


	public Object[] allAssets
	{
		[NativeMethod("GetAllLoadedAssets")]
		 get { } //Length: 81
	}

	public Object asset
	{
		 get { } //Length: 20
	}

	private AssetBundleRequest(nint ptr) { }

	[NativeMethod("GetAllLoadedAssets")]
	public Object[] get_allAssets() { }

	private static Object[] get_allAssets_Injected(nint _unity_self) { }

	public Object get_asset() { }

	[NativeMethod("GetLoadedAsset")]
	protected override Object GetResult() { }

	private static nint GetResult_Injected(nint _unity_self) { }

}
