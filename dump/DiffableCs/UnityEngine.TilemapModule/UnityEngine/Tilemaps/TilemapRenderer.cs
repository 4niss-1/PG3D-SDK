namespace UnityEngine.Tilemaps;

[NativeHeader("Modules/Tilemap/Public/TilemapMarshalling.h")]
[NativeHeader("Modules/Tilemap/TilemapRendererJobs.h")]
[NativeHeader("Modules/Grid/Public/GridMarshalling.h")]
[NativeType(Header = "Modules/Tilemap/Public/TilemapRenderer.h")]
[RequireComponent(typeof(Tilemap))]
public sealed class TilemapRenderer : Renderer
{

	internal void OnSpriteAtlasRegistered(SpriteAtlas atlas) { }

	private static void OnSpriteAtlasRegistered_Injected(nint _unity_self, nint atlas) { }

	[RequiredByNativeCode]
	internal void RegisterSpriteAtlasRegistered() { }

	[RequiredByNativeCode]
	internal void UnregisterSpriteAtlasRegistered() { }

}
