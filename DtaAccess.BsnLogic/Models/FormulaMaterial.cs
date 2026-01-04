using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DtaAccess.BsnLogic.Models;

[Table("FormulaMaterial")]
[Index("FormulaId", Name = "IX_FormulaMaterial_FormulaId")]
public partial class FormulaMaterial
{
    [Key]
    public int Id { get; set; }

    public int FormulaId { get; set; }

    public string CodigoMaterial { get; set; } = null!;

    public string DescripcionMaterial { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Cantidad { get; set; }

    public string UnidadMedida { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal CostoUnitario { get; set; }

    public string Almacen { get; set; } = null!;

    public string TipoLinea { get; set; } = null!;

    [ForeignKey("FormulaId")]
    [InverseProperty("FormulaMaterials")]
    public virtual Formula Formula { get; set; } = null!;
}
