namespace NJG;

public class UIMapArrow : MonoBehaviour
{
	[SerializeField]
	private NJGMapItem _item; //Field offset: 0x20
	public Transform child; //Field offset: 0x28
	public bool isValid; //Field offset: 0x30
	[HideInInspector]
	public UISprite sprite; //Field offset: 0x38
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0x40

	public NJGMapItem 丂一丈七丈丂且丂丑
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public Transform 与上丏与下丛不东下
	{
		 get { } //Length: 124
	}

	public UIMapArrow() { }

	public Transform get_cachedTransform() { }

	public NJGMapItem get_item() { }

	public void set_item(NJGMapItem 丁丗世下七丒丑丏丒) { }

	public void UpdatePosition(Vector2 业丄丕丅与丙丞万丒, Vector2 丐业丑丞专与上丌三, float 丐世丈丕丟专丝东专, float 丞丗专丝东丅丛业下) { }

}
