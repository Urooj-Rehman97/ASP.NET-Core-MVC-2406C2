using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CRUD.Models;

public partial class UserDatum
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Must Enter Your Name")]
    public string? UserName { get; set; }

    [Required(ErrorMessage = "Must Enter Your Email")]
    [DataType(DataType.EmailAddress)]
    [RegularExpression("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid Email Address")] 
    public string? UserEmail { get; set; }

    [Required(ErrorMessage = "Must Enter Your Password")]
    [DataType(DataType.Password)]
    public string? UserPass { get; set; }
}
