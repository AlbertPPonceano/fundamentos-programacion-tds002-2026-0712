using System;

namespace SegundoParcial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            // Unidad 6: Ciclo do-while para mantener el menú activo
            do
            {
                MostrarMenu();
                if (!int.TryParse(Console.ReadLine() ?? "", out opcion))
                {
                    opcion = -1;
                }

                Console.WriteLine();

                // Unidad 5: Estructura de selección switch
                switch (opcion)
                {
                    case 1:
                        EjecutarEvaluadorAcademico();
                        break;
                    case 2:
                        EjecutarAnalizadorPrimos();
                        break;
                    case 3:
                        EjecutarFacturacionConDescuento();
                        break;
                    case 0:
                        Console.WriteLine("Finalizando sistema del Segundo Parcial. ¡Éxitos!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Seleccione un número entre 0 y 3.");
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                    Console.Clear();
                }

            } while (opcion != 0);
        }

        // ==========================================
        // UNIDAD 7: MÉTODOS MODULARES
        // ==========================================

        static void MostrarMenu()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("   SEGUNDO PARCIAL (U5 - U7) | RETO INTEGRADOR    ");
            Console.WriteLine("==================================================");
            Console.WriteLine("1. Evaluador Académico (Decisiones + Ciclos + Métodos)");
            Console.WriteLine("2. Analizador de Números Primos (Ciclo for + Retorno bool)");
            Console.WriteLine("3. Facturación con Descuento e ITBIS (do-while + Cálculos)");
            Console.WriteLine("0. Salir");
            Console.WriteLine("==================================================");
            Console.Write("Seleccione una opción: ");
        }

        // Módulo 1: Evalúa N calificaciones usando métodos de cálculo y clasificación
        static void EjecutarEvaluadorAcademico()
        {
            Console.WriteLine("--- MÓDULO 1: EVALUADOR ACADÉMICO ---");
            int cantidad = LeerEnteroPositivo("¿Cuántas calificaciones desea procesar?: ");

            double sumaNotas = 0;
            int aprobados = 0;
            int reprobados = 0;

            for (int i = 1; i <= cantidad; i++)
            {
                double nota = LeerNotaValida($"Ingrese la nota #{i} (0 - 100): ");
                char literal = ObtenerLiteral(nota);

                sumaNotas += nota;
                if (nota >= 70)
                    aprobados++;
                else
                    reprobados++;

                Console.WriteLine($" -> Nota: {nota:F2} | Literal: {literal} | Estado: {(nota >= 70 ? "Aprobado" : "Reprobado")}");
            }

            double promedio = CalcularPromedio(sumaNotas, cantidad);

            Console.WriteLine("\n--- RESUMEN ACADÉMICO ---");
            Console.WriteLine($"Total evaluados: {cantidad}");
            Console.WriteLine($"Promedio general: {promedio:F2} ({ObtenerLiteral(promedio)})");
            Console.WriteLine($"Aprobados: {aprobados} | Reprobados: {reprobados}");
        }

        // Módulo 2: Busca números primos hasta un límite N usando ciclo for y función booleana
        static void EjecutarAnalizadorPrimos()
        {
            Console.WriteLine("--- MÓDULO 2: ANALIZADOR DE NÚMEROS PRIMOS ---");
            int limite = LeerEnteroPositivo("Ingrese el número límite superior (mayor a 1): ");

            int contadorPrimos = 0;
            int sumaPrimos = 0;

            Console.Write($"Números primos entre 2 y {limite}: ");
            for (int num = 2; num <= limite; num++)
            {
                if (EsPrimo(num))
                {
                    Console.Write($"{num} ");
                    contadorPrimos++;
                    sumaPrimos += num;
                }
            }

            Console.WriteLine($"\n\nCantidad de primos encontrados: {contadorPrimos}");
            Console.WriteLine($"Suma acumulada de los primos: {sumaPrimos}");
        }

        // Módulo 3: Caja con descuento por volumen e ITBIS
        static void EjecutarFacturacionConDescuento()
        {
            Console.WriteLine("--- MÓDULO 3: FACTURACIÓN CON DESCUENTO ---");
            Console.WriteLine("Ingrese el precio de cada artículo (Escriba 0 para finalizar):\n");

            double subtotal = 0;
            int articulos = 0;
            double precio;

            do
            {
                Console.Write($"Precio artículo #{articulos + 1} (RD$): ");
                if (double.TryParse(Console.ReadLine() ?? "", out precio) && precio > 0)
                {
                    subtotal += precio;
                    articulos++;
                }
                else if (precio < 0)
                {
                    Console.WriteLine("El precio no puede ser negativo.");
                }
            } while (precio != 0);

            double porcentajeDescuento = ObtenerPorcentajeDescuento(subtotal);
            double montoDescuento = subtotal * porcentajeDescuento;
            double subtotalConDescuento = subtotal - montoDescuento;
            double itbis = subtotalConDescuento * 0.18;
            double totalPagar = subtotalConDescuento + itbis;

            Console.WriteLine("\n--- DETALLE DE FACTURA ---");
            Console.WriteLine($"Artículos comprados:      {articulos}");
            Console.WriteLine($"Subtotal bruto:           RD$ {subtotal:N2}");
            Console.WriteLine($"Descuento ({porcentajeDescuento * 100:F0}%):          RD$ {montoDescuento:N2}");
            Console.WriteLine($"ITBIS (18%):              RD$ {itbis:N2}");
            Console.WriteLine($"TOTAL A PAGAR:            RD$ {totalPagar:N2}");
        }

        // ==========================================
        // FUNCIONES AUXILIARES (RETORNO Y VALIDACIÓN)
        // ==========================================

        static char ObtenerLiteral(double nota)
        {
            if (nota >= 90) return 'A';
            else if (nota >= 80) return 'B';
            else if (nota >= 70) return 'C';
            else return 'F';
        }

        static double CalcularPromedio(double suma, int cantidad)
        {
            return cantidad > 0 ? suma / cantidad : 0;
        }

        static bool EsPrimo(int numero)
        {
            if (numero < 2) return false;
            for (int i = 2; i <= Math.Sqrt(numero); i++)
            {
                if (numero % i == 0)
                    return false;
            }
            return true;
        }

        static double ObtenerPorcentajeDescuento(double subtotal)
        {
            if (subtotal >= 5000) return 0.15;      // 15% de descuento
            else if (subtotal >= 2000) return 0.10; // 10% de descuento
            else if (subtotal >= 1000) return 0.05; // 5% de descuento
            else return 0.0;
        }

        static int LeerEnteroPositivo(string mensaje)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine() ?? "", out valor) && valor > 0)
                    return valor;
                Console.WriteLine("Entrada inválida. Debe ingresar un entero mayor a 0.");
            }
        }

        static double LeerNotaValida(string mensaje)
        {
            double nota;
            while (true)
            {
                Console.Write(mensaje);
                if (double.TryParse(Console.ReadLine() ?? "", out nota) && nota >= 0 && nota <= 100)
                    return nota;
                Console.WriteLine("Nota inválida. Ingrese un valor entre 0 y 100.");
            }
        }
    }
}