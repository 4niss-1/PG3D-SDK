namespace FluentValidation;

public interface IValidationContext : ICommonContext
{

	public bool IsChildContext
	{
		 get { } //Length: 0
	}

	public PropertyChain PropertyChain
	{
		 get { } //Length: 0
	}

	public IDictionary<string, object> RootContextData
	{
		 get { } //Length: 0
	}

	public IValidatorSelector Selector
	{
		 get { } //Length: 0
	}

	public bool get_IsChildContext() { }

	public PropertyChain get_PropertyChain() { }

	public IDictionary<string, object> get_RootContextData() { }

	public IValidatorSelector get_Selector() { }

}
