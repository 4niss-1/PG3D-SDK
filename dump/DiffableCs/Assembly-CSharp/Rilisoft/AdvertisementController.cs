namespace Rilisoft;

public sealed class AdvertisementController : MonoBehaviour
{
	public enum 丒丙上丌且丄丁一丆
	{
		Idle = 0,
		Checking = 1,
		Disabled = 2,
		Downloading = 3,
		Error = 4,
		Complete = 5,
		Closed = 6,
	}

	private Texture2D 东丒业丏上丒丙丞丟; //Field offset: 0x20
	private UnityWebRequest 丈且丐东世且丕丈万; //Field offset: 0x28
	private 丒丙上丌且丄丁一丆 丄且丕且丛丌丈与丌; //Field offset: 0x30
	private float 三丈丄丌丂丙一丆东; //Field offset: 0x34
	private UnityWebRequest 丁上上丁三东一上上; //Field offset: 0x38
	public bool updateBanner; //Field offset: 0x40
	public bool updateFromMultiBanner; //Field offset: 0x41

	public 丒丙上丌且丄丁一丆 丈世丆上丝丄丞一万
	{
		 get { } //Length: 4
	}

	internal bool 丗东丗业丟丏丞丕东
	{
		 get { } //Length: 22
	}

	public Texture2D 丛一丌丅丘三丈丗丒
	{
		 get { } //Length: 5
	}

	public AdvertisementController() { }

	public void Close() { }

	public Texture2D get_AdvertisementTexture() { }

	public 丒丙上丌且丄丁一丆 get_CurrentState() { }

	private void OnDestroy() { }

	public void Run() { }

	private void Update() { }

	internal bool 专丆丆丌丙不丌不上() { }

}
