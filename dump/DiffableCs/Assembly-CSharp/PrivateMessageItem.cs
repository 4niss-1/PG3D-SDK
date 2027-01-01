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

		internal void 丆丘丟丏业七一丐下(FriendPrevInChatItem x) { }

		internal void 丕下万东丙丝一丞万(FriendPrevInChatItem x) { }

	}

	public enum 丂丏丟丑丈丙丕丂丅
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
	public 丂丏丟丑丈丙丕丂丅 SelectTypeChat; //Field offset: 0xA0

	public PrivateMessageItem() { }

	private void Awake() { }

	public override void SetBackground(丞丘丈丅与下丗丘世 丂丈丙丞丌专丏一丌) { }

	public override void SetFon(bool 丟丟丘丘专三丘一丁) { }

	public override void SetWidth(int 丟专七且丂丛丞专丌) { }

	private void Start() { }

	private void Update() { }

	private void 丐丗丟世下丏不丟下() { }

	private void 丑丈不丂丏丛丛与丑() { }

	private void 丗不丛丟下不丌丈世() { }

	private void 丗丛七丙一丈丂丞上() { }

}
