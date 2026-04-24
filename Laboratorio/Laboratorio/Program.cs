using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;
Dictionary<string, Prestamo> prestamos = new Dictionary<string, Prestamo>();
string ruta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "laboratorioPrestamos.txt"
        );
int opcion=0;
bool continuar;
do
{
    Console.WriteLine("Bienvenido. Seleccione una opción");
    Console.WriteLine("1) Agregar prestamo");
    Console.WriteLine("2) Registrar devolución");
    Console.WriteLine("3) Salir");
    continuar=int.TryParse(Console.ReadLine(), out opcion);
    Console.Clear();
    if (continuar)
    {
        switch (opcion)
        {
            case 1:
                string codigo;
                do
                {
                    Console.WriteLine("Ingrese cual será el código del préstamo");
                    codigo = Console.ReadLine();
                    Console.Clear();
                    foreach(var p in prestamos)
                    {
                        if (codigo == p.Key)
                        {
                            Console.WriteLine("El código ingresado ya existe");
                            continuar = false;
                            break;
                        }
                        else
                        {
                            continuar = true;
                        }
                    }
                } while (!continuar);
                string nombre;
                Console.WriteLine("Ingrese el nombre del estudiante");
                nombre = Console.ReadLine();
                Console.Clear();
                int carnet;
                do
                {
                    Console.WriteLine("Ingrese el carnet del estudiante");
                    continuar = int.TryParse(Console.ReadLine(),out carnet);
                    Console.Clear();
                    if (!continuar)
                    {
                        Console.WriteLine("Asegurese de ingresar un número entero");
                    }
                } while (!continuar);
                string carrera;
                Console.WriteLine("Ingrese la carrera del estudiante");
                carrera = Console.ReadLine();
                Console.Clear();
                string equipo;
                Console.WriteLine("Ingrese el tipo de equipo que se prestó");
                equipo = Console.ReadLine();
                Console.Clear();
                int cantidad;
                do
                {
                    Console.WriteLine("Ingrese la cantidad que se prestó");
                    continuar = int.TryParse (Console.ReadLine(), out cantidad);
                    Console.Clear();
                    if (!continuar || cantidad<=0)
                    {
                        Console.WriteLine("Asegurese de ingresar un número entero positivo");
                        continuar = false;
                    }
                } while (!continuar);
                string estado = "Prestado";
                Prestamo pres = new Prestamo(codigo,nombre,carnet,carrera,equipo,cantidad,estado);
                Console.WriteLine($"El prestamo se registró correctamente con el código: {codigo}");
                prestamos.Add(codigo, pres);
                pres.GuardarEnArchivo(ruta);
                break;
            default:
                Console.WriteLine("Ingrese una opción válida");
                break;
        }
    }
    else
    {
        Console.WriteLine("Ingrese un dato válido");
    }
} while (opcion!=3);
class Prestamo
{
    private string codigo;
    private string estudiante;
    private int carnet;
    private string carrera;
    private string equipo;
    private int cantidad;
    private string estado;

    public Prestamo(string codigo, string estudiante, int carnet, string carrera, string equipo, int cantidad, string estado)
    {
        this.codigo = codigo;
        this.estudiante = estudiante;
        this.carnet = carnet;
        this.carrera = carrera;
        this.equipo = equipo;
        this.cantidad = cantidad;
        this.estado = estado;
    }
    public string ObtenerDatos()
    {
        return "Codigo del préstamo: " + codigo + Environment.NewLine +
               "Nombre del estudiante: " + estudiante + Environment.NewLine +
               "Carnet: " + carnet + Environment.NewLine +
               "Equipo prestado: " + equipo + Environment.NewLine +
               "Cantidad prestada: " + cantidad + Environment.NewLine +
               "Estado del préstamo: " + estado + Environment.NewLine +
               "------------------------" + Environment.NewLine;
    }

    public void GuardarEnArchivo(string ruta)
    {
        File.AppendAllText(ruta, ObtenerDatos());
    }
}