# Evaluación 06 — Sistema Bancario y Gestión Financiera (RD$)

**Asignatura:** TDS-002 Fundamentos de Programación  
**Docente:** Cristian E. Sánchez Ramírez  
**Período:** Sep-Dic 2026  

## Integrantes del Equipo

- **Anthony Gabriel Peña Herrera** — Matrícula: `2026-0712`
- **Dayan Yeneve Reyes Sanchez** — Matrícula: `2026-1515`
- **Richard Eduardo Damaso Batista** — Matrícula: `2026-1539`
- **Albert Adrian Peña Ponceano** — Matrícula: `2026-0769`

## Descripción del Proyecto

Sistema de consola desarrollado en C# (.NET 10) enfocado en la gestión financiera personal en República Dominicana. Permite controlar el balance de cuenta en pesos dominicanos (`RD$`), convertir remesas recibidas en dólares (`USD` a `RD$`), validar retiros con alertas de presupuesto bajo y simular tablas de cuotas mensuales para préstamos bancarios.

### División de Módulos
1. **Menú Principal y Consulta de Balance (Anthony Gabriel Peña Herrera):** Control de flujo con `do-while` + `switch`, validación de entradas con `TryParse` y diagnóstico de estado de cuenta.
2. **Depósitos y Conversión de Remesas (Dayan Yeneve Reyes Sanchez):** Método `CalcularNuevoSaldoDeposito` con parámetros y `return` aplicando tasa de cambio vigente.
3. **Retiros y Alerta de Presupuesto (Richard Eduardo Damaso Batista):** Método `CalcularNuevoSaldoRetiro` con estructuras `if` para control de sobregiros y alertas de saldo mínimo.
4. **Simulador de Cuotas de Préstamo (Albert Adrian Peña Ponceano):** Método `SimularCuotasPrestamo` utilizando ciclo `for` y formato tabular alineado.

## Ejecución

Desde la raíz del repositorio ejecutar:

```bash
dotnet run --project Evaluacion06