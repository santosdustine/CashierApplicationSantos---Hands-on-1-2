using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashierApplicationSantos
{
    public class Item
    {
        // Protected members accessible by derived class
        protected string item_name;
        protected double item_price;
        protected int item_quantity;
        private double total_price;

        // Constructor
        public Item(string name, double price, int quantity)
        {
            item_name = name;
            item_price = price;
            item_quantity = quantity;
            total_price = 0;
        }

        // Abstract-like method to be overridden
        public virtual double getTotalPrice()
        {
            total_price = item_price * item_quantity;
            return total_price;
        }

        public virtual void setPayment(double amount)
        {
            // Base implementation (no change calculation here)
        }
    }

    public class DiscountedItem : Item
    {
        private double item_discount;
        private double discounted_price;
        private double payment_amount;
        private double change;

        // Constructor invoking base class constructor
        public DiscountedItem(string name, double price, int quantity, double discount)
            : base(name, price, quantity)
        {
            item_discount = discount;
            discounted_price = 0;
            payment_amount = 0;
            change = 0;
        }

        // Override getTotalPrice to apply discount
        public override double getTotalPrice()
        {
            double discountRate = item_discount * 0.01;
            double discountAmount = item_price * discountRate;
            discounted_price = item_price - discountAmount;
            return discounted_price * item_quantity;
        }

        // Override setPayment to compute change
        public override void setPayment(double amount)
        {
            payment_amount = amount;
            change = payment_amount - getTotalPrice();
        }

        public double getChange()
        {
            return change;
        }
    }
}
