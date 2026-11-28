using System;
class Nodo
{
    public int Dato;
    public Nodo Siguiente;
 
    public Nodo(int dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}
class ListaCircular
{
    private Nodo ultimo;
    public bool EstaVacia() => ultimo == null;
    public void InsertarInicio(int valor)
    {
        Nodo nuevo = new Nodo(valor);
        if (EstaVacia())
        {
            nuevo.Siguiente = nuevo;              
            ultimo = nuevo;
        }
        else
        {
            nuevo.Siguiente = ultimo.Siguiente;    
            ultimo.Siguiente = nuevo;              
        }
    }
    public void InsertarFinal(int valor)
    {
        InsertarInicio(valor);        
        ultimo = ultimo.Siguiente;   
    }
    public void Mostrar()
    {
        if (EstaVacia())
        {
            Console.WriteLine("La lista esta vacia.");
            return;
        }
        Nodo primero = ultimo.Siguiente;
        Nodo actual = primero;
        do                                        
        {
            Console.Write(actual.Dato + " -> ");
            actual = actual.Siguiente;
        } while (actual != primero);
        Console.WriteLine("(vuelve a " + primero.Dato + ")");
    }
    public int Buscar(int valor)
    {
        if (EstaVacia()) return 0;
        Nodo primero = ultimo.Siguiente;
        Nodo actual = primero;
        int pos = 1;
        do
        {
            if (actual.Dato == valor) return pos;
            actual = actual.Siguiente;
            pos++;
        } while (actual != primero);
        return 0;
    }
    public bool Eliminar(int valor)
    {
        if (EstaVacia()) return false;
        Nodo primero = ultimo.Siguiente;
        Nodo anterior = ultimo;
        Nodo actual = primero;
        do
        {
            if (actual.Dato == valor)
            {
                if (actual == anterior)             // unico nodo
                {
                    ultimo = null;
                }
                else
                {
                    anterior.Siguiente = actual.Siguiente;
                    if (actual == ultimo)           // se elimino el ultimo
                        ultimo = anterior;
                }
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        } while (actual != primero);
        return false;
    }
    public int Contar()
    {
        if (EstaVacia()) return 0;
        Nodo primero = ultimo.Siguiente;
        Nodo actual = primero;
        int total = 0;
        do
        {
            total++;
            actual = actual.Siguiente;
        } while (actual != primero);
        return total;
    }
} 
class Program
{
    static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int valor))
                return valor;
            Console.WriteLine("Entrada invalida: escribe un numero entero.");
        }
    }
    static void Menu()
    {
        ListaCircular lista = new ListaCircular();
        int op;
        do
        {
            Console.WriteLine("\n===== LISTA CIRCULAR =====");
            Console.WriteLine("1. Insertar al inicio");
            Console.WriteLine("2. Insertar al final");
            Console.WriteLine("3. Mostrar elementos");
            Console.WriteLine("4. Buscar elemento");
            Console.WriteLine("5. Eliminar elemento");
            Console.WriteLine("6. Contar elementos");
            Console.WriteLine("0. Salir");
            op = LeerEntero("Elige una opcion: ");
            switch (op)
            {
                case 1: lista.InsertarInicio(LeerEntero("Valor a insertar al inicio: ")); break;
                case 2: lista.InsertarFinal(LeerEntero("Valor a insertar al final: ")); break;
                case 3: lista.Mostrar(); break;
                case 4:
                    int b = LeerEntero("Valor a buscar: ");
                    int pos = lista.Buscar(b);
                    Console.WriteLine(pos > 0
                        ? $"El valor {b} esta en la posicion {pos}."
                        : $"El valor {b} NO existe en la lista.");
                    break;
                case 5:
                    int e = LeerEntero("Valor a eliminar: ");
                    Console.WriteLine(lista.Eliminar(e)
                        ? $"Se elimino el valor {e}."
                        : $"El valor {e} no esta en la lista.");
                    break;
                case 6: Console.WriteLine("Cantidad de nodos: " + lista.Contar()); break;
                case 0: Console.WriteLine("Fin del programa."); break;
                default: Console.WriteLine("Opcion no valida."); break;
            }
        } while (op != 0);
    }
    static void Demo()
    {
        ListaCircular l = new ListaCircular();
        Console.WriteLine(">>> Insertar al final: 20, 30, 40");
        l.InsertarFinal(20); l.InsertarFinal(30); l.InsertarFinal(40);
        l.Mostrar();
        Console.WriteLine(">>> Insertar al inicio: 10");
        l.InsertarInicio(10); l.Mostrar();
        Console.WriteLine(">>> Insertar al final: 50");
        l.InsertarFinal(50); l.Mostrar();
        Console.WriteLine(">>> Contar elementos: " + l.Contar());
        Console.WriteLine(">>> Buscar 30 -> posicion " + l.Buscar(30));
        Console.WriteLine(">>> Buscar 99 -> " + (l.Buscar(99) > 0 ? "existe" : "no existe"));
        Console.WriteLine(">>> Eliminar 30 (intermedio)"); l.Eliminar(30); l.Mostrar();
        Console.WriteLine(">>> Eliminar 10 (primero)");    l.Eliminar(10); l.Mostrar();
        Console.WriteLine(">>> Eliminar 50 (ultimo)");     l.Eliminar(50); l.Mostrar();
        Console.WriteLine(">>> Eliminar 99 (no existe): " + l.Eliminar(99));
        Console.WriteLine(">>> Contar elementos: " + l.Contar());
        Console.WriteLine(">>> Eliminar 20 y 40 (vaciar)");
        l.Eliminar(20); l.Eliminar(40); l.Mostrar();
        Console.WriteLine(">>> Contar elementos: " + l.Contar());
    }
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--demo") Demo();
        else Menu();
    }
}