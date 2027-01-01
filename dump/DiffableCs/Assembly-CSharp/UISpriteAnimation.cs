//Type is in global namespace

[AddComponentMenu("NGUI/UI/Sprite Animation")]
[ExecuteInEditMode]
[RequireComponent(typeof(UISprite))]
public class UISpriteAnimation : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	protected int mFPS; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	protected string mPrefix; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	protected bool mLoop; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	protected bool mSnap; //Field offset: 0x31
	protected UISprite 丛三丞丗与丆丒一一; //Field offset: 0x38
	protected float 世丈三万东一七下下; //Field offset: 0x40
	protected int 且丙且丘丆丌丁上丏; //Field offset: 0x44
	protected bool 三丗丈业东下一丅丞; //Field offset: 0x48
	protected List<string> 丙丟丛丌专专丏丂丗; //Field offset: 0x50

	public int 丈丑世万专丅丑丂丁
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool 丐丐东丐丐丂不丈丑
	{
		 get { } //Length: 5
	}

	public string 丑丘丝丐一世丛一丗
	{
		 get { } //Length: 5
		 set { } //Length: 69
	}

	public bool 丗丈万上丆一不不丟
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public int 业丏丑丞上一专丑丂
	{
		 get { } //Length: 60
	}

	public UISpriteAnimation() { }

	public int get_frames() { }

	public int get_framesPerSecond() { }

	public bool get_isPlaying() { }

	public bool get_loop() { }

	public string get_namePrefix() { }

	public void Pause() { }

	public void Play() { }

	public void RebuildSpriteList() { }

	public void ResetToBeginning() { }

	public void set_framesPerSecond(int 丁丗世下七丒丑丏丒) { }

	public void set_loop(bool 丁丗世下七丒丑丏丒) { }

	public void set_namePrefix(string 丁丗世下七丒丑丏丒) { }

	protected virtual void Start() { }

	protected virtual void Update() { }

}
