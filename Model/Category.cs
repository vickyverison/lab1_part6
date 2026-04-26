using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineStoreMVC.Domain.Model;

public partial class Category
{
    public int Id { get; set; }

    [Display(Name = "Назва категорії")]
    [Required(ErrorMessage = "Поле 'Назва категорії' є обов'язковим.")]
    [StringLength(100, ErrorMessage = "Назва категорії не повинна перевищувати 100 символів.")]
    public string Name { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
