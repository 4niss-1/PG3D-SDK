namespace UnityEngine.UIElements;

[Obsolete("UxmlFactory<TCreatedType, TTraits> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
public class UxmlFactory`2 : IUxmlFactory, IBaseUxmlFactory
{

	public UxmlFactory`2() { }

	public virtual VisualElement Create(IUxmlAttributes bag, CreationContext cc) { }

}
