# Sistema Bancario Inteligente — C# .NET 8 / Windows Forms

## Arquitectura (6 capas)

```
SistemaBancario/
├── CapaEntidad/          → Clases de dominio, excepciones, interfaces
├── Utilidades/           → Validador (módulo-10), Logger asíncrono
├── CapaDatos/            → ManejadorJson + Repositorios (persistencia JSON)
├── CapaNegocio/          → Servicios: Cliente, Cuenta, Crédito, Reporte
├── CapaPresentacion/     → Windows Forms (8 formularios)
├── CapaPruebas/          → 20 pruebas unitarias MSTest
├── Archivos/             → clientes.json, cuentas.json, transacciones.json,
│                           creditos.json, errores.log, operaciones.log
└── Reportes/             → CSV y TXT exportados
```

## Cómo abrir en Visual Studio 2022

1. Abrir `SistemaBancario.sln` con Visual Studio 2022 (versión 17.8+)
2. Restaurar paquetes NuGet: clic derecho en solución → **Restaurar paquetes NuGet**
3. Establecer `CapaPresentacion` como proyecto de inicio
4. Presionar **F5** para compilar y ejecutar

## Primer uso — Asignación automática de rol

| Registro     | Rol asignado      | Acceso                                            |
|-------------|-------------------|---------------------------------------------------|
| 1.° cliente | **Administrador** | Todos los módulos: gestión, aprobaciones, reportes |
| 2.° en adelante | **Cliente** | Cuentas propias, transacciones, solicitar créditos |

No hay selección manual de rol. El sistema lo decide internamente al registrarse.

## Módulos disponibles

### Para cualquier cliente
- **Mis Cuentas** — Abrir cuenta (Ahorros / Corriente / Empresarial), consultar saldo e interés
- **Transacciones** — Depósito, retiro, transferencia, historial
- **Mis Créditos** — Solicitar crédito (Personal / Hipotecario / Empresarial) con simulación de cuota

### Solo Administrador
- **Gestión de Clientes** — Ver, modificar, eliminar clientes
- **Aprobar Créditos** — Aprobar o rechazar solicitudes pendientes
- **Reportes** — Cuentas con mayor saldo, clientes con más movimientos, créditos pendientes → exportar CSV / TXT

## Reglas financieras implementadas

| Tipo de cuenta  | Comisión por tx | Interés mensual | Sobregiro |
|----------------|-----------------|-----------------|-----------|
| Ahorros        | 0%              | 3% sobre saldo  | No        |
| Corriente      | 0.5%            | 0%              | $500      |
| Empresarial    | 1%              | 1% sobre saldo  | No        |

Créditos: amortización francesa (cuota fija). Tasas por defecto:
- Personal: 15% anual
- Hipotecario: 9% anual
- Empresarial: 12% anual

## Pruebas unitarias

Ejecutar desde Visual Studio: **Test → Ejecutar todas las pruebas**

Cubren: validación de cédula/RUC ecuatoriana, serialización JSON, cálculo de cuotas,
fondos suficientes/insuficientes en transferencias, y asignación automática de roles.

## Principios aplicados

- **SRP** — Cada clase tiene una sola responsabilidad
- **OCP** — Nuevos tipos de cuenta/crédito se agregan por herencia, sin modificar código existente
- **DIP** — Los servicios dependen de interfaces (`ILog`), no de implementaciones concretas
- **Polimorfismo** — `List<CuentaBancaria>`, `List<Transaccion>`, `List<Credito>` con `virtual/override`
- **Encapsulamiento** — Ningún atributo público; todo mediante propiedades `{ get; set; }`
- **Persistencia JSON** — Todos los datos en `Archivos/*.json`; log en `Archivos/errores.log`
