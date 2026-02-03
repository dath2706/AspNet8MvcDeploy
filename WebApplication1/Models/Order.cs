using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public DateTime? OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = null!;

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? PaymentMethod { get; set; }

    public string? Voucher { get; set; }

    public string? ShippingMethod { get; set; }

    public decimal ShippingCost { get; set; }

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual User User { get; set; } = null!;

    public const string StatusPending = "Chờ xác nhận";
    public const string StatusShipping = "Đang giao";
    public const string StatusDelivered = "Đã giao";
    public const string StatusCanceled = "Đã hủy";
}
