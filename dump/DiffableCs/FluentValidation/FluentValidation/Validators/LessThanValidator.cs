namespace FluentValidation.Validators;

public class LessThanValidator : AbstractComparisonValidator
{

	public LessThanValidator(Func<object, object> valueToCompareFunc, MemberInfo member, string memberDisplayName) { }

	public override bool IsValid(IComparable value, IComparable valueToCompare) { }

}
