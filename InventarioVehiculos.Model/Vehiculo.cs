using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioVehiculos.Model
{
    [Table("Vehiculo")]
    public class Vehiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo Marca es requerido")]
        public MarcaVehiculo Marca { get; set; }

        [Required(ErrorMessage = "El campo Año es requerido")]
        [Range(1886, 2027, ErrorMessage = "Año debe estar entre 1886 y 2027")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "El campo Modelo es requerido")]
        [StringLength(100, ErrorMessage = "El modelo no puede exceder 100 caracteres")]
        public string Modelo { get; set; }

        public bool DobleTraccion { get; set; }
    }
}
