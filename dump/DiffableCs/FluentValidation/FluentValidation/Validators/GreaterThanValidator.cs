namespace FluentValidation.Validators;

public class GreaterThanValidator : AbstractComparisonValidator
{

	public GreaterThanValidator(IComparable value) { }

	public GreaterThanValidator(Func<object, object> valueToCompareFunc, MemberInfo member, string memberDisplayName) { }

	public override bool IsValid(IComparable value, IComparable valueToCompare) { }

}
