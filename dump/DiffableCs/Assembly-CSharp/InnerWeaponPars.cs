//Type is in global namespace

public class InnerWeaponPars : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丅三一业丁一下丛一 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InnerWeaponPars <>4__this; //Field offset: 0x20
		public float duration; //Field offset: 0x28
		public float targetVolume; //Field offset: 0x2C
		private float <startVolume>5__2; //Field offset: 0x30
		private float <time>5__3; //Field offset: 0x34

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
		public 丅三一业丁一下丛一(int <>1__state) { }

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

	internal WeaponSounds 丁三丞丂丞与丝丞丝; //Field offset: 0x20
	public GameObject animationObject; //Field offset: 0x28
	[Header("For shop shooting scaling fix")]
	public Transform[] bonesRoot; //Field offset: 0x30
	public GameObject bonusPrefab; //Field offset: 0x38
	public GameObject sphereEffect; //Field offset: 0x40
	public GameObject fakeGrenade; //Field offset: 0x48
	[Tooltip("В отличии от Sphere Effect эта сфера не отключается в виде от игрока")]
	public GameObject sphereEffectFixed; //Field offset: 0x50
	public GameObject[] bonusAdditionalInvisPrefabs; //Field offset: 0x58
	public PlayerBodyAttachment exoskeletonBone; //Field offset: 0x60
	public PlayerBodyAttachment exoskeletonWeapon; //Field offset: 0x68
	public Transform grenatePoint; //Field offset: 0x70
	public Transform[] grenadePoints; //Field offset: 0x78
	[Tooltip("CANT BE EMPTY!")]
	public Transform LeftArmorHand; //Field offset: 0x80
	public Transform LeftWrist; //Field offset: 0x88
	public GameObject particlePoint; //Field offset: 0x90
	public Texture preview; //Field offset: 0x98
	public SkinnedMeshRenderer renderArms; //Field offset: 0xA0
	[Tooltip("CANT BE EMPTY!")]
	public Transform RightArmorHand; //Field offset: 0xA8
	public Transform RightWrist; //Field offset: 0xB0
	public AudioSource audioSource; //Field offset: 0xB8
	public AudioClip shoot; //Field offset: 0xC0
	public AudioClip shootSecond; //Field offset: 0xC8
	public AudioClip reload; //Field offset: 0xD0
	public AudioClip reloadEmpty; //Field offset: 0xD8
	public AudioClip empty; //Field offset: 0xE0
	public AudioClip idle; //Field offset: 0xE8
	public AudioClip zoomIn; //Field offset: 0xF0
	public AudioClip zoomOut; //Field offset: 0xF8
	public AudioClip charge; //Field offset: 0x100
	public AudioClip loading; //Field offset: 0x108
	public AudioClip shootStart; //Field offset: 0x110
	public AudioClip shootEnd; //Field offset: 0x118
	public AudioClip chargedShoot; //Field offset: 0x120
	public GameObject traiEffectObj1; //Field offset: 0x128
	public GameObject traiEffectObj2; //Field offset: 0x130
	public float trailShowDelay; //Field offset: 0x138
	public float trailShowDuration; //Field offset: 0x13C
	[Header("Trail effect")]
	public bool trailShowEffect; //Field offset: 0x140
	public bool trailShowEffectInShop; //Field offset: 0x141
	private float 三不丁万丁丑三丐且; //Field offset: 0x144
	[Header("Fade idle effect")]
	[SerializeField]
	private bool isFade; //Field offset: 0x148
	[SerializeField]
	private float fade_Duration; //Field offset: 0x14C

	public InnerWeaponPars() { }

	private void Awake() { }

	public void FadeMute() { }

	public void FadeUnmute() { }

	public void FindArms() { }

	private void Start() { }

	internal void 丄与丄丐丁东丗世丄(Material[] 东丒丌丒东上且一丌, bool 三丁下与下上丂万不 = false) { }

	[IteratorStateMachine(typeof(丅三一业丁一下丛一))]
	private IEnumerator 业专丈丂丘一丕丕世(float 丘丟专丅专丕丝丆丘, float 不丅七丞与丕丘丙丐) { }

}
