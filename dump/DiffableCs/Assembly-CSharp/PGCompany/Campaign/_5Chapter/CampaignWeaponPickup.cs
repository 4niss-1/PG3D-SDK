namespace PGCompany.Campaign._5Chapter;

[RequireComponent(typeof(SphereCollider))]
public sealed class CampaignWeaponPickup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 且三丈一且丘丁东丌 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignWeaponPickup <>4__this; //Field offset: 0x20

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
		public 且三丈一且丘丁东丌(int <>1__state) { }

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

	private const string 世丝丟业丘且丐丆丂; //Field offset: 0x0
	[SerializeField]
	private string weaponPrefabName; //Field offset: 0x20
	[SerializeField]
	private int ammoInClip; //Field offset: 0x28
	[SerializeField]
	private int ammoInBackpack; //Field offset: 0x2C
	[SerializeField]
	private float rotationSpeed; //Field offset: 0x30
	[SerializeField]
	private Vector3 rotationAxis; //Field offset: 0x34
	[SerializeField]
	private Vector3 visualRotationOffset; //Field offset: 0x40
	[SerializeField]
	private Vector3 visualLocationOffset; //Field offset: 0x4C
	[SerializeField]
	private SphereCollider sphereCollider; //Field offset: 0x58
	private Transform 且与丛丟不丒丏丁东; //Field offset: 0x60
	private bool 业丒不丛丁丄专丞丙; //Field offset: 0x68
	private WeaponSounds 上丞上东丅丈丘丏万; //Field offset: 0x70

	public CampaignWeaponPickup() { }

	private void Awake() { }

	private void OnTriggerEnter(Collider 丆丘丒丘与丝丗丗万) { }

	private void Update() { }

	[CompilerGenerated]
	private void 丈丁丆一丛丐丑下丆(GameObject 三丞下丏业东丈一不) { }

	private bool 丏丛丘丐业世丙不丄(string 一丆下三万丒世世且) { }

	private static void 世下丐丑丒丁丄丙不(GameObject 丐业业丝丈不丛丘丏) { }

	private void 业丗丏丝下丝丂丗丈(GameObject 丒业丕七三一世三一) { }

	private static bool 丝七与丈丑丗丒丏业(Collider 丆丘丒丘与丝丗丗万, Player_move_c 丘丂三丕与丛东一业) { }

	[IteratorStateMachine(typeof(且三丈一且丘丁东丌))]
	private IEnumerator 丟丒丙丒上丐上世丘() { }

}
