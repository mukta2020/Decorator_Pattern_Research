
namespace DecoratorDemo
{
    public interface IProduct
    {
        decimal GetPrice();
        string GetDetails();
    }

    public class BaseProduct : IProduct
    {
        private readonly decimal _price;
        public BaseProduct(decimal price) => _price = price;

        public decimal GetPrice() => _price;
        public string GetDetails() => "Base Product";
    }

    public abstract class ProductDecorator : IProduct
    {
        protected readonly IProduct _product;
        public ProductDecorator(IProduct product) => _product = product;

        public virtual decimal GetPrice() => _product.GetPrice();
        public virtual string GetDetails() => _product.GetDetails();
    }

    public class GiftWrapDecorator : ProductDecorator
    {
        public GiftWrapDecorator(IProduct product) : base(product) { }
        public override decimal GetPrice() => base.GetPrice() + 5;
        public override string GetDetails() => base.GetDetails() + ", Gift Wrap";
    }

    public class ExpressDeliveryDecorator : ProductDecorator
    {
        public ExpressDeliveryDecorator(IProduct product) : base(product) { }
        public override decimal GetPrice() => base.GetPrice() + 20;
        public override string GetDetails() => base.GetDetails() + ", Express Delivery";
    }

    public class DiscountCouponDecorator : ProductDecorator
    {
        private readonly decimal _percent;
        public DiscountCouponDecorator(IProduct product, decimal percent) : base(product)
            => _percent = percent;

        public override decimal GetPrice()
        {
            var price = base.GetPrice();
            return price - (price * (_percent / 100));
        }

        public override string GetDetails() => base.GetDetails() + $", {_percent}% Coupon Applied";
    }
}
