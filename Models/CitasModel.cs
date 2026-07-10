using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvFi_Sistema_de_Gestión_de_Peluquería.Models
{
    public class CitasModel
    {
        [Key]
        public int CitaId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [ForeignKey("ClienteId")]
        public ClientesModel? Cliente { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un estilista.")]
        [Display(Name = "Estilista")]
        public int EstilistaId { get; set; }

        [ForeignKey("EstilistaId")]
        public EstilistasModel? Estilista { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un servicio.")]
        [Display(Name = "Servicio")]
        public int ServicioId { get; set; }

        [ForeignKey("ServicioId")]
        public ServiciosModel? Servicio { get; set; }

        [Required(ErrorMessage = "La fecha de la cita es obligatoria.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha y hora de la cita")]
        public DateTime Fecha { get; set; }
    }
}