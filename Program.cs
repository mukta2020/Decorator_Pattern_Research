
using System;

namespace DecoratorDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            IProduct product = new BaseProduct(100);

            // Add decorators
            product = new GiftWrapDecorator(product);
            product = new ExpressDeliveryDecorator(product);
            product = new DiscountCouponDecorator(product, 10); // 10% discount

            Console.WriteLine("Final Price: " + product.GetPrice());
            Console.WriteLine("Details: " + product.GetDetails());
        }
    }
}
