//Type is in global namespace

public sealed class LANBroadcastService : MonoBehaviour
{
	public delegate 丂不上与东丒丕丑丞
	{

		public 丂不上与东丒丕丑丞(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(string 与东丁丗三三且三下, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(string 与东丁丗三三且三下) { }

	}

	public struct 丆丈丂丗下丂三丕丟
	{
		public string 丒专一丙丈丄丅下丄; //Field offset: 0x0
		public string 丐丆不丞丕东丂不一; //Field offset: 0x8
		public string 丟丅丞丅业万丞万一; //Field offset: 0x10
		public int 丆丞与下与一万万丅; //Field offset: 0x18
		public int 一丈丝丗与丌七丛丈; //Field offset: 0x1C
		public string 丆不三丏丕丝七丑丆; //Field offset: 0x20
		public float 丅丗丌万丂丁上丆与; //Field offset: 0x28
		public int 丙丒丆丗丐丁丈丞丝; //Field offset: 0x2C
		public string 且且世丁丘丏丙丄东; //Field offset: 0x30

	}

	public delegate 丐东下丗七丘丒丘上
	{

		public 丐东下丗七丘丒丘上(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	private enum 丕丞丗业丘丁下丝丏
	{
		NotActive = 0,
		Searching = 1,
		Announcing = 2,
	}

	public 丆丈丂丗下丂三丕丟 serverMessage; //Field offset: 0x20
	private string 丐丙丟丌丛与丕专万; //Field offset: 0x58
	private 丕丞丗业丘丁下丝丏 丁丟丝世丁丈丟丛丗; //Field offset: 0x60
	public List<丆丈丂丗下丂三丕丟> lstReceivedMessages; //Field offset: 0x68
	private 丂不上与东丒丕丑丞 业丗丛与丁丌不丐丏; //Field offset: 0x70
	private 丐东下丗七丘丒丘上 丆丛丅丙丝丌丆丗万; //Field offset: 0x78
	private float 且专丂丄丅七丐世一; //Field offset: 0x80
	private float 丂上三与丕丆三上丕; //Field offset: 0x84
	private string 不丛七丅丘下丞丞丟; //Field offset: 0x88

	public string 丄丕丅且业丅丗丘下
	{
		 get { } //Length: 5
	}

	public LANBroadcastService() { }

	public string get_Message() { }

	private void Start() { }

	public void StartAnnounceBroadCasting() { }

	public void StartSearchBroadCasting(丂不上与东丒丕丑丞 丗不丙三不丆丈丟丕) { }

	public void StopBroadCasting() { }

	private void Update() { }

	private void 丆专丅且不丒丞丐丕() { }

	private void 下七世东丘丙下丟丏() { }

	private void 丌丏一丕丐一丙业丝() { }

	private void 丑丁丏丑下丘上丟丕() { }

	private void 丙三丒七且三三上丑() { }

	private void 丙丗丂丂业且丝三丙(IAsyncResult 丈专丘下丟丛七丄丗) { }

	private void 丞七不丘丙丒与三丞() { }

}
