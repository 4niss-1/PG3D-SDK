//Type is in global namespace

internal class MonoBehaviourCallbackHooks
{
	internal Action<float> m_OnUpdateDelegate; //Field offset: 0x20
	internal Action<float> m_OnLateUpdateDelegate; //Field offset: 0x28

	internal event Action<float> OnLateUpdateDelegate
	{
		 add { } //Length: 175
		 remove { } //Length: 175
	}

	public event Action<float> OnUpdateDelegate
	{
		 add { } //Length: 175
		 remove { } //Length: 175
	}

	public MonoBehaviourCallbackHooks() { }

	internal void add_OnLateUpdateDelegate(Action<float> value) { }

	public void add_OnUpdateDelegate(Action<float> value) { }

	protected override string GetGameObjectName() { }

	internal void LateUpdate() { }

	internal void remove_OnLateUpdateDelegate(Action<float> value) { }

	public void remove_OnUpdateDelegate(Action<float> value) { }

	internal void Update() { }

}
