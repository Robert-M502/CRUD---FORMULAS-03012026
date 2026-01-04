using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DtaAccess.BsnLogic.Models;

[Table("Producto")]
public partial class Producto
{
    [Key]
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Unidad { get; set; } = null!;
}
