using SolidPrinciples.API.Interfaces;
using SolidPrinciples.API.Models;

namespace SolidPrinciples.API.Services;

public class BonusService
{
    public decimal ProcessBonus(IBonusEligible employee)
    {
        return employee.CalculateBonus();
    }
}

//Before LSP

//using SolidPrinciples.API.Models;

//namespace SolidPrinciples.API.Services;

//public class BonusService
//{
//    public decimal ProcessBonus(Employee employee)
//    {
//        return employee.CalculateBonus();
//    }
//}