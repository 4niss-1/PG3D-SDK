namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/2D/Common/SpriteDataAccess.h")]
[NativeHeader("Runtime/Graphics/SpriteUtility.h")]
[NativeHeader("Runtime/2D/Common/ScriptBindings/SpritesMarshalling.h")]
[NativeType("Runtime/Graphics/SpriteFrame.h")]
public sealed class Sprite : Object
{

	public Texture2D associatedAlphaSplitTexture
	{
		[NativeMethod("GetAlphaTexture")]
		 get { } //Length: 144
	}

	public Vector4 border
	{
		 get { } //Length: 142
	}

	public Bounds bounds
	{
		 get { } //Length: 148
	}

	internal uint extrude
	{
		 get { } //Length: 118
	}

	public bool packed
	{
		 get { } //Length: 124
	}

	public SpritePackingMode packingMode
	{
		 get { } //Length: 118
	}

	public SpritePackingRotation packingRotation
	{
		 get { } //Length: 118
	}

	public Vector2 pivot
	{
		[NativeMethod("GetPivotInPixels")]
		 get { } //Length: 135
	}

	public float pixelsPerUnit
	{
		[NativeMethod("GetPixelsToUnits")]
		 get { } //Length: 118
	}

	public Rect rect
	{
		 get { } //Length: 142
	}

	public float spriteAtlasTextureScale
	{
		[NativeMethod("GetSpriteAtlasTextureScale")]
		 get { } //Length: 118
	}

	public Texture2D texture
	{
		 get { } //Length: 144
	}

	public Rect textureRect
	{
		 get { } //Length: 160
	}

	public Vector2 textureRectOffset
	{
		 get { } //Length: 135
	}

	public ushort[] triangles
	{
		[FreeFunction("SpriteAccessLegacy::GetSpriteIndices", HasExplicitThis = True)]
		 get { } //Length: 118
	}

	public Vector2[] uv
	{
		[FreeFunction("SpriteAccessLegacy::GetSpriteUVs", HasExplicitThis = True)]
		 get { } //Length: 118
	}

	public Vector2[] vertices
	{
		[FreeFunction("SpriteAccessLegacy::GetSpriteVertices", HasExplicitThis = True)]
		 get { } //Length: 118
	}

	[RequiredByNativeCode]
	private Sprite() { }

	public bool AddScriptableObject(ScriptableObject obj) { }

	private static bool AddScriptableObject_Injected(nint _unity_self, nint obj) { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType) { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border) { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTextures) { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape) { }

	internal static Sprite Create(Rect rect, Vector2 pivot, float pixelsToUnits) { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit) { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot) { }

	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude) { }

	[VisibleToOtherModules]
	internal static Sprite Create(Rect rect, Vector2 pivot, float pixelsToUnits, Texture2D texture) { }

	[FreeFunction("SpritesBindings::CreateSprite", ThrowsException = True)]
	internal static Sprite CreateSprite(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTexture) { }

	private static nint CreateSprite_Injected(nint texture, in Rect rect, in Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, in Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTexture) { }

	[FreeFunction("SpritesBindings::CreateSpriteWithoutTextureScripting")]
	internal static Sprite CreateSpriteWithoutTextureScripting(Rect rect, Vector2 pivot, float pixelsToUnits, Texture2D texture) { }

	private static nint CreateSpriteWithoutTextureScripting_Injected(in Rect rect, in Vector2 pivot, float pixelsToUnits, nint texture) { }

	[NativeMethod("GetAlphaTexture")]
	public Texture2D get_associatedAlphaSplitTexture() { }

	private static nint get_associatedAlphaSplitTexture_Injected(nint _unity_self) { }

	public Vector4 get_border() { }

	private static void get_border_Injected(nint _unity_self, out Vector4 ret) { }

	public Bounds get_bounds() { }

	private static void get_bounds_Injected(nint _unity_self, out Bounds ret) { }

	internal uint get_extrude() { }

	private static uint get_extrude_Injected(nint _unity_self) { }

	public bool get_packed() { }

	public SpritePackingMode get_packingMode() { }

	public SpritePackingRotation get_packingRotation() { }

	[NativeMethod("GetPivotInPixels")]
	public Vector2 get_pivot() { }

	private static void get_pivot_Injected(nint _unity_self, out Vector2 ret) { }

	[NativeMethod("GetPixelsToUnits")]
	public float get_pixelsPerUnit() { }

	private static float get_pixelsPerUnit_Injected(nint _unity_self) { }

	public Rect get_rect() { }

	private static void get_rect_Injected(nint _unity_self, out Rect ret) { }

	[NativeMethod("GetSpriteAtlasTextureScale")]
	public float get_spriteAtlasTextureScale() { }

	private static float get_spriteAtlasTextureScale_Injected(nint _unity_self) { }

	public Texture2D get_texture() { }

	private static nint get_texture_Injected(nint _unity_self) { }

	public Rect get_textureRect() { }

	public Vector2 get_textureRectOffset() { }

	[FreeFunction("SpriteAccessLegacy::GetSpriteIndices", HasExplicitThis = True)]
	public ushort[] get_triangles() { }

	private static ushort[] get_triangles_Injected(nint _unity_self) { }

	[FreeFunction("SpriteAccessLegacy::GetSpriteUVs", HasExplicitThis = True)]
	public Vector2[] get_uv() { }

	private static Vector2[] get_uv_Injected(nint _unity_self) { }

	[FreeFunction("SpriteAccessLegacy::GetSpriteVertices", HasExplicitThis = True)]
	public Vector2[] get_vertices() { }

	private static Vector2[] get_vertices_Injected(nint _unity_self) { }

	internal Vector4 GetInnerUVs() { }

	private static void GetInnerUVs_Injected(nint _unity_self, out Vector4 ret) { }

	internal Vector4 GetOuterUVs() { }

	private static void GetOuterUVs_Injected(nint _unity_self, out Vector4 ret) { }

	internal int GetPacked() { }

	private static int GetPacked_Injected(nint _unity_self) { }

	internal int GetPackingMode() { }

	private static int GetPackingMode_Injected(nint _unity_self) { }

	internal int GetPackingRotation() { }

	private static int GetPackingRotation_Injected(nint _unity_self) { }

	internal Vector4 GetPadding() { }

	private static void GetPadding_Injected(nint _unity_self, out Vector4 ret) { }

	public ReadOnlySpan<Vector2> GetPhysicsShape(int shapeIdx) { }

	public int GetPhysicsShape(int shapeIdx, List<Vector2> physicsShape) { }

	public int GetPhysicsShapeCount() { }

	private static int GetPhysicsShapeCount_Injected(nint _unity_self) { }

	[FreeFunction("SpritesBindings::GetPhysicsShape", ThrowsException = True)]
	private static void GetPhysicsShapeImpl(Sprite sprite, int shapeIdx, List<Vector2> physicsShape) { }

	private static void GetPhysicsShapeImpl_Injected(nint sprite, int shapeIdx, ref BlittableListWrapper physicsShape) { }

	public int GetPhysicsShapePointCount(int shapeIdx) { }

	[FreeFunction("SpritesBindings::GetPhysicsShape", ThrowsException = True)]
	private static ReadOnlySpan<Vector2> GetPhysicsShapeSpanImpl(Sprite sprite, int shapeIdx) { }

	private static void GetPhysicsShapeSpanImpl_Injected(nint sprite, int shapeIdx, out ManagedSpanWrapper ret) { }

	[FreeFunction("SpritesBindings::GetScriptableObjects", ThrowsException = True, HasExplicitThis = True)]
	public uint GetScriptableObjects(ScriptableObject[] scriptableObjects) { }

	private static uint GetScriptableObjects_Injected(nint _unity_self, ScriptableObject[] scriptableObjects) { }

	public uint GetScriptableObjectsCount() { }

	private static uint GetScriptableObjectsCount_Injected(nint _unity_self) { }

	internal Texture2D GetSecondaryTexture(int index) { }

	private static nint GetSecondaryTexture_Injected(nint _unity_self, int index) { }

	public int GetSecondaryTextureCount() { }

	private static int GetSecondaryTextureCount_Injected(nint _unity_self) { }

	[FreeFunction("SpritesBindings::GetSecondaryTextures", ThrowsException = True, HasExplicitThis = True)]
	public int GetSecondaryTextures(SecondarySpriteTexture[] secondaryTexture) { }

	private static int GetSecondaryTextures_Injected(nint _unity_self, SecondarySpriteTexture[] secondaryTexture) { }

	internal Rect GetTextureRect() { }

	private static void GetTextureRect_Injected(nint _unity_self, out Rect ret) { }

	internal Vector2 GetTextureRectOffset() { }

	private static void GetTextureRectOffset_Injected(nint _unity_self, out Vector2 ret) { }

	[NativeMethod("GetPhysicsShapePointCount")]
	private int Internal_GetPhysicsShapePointCount(int shapeIdx) { }

	private static int Internal_GetPhysicsShapePointCount_Injected(nint _unity_self, int shapeIdx) { }

	[FreeFunction("SpritesBindings::OverrideGeometry", HasExplicitThis = True)]
	public void OverrideGeometry(Vector2[] vertices, ushort[] triangles) { }

	private static void OverrideGeometry_Injected(nint _unity_self, ref ManagedSpanWrapper vertices, ref ManagedSpanWrapper triangles) { }

	[FreeFunction("SpritesBindings::OverridePhysicsShape", ThrowsException = True)]
	private static void OverridePhysicsShape(Sprite sprite, Vector2[] physicsShape, int idx) { }

	public void OverridePhysicsShape(IList<Vector2[]> physicsShapes) { }

	private static void OverridePhysicsShape_Injected(nint sprite, ref ManagedSpanWrapper physicsShape, int idx) { }

	[FreeFunction("SpritesBindings::OverridePhysicsShapeCount")]
	private static void OverridePhysicsShapeCount(Sprite sprite, int physicsShapeCount) { }

	private static void OverridePhysicsShapeCount_Injected(nint sprite, int physicsShapeCount) { }

	public bool RemoveScriptableObjectAt(uint i) { }

	private static bool RemoveScriptableObjectAt_Injected(nint _unity_self, uint i) { }

	public bool SetScriptableObjectAt(ScriptableObject obj, uint i) { }

	private static bool SetScriptableObjectAt_Injected(nint _unity_self, nint obj, uint i) { }

}
