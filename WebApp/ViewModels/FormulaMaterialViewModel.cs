using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels
{
    public class FormulaMaterialViewModel
    {
        public int Id { get; set; }

        [Required]
        public int FormulaId { get; set; }  

        [Required(ErrorMessage = "La cantidad es obligatoria")]
        public decimal Cantidad { get; set; }

        public string Almacen { get; set; }

        [Required(ErrorMessage = "El código del material es obligatorio")]
        public string CodigoMaterial { get; set; }

        public decimal CostoUnitario { get; set; }

        public string DescripcionMaterial { get; set; }

        public string TipoLinea { get; set; }

        [Required(ErrorMessage = "La unidad de medida es obligatoria")]
        public string UnidadMedida { get; set; }
    }
}
