namespace UnityEngine.Localization.PropertyVariants.TrackedObjects;

public abstract class TrackedObject : ISerializationCallbackReceiver
{
	internal class TrackedPropertiesCollection
	{
		[SerializeReference]
		public List<ITrackedProperty> items; //Field offset: 0x10

		public TrackedPropertiesCollection() { }

	}

	[HideInInspector]
	[SerializeField]
	private Object m_Target; //Field offset: 0x10
	[SerializeField]
	private TrackedPropertiesCollection m_TrackedProperties; //Field offset: 0x18
	private readonly Dictionary<string, ITrackedProperty> m_PropertiesLookup; //Field offset: 0x20

	public Object Target
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public IList<ITrackedProperty> TrackedProperties
	{
		 get { } //Length: 27
	}

	protected TrackedObject() { }

	public T AddTrackedProperty(string propertyPath) { }

	public virtual void AddTrackedProperty(ITrackedProperty trackedProperty) { }

	public abstract AsyncOperationHandle ApplyLocale(Locale variantLocale, Locale defaultLocale) { }

	public virtual bool CanTrackProperty(string propertyPath) { }

	public virtual ITrackedProperty CreateCustomTrackedProperty(string propertyPath) { }

	public Object get_Target() { }

	public IList<ITrackedProperty> get_TrackedProperties() { }

	public T GetTrackedProperty(string propertyPath, bool create = true) { }

	public virtual ITrackedProperty GetTrackedProperty(string propertyPath) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	protected virtual void PostApplyTrackedProperties() { }

	public virtual bool RemoveTrackedProperty(ITrackedProperty trackedProperty) { }

	public void set_Target(Object value) { }

}
