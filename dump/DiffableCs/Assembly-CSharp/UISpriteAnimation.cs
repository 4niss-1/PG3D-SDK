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
	protected UISprite 丗丗丄丈丝丄与专且; //Field offset: 0x38
	protected float 丝丏丌一七七丆丗与; //Field offset: 0x40
	protected int 业丌丟丝丑丞业下丝; //Field offset: 0x44
	protected bool 上丗丏专丌业丟专丞; //Field offset: 0x48
	protected List<String> 丙业东丁且东不丅不; //Field offset: 0x50

	public string 丄丝万丝丐丈丑丂丅
	{
		 get { } //Length: 5
		 set { } //Length: 69
	}

	public bool 丏丈丌丘丛丏丘专且
	{
		 get { } //Length: 5
	}

	public bool 丑丒丂万三世丕丒丘
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public int 丟且万东一不上东丙
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int 丟丟不丂东且上专业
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

	public void set_framesPerSecond(int 丒丂丐丘丂三丅丐丕) { }

	public void set_loop(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_namePrefix(string 丒丂丐丘丂三丅丐丕) { }

	protected override void Start() { }

	protected override void Update() { }

}
