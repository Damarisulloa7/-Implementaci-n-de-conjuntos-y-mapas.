using System;
using System.Collections.Generic;
using System.Linq;

namespace TorneoFutbolMapSet
{
    /// <summary>
    /// CLASE JUGADOR - Representa a un futbolista
    /// </summary>
    public class Jugador
    {
        public string Nombre { get; set; }
        public int Dorsal { get; set; }
        public string Posicion { get; set; }
        public int Edad { get; set; }

        public Jugador(string nombre, int dorsal, string posicion, int edad)
        {
            Nombre = nombre;
            Dorsal = dorsal;
            Posicion = posicion;
            Edad = edad;
        }

        public override string ToString()
        {
            return $"  👕 {Dorsal}. {Nombre} ({Edad} años) - {Posicion}";
        }
    }

    /// <summary>
    /// CLASE EQUIPO - Representa un equipo de fútbol
    /// Utiliza HashSet para garantizar dorsales únicos
    /// </summary>
    public class Equipo
    {
        public string Nombre { get; set; }
        public string Ciudad { get; set; }
        public string Estadio { get; set; }
        public int AñoFundacion { get; set; }
        public List<Jugador> Jugadores { get; set; }
        public HashSet<int> Dorsales { get; set; }

        public Equipo(string nombre, string ciudad, string estadio, int añoFundacion)
        {
            Nombre = nombre;
            Ciudad = ciudad;
            Estadio = estadio;
            AñoFundacion = añoFundacion;
            Jugadores = new List<Jugador>();
            Dorsales = new HashSet<int>();
        }

        public bool AgregarJugador(Jugador j)
        {
            if (Dorsales.Contains(j.Dorsal))
            {
                return false; // Dorsal ya existe
            }
            Jugadores.Add(j);
            Dorsales.Add(j.Dorsal);
            return true;
        }

        public bool EliminarJugador(int dorsal)
        {
            var jugador = Jugadores.FirstOrDefault(j => j.Dorsal == dorsal);
            if (jugador != null)
            {
                Jugadores.Remove(jugador);
                Dorsales.Remove(dorsal);
                return true;
            }
            return false;
        }

        public int TotalJugadores => Jugadores.Count;

        public override string ToString()
        {
            string resultado = $"\n╔════════════════════════════════════════╗\n";
            resultado += $"║ {Nombre,-36} ║\n";
            resultado += $"╠════════════════════════════════════════╣\n";
            resultado += $"║ 📍 Ciudad: {Ciudad,-29} ║\n";
            resultado += $"║ 🏟️  Estadio: {Estadio,-28} ║\n";
            resultado += $"║ 📅 Fundación: {AñoFundacion,-26} ║\n";
            resultado += $"║ 👥 Jugadores: {Jugadores.Count,-26} ║\n";
            resultado += $"╚════════════════════════════════════════╝\n";

            if (Jugadores.Any())
            {
                resultado += "\n📋 PLANTILLA DE JUGADORES:\n";
                resultado += "──────────────────────────\n";
                foreach (var j in Jugadores)
                {
                    resultado += j.ToString() + "\n";
                }
            }
            return resultado;
        }
    }

    /// <summary>
    /// CLASE PRINCIPAL - TorneoFutbolMapSet
    /// Aplicación para registro de equipos y jugadores
    /// Utiliza SortedDictionary (equivalente a TreeMap) y HashSet
    /// </summary>
    class Program
    {
        private static SortedDictionary<string, Equipo> equipos = new SortedDictionary<string, Equipo>();
        private static string nombreTorneo = "Torneo Apertura";
        private static int añoTorneo = 2026;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            Console.WriteLine("\n" + new string('═', 60));
            Console.WriteLine("           🏆 TORNEO DE FÚTBOL MAP-SET EN C# 🏆");
            Console.WriteLine("           " + nombreTorneo + " " + añoTorneo);
            Console.WriteLine(new string('═', 60));
            Console.WriteLine("📚 ESTRUCTURAS UTILIZADAS:");
            Console.WriteLine("   • SortedDictionary (equivalente a TreeMap): Equipos ordenados");
            Console.WriteLine("   • HashSet: Controla dorsales únicos por equipo");
            Console.WriteLine("   • List: Almacena jugadores por equipo");
            Console.WriteLine(new string('═', 60));
            
            MostrarMenu();
        }

        static void MostrarMenu()
        {
            int opcion;
            do
            {
                Console.WriteLine("\n🔷 MENÚ PRINCIPAL 🔷");
                Console.WriteLine("════════════════════");
                Console.WriteLine("1. 📝 Registrar nuevo equipo");
                Console.WriteLine("2. 👤 Registrar jugador");
                Console.WriteLine("3. 📋 Listar todos los equipos");
                Console.WriteLine("4. 🔍 Consultar equipo específico");
                Console.WriteLine("5. 👥 Ver todos los jugadores");
                Console.WriteLine("6. ❌ Eliminar jugador");
                Console.WriteLine("7. 📊 Reportería completa del torneo");
                Console.WriteLine("8. 🧪 Demostrar teoría de conjuntos");
                Console.WriteLine("9. 🚪 Salir");
                Console.Write("\n👉 Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1: RegistrarEquipo(); break;
                    case 2: RegistrarJugador(); break;
                    case 3: ListarEquipos(); break;
                    case 4: ConsultarEquipo(); break;
                    case 5: ListarTodosJugadores(); break;
                    case 6: EliminarJugador(); break;
                    case 7: ReporteriaCompleta(); break;
                    case 8: DemostrarConjuntos(); break;
                    case 9:
                        Console.WriteLine("\n✅ Gracias por usar el sistema. ¡Hasta pronto! 👋");
                        break;
                    default: Console.WriteLine("❌ Opción no válida. Intente de nuevo."); break;
                }
            } while (opcion != 9);
        }

        static void RegistrarEquipo()
        {
            Console.WriteLine("\n📝 REGISTRO DE NUEVO EQUIPO");
            Console.WriteLine("──────────────────────────");

            Console.Write("🏷️  Nombre del equipo: ");
            string nombre = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("❌ Error: El nombre no puede estar vacío.");
                return;
            }

            if (equipos.ContainsKey(nombre))
            {
                Console.WriteLine("❌ Error: Ya existe un equipo con ese nombre.");
                return;
            }

            Console.Write("📍 Ciudad: ");
            string ciudad = Console.ReadLine().Trim();

            Console.Write("🏟️  Estadio: ");
            string estadio = Console.ReadLine().Trim();

            Console.Write("📅 Año de fundación: ");
            if (!int.TryParse(Console.ReadLine().Trim(), out int año) || año < 1800 || año > 2026)
            {
                Console.WriteLine("❌ Error: Año no válido.");
                return;
            }

            Equipo nuevoEquipo = new Equipo(nombre, ciudad, estadio, año);
            equipos.Add(nombre, nuevoEquipo);
            Console.WriteLine($"✅ Equipo '{nombre}' registrado exitosamente.");
        }

        static void RegistrarJugador()
        {
            Console.WriteLine("\n👤 REGISTRO DE JUGADOR");
            Console.WriteLine("─────────────────────");

            if (!equipos.Any())
            {
                Console.WriteLine("❌ No hay equipos registrados. Primero registre un equipo.");
                return;
            }

            Console.Write("⚽ Nombre del equipo: ");
            string nombreEquipo = Console.ReadLine().Trim();

            if (!equipos.ContainsKey(nombreEquipo))
            {
                Console.WriteLine("❌ Error: El equipo no existe.");
                return;
            }

            Equipo equipo = equipos[nombreEquipo];

            Console.Write("🧑 Nombre del jugador: ");
            string nombreJugador = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(nombreJugador))
            {
                Console.WriteLine("❌ Error: El nombre no puede estar vacío.");
                return;
            }

            Console.Write("🔢 Dorsal (1-99): ");
            if (!int.TryParse(Console.ReadLine().Trim(), out int dorsal) || dorsal <= 0 || dorsal > 99)
            {
                Console.WriteLine("❌ Error: Dorsal inválido.");
                return;
            }

            Console.Write("⚽ Posición (POR/DEF/MED/DEL): ");
            string posicion = Console.ReadLine().Trim().ToUpper();

            string posicionCompleta = posicion switch
            {
                "POR" => "Portero",
                "DEF" => "Defensa",
                "MED" => "Mediocampista",
                "DEL" => "Delantero",
                _ => posicion
            };

            Console.Write("🎂 Edad: ");
            if (!int.TryParse(Console.ReadLine().Trim(), out int edad) || edad < 15 || edad > 50)
            {
                Console.WriteLine("❌ Error: Edad inválida.");
                return;
            }

            Jugador nuevoJugador = new Jugador(nombreJugador, dorsal, posicionCompleta, edad);

            if (equipo.AgregarJugador(nuevoJugador))
            {
                Console.WriteLine($"✅ Jugador registrado exitosamente en {nombreEquipo}.");
            }
            else
            {
                Console.WriteLine($"❌ Error: El dorsal {dorsal} ya está asignado en este equipo.");
                Console.WriteLine("   🔍 HashSet detectó dorsal duplicado.");
            }
        }

        static void ListarEquipos()
        {
            Console.WriteLine("\n🏆 LISTA DE EQUIPOS (Ordenados por SortedDictionary)");
            Console.WriteLine("════════════════════════════════════════════════════");

            if (!equipos.Any())
            {
                Console.WriteLine("📭 No hay equipos registrados.");
                return;
            }

            Console.WriteLine("\n📋 EQUIPOS EN ORDEN ALFABÉTICO:");
            int contador = 1;
            foreach (var kvp in equipos)
            {
                Console.WriteLine($"{contador++}. {kvp.Key,-20} | {kvp.Value.Ciudad,-15} | {kvp.Value.TotalJugadores} jugadores");
            }
            Console.WriteLine($"\n📊 Total de equipos: {equipos.Count}");
        }

        static void ConsultarEquipo()
        {
            Console.WriteLine("\n🔍 CONSULTAR EQUIPO");
            Console.WriteLine("──────────────────");

            if (!equipos.Any())
            {
                Console.WriteLine("📭 No hay equipos registrados.");
                return;
            }

            Console.Write("Ingrese el nombre del equipo: ");
            string nombreEquipo = Console.ReadLine().Trim();

            if (!equipos.ContainsKey(nombreEquipo))
            {
                Console.WriteLine("❌ Equipo no encontrado.");
                return;
            }

            Console.WriteLine(equipos[nombreEquipo]);
            Console.WriteLine("\n⏱️  Búsqueda realizada en tiempo O(log n) gracias al SortedDictionary.");
        }

        static void ListarTodosJugadores()
        {
            Console.WriteLine("\n👥 TODOS LOS JUGADORES DEL TORNEO");
            Console.WriteLine("═══════════════════════════════════");

            if (!equipos.Any())
            {
                Console.WriteLine("📭 No hay equipos registrados.");
                return;
            }

            int totalJugadores = 0;
            foreach (var equipo in equipos.Values)
            {
                Console.WriteLine($"\n⚽ {equipo.Nombre.ToUpper()} ({equipo.Ciudad})");
                Console.WriteLine("  " + new string('─', 40));

                if (!equipo.Jugadores.Any())
                {
                    Console.WriteLine("  (Sin jugadores)");
                }
                else
                {
                    foreach (var j in equipo.Jugadores)
                    {
                        Console.WriteLine("  " + j);
                        totalJugadores++;
                    }
                }
            }
            Console.WriteLine($"\n📊 TOTAL DE JUGADORES: {totalJugadores}");
        }

        static void EliminarJugador()
        {
            Console.WriteLine("\n❌ ELIMINAR JUGADOR");
            Console.WriteLine("──────────────────");

            if (!equipos.Any())
            {
                Console.WriteLine("📭 No hay equipos registrados.");
                return;
            }

            Console.Write("⚽ Nombre del equipo: ");
            string nombreEquipo = Console.ReadLine().Trim();

            if (!equipos.ContainsKey(nombreEquipo))
            {
                Console.WriteLine("❌ Error: El equipo no existe.");
                return;
            }

            Equipo equipo = equipos[nombreEquipo];

            if (!equipo.Jugadores.Any())
            {
                Console.WriteLine("📭 El equipo no tiene jugadores.");
                return;
            }

            Console.Write("🔢 Dorsal del jugador a eliminar: ");
            if (!int.TryParse(Console.ReadLine().Trim(), out int dorsal))
            {
                Console.WriteLine("❌ Error: Ingrese un número válido.");
                return;
            }

            if (equipo.EliminarJugador(dorsal))
            {
                Console.WriteLine($"✅ Jugador con dorsal {dorsal} eliminado.");
            }
            else
            {
                Console.WriteLine("❌ No se encontró jugador con ese dorsal.");
            }
        }

        static void ReporteriaCompleta()
        {
            Console.WriteLine("\n📊 REPORTERÍA COMPLETA DEL TORNEO");
            Console.WriteLine("═══════════════════════════════════");

            if (!equipos.Any())
            {
                Console.WriteLine("📭 No hay equipos registrados.");
                return;
            }

            // Estadísticas generales
            int totalEquipos = equipos.Count;
            int totalJugadores = 0;
            int equiposConJugadores = 0;
            int jugadoresJovenes = 0; // menores de 21
            int jugadoresVeteranos = 0; // mayores de 30

            Dictionary<string, int> posiciones = new Dictionary<string, int>();
            Dictionary<int, int> dorsalesUsados = new Dictionary<int, int>();

            foreach (var equipo in equipos.Values)
            {
                int numJugadores = equipo.Jugadores.Count;
                totalJugadores += numJugadores;

                if (numJugadores > 0)
                {
                    equiposConJugadores++;
                }

                foreach (var j in equipo.Jugadores)
                {
                    // Contar posiciones
                    if (posiciones.ContainsKey(j.Posicion))
                        posiciones[j.Posicion]++;
                    else
                        posiciones[j.Posicion] = 1;

                    // Contar edades
                    if (j.Edad < 21) jugadoresJovenes++;
                    if (j.Edad > 30) jugadoresVeteranos++;

                    // Dorsales
                    if (dorsalesUsados.ContainsKey(j.Dorsal))
                        dorsalesUsados[j.Dorsal]++;
                    else
                        dorsalesUsados[j.Dorsal] = 1;
                }
            }

            // Mostrar reporte
            Console.WriteLine("\n📈 ESTADÍSTICAS GENERALES:");
            Console.WriteLine($"   • Total de equipos: {totalEquipos}");
            Console.WriteLine($"   • Total de jugadores: {totalJugadores}");
            Console.WriteLine($"   • Equipos con jugadores: {equiposConJugadores}");
            Console.WriteLine($"   • Equipos sin jugadores: {totalEquipos - equiposConJugadores}");
            Console.WriteLine($"   • Promedio jugadores/equipo: {(totalEquipos > 0 ? (totalJugadores / (double)totalEquipos).ToString("F1") : "0")}");

            Console.WriteLine("\n🧑 DISTRIBUCIÓN POR EDAD:");
            Console.WriteLine($"   • Jugadores jóvenes (<21): {jugadoresJovenes}");
            Console.WriteLine($"   • Jugadores veteranos (>30): {jugadoresVeteranos}");
            Console.WriteLine($"   • Rango medio (21-30): {totalJugadores - jugadoresJovenes - jugadoresVeteranos}");

            if (posiciones.Any())
            {
                Console.WriteLine("\n⚽ DISTRIBUCIÓN POR POSICIONES:");
                foreach (var kvp in posiciones)
                {
                    double porcentaje = (kvp.Value * 100.0) / totalJugadores;
                    Console.WriteLine($"   • {kvp.Key,-15}: {kvp.Value} jugadores ({porcentaje:F1}%)");
                }
            }

            Console.WriteLine("\n📋 DETALLE DE EQUIPOS:");
            foreach (var equipo in equipos.Values)
            {
                Console.WriteLine($"\n   🏆 {equipo.Nombre} ({equipo.Ciudad})");
                Console.WriteLine($"      Jugadores: {equipo.TotalJugadores} | Estadio: {equipo.Estadio}");
            }
        }

        static void DemostrarConjuntos()
        {
            Console.WriteLine("\n🧪 DEMOSTRACIÓN DE TEORÍA DE CONJUNTOS EN C#");
            Console.WriteLine("════════════════════════════════════════════");

            Console.WriteLine("\n1️⃣  EJEMPLO DE HASHSET - Control de dorsales:");
            Console.WriteLine("   • Un HashSet NO permite elementos duplicados");
            Console.WriteLine("   • En nuestro programa, cada equipo tiene un HashSet<int>");
            Console.WriteLine("   • Cuando se registra un jugador, se verifica .Contains(dorsal)");
            Console.WriteLine("   • Si el dorsal ya existe, se rechaza el registro");

            Console.WriteLine("\n2️⃣  EJEMPLO DE SORTEDDICTIONARY - Almacenamiento de equipos:");
            Console.WriteLine("   • Un SortedDictionary almacena pares clave-valor ordenados");
            Console.WriteLine("   • Clave: Nombre del equipo (único)");
            Console.WriteLine("   • Valor: Objeto Equipo completo");
            Console.WriteLine("   • Mantiene las claves ordenadas automáticamente");

            // Demostración práctica
            Console.WriteLine("\n3️⃣  DEMOSTRACIÓN PRÁCTICA:");

            HashSet<int> conjuntoDemo = new HashSet<int>();
            Console.WriteLine("\n   📍 Creando HashSet de dorsales de ejemplo...");

            int[] dorsalesEjemplo = { 7, 10, 9, 7, 11, 10 };
            foreach (int d in dorsalesEjemplo)
            {
                bool añadido = conjuntoDemo.Add(d);
                Console.WriteLine($"      Intentando añadir dorsal {d}: {(añadido ? "✅ Añadido" : "❌ Rechazado (duplicado)")}");
            }

            Console.WriteLine($"\n   📍 HashSet final: [{string.Join(", ", conjuntoDemo)}]");
            Console.WriteLine($"   • Tamaño del HashSet: {conjuntoDemo.Count} (se rechazaron 2 duplicados)");

            Console.WriteLine("\n4️⃣  COMPLEJIDAD COMPUTACIONAL:");
            Console.WriteLine("   • HashSet: Operaciones O(1) - tiempo constante");
            Console.WriteLine("   • SortedDictionary: Búsqueda O(log n) - tiempo logarítmico");
            Console.WriteLine("   • SortedDictionary: Inserción O(log n) - tiempo logarítmico");
            Console.WriteLine("   • SortedDictionary: Recorrido O(n) - tiempo lineal");
        }
    }
}