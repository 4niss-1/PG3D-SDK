//Type is in global namespace

public class PrivateMessageItem : AbstractMessageItem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<FriendPrevInChatItem> <>9__21_0; //Field offset: 0x8
		public static Action<FriendPrevInChatItem> <>9__22_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 丐上世丙三专丕丝专(FriendPrevInChatItem x) { }

		internal void 业丟与下丆丗东丟丞(FriendPrevInChatItem x) { }

	}

	internal enum 丌且丄丐丟丄丛丅丏 : int
	{
		None = 0,
		PrivateFriend = 1,
		PrivateClan = 2,
		Clan = 3,
	}

	public bool isSquadChat; //Field offset: 0x48
	[Header("Your message obj")]
	public GameObject yourFonSprite; //Field offset: 0x50
	public UILabel yourMessageLabel; //Field offset: 0x58
	public UILabel yourTimeLabel; //Field offset: 0x60
	public UISprite yourSmileSprite; //Field offset: 0x68
	public UIWidget yourWidget; //Field offset: 0x70
	[Header("Other message obj")]
	public GameObject otherFonSprite; //Field offset: 0x78
	public UILabel otherMessageLabel; //Field offset: 0x80
	public UILabel otherTimeLabel; //Field offset: 0x88
	public UISprite otherSmileSprite; //Field offset: 0x90
	public UIWidget otherWidget; //Field offset: 0x98
	public 丌且丄丐丟丄丛丅丏 SelectTypeChat; //Field offset: 0xA0

	public PrivateMessageItem() { }

	private void Awake() { }

	public virtual void SetBackground(上万丅丂丘丈丅丂东 丌且丁丘丈丗丅丒丅) { }

	public virtual void SetFon(bool 专丗丆丈丏三丆丝丏) { }

	public virtual void SetWidth(int 业丙丕丒丈东万丙丘) { }

	private void Start() { }

	private void Update() { }

	private void 丅上丐世且丂丑丄丌() { }

	private void 丅丞丌万丑世不专与() { }

	private void 与丙丅丏丄丑万不七() { }

	private void 丙不丅一不丏丑世丙() { }

}
