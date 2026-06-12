using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace IDGS904ConBase.Models
{
    public class Alumno
    {

        public int Id { get; set; }
        [Required]
        [StringLength(100)]


        public string Nombre { get; set; }
        [StringLength(150)]

        public string Apaterno { get; set; }
        [StringLength(150)]

        public string Amaterno { get; set; }

        public int Edad { get; set; }

        public string Correo { get; set; }


    }
}