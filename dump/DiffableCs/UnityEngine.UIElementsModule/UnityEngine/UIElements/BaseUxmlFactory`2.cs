namespace UnityEngine.UIElements;

[Obsolete("BaseUxmlFactory<TCreatedType, TTraits> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
public abstract class BaseUxmlFactory`2
{
	internal TTraits m_Traits; //Field offset: 0x0

	public virtual string uxmlName
	{
		 get { } //Length: 90
	}

	public virtual string uxmlNamespace
	{
		 get { } //Length: 113
	}

	public virtual string uxmlQualifiedName
	{
		 get { } //Length: 90
	}

	public virtual Type uxmlType
	{
		 get { } //Length: 57
	}

	protected BaseUxmlFactory`2() { }

	public virtual bool AcceptsAttributeBag(IUxmlAttributes bag, CreationContext cc) { }

	public virtual string get_uxmlName() { }

	public virtual string get_uxmlNamespace() { }

	public virtual string get_uxmlQualifiedName() { }

	public virtual Type get_uxmlType() { }

}
