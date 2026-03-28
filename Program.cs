// See https://aka.ms/new-console-template for more information
string escaner, nombre, apellido;
int opcion = 0,subOpcion=0, operador,inum1, inum2;
double nota1, nota2, nota3,notaFinal,dnum1, dnum2,resultado;
bool exito=false, verificador=false,subMenu=false,find = false;;
var listaInts = new List<int>();
var listaString=new List<string>();
string[] ciudades = {"medellín","bogotá","cúcuta", "cartagena","barranquilla"};
do
{
    Console.WriteLine(@"====================================================================
|                  Centro de Entrenamiento Técnico                 |
====================================================================
|                           Menú principal                         |
====================================================================
|       1. Nivel 1: Suma y validación numérica                     |
|       2. Nivel 2: Cálculo y condicionales                        |
|       3. Nivel 3: Manipulación de Cadenas                        |
|       4. Nivel 4: Operaciones Lógicas (Calculadora)              |
|       5. Nivel 5: Análisis Numérico (Listas de enteros)          |
|       6. Nivel 6: Gestión de Tareas (Listas de cadenas)          |
|       7. Nivel 7: Arreglos y Búsqueda                            |      
|       8. Nivel 8: Programación Orientada a Objetos (Clases)      |
|       9. Nivel 9: CRUD de Objetos (Listas de objetos)            |
|       10. Salir                                                  |
====================================================================
Digite el número del reto que desea hacer (al elegir uno no podras salir hasta completarlo): ");
    escaner = Console.ReadLine();
    exito = int.TryParse(escaner, out opcion);
    if (exito)
    {
        switch (opcion) {
            case 1 :
                while (exito)
                {
                    Console.WriteLine("Ingrese un número entero");
                    escaner = Console.ReadLine();
                    verificador = int.TryParse(escaner, out inum1);
                    if (verificador)
                    {
                        Console.WriteLine("Ingrese otro número entero");
                        escaner = Console.ReadLine();
                        verificador = int.TryParse(escaner, out inum2);
                        if (verificador)
                        {
                            resultado=inum1+inum2;
                            Console.WriteLine($"El resultado de ({inum1})+({inum2}) es:{resultado}");
                            exito = false;
                        }
                        else
                        {
                            Console.WriteLine("Ingrese un número válido (ENTERO)");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ingrese un número válido (ENTERO)");
                    }
                }
                break;
            
            case 2 :
                while (exito)
                {
                    Console.WriteLine("Es necesario que el usuario ingrese 3 notas de calificaciones (0 a 5)");
                    Console.WriteLine("Ingrese la primera nota");
                    escaner = Console.ReadLine();
                    verificador = double.TryParse(escaner, out nota1);
                    if (verificador && nota1 is >= 0 and <= 5)
                    {
                        Console.WriteLine("Ingrese la segunda nota");
                        escaner = Console.ReadLine();
                        verificador = double.TryParse(escaner, out nota2);
                        if (verificador && nota2 is >= 0 and <= 5)
                        {
                            Console.WriteLine("Ingrese la tercera nota");
                            escaner = Console.ReadLine();
                            verificador = double.TryParse(escaner, out nota3);
                            if (verificador && nota3 is >= 0 and <= 5)
                            {
                                notaFinal=(nota1+nota2+nota3)/3;
                                Console.WriteLine(notaFinal >= 3
                                    ? $"Usted posee una calificación final de {notaFinal}, por lo tanto usted está aprobado"
                                    : $"Usted posee una calificación final de {notaFinal}, por lo tanto usted está reprobado");
                                exito = false;
                            }
                            else
                            {
                                Console.WriteLine("Ingrese una nota válida (0 a 5)");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ingrese una nota válida (0 a 5)");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ingrese una nota válida (0 a 5)");
                    }
                }
                break;
            case 3 :
                while (exito)
                {   
                    Console.WriteLine("Ingrese su nombre");
                    nombre = Console.ReadLine();
                    if (nombre == null || nombre.Length < 3)
                    {
                        Console.WriteLine("Ingrese un nombre valido");
                    }
                    else
                    {
                        Console.WriteLine("Ingrese su apellido");
                        apellido = Console.ReadLine();
                        if (apellido == null || apellido.Length < 3)
                        {
                            Console.WriteLine("Ingrese un apellido valido");
                        }
                        else
                        {
                            Console.WriteLine($"Hola {nombre} {apellido}, un gusto tenerte aquí");
                            exito = false;
                        }
                    }
                }
                break;
            case 4 : 
                while (exito)
                {
                    Console.WriteLine("Ingrese un número");
                    escaner = Console.ReadLine();
                    verificador = double.TryParse(escaner, out dnum1);
                    
                    
                    if (verificador)
                    {
                        Console.WriteLine("Ingrese otro número");
                        escaner = Console.ReadLine();
                        verificador = double.TryParse(escaner, out dnum2);
                        if (verificador)
                        {
                            Console.WriteLine(@"Ingrese que operación desea realizar (#):
1.+
2.-
3.*
4./");
                            escaner = Console.ReadLine();
                            verificador = int.TryParse(escaner, out operador);
                            switch (operador)
                            {
                                case 1:
                                    resultado=dnum1+dnum2;
                                    Console.WriteLine($"{dnum1}+{dnum2}={resultado}");
                                    break;
                                case 2 :
                                    resultado=dnum1-dnum2;
                                    Console.WriteLine($"{dnum1}-{dnum2}={resultado}");
                                    break;
                                case 3:
                                    resultado=dnum1*dnum2;
                                    Console.WriteLine($"{dnum1}*{dnum2}={resultado}");
                                    break;
                                case 4:
                                    if (dnum2 == 0)
                                    {
                                        Console.WriteLine("No se puede dividir entre 0");
                                    }
                                    else
                                    {
                                        resultado=dnum1/dnum2;
                                        Console.WriteLine($"{dnum1}/{dnum2}={resultado}");
                                    }
                                    break;
                                default:
                                    Console.WriteLine("Ingrese una opción válida");
                                    break;
                            }
                            exito = false;
                        }
                        else
                        {
                            Console.WriteLine("Ingrese un número válido");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ingrese un número válido");
                    }
                }
                break;
            case 5 : 
                while (exito)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        Console.WriteLine($"Ingrese un número entero para la posición {i+1}:");
                        escaner = Console.ReadLine();
                        verificador = int.TryParse(escaner, out inum1);
                        if (verificador)
                        {
                            listaInts.Add(inum1);
                        }
                        else
                        {
                            Console.WriteLine("Debes ingresar un número entero!");
                            i--;
                        }
                    }
                    Console.WriteLine("Lista completa:"); //mostrar la lista
                    for (int i = 0; i < 5; i++)
                    {
                        Console.Write($"|{listaInts[i]}");
                    }
                    Console.WriteLine("|");
                    //Suma total
                    int suma = 0;
                    foreach (int n in listaInts) suma += n;
                    //máximo y minimo
                    int max = listaInts[0];
                    int min = listaInts[0];
                    foreach (int n in listaInts)
                    {
                        if (n > max) max = n;
                        if (n < min) min = n;
                    }
                    //resultados
                    Console.WriteLine($"Suma total: {suma}");
                    Console.WriteLine($"Número mayor: {max}. y número menor: {min}");
                    exito = false;
                }
                break;
            case 6 : 
                while (exito)
                {
                    do
                    {
                        Console.WriteLine(@"====================================================================
|                        Gestor de tareas                          |
====================================================================
|                       1. Agregar tarea                           |
|                       2. Ver tareas                              |
|                       3. Eliminar tarea                          |
|                       0. Salir                                   |
====================================================================
Digite la acción que desea realizar: ");
                        escaner = Console.ReadLine();
                        subMenu = int.TryParse(escaner, out subOpcion);
                        if (subMenu)
                        {
                            switch (subOpcion)
                            {
                                case 1:
                                    Console.WriteLine("Digite que tarea desea registrar");
                                    string tarea = Console.ReadLine();
                                    listaString.Add(tarea);
                                    Console.WriteLine("Tarea registrada con éxito");
                                    break;
                                case 2:
                                    if (listaString.Count < 1)
                                    {
                                        Console.WriteLine("La lista de tareas está vacia");
                                    }
                                    else
                                    {
                                        for (int i = 0; i < listaString.Count; i++)
                                        {
                                            Console.WriteLine($"{i}.|   {listaString[i]}      |");
                                        }
                                    }
                                    break;
                                case 3:
                                    Console.WriteLine("Ingrese el índice del valor que desea eliminar");
                                    escaner = Console.ReadLine();
                                    bool extra = int.TryParse(escaner, out inum1);
                                    if (extra && listaString.Count > 0 && inum1 < listaString.Count)
                                    {
                                        listaString.RemoveAt(inum1);
                                        Console.WriteLine("Indice eliminado exitosamente");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Ingrese un dato valido.");
                                    }
                                    break;
                                case 0:
                                    Console.WriteLine("Regresando al menú principal");
                                    break;
                                default:
                                    Console.WriteLine("Opción inválida, intentelo nuevamente.");
                                    subOpcion = -1;
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ingrese una opción válida");
                        }
                        
                    } while (subOpcion!=0);
                    exito = false;
                }
                
                break;
            case 7 : 
                while (exito)
                {
                    Console.WriteLine("Ingrese que ciudad desea buscar (tildes necesarias)");
                    escaner = Console.ReadLine().ToLower();
                    foreach (var t in ciudades)
                    {
                        if (t == escaner)
                        {
                            find = true;
                            break;
                        }
                        else
                        {
                            find = false;
                        }
                    }
                    Console.WriteLine(find
                        ? "Ciudad encontrada" 
                        : "Ciudad no encontrada");
                    exito = false;
                }
                break;
            case 8 : 
                Console.WriteLine("Por un error no se realiza este punto");
                break;
            case 9 : 
                Console.WriteLine("Por un error no se realiza este punto");
                break;

            case 10 :
                Console.WriteLine("Se termino el proceso, adios");
                opcion = 10;
                break;
            default : 
                Console.WriteLine("Opción incorrecta, intentelo nuevamente.");
                opcion = -1;
                break;
        }
    }
    else
    {
        Console.WriteLine("Ingrese un dato valido.");
    }
}while(opcion != 10);