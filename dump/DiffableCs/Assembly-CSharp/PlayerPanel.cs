//Type is in global namespace

public sealed class PlayerPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丟丈丅丐丟专七丞丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerPanel <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丟丈丅丐丟专七丞丑(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal static PlayerPanel 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	[SerializeField]
	private UILabel raitingLabel; //Field offset: 0x20
	private string 丆丂万丐丘丑丐丐与; //Field offset: 0x28
	[SerializeField]
	public UILabel experienceLabel; //Field offset: 0x30
	[SerializeField]
	public UILabel likesLabel; //Field offset: 0x38
	[SerializeField]
	public UISprite currentExp; //Field offset: 0x40
	[SerializeField]
	public UISprite oldExp; //Field offset: 0x48
	[SerializeField]
	public UILabel rankLabel; //Field offset: 0x50
	[SerializeField]
	public GameObject trophys; //Field offset: 0x58
	[SerializeField]
	public GameObject like; //Field offset: 0x60
	private int 业不丑世丌上业与丌; //Field offset: 0x68
	private int 三丄丑三丄丑丄丈上; //Field offset: 0x6C
	[SerializeField]
	private UILabel playerName; //Field offset: 0x70
	[SerializeField]
	private UITexture clanIcon; //Field offset: 0x78
	[SerializeField]
	private UILabel clanName; //Field offset: 0x80
	private Vector3 专与东万与且丒七丑; //Field offset: 0x88
	private string 世三下丕东丆一且与; //Field offset: 0x98
	private int 丛丗丗丗丌上丞七不; //Field offset: 0xA0
	private WaitForSeconds 丛丁丈七丘不丁七专; //Field offset: 0xA8

	public float 万丐丈专丈万七丕万
	{
		 get { } //Length: 154
		 set { } //Length: 193
	}

	public string 丈专丈丒业丂丄丕东
	{
		 get { } //Length: 143
		 set { } //Length: 154
	}

	public float 专丂丈丒丙丁丆丑丟
	{
		 get { } //Length: 154
		 set { } //Length: 286
	}

	public int 专丘丒丝丑一丂世丐
	{
		 get { } //Length: 4
		 set { } //Length: 145
	}

	public PlayerPanel() { }

	private void Awake() { }

	public float get_CurrentProgress() { }

	public string get_ExperienceLabel() { }

	public float get_OldProgress() { }

	public int get_RankSprite() { }

	public void HandleOpenProfile() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_CurrentProgress(float 丒丂丐丘丂三丅丐丕) { }

	public void set_ExperienceLabel(string 丒丂丐丘丂三丅丐丕) { }

	public void set_OldProgress(float 丒丂丐丘丂三丅丐丕) { }

	public void set_RankSprite(int 丒丂丐丘丂三丅丐丕) { }

	private void Update() { }

	public void UpdateClanInfo() { }

	public void UpdateExp() { }

	public void UpdateNickPlayer() { }

	public void UpdateRating() { }

	private void 丈丄丆丂东专丙丈丗(bool 与专丟七丅下丝丗丝 = false) { }

	private void 丑丏丏丌万丗丐三丛() { }

	private void 专上丈丂且世丌丅万() { }

	[IteratorStateMachine(typeof(丟丈丅丐丟专七丞丑))]
	private IEnumerator 丞丗与丛业丈丏丗丌() { }

}
