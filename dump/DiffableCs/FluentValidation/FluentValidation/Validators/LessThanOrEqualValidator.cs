namespace FluentValidation.Validators;

public class LessThanOrEqualValidator : AbstractComparisonValidator
{

	public LessThanOrEqualValidator(IComparable value) { }

	public override bool IsValid(IComparable value, IComparable valueToCompare) { }

}
