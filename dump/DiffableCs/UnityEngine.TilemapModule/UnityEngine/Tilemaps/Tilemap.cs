namespace UnityEngine.Tilemaps;

[NativeHeader("Modules/Tilemap/Public/TilemapMarshalling.h")]
[NativeHeader("Modules/Grid/Public/GridMarshalling.h")]
[NativeHeader("Modules/Grid/Public/Grid.h")]
[NativeHeader("Modules/Tilemap/Public/TilemapTile.h")]
[NativeHeader("Runtime/Graphics/SpriteFrame.h")]
[NativeType(Header = "Modules/Tilemap/Public/Tilemap.h")]
[RequireComponent(typeof(Transform))]
public sealed class Tilemap : GridLayout
{
	[RequiredByNativeCode]
	public struct SyncTile
	{
		internal Vector3Int m_Position; //Field offset: 0x0
		internal TileBase m_Tile; //Field offset: 0x10
		internal TileData m_TileData; //Field offset: 0x18

	}

	internal struct SyncTileCallbackSettings
	{
		internal bool hasSyncTileCallback; //Field offset: 0x0
		internal bool hasPositionsChangedCallback; //Field offset: 0x1
		internal bool isBufferSyncTile; //Field offset: 0x2

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<Tilemap, SyncTile[]> tilemapTileChanged; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<Tilemap, NativeArray<Vector3Int>> tilemapPositionsChanged; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<Tilemap, NativeArray<Vector3Int>> loopEndedForTileAnimation; //Field offset: 0x10
	private bool m_BufferSyncTile; //Field offset: 0x18

	internal bool bufferSyncTile
	{
		 get { } //Length: 7
	}

	[RequiredByNativeCode]
	private void DoLoopEndedForTileAnimationCallback(int count, nint positionsIntPtr) { }

	[RequiredByNativeCode]
	private void DoPositionsChangedCallback(int count, nint positionsIntPtr) { }

	[RequiredByNativeCode]
	private void DoSyncTileCallback(SyncTile[] syncTiles) { }

	internal bool get_bufferSyncTile() { }

	[RequiredByNativeCode]
	internal void GetLoopEndedForTileAnimationCallbackSettings(ref bool hasEndLoopForTileAnimationCallback) { }

	[RequiredByNativeCode]
	internal void GetSyncTileCallbackSettings(ref SyncTileCallbackSettings settings) { }

	private void HandleLoopEndedForTileAnimationCallback(int count, nint positionsIntPtr) { }

	private void HandlePositionsChangedCallback(int count, nint positionsIntPtr) { }

	private void HandleSyncTileCallback(SyncTile[] syncTiles) { }

	internal static bool HasLoopEndedForTileAnimationCallback() { }

	internal static bool HasPositionsChangedCallback() { }

	internal static bool HasSyncTileCallback() { }

	[NativeMethod(Name = "RefreshTileAsset")]
	public void RefreshTile(Vector3Int position) { }

	private static void RefreshTile_Injected(nint _unity_self, in Vector3Int position) { }

	[FreeFunction(Name = "TilemapBindings::RefreshTileAssetsNative", HasExplicitThis = True)]
	internal void RefreshTilesNative(void* positions, int count) { }

	private static void RefreshTilesNative_Injected(nint _unity_self, void* positions, int count) { }

	private void SendLoopEndedForTileAnimationCallback(NativeArray<Vector3Int> positions) { }

	private void SendTilemapPositionsChangedCallback(NativeArray<Vector3Int> positions) { }

	private void SendTilemapTileChangedCallback(SyncTile[] syncTiles) { }

}
