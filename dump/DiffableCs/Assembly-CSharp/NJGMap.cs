//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/Map")]
[ExecuteInEditMode]
public class NJGMap : NJGMapBase
{
	private static NJGMap 丘丒丌丒专万丒不七; //Field offset: 0x0
	public UIAtlas atlas; //Field offset: 0x1A8
	public UISpriteData defaultSprite; //Field offset: 0x1B0
	public UICamera uiCam; //Field offset: 0x1B8

	public virtual bool 一丞三且丞一丗三丅
	{
		 get { } //Length: 187
	}

	public static NJGMap 三丄丌丛丏丅与丗丏
	{
		 get { } //Length: 391
	}

	public NJGMap() { }

	public static NJGMap get_instance() { }

	public virtual bool get_isMouseOver() { }

	public UISpriteData GetArrowSprite(int 丟丆丆丐丝丙万丑且) { }

	public UISpriteData GetSprite(int 丟丆丆丐丝丙万丑且) { }

	public UISpriteData GetSpriteBorder(int 丟丆丆丐丝丙万丑且) { }

	private void OnDestroy() { }

}
