 
# 🚀 Prueba Técnica - Backend (.NET)

## 📌 Descripción

Este proyecto corresponde al desarrollo de una API REST construida en .NET, como parte de una prueba técnica. La aplicación permite la gestión de información y se encuentra estructurada bajo una arquitectura por capas.

---

## 🏗️ Arquitectura

El proyecto está organizado en las siguientes capas:

* **Application**: Lógica de negocio y casos de uso
* **Domain**: Entidades del dominio
* **Persistence**: Acceso a datos
* **WebApi**: Exposición de endpoints

---

## ⚙️ Tecnologías utilizadas

* .NET
* Entity Framework (si aplica)
* SQL Server / MySQL
* Arquitectura por capas

---

## 🗄️ Base de datos

El proyecto incluye un script SQL para la creación de la base de datos:

📂 `scriptInterRapidisimo.sql`

---

## ▶️ Ejecución del proyecto

### 1. Clonar repositorio

```bash
git clone https://github.com/TU-USUARIO/prueba-tecnica-backend.git
```

### 2. Restaurar dependencias

```bash
dotnet restore
```

### 3. Configurar base de datos

* Ejecutar el script SQL incluido
* Configurar la cadena de conexión en `appsettings.json`

### 4. Ejecutar la API

```bash
dotnet run
```

---

## 🔐 Notas adicionales

* Verificar que la base de datos esté activa
* Revisar configuración de puertos en `launchSettings.json`

---

## 👨‍💻 Autor

Alexander Cuellar
