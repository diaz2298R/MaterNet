using System;

namespace MasterNet.Domain;

public class Precio : BaseEntity
{

        public String? nombre { get; set; }

        public decimal PrecioActual { get; set; }

        public decimal PrecioPromocional { get; set; }

        public ICollection<Curso>? Cursos { get; set; }

        public ICollection<CursoPrecio>? CursoPrecios { get; set; }

        
}
