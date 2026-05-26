using T2;
ArbolBBP arbol = new ArbolBBP();
int op = 0;
do
{
    Console.WriteLine("              ARBOL EMPLADOS                ");
    Console.WriteLine("============================================");
    Console.WriteLine("1. Agregar Empleado");
    Console.WriteLine("2. Mostrar Empleados por Codigo");
    Console.WriteLine("3. Mostrar Empleados por Antiguedad");
    Console.WriteLine("4. Mayor Antiguedad");
    Console.WriteLine("5. penultimo Empleado");
    Console.WriteLine("9. Salir");
    Console.WriteLine("============================================");
    Console.Write("Ingrese una opcion: ");
    op = int.Parse(Console.ReadLine());

    switch (op)
    {
        case 1:
            Console.Write("Ingrese el codigo del empleado: ");
            int codigo = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el nombre del empleado: ");
            string nombre = Console.ReadLine();
            Console.Write("Ingrese la antiguedad del empleado: ");
            int antiguedad = int.Parse(Console.ReadLine());
            Empleado emp = new Empleado(codigo, nombre, antiguedad);
            arbol.Agregar(emp);
            break;
        case 2:
            arbol.MuestraInCodigo();
            break;
        case 3:
            arbol.MuestraPosAntiguedad();
            break;
        case 4:
            Console.Write("Ingrese la antiguedad a comparar: ");
            int antiguedadcomp = int.Parse(Console.ReadLine());
            int mayores = arbol.MayoresA(antiguedadcomp);
            Console.WriteLine($"Cantidad de empleados con antiguedad mayor a {antiguedadcomp}: {mayores}");
            break;
        case 5:
            Empleado penultimo = arbol.PenultimoEmpleado();
            if (penultimo != null)
            Console.WriteLine($"Penultimo Empleado: Codigo: {penultimo.Codigo}, Nombre: {penultimo.Nombre}, Antiguedad: {penultimo.Antiguedad}");
            
            else Console.WriteLine("Se necesita mas empleados para tener el penultimo");
            
            break;
        case 9:
            Console.WriteLine("Saliendo");
            return;
        default:
            Console.WriteLine("Opcion no valida");
            break;
    }

} while(op != 9);
