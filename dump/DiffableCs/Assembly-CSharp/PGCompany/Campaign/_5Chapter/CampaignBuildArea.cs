namespace PGCompany.Campaign._5Chapter;

public class CampaignBuildArea : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 万丛丆丌丛丈不丝丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignBuildArea <>4__this; //Field offset: 0x20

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
		public 万丛丆丌丛丈不丝丕(int <>1__state) { }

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

	public 丄丄丅丑专丕万丂一 buildType; //Field offset: 0x50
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
	private int 丟丆丌丑上丘丟东丐; //Field offset: 0xA8
	private float 丌丞丒与丅万丛三丏; //Field offset: 0xAC
	private CampaignBuildController 丗东丟丘丈下丗丒专; //Field offset: 0xB0
	private CampaignBuildSettings 丁丘丙三丈丌业万丈; //Field offset: 0xB8
	[SerializeField]
	protected GameObject currentBuilding; //Field offset: 0xC0
	[SerializeField]
	protected GameObject destroyEffect; //Field offset: 0xC8
	private CampaignBuildAreaLabel 东一七丑上丕丗不丝; //Field offset: 0xD0
	private Action<Int32, Transform> 丈丁丌丐丂丑丕不七; //Field offset: 0xD8
	private Action<String> 丏丑七丝且丏丟且一; //Field offset: 0xE0
	private TurretControllerScene 专丌三丞丆丐与不业; //Field offset: 0xE8
	private DamageableObject 丑丝下丑东七丏且不; //Field offset: 0xF0
	private Action<String> 丂且不一三世丐一丒; //Field offset: 0xF8

	public Transform 一丄丕下丕丕业丛专
	{
		 get { } //Length: 5
	}

	public CampaignBuildArea() { }

	public void DisableDropPoint() { }

	public Transform get_DropPoint() { }

	private void OnDisable() { }

	public void SetTurretTarget(Transform 业丕专丕丒丂丒丐丂) { }

	public override void Setup(CampaignBuildController 丝丑一丗丕业丕丗丌, CampaignBuildSettings 丐丅丆丏丏丙丁东一, Action<Int32, Transform> 下丘上三丒下丄丌丄 = null, Action<String> 上丛丙与丞丌且七丅 = null) { }

	public void SetupUIUpdate(Action<String> 丝丙丌丈丐丞丅丕三, Action<String> 且丛世一世专丝不万 = null) { }

	public void Shot() { }

	public override void TryLevelUp() { }

	private void 丆东丑丌丛丞丝东丛(DamageableObject 丈丑丙业上丘丗七万) { }

	[IteratorStateMachine(typeof(万丛丆丌丛丈不丝丕))]
	private IEnumerator 上专业丞丅丒一下丞() { }

	[CompilerGenerated]
	private bool 丒三世丞丝东与与丅(CampaignBuildingData 且三业与丅一丐丒丝) { }

	private void 丛丙丄丆丕丒丗东丒(float 丟丄丒万专丙且丄丙) { }

}
