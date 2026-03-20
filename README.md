# SGCM
Sistema de Gestión de Citas Médicas
# SGCM — Sistema de Gestión de Citas Médicas

Aplicación de escritorio desarrollada en C# con WPF para la gestión integral de consultorios médicos. Cubre el ciclo completo de atención: registro de pacientes → programación de citas → historial clínico → facturación.

> "Del turno al ticket, todo en un solo sistema."

---

## Stack tecnológico

| Componente | Tecnología |
|---|---|
| Lenguaje | C# (.NET Framework) |
| Interfaz gráfica | WPF (Windows Presentation Foundation) |
| Base de datos | SQL Server Express |
| Acceso a datos | ADO.NET (SqlConnection / SqlCommand) |
| Autenticación BD | Integrated Security (Windows Auth) |

---

## Arquitectura

El sistema implementa una arquitectura en **3 capas** sobre un modelo **cliente-servidor**:

```
Capa de Presentación  →  Vistas WPF (XAML + code-behind)
Capa de Negocio       →  Servicios (reglas de negocio y validaciones)
Capa de Datos         →  Repositorios (ADO.NET) + Modelos
```

**Regla fundamental:** las Vistas nunca acceden a los Repositorios directamente. Toda operación pasa por un Servicio.

---

## Módulos

| Módulo | Descripción |
|---|---|
| Gestión de Pacientes | ABM con baja lógica. Distingue pacientes particulares de afiliados a obra social. |
| Gestión de Médicos | ABM con matrícula única y tarifa particular por médico. |
| Gestión de Citas | Programación de turnos con validación de horarios y estados (Pendiente → Realizada / Cancelada). |
| Obras Sociales | ABM con tarifa de consulta propia por obra social. |
| Facturación | Generación de facturas con cálculo automático de tarifa según cobertura del paciente. |
| Historial Médico | Registro de diagnóstico, tratamiento y observaciones por consulta. |
| Usuarios y Roles | Control de acceso con tres roles: Administrador, Recepcionista y Médico. |

---

## Roles del sistema

| Rol | Acceso |
|---|---|
| Administrador | Acceso completo a todos los módulos |
| Recepcionista | Pacientes, Citas, Obras Sociales, Facturación |
| Médico | Sus citas del día e Historial Médico |

---

## Lógica de facturación

La regla central del sistema determina el monto a cobrar según el tipo de paciente:

- **Paciente particular** (`IdObraSocial == null`) → se aplica la `TarifaParticular` del médico
- **Paciente con obra social** → se aplica la `TarifaConsulta` de la obra social

---

## Base de datos

8 tablas relacionales en SQL Server Express:

```
Pacientes ──────── ObrasSociales
Medicos ─────────── Especialidades
Citas ──────────── Pacientes + Medicos
Facturas ────────── Citas (relación 1:1)
HistorialMedico ─── Citas (relación 1:1)
Usuarios ────────── Medicos (vínculo opcional por rol)
```

Todas las eliminaciones son **bajas lógicas** (`Activo = 0`) — ningún registro se borra físicamente de la base de datos.

---

## Requisitos

- Windows con .NET Framework instalado
- SQL Server Express con la base de datos `SGCM` configurada
- Acceso al servidor `Cc-nta-Software\SQLEXPRESS` (o modificar la cadena de conexión en `DatabaseConnection.cs`)

---

## Cadena de conexión

```csharp
// DatabaseConnection.cs
Server=Cc-nta-Software\SQLEXPRESS;Database=SGCM;Integrated Security=True;
```

Para usar en otro entorno, modificar el valor de `CadenaConexion` en `DatabaseConnection.cs`.

---

## Autora

**Cynthia Ortiz**  
Tecnicatura Superior en Desarrollo de Software  
Programación II — Prof. Eduardo Albertus