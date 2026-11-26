using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaWeb.Models
{
    public class Cerveza
    {
        internal object id;

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingresa el Nombre de la Cerveza")]
        [Display(Name = "Nombre Cerveza")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "Ingresa el % de Alcohol")]
        [Display(Name = "% de Alcohol")]
        public double Alcohol { get; set; }

        [Display(Name = "Estilo")]
        public int IdEstilo { get; set; }

        [ForeignKey("IdEstilo")]
        public Estilo? Estilo { get; set; }

        [Required(ErrorMessage = "Ingresa el Precio de la Cerveza")]
        [Display(Name = "Precio Cerveza")]
        public double Precio { get; set; }

        [Display(Name = "Imagen")]
        public string? UrlImagen { get; set; }
    }
}