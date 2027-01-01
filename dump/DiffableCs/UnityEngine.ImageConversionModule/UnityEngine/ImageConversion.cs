namespace UnityEngine;

[Extension]
[NativeHeader("Modules/ImageConversion/ScriptBindings/ImageConversion.bindings.h")]
public static class ImageConversion
{

	[Extension]
	[NativeMethod(Name = "ImageConversionBindings::EncodeToJPG", IsFreeFunction = True, ThrowsException = True)]
	public static byte[] EncodeToJPG(Texture2D tex, int quality) { }

	[Extension]
	public static byte[] EncodeToJPG(Texture2D tex) { }

	private static void EncodeToJPG_Injected(nint tex, int quality, out BlittableArrayWrapper ret) { }

	[Extension]
	[NativeMethod(Name = "ImageConversionBindings::EncodeToPNG", IsFreeFunction = True, ThrowsException = True)]
	public static byte[] EncodeToPNG(Texture2D tex) { }

	private static void EncodeToPNG_Injected(nint tex, out BlittableArrayWrapper ret) { }

	[Extension]
	[NativeMethod(Name = "ImageConversionBindings::LoadImage", IsFreeFunction = True)]
	public static bool LoadImage(Texture2D tex, ReadOnlySpan<byte> data, bool markNonReadable) { }

	[Extension]
	public static bool LoadImage(Texture2D tex, byte[] data, bool markNonReadable) { }

	[Extension]
	public static bool LoadImage(Texture2D tex, byte[] data) { }

	private static bool LoadImage_Injected(nint tex, ref ManagedSpanWrapper data, bool markNonReadable) { }

}
