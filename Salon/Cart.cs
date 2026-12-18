using Salon;
using System.Collections.Generic;
using System.Linq;

namespace CosmoLozha
{
    public class CartItem
    {
        public Products Product { get; set; }
        public int Quantity { get; set; }
        public decimal FinalPrice
        {
            get { return Product.Price * (1 - Product.Discount / 100m); }
        }
    }

    public static class Cart
    {
        public static List<CartItem> Items = new List<CartItem>();

        public static void Add(Products product)
        {
            CartItem item = Items.FirstOrDefault(i => i.Product.ProductId == product.ProductId);
            if (item == null)
                Items.Add(new CartItem { Product = product, Quantity = 1 });
            else
                item.Quantity++;
        }

        public static decimal Total()
        {
            return Items.Sum(i => i.FinalPrice * i.Quantity);
        }
    }
}
