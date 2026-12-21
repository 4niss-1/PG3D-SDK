//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Sound")]
public class UIPlaySound : MonoBehaviour
{
	internal enum 不丛与丛丐七丌丂丙 : int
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
	public 不丛与丛丐七丌丂丙 trigger; //Field offset: 0x28
	[Range(0, 1)]
	public float volume; //Field offset: 0x2C
	[Range(0, 2)]
	public float pitch; //Field offset: 0x30
	private bool 丈七丟丙丏三丝丟丅; //Field offset: 0x34

	protected bool 丁业不丑一丌与丛七
	{
		 get { } //Length: 173
	}

	public UIPlaySound() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnHover(bool 丙上下丏且上万丗上) { }

	private void OnPress(bool 丘丟七丘一一丏丝业) { }

	private void OnSelect(bool 万不三万丈东丙丏丗) { }

	public void Play() { }

	protected bool 丟上三丁丈业且丈上() { }

}
