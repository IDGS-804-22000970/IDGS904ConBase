using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IDGS904ConBase.Models
{
    public class Alumno
    {

        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Apaterno { get; set; }

        public string Amaterno { get; set; }

        public int Edad { get; set; }

        public string Correo { get; set; }


    }
}