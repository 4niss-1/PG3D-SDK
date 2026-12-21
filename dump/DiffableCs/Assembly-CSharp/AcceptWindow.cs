//Type is in global namespace

internal sealed class AcceptWindow : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丅业丈丞丁丗丗万丅
	{
		public Action OnSucces; //Field offset: 0x10
		public Action OnCancle; //Field offset: 0x18

		public 丅业丈丞丁丗丗万丅() { }

		internal void 丛丅东丟丙丕丅且丄(object sender, EventArgs e) { }

		internal void 丟专业业丏不三丙七(object sender, EventArgs e) { }

	}

	[SerializeField]
	private UILabel labelForText; //Field offset: 0x50
	[SerializeField]
	private UILabel buttonAcceptLabel; //Field offset: 0x58
	[SerializeField]
	private ButtonHandler acceptButton; //Field offset: 0x60
	[SerializeField]
	private ButtonHandler cancleButton; //Field offset: 0x68
	public string installSeasonKey; //Field offset: 0x70
	public string installBundleKey; //Field offset: 0x78
	public string btnInstallBundleKey; //Field offset: 0x80
	public string btnInstallSeasonKey; //Field offset: 0x88
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x90

	public AcceptWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Setup(bool 下丈东丄丈丘丕丑丛, Action 丄丘世丝业东丕万下, Action 丙与丌专丞丄丅丑一) { }

	public void U_BackRequest() { }

}
