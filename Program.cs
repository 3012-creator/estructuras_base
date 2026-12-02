using System;
using System.Collections.Generic;

namespace EstructurasDeDatosDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 1. LISTA (List<T>) - Orden dinámico e índice ===");
            List<string> tareas = new List<string>
            {
                "Modelar personaje",
                "Escribir lógica en C#",
                "Probar colisiones"
            };
            tareas.Add("Subir Program.cs");

            for (int i = 0; i < tareas.Count; i++)
            {
                Console.WriteLine($"[{i}] {tareas[i]}");
            }

            Console.WriteLine("\n=== 2. PILA (Stack<T>) - LIFO (Último en entrar, primero en salir) ===");
            Stack<string> historialDeshacer = new Stack<string>();
            historialDeshacer.Push("Crear cubo");
            historialDeshacer.Push("Mover cubo a (2, 0, 1)");
            historialDeshacer.Push("Aplicar material metálico");

            Console.WriteLine($"Acción más reciente (Peek): {historialDeshacer.Peek()}");
            string accionDeshecha = historialDeshacer.Pop();
            Console.WriteLine($"Deshaciendo (Pop): {accionDeshecha}");

            Console.WriteLine("\n=== 3. COLA (Queue<T>) - FIFO (Primero en entrar, primero en salir) ===");
            Queue<string> filaTurno = new Queue<string>();
            filaTurno.Enqueue("Jugador 1");
            filaTurno.Enqueue("Jugador 2");
            filaTurno.Enqueue("Jugador 3");

            Console.WriteLine($"Siguiente en turno (Peek): {filaTurno.Peek()}");
            string atendido = filaTurno.Dequeue();
            Console.WriteLine($"Entrando ahora (Dequeue): {atendido}");

            Console.WriteLine("\n=== 4. DICCIONARIO (Dictionary<TKey, TValue>) - Clave -> Valor ===");
            Dictionary<string, int> puntajes = new Dictionary<string, int>
            {
                { "Ana", 150 },
                { "Luis", 240 },
                { "Sofía", 190 }
            };

            puntajes["Ana"] += 50; // Actualiza o agrega por clave

            string jugadorBuscado = "Luis";
            if (puntajes.TryGetValue(jugadorBuscado, out int puntaje))
            {
                Console.WriteLine($"Puntaje de {jugadorBuscado}: {puntaje}");
            }

            foreach (var par in puntajes)
            {
                Console.WriteLine($"- {par.Key}: {par.Value} pts");
            }
        }
    }
}
