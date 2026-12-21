//Type is in global namespace

public sealed class LANBroadcastService : MonoBehaviour
{
	internal sealed class 万三丞丗丂业丐且上 : MulticastDelegate
	{

		public 万三丞丗丂业丐且上(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	internal sealed class 与与七丈与丆丏业丐 : MulticastDelegate
	{

		public 与与七丈与丆丏业丐(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(string 且东与世丆一且丁不, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(string 且东与世丆一且丁不) { }

	}

	private enum 丐丗丝丐丕东一丂丟 : int
	{
		NotActive = 0,
		Searching = 1,
		Announcing = 2,
	}

	internal struct 丕丅丐丆丝丐与丞丝
	{
		public string 七不且不丕上丒丐且; //Field offset: 0x0
		public string 丆万丘丑七专丆七且; //Field offset: 0x8
		public string 业上业一丝不丞万且; //Field offset: 0x10
		public int 三丁丂丝专七下丙七; //Field offset: 0x18
		public int 且丝与丛丄丄三丆丈; //Field offset: 0x1C
		public string 下三丈与不丙丈一业; //Field offset: 0x20
		public float 丂一丆不丙专丂东丑; //Field offset: 0x28
		public int 丗不丁丒丗丘丅丈丑; //Field offset: 0x2C
		public string 上与上丅丗一丗丘丑; //Field offset: 0x30

	}

	public 丕丅丐丆丝丐与丞丝 serverMessage; //Field offset: 0x20
	private string 七丄丆丅下丂世丏丒; //Field offset: 0x58
	private 丐丗丝丐丕东一丂丟 丞下东丅丈丅丈不丘; //Field offset: 0x60
	public List<丕丅丐丆丝丐与丞丝> lstReceivedMessages; //Field offset: 0x68
	private 与与七丈与丆丏业丐 丐上丁丛丝三且丙丛; //Field offset: 0x70
	private 万三丞丗丂业丐且上 丈丕业丙丆丂下世专; //Field offset: 0x78
	private float 下且专三丙丆丅丐丅; //Field offset: 0x80
	private float 丛丘丁丞丛一丘丝上; //Field offset: 0x84
	private string 丐七丅上丏丅丟万丌; //Field offset: 0x88

	public string 与下丌业上丛丒世丈
	{
		 get { } //Length: 5
	}

	public LANBroadcastService() { }

	public string get_Message() { }

	private void Start() { }

	public void StartAnnounceBroadCasting() { }

	public void StartSearchBroadCasting(与与七丈与丆丏业丐 丐丗东七丌世丕丗丏) { }

	public void StopBroadCasting() { }

	private void Update() { }

	private void 丁丁东丌丐万与丒丄(IAsyncResult 丁丅世丛丟三世上专) { }

	private void 三丆丗丑与丅丞丈世() { }

	private void 不丌丏丙与东丞丌丒() { }

	private void 专东丆丒丂上丏一丄() { }

	private void 丕丁万丂不一上三下() { }

	private void 丕丂丕丈丐丁丆且丁() { }

	private void 业一丝丂丏丅上丄不() { }

}
