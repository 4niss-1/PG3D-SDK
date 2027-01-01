//Type is in global namespace

public class CaseAnimationWrapper : MonoBehaviour
{
	public enum 丐且东丌丛丌丘丛丅
	{
		accept = 0,
		bet = 1,
		betRise = 2,
		change = 3,
	}

	public struct 丞一丐丒一丄丄万不
	{
		public 丗下业丒且丆三丏业 丝与不丐丂与丘丏丙; //Field offset: 0x0
		public 丗下业丒且丆三丏业 丄万丘丁丁丄与一丅; //Field offset: 0x4
		public 丐且东丌丛丌丘丛丅 东与丁丈上下丑丄不; //Field offset: 0x8
		public bool 丌下丕丞不专丛丘丁; //Field offset: 0xC

		public 丞一丐丒一丄丄万不(丗下业丒且丆三丏业 丝与不丐丂与丘丏丙, 丗下业丒且丆三丏业 丄万丘丁丁丄与一丅, 丐且东丌丛丌丘丛丅 东与丁丈上下丑丄不, bool 丌下丕丞不专丛丘丁) { }

	}

	[CompilerGenerated]
	private sealed class 丞丈丞下丒东三不丟 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CaseAnimationWrapper <>4__this; //Field offset: 0x20
		public 丐且东丌丛丌丘丛丅 type; //Field offset: 0x28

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
		public 丞丈丞下丒东三不丟(int <>1__state) { }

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

	public Animator animPrev; //Field offset: 0x20
	public Animator animNext; //Field offset: 0x28
	public Transform casePrev; //Field offset: 0x30
	public Transform caseNext; //Field offset: 0x38
	public GameObject ParticleAccept; //Field offset: 0x40
	public GameObject ParticleRise; //Field offset: 0x48
	private GameObject[] 丏丆万下丆丁丅且丆; //Field offset: 0x50
	private GameObject 万丄且三下上丒世丘; //Field offset: 0x58
	private GameObject 丂丒世万一丘且丈丟; //Field offset: 0x60
	private float 丘丝丂丌丏丆下丛丐; //Field offset: 0x68
	private List<丞一丐丒一丄丄万不> 三丒专业丆且七且丅; //Field offset: 0x70
	private string 丛丘东丘丑丏丝丆丛; //Field offset: 0x78

	public CaseAnimationWrapper() { }

	public void AddCaseAnimation(丗下业丒且丆三丏业 丝与不丐丂与丘丏丙, 丗下业丒且丆三丏业 丄万丘丁丁丄与一丅, 丐且东丌丛丌丘丛丅 东与丁丈上下丑丄不, bool 丌下丕丞不专丛丘丁) { }

	public void ClearAnimations() { }

	public void Initialize(string 丛丘东丘丑丏丝丆丛) { }

	public void ResetState() { }

	private void Update() { }

	private GameObject 丅丞丂丕丐上丗且丝(丗下业丒且丆三丏业 与下丆东丒丐丄与丒) { }

	private void 不丕且丑丘东丌上与(string 丈万丞丐丆七丈与丁) { }

	private void 不丞专不丈下丌丂万(丞一丐丒一丄丄万不 东与丁丈上下丑丄不) { }

	[IteratorStateMachine(typeof(丞丈丞下丒东三不丟))]
	private IEnumerator 丞一业丅且丈且与与(丐且东丌丛丌丘丛丅 丝下专丂下与丛东丏) { }

}
