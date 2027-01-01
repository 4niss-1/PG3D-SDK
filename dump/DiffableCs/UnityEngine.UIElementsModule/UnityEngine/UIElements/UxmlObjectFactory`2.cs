namespace UnityEngine.UIElements;

[Obsolete("UxmlObjectFactory<TCreatedType, TTraits> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
internal class UxmlObjectFactory`2 : IUxmlObjectFactory<TCreatedType>, IBaseUxmlObjectFactory, IBaseUxmlFactory
{

	public UxmlObjectFactory`2() { }

	public virtual TCreatedType CreateObject(IUxmlAttributes bag, CreationContext cc) { }

}
