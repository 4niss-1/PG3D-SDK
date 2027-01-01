namespace Org.BouncyCastle.Math.Field;

public interface IPolynomial
{

	public int Degree
	{
		 get { } //Length: 0
	}

	public int get_Degree() { }

	public int[] GetExponentsPresent() { }

}
