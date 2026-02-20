# IZUMU Clientes — Prueba Técnica

## 📌 Descripción

Aplicación web desarrollada en .NET que permite administrar clientes de planes de medicina prepagada.

Incluye:

* Base de datos SQL Server
* API REST (.NET)
* Aplicación Web MVC
* CRUD completo de clientes
* Validaciones de negocio
* Pruebas unitarias

---

## 🛠 Tecnologías usadas

* .NET 10 *Se trato de instalar las versiones indicadas en la pruebas 6/8 pero no fue posible, la 6 fue descontinuada y la 8 no se dejo descargar*
* Entity Framework Core
* SQL Server Express
* ASP.NET MVC
* xUnit (pruebas)

---

## 🗄 Base de datos

Ejecutar script:

```
Ejecutar scripts en orden:

database/01_CreateDatabase.sql
database/02_Tables.sql
database/03_Inserts.sql
```

Esto crea:

* Base de datos
* Tablas
* Relaciones

---

## ▶ Cómo ejecutar el proyecto

### 1️⃣ Clonar repositorio

```
git clone URL_DEL_REPO
```

---

### 2️⃣ Configurar conexión DB

Editar archivo:

```
IZUMU.Clientes.Api/appsettings.json
```

Cambiar:

```
Server=.\SQLEXPRESS;
```

si tu instancia es distinta.

---

### 3️⃣ Ejecutar API

Seleccionar proyecto startup:

```
IZUMU.Clientes.Api
```

Ejecutar:

```
Ctrl + F5
```

Swagger disponible en:

```
https://localhost:xxxx/swagger
```

---

### 4️⃣ Ejecutar Web

Seleccionar proyecto startup:

```
IZUMU.Clientes.Web
```

Ejecutar:

```
Ctrl + F5
```

Abrir:

```
https://localhost:xxxx/Clientes
```

---

## ✔ Validaciones implementadas

* No permite clientes duplicados
* Validación formato email
* Confirmación al eliminar
* Mensajes de éxito y error
* Fecha con selector calendario

---

## 🧪 Pruebas unitarias

Proyecto:

```
IZUMU.Clientes.Tests
```

Ejecutar:

```
Test → Run All Tests
```

---

##  Autor

Prueba técnica desarrollada por:
**[Francisco ospina]**

---


