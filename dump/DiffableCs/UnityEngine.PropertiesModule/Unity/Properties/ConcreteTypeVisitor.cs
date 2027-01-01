namespace Unity.Properties;

public abstract class ConcreteTypeVisitor : IPropertyBagVisitor
{

	protected ConcreteTypeVisitor() { }

	private void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TContainer> properties, ref TContainer container) { }

	protected abstract void VisitContainer(ref TContainer container) { }

}
