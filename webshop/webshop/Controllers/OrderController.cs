using Microsoft.AspNetCore.Mvc;
using webshop.Models;
using System;
using System.Collections.Generic;

namespace webshop.Controllers
{
    public class OrderController : Controller
    {
        private static readonly List<Order> _dummyOrders = new List<Order>
        {
            new Order
            {
                Id = 1001,
                OrderDate = DateTime.Now.AddDays(-2),
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductName = "Whey Protein", Price = 29.99m, Quantity = 2 },
                    new OrderItem { ProductName = "Creatine", Price = 19.99m, Quantity = 1 }
                }
            },
            new Order
            {
                Id = 1002,
                OrderDate = DateTime.Now.AddDays(-5),
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductName = "Pre-Workout", Price = 24.99m, Quantity = 1 }
                }
            }
        };

        public IActionResult History()
        {
            return View(_dummyOrders);
        }

        public IActionResult Details(int id)
        {
            var order = _dummyOrders.Find(o => o.Id == id);
            if (order == null) return NotFound();
            return View(order);
        }
    }
}
