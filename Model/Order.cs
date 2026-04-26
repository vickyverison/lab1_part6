using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineStoreMVC.Domain.Model;

public partial class Order
{
    public int Id { get; set; }

    [Display(Name = "Дата замовлення")]
    [Required(ErrorMessage = "Поле 'Дата замовлення' є обов'язковим.")]
    public DateTime Orderdate { get; set; }

    [Display(Name = "Загальна сума")]
    [Required(ErrorMessage = "Поле 'Загальна сума' є обов'язковим.")]
    [Range(0.01, 10000000, ErrorMessage = "Загальна сума повинна бути більшою за 0.")]
    public decimal Totalamount { get; set; }

    [Display(Name = "Користувач")]
    [Required(ErrorMessage = "Потрібно обрати користувача.")]
    public int? Userid { get; set; }

    [Display(Name = "Склад замовлення")]
    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    [Display(Name = "Користувач")]
    public virtual User? User { get; set; }
}
