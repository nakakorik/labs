using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class Order
    {
        public string OrderNumber { get; set; } = string.Empty;
        public List<string> Items { get; set; } = new List<string>();
        public decimal TotalAmount { get; set; }
        public string DeliveryType { get; set; } = string.Empty;
        public bool HasCargoInsurance { get; set; }
        public bool RequiresTaxInvoice { get; set; }

        public override string ToString()
        {
            return $"Заказ #{OrderNumber} | Товаров: {Items.Count} | Сумма: {TotalAmount} | " +
                   $"Доставка: {DeliveryType} | Страховка: {(HasCargoInsurance ? "Да" : "Нет")} | " +
                   $"Закрывающие документы (УПД): {(RequiresTaxInvoice ? "Да" : "Нет")}";
        }
    }

    
    public interface IOrderBuilder
    {
        void SetBaseInfo(string orderNumber, List<string> items, decimal rawAmount);
        void ConfigureDelivery();
        void ConfigureInsurance();
        void ConfigureDocuments();
        void ApplyDiscounts();
        Order GetResult();
    }

    // Обычный заказ
    public class RetailOrderBuilder : IOrderBuilder
    {
        private Order _order = new Order();

        public void SetBaseInfo(string orderNumber, List<string> items, decimal rawAmount)
        {
            _order.OrderNumber = orderNumber;
            _order.Items = items;
            _order.TotalAmount = rawAmount;
        }

        public void ConfigureDelivery() => _order.DeliveryType = "ПВЗ";
        public void ConfigureInsurance() => _order.HasCargoInsurance = false;
        public void ConfigureDocuments() => _order.RequiresTaxInvoice = false;
        public void ApplyDiscounts() { }

        public Order GetResult()
        {
            var result = _order;
            //_order = new Order();
            return result;
        }
    }

    // Корпоративный заказ
    public class CorporateOrderBuilder : IOrderBuilder
    {
        private Order _order = new Order();

        public void SetBaseInfo(string orderNumber, List<string> items, decimal rawAmount)
        {
            _order.OrderNumber = orderNumber;
            _order.Items = items;
            _order.TotalAmount = rawAmount;
        }

        public void ConfigureDelivery() => _order.DeliveryType = "курьер";
        public void ConfigureInsurance() => _order.HasCargoInsurance = true;
        public void ConfigureDocuments() => _order.RequiresTaxInvoice = true;
        public void ApplyDiscounts() => _order.TotalAmount *= 0.90m; // Корпоративная скидка 10%

        public Order GetResult()
        {
            var result = _order;
            //_order = new Order();
            return result;
        }
    }

    // Директор
    public class OrderDirector
    {
        public void ConstructOrder(IOrderBuilder builder, string orderNumber, List<string> items, decimal rawAmount)
        {
            builder.SetBaseInfo(orderNumber, items, rawAmount);
            builder.ConfigureDelivery();
            builder.ConfigureInsurance();
            builder.ConfigureDocuments();
            builder.ApplyDiscounts();
        }
    }
 
}
