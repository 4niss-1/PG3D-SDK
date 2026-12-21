//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/Minimap")]
[ExecuteInEditMode]
public class UIMiniMap : UIMiniMapBase
{
	private static UIMiniMap 丘丒丌丒专万丒不七; //Field offset: 0x0
	public static Action<Vector3> onMapDoubleClick; //Field offset: 0x8
	public UIWidget miniMapWidget; //Field offset: 0x408
	private UIPanel 丁丑丄万丛丁三丝万; //Field offset: 0x410
	protected int 丟世不不丁上丑一丂; //Field offset: 0x418
	private Vector3 上世万丕上一七世一; //Field offset: 0x41C

	public static UIMiniMap 三丄丌丛丏丅与丗丏
	{
		 get { } //Length: 391
	}

	private UIPanel 三丐丅丙丄丒丂丞东
	{
		private get { } //Length: 153
	}

	public UIMiniMap() { }

	protected virtual void Awake() { }

	public static UIMiniMap get_instance() { }

	public virtual UIMapIconBase GetEntry(NJGMapItem 丂丛且丒且丈上不东) { }

	public void OnDoubleClick() { }

	protected virtual void OnEnable() { }

	public void OnHoverOut() { }

	public void OnHoverOver() { }

	protected virtual void Start() { }

	public virtual void UpdateAlignment() { }

	private UIPanel 丑下丑丝丗丗丅丝三() { }

	protected virtual UIMapArrow 丙丆丏丂丕丗一丒丌(object 丅丗专丏丟丗丝丘丑) { }

}
