using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels
{
    public class FormulaViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Unidad Medida")]
        [Required(ErrorMessage = "La unidad de medida es obligatoria")]
        public string UnidadMedida { get; set; }

        [Display(Name = "Cantidad Total")]
        [Required(ErrorMessage = "La cantidad total es obligatoria")]
        public decimal CantidadTotal { get; set; }

        [Display(Name = "Codigo Producto")]
        [Required(ErrorMessage = "El código de producto es obligatorio")]
        public string CodigoProducto { get; set; }

        [Display(Name = "Creado Por")]
        public string CreadoPor { get; set; }

        public string Estado { get; set; }

        [Display(Name = "Fecha Creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Display(Name = "Nombre Producto")]
        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        public string NombreProducto { get; set; }

        [Display(Name = "Tipo Formula")]
        public string TipoFormula { get; set; }

        public List<FormulaMaterialViewModel> Materiales { get; set; } = new();
    }
}
