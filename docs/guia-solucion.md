# Guía de la Solución (.sln) en .NET

Este documento explica qué es un archivo de solución en .NET (`utel-dotnet.sln`), cómo crearlo desde cero y los comandos principales para administrarlo en un repositorio con múltiples proyectos/ejercicios.

## ¿Qué es una solución (`.sln`)?

En el ecosistema .NET, un archivo `.sln` (Solution) es un **contenedor lógico o índice maestro**. 

* **No contiene código fuente** ni compila por sí solo.
* **No dicta el orden de carpetas** en el disco (es un mapa virtual de rutas).
* **Su función principal** es agrupar múltiples proyectos independientes (`*.csproj`) bajo un mismo paraguas para que:
  1. **VS Code (`C# Dev Kit`)** los muestre juntos en el *Solution Explorer*.
  2. Puedas **compilar todo el repositorio** de una sola vez (`dotnet build`).
  3. Puedas **restaurar dependencias** globalmente (`dotnet restore`).
  4. Puedas **referenciar un proyecto desde otro** de forma ordenada (por ejemplo, una API usando una librería de utilidades).

## Como crear una solución desde cero?

Siempre ejecuta estos comandos desde la **raíz de tu repositorio** (`utel-dotnet/`).

### Crear el archivo `.sln`
```bash
dotnet new sln -n utel-dotnet
```
---
### Añadir un proyecto a lsolucion
```bash
dotnet sln add src/01-fundamentos/01-hola-mundo/01-hola-mundo.csproj
```

### Quitar un proyecto de la solucion
```bash
dotnet sln remove src/01-fundamentos/01-hola-consola/01-hola-consola.csproj
```

### Listar proyectos
```bash
dotnet sln list
```
