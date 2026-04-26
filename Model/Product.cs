using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineStoreMVC.Domain.Model;

public partial class Product
{
    public int Id { get; set; }

    [Display(Name = "Назва товару")]
    [Required(ErrorMessage = "Поле 'Назва товару' є обов'язковим.")]
    [StringLength(150, ErrorMessage = "Назва товару не повинна перевищувати 150 символів.")]
    public string Name { get; set; } = null!;

    [Display(Name = "Опис")]
    [StringLength(500, ErrorMessage = "Опис не повинен перевищувати 500 символів.")]
    public string? Description { get; set; }

    [Display(Name = "Ціна")]
    [Required(ErrorMessage = "Поле 'Ціна' є обов'язковим.")]
    [Range(0.01, 1000000, ErrorMessage = "Ціна повинна бути більшою за 0.")]
    public decimal Price { get; set; }

    [Display(Name = "Кількість на складі")]
    [Required(ErrorMessage = "Поле 'Кількість на складі' є обов'язковим.")]
    [Range(0, 100000, ErrorMessage = "Кількість на складі не може бути від'ємною.")]
    public int Stockquantity { get; set; }

    [Display(Name = "Категорія")]
    [Required(ErrorMessage = "Потрібно обрати категорію.")]
    public int? Categoryid { get; set; }

    [Display(Name = "Категорія")]
    public virtual Category? Category { get; set; }

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();
}
