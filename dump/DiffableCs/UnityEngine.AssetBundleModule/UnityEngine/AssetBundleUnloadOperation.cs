namespace UnityEngine;

[NativeHeader("Modules/AssetBundle/Public/AssetBundleUnloadOperation.h")]
[RequiredByNativeCode]
public class AssetBundleUnloadOperation : AsyncOperation
{
	internal static class BindingsMarshaller
	{

		public static AssetBundleUnloadOperation ConvertToManaged(nint ptr) { }

		public static nint ConvertToNative(AssetBundleUnloadOperation assetBundleUnloadOperation) { }

	}


	private AssetBundleUnloadOperation(nint ptr) { }

	[NativeMethod("WaitForCompletion")]
	public void WaitForCompletion() { }

	private static void WaitForCompletion_Injected(nint _unity_self) { }

}
