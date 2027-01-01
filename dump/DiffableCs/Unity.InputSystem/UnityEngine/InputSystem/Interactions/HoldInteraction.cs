namespace UnityEngine.InputSystem.Interactions;

[DisplayName("Hold")]
public class HoldInteraction : IInputInteraction
{
	public float duration; //Field offset: 0x10
	public float pressPoint; //Field offset: 0x14
	private double m_TimePressed; //Field offset: 0x18

	private float durationOrDefault
	{
		 get { } //Length: 108
	}

	private float pressPointOrDefault
	{
		 get { } //Length: 83
	}

	public HoldInteraction() { }

	private float get_durationOrDefault() { }

	private float get_pressPointOrDefault() { }

	public void Process(ref InputInteractionContext context) { }

	public void Reset() { }

}
