# 14-ProyectoFinal — Sistema Integral de Inventario y Facturación (RD$)

**Asignatura:** TDS-002 Fundamentos de Programación  
**Docente:** Cristian E. Sánchez Ramírez  
**Período:** Sep-Dic 2026  

## Integrantes del Equipo (Grupo 5)
- **Anthony Gabriel Peña Herrera** — Matrícula: `2026-0712` (Menú principal, búsqueda/filtros y persistencia en archivo)
- **Dayan Yeneve Reyes Sanchez** — Matrícula: `2026-1515` (Registro y reabastecimiento de productos)
- **Richard Eduardo Damaso Batista** — Matrícula: `2026-1539` (Facturación, descuentos por volumen e ITBIS)
- **Albert Adrian Peña Ponceano** — Matrícula: `2026-0769` (Reporte estadístico y alertas de stock crítico)

## Descripción Técnica
Aplicación de consola desarrollada en C# (.NET 10) que administra el catálogo, stock y facturación de una tienda tecnológica en pesos dominicanos (`RD$`). Integra clases (`Producto`), colecciones dinámicas (`List<Producto>`), almacenamiento persistente (`inventario.txt`), operador ternario, ciclos `for` / `foreach` / `do-while`, métodos modulares con parámetros y `return`, y validación segura con `TryParse`.

## Ejecución
```bash
dotnet run --project 14-ProyectoFinal
```