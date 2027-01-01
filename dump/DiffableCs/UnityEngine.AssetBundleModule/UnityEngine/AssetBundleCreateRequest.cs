namespace UnityEngine;

[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadFromAsyncOperation.h")]
[RequiredByNativeCode]
public class AssetBundleCreateRequest : AsyncOperation
{
	internal static class BindingsMarshaller
	{

		public static AssetBundleCreateRequest ConvertToManaged(nint ptr) { }

		public static nint ConvertToNative(AssetBundleCreateRequest assetBundleCreateRequest) { }

	}


	public AssetBundle assetBundle
	{
		[NativeMethod("GetAssetBundleBlocking")]
		 get { } //Length: 132
	}

	private AssetBundleCreateRequest(nint ptr) { }

	[NativeMethod("GetAssetBundleBlocking")]
	public AssetBundle get_assetBundle() { }

	private static nint get_assetBundle_Injected(nint _unity_self) { }

}
