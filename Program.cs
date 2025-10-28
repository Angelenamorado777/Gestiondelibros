
class Program
{
    static void Main()
    {
        Libro libro1 = new Libro();
        libro1.Titulo = "El Principito";
        libro1.Autor = "Antoine de Saint-Exupéry";
        libro1.AñoPublicacion = 1943;


        Libro libro2 = new Libro();
        libro2.Titulo = "Game of Thrones";
        libro2.Autor = "Georgie R. R. Martin";
        libro2.AñoPublicacion = 1996;
    
        Libro libro3 = new Libro();
        libro3.Titulo = "El Hobbit";
        libro3.Autor = "J.R.R Tolkien";
        libro3.AñoPublicacion = 1937;

        Persona persona1 = new Persona();
        persona1.Nombre = "Angel";
        persona1.Apellido = "Rápalo";
        persona1.Edad = 19;

        Persona persona2 = new Persona();
        persona2.Nombre = "Oscar";
        persona2.Apellido = "Hernández";
        persona2.Edad = 50;
        
         Estante estante1 = new Estante { NumeroEstante = 1, CapacidadMaxima = 5 };
         estante1.LibrosEnEstante.Add(libro1);
         estante1.LibrosEnEstante.Add(libro2);
         estante1.LibrosEnEstante.Add(libro3); 
            
         estante1.MostrarContenido();

         persona1.Saludar();
         persona2.Saludar();
       
    }

}

