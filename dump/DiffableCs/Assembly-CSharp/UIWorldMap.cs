//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/World Map")]
[ExecuteInEditMode]
public class UIWorldMap : UIWorldMapBase
{
	private static UIWorldMap 丘丒丌丒专万丒不七; //Field offset: 0x0
	public GameObject marker; //Field offset: 0x350
	public List<UISprite> worldmapSprites; //Field offset: 0x358
	private GameObject 丘不丟丑丄与丘丈丌; //Field offset: 0x360
	private UISlider 下丘丘上一不丄丞丁; //Field offset: 0x368
	protected int 丟世不不丁上丑一丂; //Field offset: 0x370
	private NJGMapItem 丁且下丞万一业东丂; //Field offset: 0x378

	public static UIWorldMap 三丄丌丛丏丅与丗丏
	{
		 get { } //Length: 391
	}

	public UIWorldMap() { }

	public static UIWorldMap get_instance() { }

	public virtual UIMapIconBase GetEntry(NJGMapItem 丂丛且丒且丈上不东) { }

	public void OnClick() { }

	public void OnDoubleClick() { }

	public void OnHoverOut() { }

	public void OnHoverOver() { }

	public void OnPress(bool 丆丄丌丅丒世业且丈) { }

	protected virtual void Update() { }

	private void 上丗七丐业丞丆丄一() { }

	protected virtual void 东丗一丑丒丘丟丞丌() { }

}
