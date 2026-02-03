using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;



namespace WebApplication1.Models;

public partial class User 
{
    public int Id { get; set; }


    public string Username { get; set; } = null!;


    public string PasswordHash { get; set; } = null!;

    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
    public string Email { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    [NotMapped]
    [Compare("PasswordHash", ErrorMessage = "Mật khẩu không trùng khớp.")]
    public string ?ConfirmPassword { get; set; }

    public string? Role { get; set; }

    public string? userimage { get; set; }

    public string? useraddress { get; set; }

    public string? userphone { get; set; }

    public ICollection<Order> Orders { get; set; }

    public ICollection<Cart> Carts { get; set; }
}
