using Self.Upgrade._5point.DecoratorPattern.Interface;

namespace Self.Upgrade._5point.DecoratorPattern.Decorator
{
    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription()
        {
            return _coffee.GetDescription() + ", с молоком";
        }

        public override double GetCost()
        {
            return _coffee.GetCost() + 1.5;
        }
    }
}
