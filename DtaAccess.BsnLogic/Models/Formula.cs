using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DtaAccess.BsnLogic.Models;

[Table("Formula")]
public partial class Formula
{
    [Key]
    public int Id { get; set; }

    public string CodigoProducto { get; set; } = null!;

    public string NombreProducto { get; set; } = null!;

    public string UnidadMedida { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal CantidadTotal { get; set; }

    public string TipoFormula { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string CreadoPor { get; set; } = null!;

    [InverseProperty("Formula")]
    public virtual ICollection<FormulaMaterial> FormulaMaterials { get; set; } = new List<FormulaMaterial>();
}
