using System.ComponentModel.DataAnnotations;

namespace Modelos
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Nombre de categoria es Obligatorio")]
        public string NombreCategoria { get; set; }
        [Required(ErrorMessage ="Orden es obligatorio")]
        [Range(1,int.MaxValue, ErrorMessage =("El orden debe ser mayor que cero"))]
        public int Orden {  get; set; }
        public bool Estado {  get; set; }
    }
}
