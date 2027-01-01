//Type is in global namespace

[RequireComponent(typeof(UITexture))]
public class UIColorPicker : MonoBehaviour
{
	public static UIColorPicker current; //Field offset: 0x0
	private static AnimationCurve 不丌丒一丗专丛丌丑; //Field offset: 0x8
	private static AnimationCurve 丅丄且丅丐世丏丆东; //Field offset: 0x10
	private static AnimationCurve 与丄下七七三丅丝丟; //Field offset: 0x18
	public Color value; //Field offset: 0x20
	public UIWidget selectionWidget; //Field offset: 0x30
	public List<EventDelegate> onChange; //Field offset: 0x38
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0x40
	private UITexture 上三上丝丐与丂丆丑; //Field offset: 0x48
	private Texture2D 与丂东丏一丆世丏丗; //Field offset: 0x50
	private UICamera 专丂丕丕丁专一上东; //Field offset: 0x58
	private Vector2 丑丄丘专丙丛丏丟丟; //Field offset: 0x60
	private int 丄丈丄七且世丝丞业; //Field offset: 0x68
	private int 专丂丕丆下丝丈丄丘; //Field offset: 0x6C

	public UIColorPicker() { }

	private void OnDestroy() { }

	private void OnDrag(Vector2 丝丛丑七丝丁丌三世) { }

	private void OnPress(bool 丅丒上丆丈丂业不丘) { }

	public static Color Sample(float 丈丘专丁丒万丄丒丝, float 专丝丌不丞丁丕上丂) { }

	public void Select(Vector2 丑丕丛丒丑丛丟不下) { }

	public Vector2 Select(Color 丌丛丘业丁丅丑丂丈) { }

	private void Start() { }

	private void 丈丂三三丗丈丁丂不() { }

	private void 丝丈丗世世世且下丄(Vector2 丝丛丑七丝丁丌三世) { }

}
