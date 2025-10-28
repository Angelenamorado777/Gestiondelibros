

    public class Estante
    {
        public int NumeroEstante { get; set; }
        public int CapacidadMaxima { get; set; }

       
        public List<Libro> LibrosEnEstante { get; set; }

        public Estante()
        {
            LibrosEnEstante = new List<Libro>();
        }

        public void MostrarContenido()
        {
            Console.WriteLine($"Estante: {NumeroEstante}");
            Console.WriteLine($"Capacidad máxima: {CapacidadMaxima} libros");

            if (LibrosEnEstante.Count == 0)
            {
                Console.WriteLine("No hay libros en el estante");
            }
            else
            {
            Console.WriteLine($"Libros en el estante ({LibrosEnEstante.Count}):");
            Console.WriteLine("------------------------------------------");

                foreach (var libro in LibrosEnEstante)
                {
                    libro.MostrarInformacion();
                }
            }
        }
    }

