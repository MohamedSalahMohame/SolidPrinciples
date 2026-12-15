using SolidPrinciples.API.Interfaces;

namespace SolidPrinciples.API.Models;

public class FullTimeEmployee : Employee, IBonusEligible
{
    public decimal CalculateBonus()
    {
        return 1000;
    }
}