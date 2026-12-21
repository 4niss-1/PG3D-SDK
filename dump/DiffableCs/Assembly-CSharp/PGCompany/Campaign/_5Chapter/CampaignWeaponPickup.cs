namespace PGCompany.Campaign._5Chapter;

[RequireComponent(typeof(SphereCollider))]
public sealed class CampaignWeaponPickup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 世三不丛不丌丒丛世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignWeaponPickup <>4__this; //Field offset: 0x20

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
		public 世三不丛不丌丒丛世(int <>1__state) { }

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

	private const string 丒丘世丈三丐与丑丆; //Field offset: 0x0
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
	private Transform 专一且丕丞与七丄丂; //Field offset: 0x60
	private bool 世一上上丆丆万丏丌; //Field offset: 0x68
	private WeaponSounds 丁上且丐丅万丘上丏; //Field offset: 0x70

	public CampaignWeaponPickup() { }

	private void Awake() { }

	private void OnTriggerEnter(Collider 丑丙与与万不世丈三) { }

	private void Update() { }

	private bool 丌丑丘丝丐七丝丄丄(string 丐业三三丛丙丗丁丟) { }

	private static void 丏丂丏丞丁丝丌丆丝(GameObject 丘与与丌丕一丙丂且) { }

	[IteratorStateMachine(typeof(世三不丛不丌丒丛世))]
	private IEnumerator 丗丕丛下一丕下上丑() { }

	private void 丕丞丏丛丙不丞丛丗(GameObject 丆丅丐丌丄世丁丟且) { }

	private static bool 丛丏三东丆上一丛丂(Collider 丑丙与与万不世丈三, Player_move_c 且丈丂下万专丆丅丅) { }

	[CompilerGenerated]
	private void 丟专世丙丛丂丗丐三(GameObject 与东丒下丈且丐丕上) { }

}
