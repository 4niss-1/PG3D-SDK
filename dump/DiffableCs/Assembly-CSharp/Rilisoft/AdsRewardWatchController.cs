namespace Rilisoft;

internal abstract class AdsRewardWatchController : MonoBehaviour
{
	private static Dictionary<丕丐三丒丞下上丗一, 丕丐三丒丞下上丗一> 丈专丑丒丂丟丆专业; //Field offset: 0x0
	protected static 丕丐三丒丞下上丗一 丗丕丌丒且丗一丄一; //Field offset: 0x8
	protected 丅不丄上丏丞一丗丏 七七丏丐丗业丒上丘; //Field offset: 0x20
	protected int 东丐丏丅丒丄丘七丝; //Field offset: 0x28
	protected ReusableRewardedVideo 三丌丌丗丕一丐丟专; //Field offset: 0x30
	[SerializeField]
	protected GameObject _rewardedVideoParent; //Field offset: 0x38
	protected string 与丈丞与丄下三丕丟; //Field offset: 0x40

	protected virtual bool 万丆丅与业丌丁丘丛
	{
		 get { } //Length: 64
	}

	public GameObject 与一丅且丗业丆丕丄
	{
		 get { } //Length: 124
	}

	private static CultureInfo 丐丕丕万丑万丝丝一
	{
		 get { } //Length: 64
	}

	protected abstract string 丕丛丁丑业丈与万丁
	{
		 get { } //Length: 0
	}

	public bool 世丅丄丏丘七丁万丂
	{
		 get { } //Length: 140
	}

	public ReusableRewardedVideo 东万丘下万丆专丙丛
	{
		 get { } //Length: 1319
	}

	private static AdsRewardWatchController() { }

	protected AdsRewardWatchController() { }

	public virtual void AccrueReward(int 丂上丟三东七世丕与) { }

	public void EnterWacthing() { }

	public void ExitWacthing() { }

	public bool get_IsRewardVideoShowing() { }

	public ReusableRewardedVideo get_RewardedVideo() { }

	public GameObject get_RewardedVideoParent() { }

	public static 丕丐三丒丞下上丗一 GetCountKey(丕丐三丒丞下上丗一 丈丟丐与三丕丈万七) { }

	public string GetErrorCode() { }

	public virtual void OnAdWatchedSuccessfully(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	protected void OnDestroy() { }

	public virtual void OnDiscardWatching(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	public virtual void OnEnterWatching(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	public void OnExitWatching(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	public void OnShow(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	public virtual void OnSwonRewardVideo() { }

	public virtual void ResetReward(int 丂上丟三东七世丕与) { }

	public virtual bool TryShowAdcInterface() { }

	public void UpdateDefKey(丕丐三丒丞下上丗一 丈丟丐与三丕丈万七) { }

	protected void 丂丆三丞七丗下丒丆(object 丄世下七丄丏丟下丗, Task<string> 上丙丈下丆丞丕世丒) { }

	protected bool 七三丟丄丘业丏业且(string 世业东丏三七丂丂丈, string 专世丒丆丙东丅万丄 = "") { }

	internal void 丅丗丏专丐丄丁业丕(GameObject 丄丝丑东丞丆丈不丞) { }

	internal static KeyValuePair<DateTime, int> 丈丆上与丗三不丌七() { }

	protected bool 三丆丕丟丌丑七丆丏(bool 丄丕丐专丂丌专不专, out string 丌丕丘丁丅七丆业丈, bool 上丗丙丐丅丌下丙业 = false) { }

	internal bool 三世丙丝丘丝且世丄(bool 丄丕丐专丂丌专不专 = false, bool 上专世丑丟丈丏与丄 = false) { }

	private static bool 下专丄丘丁丐上丆七() { }

	private bool 不丈三丗丌下丗专不(与上丁丕丗一丐丐业 七丘丟丅万丆丙丁下, 丅不丄上丏丞一丗丏 上七七万下丅丘丕丅, DateTime 丌丛丛上丕丗三丕丄) { }

	protected virtual void 丑丛东一丝丂丑东且() { }

	protected abstract string 丒业丑丈丝丅且丑上() { }

	internal static Nullable<DateTime> 专丒世丏丑丒丞丞下() { }

	protected static int 丕世丛丙七不丞丕世(DateTime 丟丑东丄丏上与丐世) { }

	protected bool 丕丘不丝上丛专下上(string 世业东丏三七丂丂丈, string 专世丒丆丙东丅万丄 = "") { }

	protected static void 丘不丌丝丟业上丏丏(DateTime 丁不丘上与丆丒丒丟) { }

	protected static bool 丘丞丆丝丌且丆上不(string 丂专丅丐丏丕七与下, out string 世业东丏三七丂丂丈) { }

	protected virtual bool 丙万东丝丕丅丏下丒() { }

	protected void 东丗丟与一丐七上丙(丅不丄上丏丞一丗丏 上七七万下丅丘丕丅) { }

	protected static bool 丞三丈丛下丆丆丌东(string 丂专丅丐丏丕七与下, out string 世业东丏三七丂丂丈) { }

	private static CultureInfo 丟上丏丘丆丂三丘万() { }

}
