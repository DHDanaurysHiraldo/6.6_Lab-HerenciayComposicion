# Laboratorio 6.6 — Herencia y Composición

Sistema sencillo de gestión de empleados en C# que aplica **herencia**, **colecciones** y **polimorfismo**, como parte del **Programa FullStack .NET Cloud Developer** (Semana 6 — Programación Orientada a Objetos II).

## Objetivo

Aplicar relaciones entre clases mediante un sistema de gestión de empleados: una clase base `Empleado`, una clase derivada `Desarrollador` y un `Departamento` que contiene una colección de empleados.

## Requerimientos

| # | Requerimiento | Implementación |
|---|---|---|
| 1 | Crear una clase `Empleado` con `Id`, `Nombre` y `SalarioBase` | `Modelos/Empleado.cs` |
| 2 | Crear una clase `Desarrollador` que herede de `Empleado` | `class Desarrollador : Empleado` |
| 3 | Agregar la propiedad `LenguajePrincipal` | `Desarrollador.LenguajePrincipal` |
| 4 | Utilizar `base` para invocar el constructor de la clase padre | `: base(id, nombre, salarioBase)` |
| 5 | Crear una clase `Departamento` | `Modelos/Departamento.cs` |
| 6 | Agregar una colección de empleados al departamento | Campo `private readonly List<Empleado> _empleados`, creado en el constructor |
| 7 | Implementar un método para listar los empleados registrados | `ObtenerEmpleados()`, que devuelve `IReadOnlyList<Empleado>` |
| 8 | Crear al menos tres objetos y demostrar su funcionamiento | `Program.cs`: un `Empleado` y dos `Desarrollador` agregados y listados |

## Diagrama de clases

```mermaid
classDiagram
    direction LR

    class Empleado {
        +string Id
        +string Nombre
        +decimal SalarioBase
        +Empleado(string id, string nombre, decimal salarioBase)
        +ObtenerDetalle() string
    }

    class Desarrollador {
        +string LenguajePrincipal
        +Desarrollador(string id, string nombre, decimal salarioBase, string lenguajePrincipal)
        +ObtenerDetalle() string
    }

    class Departamento {
        +string Nombre
        -List~Empleado~ _empleados
        +Departamento(string nombre)
        +Agregar(Empleado empleado) void
        +ObtenerEmpleados() IReadOnlyList~Empleado~
    }

    Empleado <|-- Desarrollador : hereda
    Departamento "1" o-- "0..*" Empleado : contiene
```

| Notación | Significado |
|---|---|
| Triángulo hueco (`Desarrollador` → `Empleado`) | Herencia |
| Rombo vacío del lado de `Departamento` | Agregación: un departamento contiene de 0 a muchos empleados |
| `+` / `-` | `public` / `private` |

También disponible como imagen en [`docs/diagrama.png`](docs/diagrama.png).

## Relaciones implementadas

### Herencia: `Desarrollador` → `Empleado`
Un desarrollador **es un** empleado: tiene un id, un nombre y un salario base, y además un lenguaje principal. `Desarrollador` no vuelve a declarar los datos de `Empleado`, sino que los hereda, y su constructor delega su inicialización en el constructor de la clase padre mediante `base(id, nombre, salarioBase)`. En su propio cuerpo solo asigna lo que le es exclusivo: `LenguajePrincipal`.

### Colección: `Departamento` contiene empleados
Un departamento **tiene** empleados. La colección es un campo `private readonly` que el departamento crea en su constructor, por lo que ninguna otra clase puede reemplazarla. Los empleados solo se agregan a través del método `Agregar`, que rechaza valores nulos, y `ObtenerEmpleados()` devuelve una vista de **solo lectura** (`AsReadOnly()`): quien la recibe puede recorrerla y contarla, pero no modificarla.

> **Composición o agregación.** La colección en sí forma parte del departamento: nace con él y nadie más la posee. Sin embargo, los empleados se crean fuera del departamento y existen independientemente de él, por lo que, en notación UML estricta, la relación entre `Departamento` y `Empleado` es de **agregación** (rombo vacío) y no de composición (rombo relleno).

### Polimorfismo: `ObtenerDetalle()`
`Empleado` declara el método `ObtenerDetalle()` como `virtual`, y `Desarrollador` lo redefine con `override`, reutilizando la versión de la clase padre mediante `base.ObtenerDetalle()` y agregando su lenguaje. Como la colección es de tipo `Empleado`, puede guardar empleados y desarrolladores a la vez; al recorrerla, la misma llamada `ObtenerDetalle()` ejecuta la versión correspondiente a cada objeto, sin que `Program` necesite preguntar su tipo.

## Encapsulamiento

| Miembro | Acceso |
|---|---|
| `Empleado.Id` | Solo lectura (`{ get; }`): no cambia después de crearse |
| `Nombre`, `SalarioBase`, `LenguajePrincipal` | Lectura pública, escritura privada (`{ get; private set; }`) |
| `Departamento._empleados` | Campo `private readonly`: solo se modifica mediante `Agregar` |
| `Departamento.ObtenerEmpleados()` | Devuelve `IReadOnlyList<Empleado>` (vista de solo lectura) |

## Ejecución

`Program.cs` crea el departamento **Tecnología**, un empleado y dos desarrolladores, los agrega al departamento y los lista.

```
 - - - 6.6 Laboratorio Herencia y Composición - - -
Nombre del Departamento: Tecnología
No. de empleados: 3

63 | Juan Ulises | RD$ 48,000.00
128 | Danaurys Hiraldo | RD$ 80,000.00 | Lenguaje: C#
96 | Manuel Titin | RD$ 86,000.00 | Lenguaje: Java
```

Los tres objetos se listan con la misma línea de código, y solo los desarrolladores muestran su lenguaje: es el efecto del polimorfismo. El orden corresponde al orden en que fueron agregados al departamento.

![Ejecución del laboratorio](docs/evidencias/ejecucion.png)

## Estructura del proyecto

```
├── Modelos/
│   ├── Empleado.cs                # Clase base
│   ├── Desarrollador.cs           # Hereda de Empleado
│   └── Departamento.cs            # Contiene la colección de empleados
├── docs/
│   ├── diagrama.png               # Diagrama de clases
│   └── evidencias/
│       └── ejecucion.png          # Captura de la ejecución
├── Program.cs                     # Demostración
├── 6-6_Lab-HerenciayComposicion.csproj
└── 6-6_Lab-HerenciayComposicion.slnx
```

## Cómo ejecutar

Requisito: [.NET SDK 10](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/DHDanaurysHiraldo/6.6_Lab-HerenciayComposicion.git
cd 6.6_Lab-HerenciayComposicion
dotnet run
```

## Autor

**DHDanaurysHiraldo** — [GitHub](https://github.com/DHDanaurysHiraldo)
