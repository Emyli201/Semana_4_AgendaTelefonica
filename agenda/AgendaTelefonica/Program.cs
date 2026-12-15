using System;

Agenda agenda = new Agenda();
int option;

do
{
    Console.WriteLine("\n=== AGENDA TELEFONICA ===");
    Console.WriteLine("1. Registrar contacto");
    Console.WriteLine("2. Visualizar");
    Console.WriteLine("3. Consultar contacto");
    Console.WriteLine("4. Reporte");
    Console.WriteLine("5. Salir");
    option = Validador.Numero("Opcion: ", 1, 5);

    if (option == 1)
    {
     string nombre = Validador.Texto("Nombre: ");
     string telefono = Validador.Telefono("Telefono: ");
    string correo = Validador.Correo("Correo: ");
    char categoria = Validador.Letra("Categoria (F, T, O): ", "FTO");
    int edad = Validador.Numero("Edad: ", 0, 120);
    bool favorito = Validador.Letra("Favorito (S/N): ", "SN") == 'S';
        agenda.Registrar(new Contacto(nombre, telefono, correo, categoria, edad, favorito));
    }
    else if (option == 2)
    {
        agenda.Visualizar();
    }
    else if (option == 3)
    {
        agenda.Consultar(Validador.Texto("Nombre a buscar: "));
    }
    else if (option == 4)
    {
        agenda.Reporte();
    }
} while (option != 5);

struct Contacto
{
    public string Nombre { get; }
    public string Telefono { get; }
    public string Correo { get; }
    public char Categoria { get; }
    public int Edad { get; }
    public bool Favorito { get; }

    public Contacto(string nombre, string telefono, string correo, char categoria, int edad, bool favorito)
    {
        Nombre = nombre;
        Telefono = telefono;
        Correo = correo;
        Categoria = categoria;
        Edad = edad;
        Favorito = favorito;
    }
}

class Agenda
{
    private Contacto[] contactos = new Contacto[100];
private int total = 0;

public void Registrar(Contacto nuevo)
    {
        if (total == contactos.Length)
        {
            Console.WriteLine("La agenda esta llena");
            return;
        }
        contactos[total] = nuevo;
        total++;
        Console.WriteLine("Contacto registrado");
    }

    public void Visualizar()
    {
        if (total == 0) Console.WriteLine("No hay contactos");

        for (int i = 0; i < total; i++)
        {
            Imprimir(contactos[i]);
        }
    }

    public void Consultar(string buscado)
    {
        int encontrados = 0;
        for (int i = 0; i < total; i++)
        {
            if (contactos[i].Nombre.ToUpper().Contains(buscado.ToUpper()))
            {
                Imprimir(contactos[i]);
                encontrados++;
            }
        }
        if (encontrados == 0) Console.WriteLine("No se encontro el contacto");
    }

    public void Reporte()
    {
        int[,] matriz = new int[3, 2];
        int sumaEdad = 0;

        for (int i = 0; i < total; i++)
        {
            Contacto c = contactos[i];
            int fila = 2;
            if (c.Categoria == 'F') fila = 0;
            if (c.Categoria == 'T') fila = 1;
            int columna = 1;
            if (c.Favorito) columna = 0;
            matriz[fila, columna]++;
            sumaEdad += c.Edad;
        }

        string[] categorias = { "Familia", "Trabajo", "Otro" };
        Console.WriteLine("Categoria | Favoritos | No favoritos");
        for (int f = 0; f < 3; f++)
        {
            Console.WriteLine($"{categorias[f]} | {matriz[f, 0]} | {matriz[f, 1]}");
        }

     double promedio = 0;
        if (total > 0) promedio = (double)sumaEdad / total;
        Console.WriteLine($"Edad promedio: {promedio:F2}");
    }

    private void Imprimir(Contacto c)
    {
        string favorito = c.Favorito ? "Si" : "No";
        Console.WriteLine($"{c.Nombre} | {c.Telefono} | {c.Correo} | {c.Categoria} | {c.Edad} | Favorito: {favorito}");
    }
}

class Validador
{
    public static string Texto(string mensaje)
    {
        string dato = "";
        while (dato == "")
        {
            Console.Write(mensaje);
            dato = (Console.ReadLine() ?? "").Trim();
            if (dato == "") Console.WriteLine("No puede estar vacio");
        }
        return dato;
    }

    public static int Numero(string mensaje, int minimo, int maximo)
    {
        while (true)
        {
            try
            {
                int numero = int.Parse(Texto(mensaje));
                if (numero >= minimo && numero <= maximo) return numero;
            }
            catch (FormatException) { }
            catch (OverflowException) { }
            Console.WriteLine($"Ingrese un numero entre {minimo} y {maximo}");
        }
    }

    public static char Letra(string mensaje, string validas)
    {
        while (true)
        {
            string dato = Texto(mensaje).ToUpper();
            if (dato.Length == 1 && validas.Contains(dato)) return dato[0];
            Console.WriteLine("Opcion no valida");
        }
    }

    public static string Telefono(string mensaje)
    {
        while (true)
        {
            string dato = Texto(mensaje);
            bool valido = dato.Length >= 7 && dato.Length <= 10;
            foreach (char letra in dato)
            {
                if (!char.IsDigit(letra)) valido = false;
            }
            if (valido) return dato;
            Console.WriteLine("Ingrese de 7 a 10 digitos");
        }
    }

    public static string Correo(string mensaje)
    {
        while (true)
        {
            string dato = Texto(mensaje);
            if (dato.Contains("@") && dato.Contains(".")) return dato;
            Console.WriteLine("Correo no valido");
        }
    }
}