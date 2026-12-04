# 🛒 TiendaWebGRPC

Sistema distribuido para la gestión de productos y ventas desarrollado con arquitectura basada en microservicios **gRPC**, una **API REST** intermedia en .NET y una interfaz web en **React + TypeScript**.

---

## 📁 Estructura del Proyecto

El repositorio contiene 4 proyectos independientes organizados en una única solución:

* **`ProductoGrpc`**: Servicio gRPC en .NET encargado de la lógica y acceso a datos de productos.
* **`VentasGrpc`**: Servicio gRPC en .NET encargado de la gestión y registro de ventas.
* **`TiendaWebApi`**: API REST (.NET) que actúa como puerta de enlace (*gateway*) consumiendo los servicios gRPC y exponiendo endpoints HTTP para el frontend.
* **`TiendaWeb`**: Aplicación cliente desarrollada en React + TypeScript + Vite.

---

## 🛠️ Requisitos Previos

* [.NET SDK](https://microsoft.com) (compatible con la versión del proyecto)
* [Node.js](https://nodejs.org) (v18 o superior)
* SQL Server (o el motor configurado en los scripts `.sql`)
* Visual Studio 2022 / VS Code

---

## 🚀 Guía de Instalación y Ejecución

### 1. Clonar el repositorio
```bash
git clone https://github.com/JhosepCampos/Proyecto--gRPC
cd TiendaWebGRPC
```

### 2. Configurar la Base de Datos
Ejecuta los scripts SQL incluidos en los servicios gRPC en tu gestor de base de datos y verifica las cadenas de conexión en los archivos `appsettings.json` o `ConexionBD.cs` de cada servicio:
* `ProductoGrpc/Data/TiendaBD.sql`
* `VentasGrpc/Data/BaseDatos.sql`

### 3. Ejecutar los Servicios Backend (.NET)
Abre y ejecuta los 3 proyectos en Visual Studio (al compilar, el IDE restaurará automáticamente los paquetes NuGet). **Se recomienda iniciarlos en el siguiente orden:**

1. **`ProductoGrpc`** (Servicio gRPC de Productos)
2. **`VentasGrpc`** (Servicio gRPC de Ventas)
3. **`TiendaWebApi`** (API REST)

*(También puedes ejecutarlos desde la terminal dentro de cada carpeta usando `dotnet run`).*

### 4. Ejecutar el Frontend (`TiendaWeb`)
Abre una terminal dentro de la carpeta `TiendaWeb`, instala las dependencias de Node y levanta el servidor de desarrollo:

```bash
cd TiendaWeb
npm install
npm run dev
```

Una vez iniciado, abre en tu navegador la URL local que te indique Vite (por defecto `http://localhost:5173`).
