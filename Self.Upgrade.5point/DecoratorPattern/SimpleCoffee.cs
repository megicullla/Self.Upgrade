using Self.Upgrade._5point.DecoratorPattern.Interface;

namespace Self.Upgrade._5point.DecoratorPattern
{
    public class SimpleCoffee : ICoffee
    {
        public string GetDescription()
        {
            return "Простой кофе";
        }

        public double GetCost()
        {
            return 5.0;
        }
    }
}
