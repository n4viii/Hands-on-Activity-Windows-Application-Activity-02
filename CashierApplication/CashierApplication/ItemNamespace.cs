using System;

namespace ItemNamespace
{
    public abstract class Item
    {
        protected string item_name;
        protected double item_price;
        protected int item_quantity;

        public Item(string name, double price, int quantity)
        {
            this.item_name = name;
            this.item_price = price;
            this.item_quantity = quantity;
        }

        public abstract double getTotalPrice();
        public abstract void setPayment(double amount);
    }

    public class DiscountedItem : Item
    {
        private double item_discount, discounted_price, payment_amount, change;

        public DiscountedItem(string name, double price, int quantity, double discount)
            : base(name, price, quantity) { this.item_discount = discount; }

        public override double getTotalPrice()
        {
            double discountRate = this.item_discount * 0.01;
            this.discounted_price = this.item_price - (this.item_price * discountRate);
            return this.discounted_price * this.item_quantity;
        }

        public override void setPayment(double amount) { this.payment_amount = amount; }
        public double getChange() { this.change = this.payment_amount - getTotalPrice(); return this.change; }
    }
}