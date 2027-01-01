//Type is in global namespace

[ExecuteInEditMode]
public class HintedObject : MonoBehaviour
{
	public enum 丘丘丆下丞丟一且丟
	{
		botRight = 0,
		botCenter = 1,
		botLeft = 2,
		leftBot = 3,
		leftCenter = 4,
		leftTop = 5,
		rightTop = 6,
		rightCenter = 7,
		rightBot = 8,
		topLeft = 9,
		topCenter = 10,
		topRight = 11,
	}

	public int fontSize; //Field offset: 0x20
	public string term; //Field offset: 0x28
	public float timeToShowHint; //Field offset: 0x30
	public MenuHintObject hintObj; //Field offset: 0x38
	public Vector3 position; //Field offset: 0x40
	public 丘丘丆下丞丟一且丟 arrowPos; //Field offset: 0x4C
	public bool showOnPress; //Field offset: 0x50
	public bool preview; //Field offset: 0x51
	private float 且三丘下世业专丞丕; //Field offset: 0x54
	private bool 丏丅丂世下丅丑东丝; //Field offset: 0x58
	private Transform 三丆世丏丄丕丌且丏; //Field offset: 0x60
	private bool 丑三丐业丁上丞丌丛; //Field offset: 0x68

	public HintedObject() { }

	public void CloseHint() { }

	private void OnPress(bool 丅丒上丆丈丂业不丘) { }

	public void ShowHint() { }

	private void Update() { }

}
