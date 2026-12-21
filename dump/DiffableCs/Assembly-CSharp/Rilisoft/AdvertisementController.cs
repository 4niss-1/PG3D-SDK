namespace Rilisoft;

public sealed class AdvertisementController : MonoBehaviour
{
	internal enum 丝世丁丌丘下丙丁丈 : int
	{
		Idle = 0,
		Checking = 1,
		Disabled = 2,
		Downloading = 3,
		Error = 4,
		Complete = 5,
		Closed = 6,
	}

	private Texture2D 丟不业丛丞丏丒丈丅; //Field offset: 0x20
	private UnityWebRequest 上丂丟东丘丅万丛三; //Field offset: 0x28
	private 丝世丁丌丘下丙丁丈 世不丕丁丟丑且且丅; //Field offset: 0x30
	private float 丄三业上丟七世丝丞; //Field offset: 0x34
	private UnityWebRequest 丗丗丄丂一丁丏丟丞; //Field offset: 0x38
	public bool updateBanner; //Field offset: 0x40
	public bool updateFromMultiBanner; //Field offset: 0x41

	public 丝世丁丌丘下丙丁丈 三丄丄丝上丒丐专丄
	{
		 get { } //Length: 4
	}

	internal bool 上下丝与丏丆下丂与
	{
		internal get { } //Length: 22
	}

	public Texture2D 丟丁丐业丟业丄世不
	{
		 get { } //Length: 5
	}

	public AdvertisementController() { }

	public void Close() { }

	public Texture2D get_AdvertisementTexture() { }

	public 丝世丁丌丘下丙丁丈 get_CurrentState() { }

	private void OnDestroy() { }

	public void Run() { }

	private void Update() { }

	internal bool 丄丅丒专丛丐丙世且() { }

}
