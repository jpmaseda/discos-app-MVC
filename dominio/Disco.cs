using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace dominio
{
    public class Disco
    {
        public int Id { get; set; }
        [DisplayName("Título")]
        [Required(ErrorMessage = "El campo es requerido.")]
        public string Titulo { get; set; }
        [DisplayName("Año de lanzamiento")]
        [DisplayFormat(DataFormatString = "{0:yyyy}"/*, ApplyFormatInEditMode = true*/)]
        //[Range(typeof(DateTime), "1900-01-01", "2100-12-31", ErrorMessage = "La fecha debe estar entre 1900 y 2100")]
        [Required(ErrorMessage = "El campo es requerido.")]
        public DateTime FechaLanzamiento { get; set; }
        [DisplayName("Cantidad de canciones")]
        [Required(ErrorMessage = "El campo es requerido.")]
        public int CantidadCanciones { get; set; }
        [DisplayName("Tapa")]
        public string UrlTapa { get; set; }
        public Estilo Estilo { get; set; }
        [DisplayName("Tipo de edición")]

        public TipoEdicion TipoEdicion { get; set; }
    }
}
