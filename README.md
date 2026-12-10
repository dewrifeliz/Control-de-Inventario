# Caso 4 – Control de Inventario (Almacén "La Económica")

**Nombre:** Dewri Luis Feliz Kent
**Matrícula:** 2024-0773
**Materia:** Programación Basica
**Profesor:** Gamalier Reyes

## Descripción
Aplicación Windows Forms (C#, .NET Framework 4.7.2) con un solo formulario (`frmInventario`) que controla
las entradas y salidas de un producto y avisa cuándo reponerlo. Usa `ErrorProvider` para validar campos y
`MessageBox` para los mensajes.

Reglas: una salida no puede superar la existencia; se debe reponer cuando existencia <= mínimo;
valor del inventario = existencia × costo.

## Datos de entrada

- **txtCodigo:** el código del producto. Muestra error si no tiene exactamente 3 dígitos.
- **txtProducto:** el nombre del producto. Muestra error si está vacío.
- **txtCosto:** el costo unitario. Muestra error si no es un número decimal mayor que 0.
- **txtExistencia:** la cantidad disponible. Muestra error si no es un número entero de 0 en adelante.
- **txtMinimo:** la cantidad mínima antes de reponer. Muestra error si no es un número entero mayor que 0.
- **txtMovimiento:** la cantidad de la entrada o salida. Muestra error si no es un número entero mayor que 0, o si es una salida y supera la existencia.
- **rbtEntrada / rbtSalida:** botones de opción para elegir si el movimiento suma (entrada) o resta (salida) a la existencia.

Además: `rbtEntrada` / `rbtSalida` para el tipo de movimiento.

## Proceso
- **Registrar:** valida, guarda los datos en variables, muestra el valor del inventario y bloquea los campos.
- **Aplicar:** suma (entrada) o resta (salida) el movimiento, actualiza existencia y valor; avisa si hay que reponer.
- **Nuevo producto:** limpia y desbloquea los campos.
- **Salir:** pregunta Sí/No y cierra.

Mensajes: Error (campos inválidos), Warning (aplicar sin producto registrado / producto por reponer),
Question (confirmar salir), Information (producto registrado / movimiento aplicado).

## Salida
Caso de prueba: 102 Aceite, costo 600, existencia 10, mínimo 4.
1. Salida de 7 → existencia 3, valor RD$ 1,800.00 y alerta de reposición.
2. Entrada de 5 → existencia 8, valor RD$ 4,800.00.
3. Salida de 25 → error (supera la existencia).

## Capturas
## Capturas

![Captura 1](capturas/Screenshot%202026-12-10%20190023.png)

![Captura 2](capturas/Screenshot%202026-12-10%20190156.png)

![Captura 3](capturas/Screenshot%202026-12-10%20190218.png)

![Captura 4](capturas/Screenshot%202026-12-10%20190235.png)

![Captura 5](capturas/Screenshot%202026-12-10%20190315.png)

![Captura 6](capturas/Screenshot%202026-12-10%20190418.png)
