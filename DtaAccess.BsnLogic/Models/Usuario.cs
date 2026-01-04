using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DtaAccess.BsnLogic.Models;

[Table("Usuario")]
[Index("RolId", Name = "IX_Usuario_RolId")]
public partial class Usuario
{
    [Key]
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public int RolId { get; set; }

    [ForeignKey("RolId")]
    [InverseProperty("Usuarios")]
    public virtual Rol Rol { get; set; } = null!;
}
