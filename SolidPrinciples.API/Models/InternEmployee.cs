namespace SolidPrinciples.API.Models;

public class InternEmployee : Employee
{
}


//Before LSP
//namespace SolidPrinciples.API.Models;

//public class InternEmployee : Employee
//{
//    public override decimal CalculateBonus()
//    {
//        throw new NotSupportedException(
//            "Intern employees are not eligible for bonuses."
//        );
//    }
//}