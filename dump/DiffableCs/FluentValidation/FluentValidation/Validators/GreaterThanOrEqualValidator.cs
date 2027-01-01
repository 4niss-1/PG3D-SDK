namespace FluentValidation.Validators;

public class GreaterThanOrEqualValidator : AbstractComparisonValidator
{

	public GreaterThanOrEqualValidator(IComparable value) { }

	public GreaterThanOrEqualValidator(Func<object, object> valueToCompareFunc, MemberInfo member, string memberDisplayName) { }

	public override bool IsValid(IComparable value, IComparable valueToCompare) { }

}
