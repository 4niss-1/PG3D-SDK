namespace PGCompany.Campaign._5Chapter;

public class CampaignBuildArea : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 万且丏丈丟丂丑丂与 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignBuildArea <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 万且丏丈丟丂丑丂与(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public 与丘丕丂丙不丒丆上 buildType; //Field offset: 0x50
	[SerializeField]
	private int id; //Field offset: 0x54
	[SerializeField]
	private Transform buildPoint; //Field offset: 0x58
	[SerializeField]
	private Transform dropPoint; //Field offset: 0x60
	[SerializeField]
	private GameObject dropEffect; //Field offset: 0x68
	[SerializeField]
	private GameObject levelUpEffect; //Field offset: 0x70
	[SerializeField]
	private float disableDropPointDelay; //Field offset: 0x78
	[SerializeField]
	private CampaignBuildAreaLabel labelPrefab; //Field offset: 0x80
	[SerializeField]
	private string nameKey; //Field offset: 0x88
	[SerializeField]
	private string destroyKey; //Field offset: 0x90
	public int NeedResourceCount; //Field offset: 0x98
	public int CurrentResourceCount; //Field offset: 0x9C
	public int CurrentHealth; //Field offset: 0xA0
	public bool IsReachedMaxLevel; //Field offset: 0xA4
	public bool IsOneLevel; //Field offset: 0xA5
	private int 丟丛丄丟不上丐丂丗; //Field offset: 0xA8
	private float 下丘丕丏且七一万丛; //Field offset: 0xAC
	private CampaignBuildController 一丞七丅专业不丏丛; //Field offset: 0xB0
	private CampaignBuildSettings 专丙且且丟一下下不; //Field offset: 0xB8
	[SerializeField]
	protected GameObject currentBuilding; //Field offset: 0xC0
	[SerializeField]
	protected GameObject destroyEffect; //Field offset: 0xC8
	private CampaignBuildAreaLabel 丞丏丏万丗丈丗世世; //Field offset: 0xD0
	private Action<int, Transform> 丟丈丏东丟上与丗世; //Field offset: 0xD8
	private Action<string> 世丞专丄丛专丐丞丙; //Field offset: 0xE0
	private TurretControllerScene 业万世丛丟丏下丑一; //Field offset: 0xE8
	private DamageableObject 丆且三业丁丂丆丒且; //Field offset: 0xF0
	private Action<string> 丞丕丛下一丈丂一丕; //Field offset: 0xF8

	public Transform 丘一丂丝且下丕丐丆
	{
		 get { } //Length: 5
	}

	public CampaignBuildArea() { }

	public void DisableDropPoint() { }

	public Transform get_DropPoint() { }

	private void OnDisable() { }

	public void SetTurretTarget(Transform 世七丝丏丁丗丙丟业) { }

	public virtual void Setup(CampaignBuildController 丌丂丈丒丘丐与丄一, CampaignBuildSettings 丆丝丅丕丅一丒下东, Action<int, Transform> 丆与丏一一丈丈丄丗 = null, Action<string> 丆业丘上丑丆丛丏万 = null) { }

	public void SetupUIUpdate(Action<string> 万丑三东丗丑专丂丗, Action<string> 下世上万丞业丑丑与 = null) { }

	public void Shot() { }

	public virtual void TryLevelUp() { }

	[IteratorStateMachine(typeof(万且丏丈丟丂丑丂与))]
	private IEnumerator 丆丏丏丆丝丒丕丗且() { }

	[CompilerGenerated]
	private bool 丌丈丘与一万七七东(CampaignBuildingData 丈丘专丁丒万丄丒丝) { }

	private void 不世丅世丘与与丞丁(DamageableObject 世一丆世丑丁丝丘丑) { }

	private void 丙不丁丄丘上丆丄丑(float 下丝七丗业丁丒三一) { }

}
