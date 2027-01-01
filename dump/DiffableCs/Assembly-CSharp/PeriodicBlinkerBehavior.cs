//Type is in global namespace

public class PeriodicBlinkerBehavior : PGBehaviour
{
	public class ColoringParams
	{
		public Renderer Target; //Field offset: 0x10
		public Color Max; //Field offset: 0x18
		public Color Min; //Field offset: 0x28
		[Tooltip("сколько времени в секундах занимает смена цвета от min до max и от max до min")]
		public float ScaleDuration; //Field offset: 0x38
		[Tooltip("сколько времени в секундах проходит до начала цикла")]
		public float StartScaleDelay; //Field offset: 0x3C
		[Tooltip("сколько времени в секундах объект находится в Max color, прежде чем начнет скейлится обратно")]
		public float MaxScaleDelay; //Field offset: 0x40

		public ColoringParams() { }

	}

	private static readonly int 丛一丒丌专丗丐不丆; //Field offset: 0x0
	[SerializeField]
	private ColoringParams[] transforms; //Field offset: 0x50
	private float[] 上丞丈丘丈丕丞万丈; //Field offset: 0x58

	private static PeriodicBlinkerBehavior() { }

	public PeriodicBlinkerBehavior() { }

	private void OnValidate() { }

	private void Start() { }

	private void Update() { }

	private void 丛丛丆不世丟丂丆万() { }

}
