
# 📂 Sistema de Mesa de Partes

![C#](https://img.shields.io/badge/Lenguaje-C%23-512BD4)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Windows Forms](https://img.shields.io/badge/Interfaz-Windows%20Forms-blue)
![JSON](https://img.shields.io/badge/Almacenamiento-JSON-orange)
![UPN](https://img.shields.io/badge/Universidad-UPN-yellow)

## 📖 Descripción del proyecto

Sistema de escritorio desarrollado en C# utilizando Windows Forms,
orientado a la gestión y administración de expedientes de una mesa
de partes.

El programa permite registrar, consultar, modificar, eliminar y
organizar expedientes, facilitando el manejo de información y
reduciendo la dependencia de registros manuales.

Este proyecto fue desarrollado como parte del curso de Fundamentos
de Programación de la Universidad Privada del Norte (UPN).

## 🎯 Objetivos

- Automatizar el registro y gestión de expedientes.
- Facilitar la búsqueda y organización de información.
- Garantizar la persistencia de los registros mediante archivos JSON.
- Aplicar los conceptos fundamentales de programación.
- Fomentar el desarrollo colaborativo mediante Git y GitHub.

## 🚀 Funcionalidades

- Registro de nuevos expedientes.
- Generación de códigos de identificación.
- Validación de nombres y DNI.
- Búsqueda iterativa y recursiva.
- Visualización de todos los expedientes.
- Ordenamiento alfabético mediante el algoritmo burbuja.
- Edición de expedientes.
- Eliminación de expedientes con confirmación.
- Resumen mediante arreglos paralelos.
- Estadísticas mediante matrices bidimensionales.
- Almacenamiento y recuperación de datos mediante JSON.
- Manejo de excepciones y protección de archivos.

## 🛠️ Tecnologías utilizadas

| Tecnología | Aplicación |
|---|---|
| C# | Lenguaje de programación |
| .NET 10 | Plataforma de desarrollo |
| Windows Forms | Interfaz gráfica |
| JSON | Persistencia de datos |
| Visual Studio | Entorno de desarrollo |
| Git | Control de versiones |
| GitHub | Desarrollo colaborativo |

## 📚 Temas académicos aplicados

El proyecto integra los siete temas del curso de Fundamentos
de Programación.

| Tema | Aplicación en el sistema |
|---|---|
| 1. Control de versiones y estructuras fundamentales | Git, GitHub, variables, condicionales y ciclos |
| 2. Funciones y modularidad | Métodos, parámetros, retornos y parámetros out |
| 3. Arreglos y procesamiento de datos lineales | Listas, matrices, búsqueda y ordenamiento burbuja |
| 4. Cadenas y arreglos paralelos | Validación de texto y resumen de expedientes |
| 5. Persistencia de datos | Lectura y escritura de archivos JSON |
| 6. Programación modular | Organización en clases y reutilización de código |
| 7. Recursividad | Búsqueda recursiva de expedientes |

## 📁 Estructura del proyecto

```text
Mesa-de-Partes/
│
├── Forms/
│   └── Form1.cs
│
├── Models/
│   └── Expediente.cs
│
├── Services/
│   ├── ArchivoJson.cs
│   ├── ExpedienteService.cs
│   └── Validador.cs
│
├── Program.cs
├── SistemaExpedientes.csproj
├── .gitignore
└── README.md
```

## 🧩 Arquitectura del sistema

```mermaid
flowchart TD
    A[Usuario] --> B[Form1 - Interfaz gráfica]
    B --> C[ExpedienteService]
    B --> D[Validador]
    C --> E[Modelo Expediente]
    C --> F[ArchivoJson]
    F --> G[(Archivo JSON)]
```

### Componentes principales

- **Form1:** interfaz gráfica e interacción con el usuario.
- **Expediente:** modelo que representa los datos de un expediente.
- **ExpedienteService:** lógica de negocio, búsqueda, ordenamiento,
  edición, eliminación y estadísticas.
- **Validador:** validación y procesamiento de datos de entrada.
- **ArchivoJson:** almacenamiento y recuperación de información.
- **Program:** punto de entrada de la aplicación.

## 💻 Requisitos de instalación

- Sistema operativo Windows.
- Visual Studio compatible con .NET 10.
- SDK de .NET 10.
- Carga de trabajo Desarrollo de escritorio de .NET.
- Git.

## ⚙️ Instalación y ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/carlosenrique130792-pixel/Mesa-de-Partes.git
```

### 2. Acceder al proyecto

```bash
cd Mesa-de-Partes
```

### 3. Abrir en Visual Studio

Abrir el archivo:

```text
SistemaExpedientes.csproj
```

### 4. Compilar y ejecutar

Presionar `Ctrl + Shift + B` para compilar y `F5` para ejecutar.

## 🖥️ Manual básico de usuario

| Botón | Función |
|---|---|
| Registrar | Registra un nuevo expediente |
| Limpiar | Limpia los campos del formulario |
| Buscar | Busca un expediente mediante su código |
| Ver Todos | Muestra todos los registros |
| Ordenar A-Z | Ordena los expedientes por nombre |
| Resumen | Muestra códigos y nombres mediante arreglos paralelos |
| Editar | Modifica un expediente existente |
| Eliminar | Elimina un expediente previa confirmación |
| Estadísticas | Presenta información agrupada de los expedientes |

## 📸 Capturas del sistema

<!-- Agregar aquí las capturas reales del programa -->

## 🧪 Pruebas del sistema

El plan de pruebas contempla los siguientes escenarios:

- Registro correcto de expedientes.
- Validación de campos obligatorios.
- Validación de DNI.
- Búsqueda de códigos existentes e inexistentes.
- Ordenamiento alfabético.
- Edición y eliminación de registros.
- Funcionamiento de arreglos paralelos.
- Procesamiento de matrices bidimensionales.
- Persistencia de información.
- Recuperación de registros después de reiniciar.
- Manejo de archivos JSON inválidos.

## 🔮 Mejoras futuras

- Incorporación de una base de datos.
- Implementación de inicio de sesión.
- Gestión de roles y permisos.
- Exportación de reportes a Excel y PDF.
- Seguimiento del estado de los expedientes.
- Mejoras en el diseño de la interfaz gráfica.

## 🎓 Información académica

- **Universidad:** Universidad Privada del Norte (UPN).
- **Facultad:** Ingeniería.
- **Carrera:** Ingeniería de Sistemas Computacionales.
- **Curso:** Fundamentos de Programación.
- **Código del curso:** CIIN1205P.
- **Docente:** Ronny Frank Lagos Povis.
- **Periodo académico:** 2026-2.
- **Modalidad del proyecto:** Trabajo grupal.

## 👥 Integrantes

- Nombre del integrante 1
- Nombre del integrante 2
- Nombre del integrante 3
- Nombre del integrante 4

## 📌 Estado del proyecto

Proyecto académico desarrollado para aplicar los conocimientos
adquiridos durante el curso de Fundamentos de Programación.

## 📄 Uso del proyecto

Proyecto desarrollado con fines educativos.

---

Desarrollado por estudiantes de Ingeniería de Sistemas
Computacionales — UPN | 2026
