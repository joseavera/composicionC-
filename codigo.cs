public class Computadora
{
    //composicion
    private Procesador procesador;
    
    //constructor
    public Computadora()
    {
        procesador = new Procesador();
        procesador.Marca="AMD";
    }
    
    public void Encender()
    {
        Console.WriteLine("La computadora esta encendida");
        procesador.MostrarMarca();
    }
    
}
