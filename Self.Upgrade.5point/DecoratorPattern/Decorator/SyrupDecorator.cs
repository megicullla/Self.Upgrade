using Self.Upgrade._5point.DecoratorPattern.Interface;

namespace Self.Upgrade._5point.DecoratorPattern.Decorator
{
    public class SyrupDecorator : CoffeeDecorator
    {
        public SyrupDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription()
        {
            return _coffee.GetDescription() + ", с сиропом";
        }

        public override double GetCost()
        {
            return _coffee.GetCost() + 2.0;
        }
    }
}
