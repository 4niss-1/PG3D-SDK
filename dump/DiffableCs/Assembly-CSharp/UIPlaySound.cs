//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Sound")]
public class UIPlaySound : MonoBehaviour
{
	public enum 丒丂丁丙东丂东丑丘
	{
		OnClick = 0,
		OnMouseOver = 1,
		OnMouseOut = 2,
		OnPress = 3,
		OnRelease = 4,
		Custom = 5,
		OnEnable = 6,
		OnDisable = 7,
	}

	public AudioClip audioClip; //Field offset: 0x20
	public 丒丂丁丙东丂东丑丘 trigger; //Field offset: 0x28
	[Range(0, 1)]
	public float volume; //Field offset: 0x2C
	[Range(0, 2)]
	public float pitch; //Field offset: 0x30
	private bool 丄丐丘丝万东丄丏三; //Field offset: 0x34

	protected bool 三三丛七丕七丛丞万
	{
		 get { } //Length: 173
	}

	public UIPlaySound() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnHover(bool 丏丏东东与三丈丒丏) { }

	private void OnPress(bool 七丕业不丒丂且丑丘) { }

	private void OnSelect(bool 丆下一三世丈丞丆东) { }

	public void Play() { }

	protected bool 丐丗丐丗七丁丌丁丛() { }

}
