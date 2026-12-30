# 1、Actúa como mi T...

**问题详情：**
Actúa como mi TUTOR TÉCNICO PERSONAL mientras yo.txt

---

**回答（Answer）：**

## 👋 Bienvenido — Sesión 1: Fase 0 (Comprensión de requerimientos)

Antes de tocar una sola línea de código, necesito verificar que entendiste el negocio. Un buen desarrollador de APIs no empieza escribiendo `app.get()`; empieza entendiendo **qué problema resuelve**.

Voy a hacerte **5 preguntas de comprensión**. No hay prisa. Léelas, piénsalas y respóndeme con tus palabras (no copies el documento).

---

### ❓ Preguntas de comprensión

**1. Anticipación de pedidos**
Doña Tere dice: *"Con que me avisen hoy para mañana, la hago. Para hoy mismo, ya no."*
👉 Si un cliente le pide tamales un **lunes a las 3 PM para el martes**, ¿el sistema debe aceptarlo o rechazarlo? ¿Y si le piden para el **miércoles**? Explica **por qué** en cada caso.

**2. Disponibilidad DIARIA**
Ella dice que no es un problema de *inventario* sino de *producción*.
👉 ¿Qué diferencia hay entre "inventario" y "disponibilidad diaria"? ¿Por qué esto cambia cómo modelas el dato de "producto disponible" en la base de datos? (Pista: ¿la disponibilidad vive en la tabla `productos` o en otra tabla?)

**3. El total del pedido**
El documento dice: *"que le calcule sola el total del pedido sin que ella lo tenga que hacer a mano"*.
👉 ¿Quién debe enviar el total al servidor: el celular de Doña Tere (el cliente de la API) o el servidor debe calcularlo? **¿Por qué?** ¿Qué riesgo tiene confiar en el cliente?

**4. Borrar vs. desactivar**
El cuaderno mojado es una metáfora del miedo de Doña Tere.
👉 Si ella deja de vender "pastelitos de piña", ¿deberías hacer `DELETE FROM productos WHERE id=5`? ¿Qué pasaría con los pedidos históricos que incluían ese producto? ¿Qué alternativa propone el documento?

**5. Cancelación**
Ella dijo: *"Si me cancelan el mismo día ya me chupó... Antes del día anterior todavía la libro."*
👉 Si hoy es **viernes 10** y el pedido es para el **sábado 11**, ¿se puede cancelar? ¿Y si el pedido es para el **domingo 12**? Explica la regla exacta que implementarías.

---

### 🧭 Pregunta de orientación técnica (no la decido yo, la decides tú)

Cuando termines de responder las 5, quiero que me digas:

> **¿Con qué lenguaje/framework quieres construir la API y por qué?**

Te doy contexto para que elijas con criterio (no te digo cuál usar):

| Opción | Ventaja | Riesgo / costo |
| --- | --- | --- |
| **Node.js + Express** | Rápido de aprender, JS ubicuo, mucho material | Tipado débil (a menos que uses TypeScript) |
| **Python + FastAPI** | Sintaxis clara, validación automática con Pydantic, docs automáticas | Ecosistema async distinto al de Node |
| **PHP + Laravel** | Muy usado en negocios pequeños, hosting barato | Más "pesado" para un MVP personal |
| **Java + Spring Boot** | Robusto, tipado fuerte | Curva de aprendizaje alta para MVP |

Piensa en: **¿qué sabes ya?**, **¿dónde lo vas a correr?** (la compu de la casa), **¿quién lo va a mantener?** (tú), y **¿qué tan rápido quieres ver resultados?**

---

### 📋 Formato de tu respuesta

Responde así para que avancemos ordenados:

```text
1. [tu respuesta]
2. [tu respuesta]
3. [tu respuesta]
4. [tu respuesta]
5. [tu respuesta]

Lenguaje/framework: [tu elección]
Por qué: [tu razonamiento]
```

---

⏸️ **No avanzo a Fase 1 (modelo de datos) hasta que respondas correctamente las 5.** Si alguna te falla, te doy una pista y lo intentas de nuevo. Tómate tu tiempo — aquí no hay prisa, hay aprendizaje. 💪

---

# 2、Martes: Sí se a...

**问题详情：**
Martes: Sí se acepta, porque se pidió un día antes.Martes: Sí se acepta, porque se pidió un día antes.Miércoles: Sí se acepta, porque se pidió con más anticipación y n2. Disponibilidad diaria
El inventario son las existencias de productos y la disponibilidad diaria indica si se puede preparar un producto en una fecha específica.

Por eso, debe guardarse en una tabla aparte llamada DisponibilidadProductos, no en productos.
El total del pedido
El servidor debe calcular el total automáticamente, pq así evita que el cliente envíe precios o cantidades manipuladas y se guarden cobros incorrectos.
Borrar vs desactivar
No se debe eliminar el producto con deleyte porque se perdería la referencia de los pedidos históricos.

Lo correcto es desactivarlo para conservar su información y evitar que se utilice en nuevos pedidos. baja llogocas creon q se llaamn 
 Cancelación
- Sábado 11: No se puede cancelar, porque se entrega al día siguiente.
- Domingo 12: Sí se puede cancelar, porque todavía falta más de un día.
La regla es permitir cancelaciones únicamente hasta dos días antes de la entrega.o se permiten pedidos para el mismo día ni fechas pasadas

---

**回答（Answer）：**

## 🔍 Revisión de tus respuestas — Fase 0

Vamos una por una. Te marco ✅, ⚠️ y ❓ como acordamos.

---

### 1. Anticipación ✅ (con matiz)

✅ **Bien:** Entendiste la regla central: *"hoy para mañana, sí; hoy para hoy, no"*. Martes→miércoles se acepta (más anticipación = bien).

⚠️ **Revisa esto:** Tu respuesta se cortó (`"...y n"`). Además, ojo con una trampa: dijiste *"Martes: Sí se acepta"* pero la pregunta era **lunes 3 PM pidiendo para martes**. ¿Estás seguro de que "un día antes" es suficiente, o el documento pide algo más estricto?

❓ **Pregúntate:** Si hoy es **lunes a las 11 PM** y piden para el **martes**, técnicamente es "un día antes". ¿La regla es de **días calendario** o de **horas de anticipación**? ¿Cuál es más simple de implementar y cuál refleja mejor lo que Doña Tere necesita? (Pista: ella cocina *"desde la noche anterior"*).

---

### 2. Disponibilidad diaria ✅✅

✅ **Bien:** Diferenciaste inventario de disponibilidad. ✅ Y propusiste **tabla aparte** (`DisponibilidadProductos`) — ¡exactamente el punto! La disponibilidad es un **hecho por fecha**, no un atributo del producto.

⚠️ **Revisa esto:** Dijiste *"debe guardarse en una tabla aparte"*. Bien, pero **¿qué campos tendría esa tabla?** No me des el `CREATE TABLE`, solo dime: ¿qué necesitas guardar en cada fila para saber "el 15 de diciembre, los pastelitos de piña NO están disponibles"? (Pista: ¿basta con `producto_id` y `fecha`? ¿O falta algo como `disponible`?)

❓ **Pregúntate:** Si un producto **no tiene fila** en `DisponibilidadProductos` para el 15 de diciembre, ¿significa que **está disponible** o que **no está disponible**? Esta decisión (default) cambia toda la lógica de validación. ¿Cuál default es más seguro para Doña Tere?

---

### 3. Total calculado por el servidor ✅✅

✅ **Bien:** El servidor calcula, no el cliente. ✅ Y explicaste el riesgo: **manipulación de precios/cantidades**. Perfecto.

❓ **Pregúntate (para Fase 6):** Si el servidor calcula el total, ¿de dónde saca el **precio unitario**? ¿Del `body` que manda el cliente, o de la tabla `productos`? ¿Qué pasa si Doña Tere cambió el precio del tamal ayer y el pedido se registró hace una semana — el total histórico, ¿se recalcula o se congela?

---

### 4. Borrar vs. desactivar ✅ (con corrección de concepto)

✅ **Bien:** Entendiste que `DELETE` rompe la referencia histórica. ✅ Y que se **desactiva** (soft delete / baja lógica).

⚠️ **Revisa esto:** Escribiste *"baja llogocas creon q se llaamn"* — creo que quisiste decir **"baja lógica"** (soft delete). El concepto es correcto, solo cuida la ortografía en tus apuntes. 😄

❓ **Pregúntate:** Si un producto está **desactivado** (ya no se vende), ¿debe seguir apareciendo en el reporte de *"productos más pedidos"* históricos? ¿Y debe poder seleccionarse al crear un pedido **nuevo**? Son dos preguntas distintas con respuestas distintas.

---

### 5. Cancelación ⚠️ (aquí hay un error de lectura)

⚠️ **Revisa esto:** Dijiste *"la regla es permitir cancelaciones únicamente hasta dos días antes"*. Pero el documento dice:

> *"Si me cancelan el mismo día ya me chupó... **Antes del día anterior** todavía la libro."*

Y la regla de negocio del tutor dice:

> *"Impedir cancelación **el día de la entrega**."*

Es decir: **solo se impide cancelar EL DÍA de la entrega**. Todo lo anterior (incluido el día previo) **sí se puede cancelar**.

Tu respuesta:

- Sábado 11, hoy viernes 10 → dijiste **"no se puede"** ❌ (es el día anterior, **sí se puede**)
- Domingo 12, hoy viernes 10 → dijiste **"sí se puede"** ✅

❓ **Pregúntate:** ¿Por qué crees que el documento solo prohíbe cancelar **el mismo día** y no "dos días antes"? ¿Qué pasaría con Doña Tere si un cliente quiere cancelar el viernes para el sábado — ya compró ingredientes? (Lee otra vez su cita textual).

---

### 🎯 Pregunta pendiente: lenguaje/framework

Aún **no me dijiste** con qué lenguaje/framework quieres hacer la API. La necesito antes de Fase 1.

---

### 📝 Tu tarea ahora (responde solo esto):

```text
5. (corregido) La regla de cancelación es: __________
   - Sábado 11 (hoy viernes 10): ¿se puede? ____ porque ____
   - Domingo 12 (hoy viernes 10): ¿se puede? ____ porque ____

2b. La tabla DisponibilidadProductos necesita estos campos: __________
    Si no hay fila para una fecha, el default es: __________

3b. El precio unitario lo saco de: __________
    El total histórico se: __________ (congela / recalcula)

Lenguaje/framework: __________
Por qué: __________
```

Cuando respondas esto, **cerramos Fase 0** y te doy el mini-resumen de sesión antes de entrar a **Fase 1: modelo de datos**. 💪

---

# 3、C# sobre .NET 1...

**问题详情：**
C# sobre .NET 10 con La arquitectura es en capas: Controller → Validator → Service → Repository → MySQL.

---

**回答（Answer）：**

¡Excelente elección! **C# + .NET 10 + MySQL** es una base sólida, tipada y con soporte a largo plazo (LTS hasta 2028) . Y tu arquitectura en capas `Controller → Validator → Service → Repository → MySQL` es exactamente el tipo de separación de responsabilidades que necesitas para un MVP mantenible.

Pero antes de dar Fase 0 por cerrada, tengo que señalarte algo importante sobre tu elección.

---

## ⚠️ Revisa esto: tu capa "Validator" está fuera de orden

Tu propuesta es: `Controller → Validator → Service → Repository`.

❓ **Pregúntate:** ¿La validación de **formato** (ej. "el nombre no viene vacío", "el teléfono tiene 10 dígitos") es lo mismo que la validación de **reglas de negocio** (ej. "no se puede pedir para hoy", "el producto no está disponible ese día")?

- La validación de **formato** ocurre **antes** de tocar la base de datos.
- La validación de **reglas de negocio** necesita **consultar la base de datos** (¿existe el producto? ¿está disponible esa fecha? ¿ya hay un pedido?).

Si pones un "Validator" entre Controller y Service, ese validador **no puede** verificar reglas que dependen de la BD sin inyectarle el repositorio... y si le inyectas el repositorio, ya estás haciendo trabajo de Service.

✅ **Lo que sí funciona bien en .NET:** usar **FluentValidation** para el formato en el Controller (o como filtro), y dejar las **reglas de negocio dentro del Service** (que sí tiene acceso al Repository).

❓ **Pregúntate:** Para la regla *"no permitir pedidos para hoy ni fechas pasadas"*, ¿dónde la validarías: en el Validator (sin BD) o en el Service (con BD)? ¿Por qué?

---

## 🎯 Cierre de Fase 0 — Mini-resumen

Antes de avanzar, confirmemos lo aprendido:

| Concepto | Lo que entendiste |
| --- | --- |
| **Anticipación** | Mínimo 1 día. "Hoy para mañana" sí; "hoy para hoy" no. (Pendiente: definir si es por días calendario o por horas) |
| **Disponibilidad diaria** | Vive en tabla aparte (`DisponibilidadProducto`), no en `Producto`. Default pendiente de definir. |
| **Total del pedido** | Lo calcula el servidor. Precio se toma de la BD, no del cliente. |
| **Borrado** | Lógico (soft delete). Los históricos se conservan. |
| **Cancelación** | Solo se impide **el mismo día de la entrega**. Día anterior sí se puede. |

**Lo que aún no cerramos:**

1. ¿La anticipación es por **días calendario** o por **horas**?
2. En `DisponibilidadProducto`, si **no hay fila** para una fecha, ¿el default es "disponible" o "no disponible"?
3. El **precio histórico** en un pedido: ¿se congela al momento de crear el pedido o se recalcula?

---

## ❓ Mis 2 preguntas para ti (responde esto y cerramos Fase 0)

**Pregunta 1 (negocio):** Para la anticipación, ¿prefieres que el sistema valide **"la fecha de entrega debe ser al menos el día siguiente al día actual"** (días calendario, simple) o **"deben pasar al menos 24 horas entre ahora y la fecha de entrega"** (horas, más preciso)? ¿Cuál crees que se acerca más a lo que Doña Tere necesita y por qué?

**Pregunta 2 (técnica):** Para MySQL con EF Core en .NET, el proveedor recomendado es **Pomelo.EntityFrameworkCore.MySql** . ¿Ya lo conocías o investigarías un poco antes de la Fase 3? No necesitas instalarlo aún, solo dime si te suena o si quieres que te explique **qué es un ORM y por qué lo usaríamos** en la capa Repository.

Cuando respondas, **cerramos Fase 0** y pasamos a **Fase 1: Modelo de datos**. Ahí tú propones las tablas y yo las reviso. 💪

---

# 4、Prefiero valida...

**问题详情：**
Prefiero validar que la fecha de entrega sea al menos el día siguiente al actual, porque Doña Tere solo necesita un día de anticipación y así la regla es más sencilla de aplicar ys i conzzoco pomelo

---

**回答（Answer）：**

## ✅ Fase 0 cerrada — Bien hecho

### Revisión rápida de tus respuestas

✅ **Bien:** Elegiste **días calendario** ("al menos el día siguiente al actual"). Es la decisión correcta para este MVP, y tu razón es sólida: la regla de negocio de Doña Tere es *"hoy para mañana, sí; hoy para hoy, no"* — eso es exactamente días calendario.

✅ **Bien:** Conoces Pomelo. Eso me ahorra explicarte qué es un ORM. Solo confirmo el porqué para que lo tengas claro:

- **Qué es:** EF Core es el ORM; Pomelo es el *proveedor* que traduce LINQ → SQL de MySQL.
- **Por qué lo usamos en Repository:** evita SQL manual propenso a errores, da tipado fuerte (C#), y facilita migraciones.
- **Riesgo:** el ORM puede generar SQL ineficiente si no cuidas las consultas (N+1, `Include` innecesarios). Lo revisaremos en Fase 3.

⚠️ **Ojo con esto (no es error, es decisión que tomamos):** con días calendario, si hoy es lunes 11:59 PM y piden para martes, **se acepta** (aunque pasen 1 minuto). Es simple y cumple la regla. Lo dejamos así y lo documentamos como decisión de diseño.

---

### 📋 Mini-resumen de Fase 0 — Lo que aprendiste

| # | Decisión | Por qué | Alternativa descartada | Riesgo |
| --- | --- | --- | --- | --- |
| 1 | Anticipación por **días calendario** | Simple, refleja "hoy para mañana" | Validar por horas (24h) — más preciso pero más complejo y no aporta al negocio | Pedidos a última hora del día anterior se aceptan (aceptable) |
| 2 | Disponibilidad en **tabla aparte** | Es un hecho por fecha, no atributo del producto | Poner `disponible` en `Producto` — no permite historial diario | Requiere JOIN en consultas |
| 3 | Total calculado en **servidor**, precio desde BD | Evita manipulación del cliente | Confiar en el cliente — inseguro | El precio histórico hay que congelarlo (pendiente) |
| 4 | **Soft delete** en productos/clientes | Conserva histórico (cuaderno mojado) | `DELETE` físico — rompe referencias | Consultas deben filtrar `activo = true` |
| 5 | Cancelación prohibida **solo el día de entrega** | Doña Tere "la libra" antes del día | Prohibir 2 días antes — no lo pidió | Cliente puede cancelar el día anterior (aceptable) |

**Pendientes que resolveremos en Fase 1:**

- Default de disponibilidad cuando no hay fila para una fecha.
- Si el precio del pedido se congela o se recalcula.

---

### 🚀 Fase 1: Modelo de datos — Ahora te toca a ti proponer

Aquí **no te doy las tablas**. Tú las propones y yo las reviso. Para guiarte, piensa en el negocio y responde estas preguntas antes de escribir nada:

**❓ Preguntas guía (responde en texto, no en SQL todavía):**

1. **Productos y categorías:** Doña Tere quiere agrupar productos por tipo (tamales, pastelitos, bebidas). ¿Necesitas **dos tablas** o puedes meter la categoría como un texto dentro de `Producto`? ¿Qué ventaja tiene cada opción? ¿Qué pasa si mañana quiere renombrar "bebidas" a "bebidas calientes"?
2. **Clientes:** El documento dice que se registran con **nombre y teléfono**. ¿El teléfono debe ser único? ¿Qué pasa si dos clientes comparten teléfono (matrimonio, familia)? ¿Y si un cliente cambia de número?
3. **Pedidos:** Un pedido tiene: cliente, fecha de entrega, estado de pago (pagado/debe), y **varios productos con cantidades**. ¿Cómo representas "varios productos con cantidades"? ¿Una sola tabla `Pedido` con columnas `producto1, producto2...`? ¿O dos tablas? ¿Cómo se llama esa segunda tabla y qué campos lleva?
4. **Precio histórico:** Cuando se crea un pedido, ¿guardas solo `producto_id` y `cantidad`, o también el **precio unitario al momento de la compra**? Piensa: si el tamal sube de $15 a $18 en enero, ¿el pedido de diciembre debe mostrar $15 o $18?
5. **Disponibilidad:** La tabla `DisponibilidadProducto` — ¿qué campos lleva? ¿Necesita saber **quién** la cambió o solo **cuándo**? (Pista: es un solo usuario, Doña Tere).

---

### 📝 Formato de tu respuesta

Responde las 5 preguntas en **texto plano** (no SQL aún). Ejemplo:

```text
1. Propongo dos tablas porque...
2. El teléfono debería ser...
3. Para los productos del pedido usaría...
4. Guardaría el precio porque...
5. La tabla llevaría los campos...
```

Cuando respondas, te doy feedback con ✅/⚠️/❓ y **luego** pasamos a escribir el modelo en C# (clases) y después el SQL/migración. Un paso a la vez. 💪

---

# 5、Pasted text.txt

---

**回答（Answer）：**

## 🔍 Revisión del modelo de datos — Fase 1

Buen trabajo. Se nota que pensaste el modelo. Vamos por partes con el formato acordado.

---

### ✅ Lo que está bien

✅ **Bien:** Separaste `categorias` de `productos`. Correcto, permite renombrar sin tocar productos.
✅ **Bien:** `activo` para soft delete en categorías, productos y clientes. Consistente con la regla del cuaderno mojado.
✅ **Bien:** `precio_unitario` en `detalles_pedido` — **congelaste el precio histórico**. Esa era la decisión pendiente de Fase 0 y la resolviste bien.
✅ **Bien:** `UNIQUE (pedido_id, producto_id)` en detalles — evita duplicar el mismo producto en un pedido. Buen instinto.
✅ **Bien:** Índices en `fecha_entrega` y `producto_id` — pensaste en los reportes.
✅ **Bien:** `CHECK` constraints para precio > 0 y cantidad > 0.

---

### ⚠️ Revisa esto (errores de diseño importantes)

#### ⚠️ 1. `productos.disponible` contradice la Fase 0

En Fase 0 concluimos que la disponibilidad es **DIARIA** y vive en **tabla aparte** (`DisponibilidadProducto`). Pero tu `productos` tiene una columna `disponible TINYINT(1)`.

**¿Por qué está mal?** Si `Pastelito de piña` está `disponible=0` hoy, ¿qué pasa mañana que sí hay piña? Tendrías que cambiar el producto. Y **no queda historial** de qué estaba disponible cada día. Eso es exactamente lo que Doña Tere necesita consultar ("¿qué tenía disponible el sábado pasado?").

❓ **Pregúntate:** ¿Qué tabla falta y qué campos debería tener? Pista: necesita `producto_id`, `fecha`, y algo que indique el estado de ese día. ¿Y qué pasa si **no hay fila** para una fecha — default disponible o no disponible?

---

#### ⚠️ 2. `clientes.telefono UNIQUE` — decisión riesgosa

Dijiste en la pregunta 2 que dos clientes pueden compartir teléfono (matrimonio, familia). Pero pusiste `CONSTRAINT uq_clientes_telefono UNIQUE (telefono)`.

❓ **Pregúntate:** Si llega "Rosa Pérez" con el mismo teléfono que "Juan Pérez" (esposos), ¿el sistema la rechaza? ¿Es eso lo que Doña Tere quiere? ¿Qué alternativa hay? (Pista: ¿realmente necesitas UNIQUE aquí, o basta con un índice normal?).

---

#### ⚠️ 3. `ck_pedidos_fecha` — el CHECK está mal planteado

```sql
CONSTRAINT ck_pedidos_fecha CHECK (fecha_entrega > DATE(fecha_registro))
```

**¿Por qué está mal?**

- En **MySQL**, los `CHECK` con funciones como `DATE()` pueden no evaluarse como esperas (MySQL 8.0.16+ sí los aplica, pero `DATE()` sobre una columna `DATETIME` con `DEFAULT CURRENT_TIMESTAMP` es frágil).
- Pero el problema **real de negocio**: esta regla se valida **al insertar**, pero **¿qué pasa si insertas un pedido hoy para mañana, y mañana lo consultas?** El CHECK ya se cumplió, pero si el pedido sigue `Pendiente` y ya pasó la fecha, nadie lo detecta.
- **Además:** la regla "mínimo 1 día de anticipación" es **lógica de negocio**, no de base de datos. En tu arquitectura, eso va en el **Service**, no en un CHECK.

❓ **Pregúntate:** ¿Dónde debe vivir la validación de "fecha de entrega ≥ mañana"? ¿En la BD (CHECK) o en el Service de C#? ¿Qué pasa si mañana Doña Tere quiere cambiar la regla a "2 días"? ¿Tendrías que hacer una migración de BD o solo cambiar código?

---

#### ⚠️ 4. `pedidos.estado` como VARCHAR — funcional pero mejorable

✅ Funciona con el CHECK. Pero en C# vas a querer un **enum** (`EstadoPedido.Pendiente`, `Entregado`, `Cancelado`). EF Core puede mapear enum → string o → int.

❓ **Pregúntate:** ¿Prefieres guardar el estado como `VARCHAR` ('Pendiente') o como `TINYINT` (1, 2, 3) con un enum en C#? Ventaja de VARCHAR: legible en la BD. Ventaja de TINYINT: eficiente e imposible de escribir mal. ¿Cuál te conviene para un MVP de un solo usuario?

---

#### ⚠️ 5. Falta el reporte "ventas del mes" — pero tu query tiene un bug

```sql
SELECT SUM(total) FROM pedidos
WHERE YEAR(fecha_entrega) = @anio AND MONTH(fecha_entrega) = @mes
  AND estado <> 'Cancelado';
```

✅ **Bien:** excluyes cancelados.
⚠️ **Revisa:** ¿"ventas del mes" se refiere a pedidos **entregados** o a pedidos **registrados** en el mes? Tu query filtra por `fecha_entrega`, no por `fecha_registro`. Si Doña Tere quiere saber "cuánto vendí en octubre", ¿es lo que **entregó** en octubre o lo que **vendió** (registró) en octubre? **Son cosas distintas.**

❓ **Pregúntate:** ¿Y qué pasa con un pedido `Pendiente` con `fecha_entrega` en octubre pero que aún no se entregó? ¿Cuenta como venta? ¿O solo `Entregado`?

---

#### ⚠️ 6. Falta el reporte "pendientes por fecha" — tu query está bien, pero...

```sql
WHERE p.fecha_entrega = @fecha AND p.estado = 'Pendiente'
```

✅ **Bien:** filtra por fecha y estado.
⚠️ **Revisa:** ¿Qué pasa si un pedido está `Pagado` pero no `Entregado`? Tu modelo tiene `pagado` (booleano) **y** `estado` (Pendiente/Entregado/Cancelado). **Son dos dimensiones distintas.** Un pedido puede estar `Pendiente` + `pagado=1` (ya pagó, falta entregar). Tu query lo incluye ✅. Pero, ¿un pedido `Entregado` + `pagado=0` (debe) aparece en algún reporte de deudas? **No tienes reporte de deudores.** Doña Tere dijo: *"al final de la semana ya no me acuerdo bien quién me debe."* ❓ **¿Falta un reporte?**

---

#### ⚠️ 7. `SET @fecha = '2026-10-25'` — ojo con el año

Estás probando con **2026**. Si hoy es 2025, tus pedidos de prueba son futuros. No es error, pero verifica que tus datos de prueba tengan sentido con las reglas de anticipación.

---

### 🎯 Decisiones de diseño que tomaste (y su justificación)

| Decisión | Por qué | Alternativa descartada | Riesgo |
| --- | --- | --- | --- |
| Precio histórico en `detalles_pedido` | Congela el precio al momento de la compra | Recalcular desde `productos` | Si cambia el precio, el histórico se mantiene correcto |
| `UNIQUE (pedido_id, producto_id)` | Evita duplicar producto en un pedido | Permitir duplicados y sumar | Si Doña Tere quiere 2 tamales de rajas + 1 de puerco, son productos distintos, ok; pero si quiere 10 tamales de rajas, usa `cantidad` |
| `estado` VARCHAR con CHECK | Legible | TINYINT con enum | Más fácil de leer en la BD, pero C# necesita enum igual |
| `activo` en 3 tablas | Soft delete consistente | Borrado físico | Consultas deben filtrar `activo=1` siempre |
| `total` en `pedidos` | Cálculo rápido de reportes | Calcular con SUM(detalles) cada vez | **Riesgo:** si alguien modifica detalles, el `total` puede quedar desincronizado. ¿Quién garantiza que `total` = SUM(cantidad × precio_unitario)? |

❓ **Pregúntate (importante):** ¿El `total` de `pedidos` se calcula **una vez** al crear el pedido (y se guarda), o se **recalcula** cada vez que se consulta? Si se guarda, ¿qué pasa si agregas un detalle después? ¿Hay un trigger, o el Service lo recalcula?

---

### 📝 Tu tarea ahora (responde esto)

No me des SQL todavía. Responde en texto:

```text
1. Disponibilidad diaria: propongo tabla ______ con campos ______.
   Default si no hay fila: ______ (disponible / no disponible) porque ______.

2. Teléfono UNIQUE: lo quito / lo dejo porque ______.

3. CHECK de fecha: lo muevo a ______ porque ______.

4. Estado: prefiero VARCHAR / TINYINT porque ______.

5. Total del pedido: se calcula ______ (al crear / al consultar) porque ______.

6. Reporte de deudores: sí falta / no falta porque ______.
   Si falta, la query sería: ______ (pseudocódigo, no SQL).

7. "Ventas del mes": filtra por ______ (fecha_entrega / fecha_registro) y estado ______ porque ______.
```

Cuando respondas, **cerramos Fase 1** y pasamos a **Fase 2: estructura del proyecto en C#**. 💪

---

# 6、El concepto de ...

**问题详情：**
El concepto de "disponibilidad" es diario, no permanente. Un producto puede estar disponible un día y no al siguiente. El sistema debe permitir activar y desactivar productos de forma simple, sin eliminarlos.  no es necesario eso q me dices pq en est parte no dice nada de q quiere el regustro de lo que estuvoo disponible

---

**回答（Answer）：**

## ⚠️ Alto ahí — Buena observación, pero revisemos juntos

Me encanta que cuestiones lo que te digo en lugar de aceptarlo. Eso es exactamente lo que quiero de ti. **Pero** tu argumento tiene un hueco. Vamos a analizarlo.

---

### Lo que dijiste (y por qué es parcialmente correcto)

> *"no es necesario eso q me dices pq en est parte no dice nada de q quiere el regustro de lo que estuvoo disponible"*

✅ **Tienes razón en esto:** El documento **no dice explícitamente** que Doña Tere quiera un **historial** de qué estuvo disponible cada día. No hay una frase como *"quiero saber qué tenía disponible el sábado pasado"*.

⚠️ **Pero revisa esto:** Hay dos conceptos que estás mezclando:

1. **Disponibilidad diaria** (lo que el documento SÍ dice): *"Un producto puede estar disponible un día y no al siguiente"*.
2. **Historial de disponibilidad** (lo que yo te sugerí): guardar qué estuvo disponible cada fecha.

El documento **sí pide el concepto 1**. La pregunta es: **¿cómo lo implementas?**

---

### ❓ Pregúntate: ¿Tu columna `disponible` en `productos` cumple el concepto 1?

Tu diseño actual:

```sql
CREATE TABLE productos (
    ...
    disponible TINYINT(1) NOT NULL DEFAULT 1,  -- disponibilidad del día
    ...
);
```

**Escenario real:**

- **Lunes:** Doña Tere marca `Pastelito de piña` como `disponible = 1`. Vende varios.
- **Martes:** No encontró piña buena. Marca `disponible = 0`.
- **Miércoles:** Sí encontró piña. Marca `disponible = 1`.

✅ **Funciona** para el día **actual**. Pero:

❓ **Pregúntate:** ¿Qué pasa si el **martes a las 8 PM** un cliente le pide pastelitos de piña **para el jueves**? El sistema revisa `disponible` — pero `disponible` refleja el estado de **hoy (martes)**, no el del **jueves**. ¿Cómo sabe el sistema si el jueves habrá piña? **No lo sabe.**

❓ **Y peor:** ¿Qué pasa si el **jueves a las 6 AM** Doña Tere marca `disponible = 0` porque no consiguió piña, pero **ya tiene un pedido del martes para el jueves**? El pedido ya se registró cuando `disponible = 1`. ¿El sistema lo detecta? **No.**

---

### 🎯 El punto clave (no es historial, es **a qué fecha pertenece la disponibilidad**)

El documento dice: *"No permitir productos marcados como NO disponibles **ese día**"*. La frase clave es **"ese día"** — el día de la **entrega**, no el día en que se registra el pedido.

Con tu columna `disponible` en `productos`, solo tienes **un booleano global** que cambia con el tiempo. No puedes responder: *"¿Estará disponible el producto X el día Y?"* porque no guardas la relación producto-fecha.

**No necesitas historial por el historial mismo.** Necesitas **saber la disponibilidad de una fecha futura** para validar pedidos. Eso es distinto.

---

### 🔍 Comparemos las dos opciones

| Opción | Cómo funciona | ¿Cumple "no disponible ese día"? | ¿Historial? |
| --- | --- | --- | --- |
| **A) `productos.disponible`** (tu diseño) | Un booleano global que cambia | ❌ Solo refleja HOY, no la fecha de entrega | ❌ Se pierde al cambiar |
| **B) Tabla `disponibilidad_producto(producto_id, fecha, disponible)`** | Una fila por producto por fecha | ✅ Consultas la fecha exacta de entrega | ✅ Queda registrado |

**Opción B no es "historial por gusto"** — es la **única forma** de validar la regla *"no permitir productos NO disponibles ese día"* cuando el pedido es para una fecha futura.

---

### ❓ Pregúntate (la pregunta que decide todo)

**Si un cliente pide el martes para el jueves, ¿cómo valida el sistema que el producto esté disponible el jueves?**

- Con tu diseño: **no puede**. Solo ve el estado del martes.
- Con tabla por fecha: consulta la fila `(producto_id, '2026-10-30')` y sabe la respuesta.

---

### ⚠️ Alternativa que quizás estás pensando (y por qué no funciona)

Podrías decir: *"Doña Tere solo marca disponible el día que cocina, y los pedidos son para mañana, así que con el booleano actual basta."*

❓ **Pregúntate:** ¿Y si Doña Tere **ya sabe** el lunes que el jueves no va a hacer pastelitos de piña (porque no hay piña en el mercado)? ¿Cómo lo marca para el jueves sin afectar el lunes? Con tu diseño, **no puede**. Tendría que esperar al jueves para marcarlo, y para entonces ya aceptó pedidos.

---

### 📝 Tu tarea

No te pido que aceptes mi diseño. Te pido que respondas con argumentos:

```text
1. ¿Tu columna productos.disponible permite validar la disponibilidad
   de una FECHA FUTURA (fecha_entrega)? Sí / No, porque ______.

2. Si la respuesta es No, ¿qué estructura necesitas para saber
   "el producto X está disponible el día Y"? ______.

3. Si insistes en productos.disponible, ¿cómo resuelves el caso
   "pedido del martes para el jueves, y el jueves no hay piña"? ______.
```

---

💡 **No estoy diciendo que tu diseño esté "mal" por rebeldía.** Estoy diciendo que hay una **regla de negocio** (validar disponibilidad **en la fecha de entrega**) que tu modelo actual **no puede cumplir**. Si me demuestras con argumentos que sí puede, acepto y avanzamos. Pero necesito que me respondas esas 3 preguntas.

¿Qué opinas? 🤔

---

# 7、Necesito implem...

**问题详情：**
Necesito implementar tres consultas para obtener información importante sobre los pedidos y las ventas del negocio.

Quiero que me ayudes a desarrollarlas paso a paso, tomando en cuenta la estructura actual de mi proyecto y mi base de datos.

Las tres consultas que necesito son:

1. Pedidos pendientes por fecha de entrega

Necesito consultar todos los pedidos que todavía están pendientes de entregar en una fecha específica.

El objetivo es que Doña Tere pueda saber cuántos pedidos tiene para ese día, qué productos debe preparar y en qué cantidades.

La consulta debe permitir seleccionar una fecha y mostrar los pedidos correspondientes que aún no se hayan entregado.

2. Productos más pedidos

Necesito identificar cuáles son los productos que más solicitan los clientes.

La consulta debe agrupar los productos y mostrar cuántas veces se han pedido o cuántas unidades se han vendido de cada uno.

El objetivo es ayudar a Doña Tere a identificar qué productos debe preparar en mayor cantidad.

3. Total de ventas del mes

Necesito consultar cuánto dinero ha vendido el negocio durante un mes determinado.

La consulta debe permitir seleccionar un mes y un año, y calcular el total de ventas correspondiente, considerando únicamente los pedidos que correspondan según el estado de pago y las reglas actuales del sistema.

---

**回答（Answer）：**

## 🛑 Pausa — No podemos saltar fases

Me pides las 3 consultas, y entiendo la urgencia. **Pero hay un problema de fondo que debemos resolver antes**, y no es burocracia: si escribimos las consultas ahora, van a estar **mal** porque el modelo de datos tiene un hueco que **tú mismo dejaste abierto** en el mensaje anterior.

Déjame ser directo contigo, como tutor:

---

### ⚠️ Lo que quedó pendiente de Fase 1

En tu último mensaje argumentaste que **no necesitas** una tabla de disponibilidad por fecha porque *"el documento no dice que quiera historial"*. Yo te respondí con 3 preguntas que **no respondiste**. Y ahora quieres pasar directo a las consultas.

❓ **Pregúntate:** ¿La consulta #1 ("pedidos pendientes por fecha") y la consulta #2 ("productos más pedidos") dependen de cómo modelaste la disponibilidad?

**Sí dependen.** Pero más importante: la **regla de negocio** dice *"no permitir productos NO disponibles ese día"*. Si tu modelo no puede validar eso, entonces **los pedidos que registres van a ser inválidos**, y las consultas van a reportar datos **sucios**. No tiene sentido optimizar reportes sobre datos que no cumplen las reglas.

---

### 🎯 Lo que sí puedo hacer (y es lo correcto)

**No te doy las 3 consultas completas.** Te guío para que **tú** las construyas, una por una, y **primero** cerramos el pendiente de Fase 1.

Vamos en este orden:

1. **Cerrar Fase 1** (disponibilidad por fecha) — 1 respuesta tuya.
2. **Fase 2** (estructura del proyecto en C#) — rápida, es organizativa.
3. **Fase 3** (conexión a BD con Pomelo) — necesaria para que las consultas corran.
4. **Fase 7** (reportes) — **aquí** sí entramos a las 3 consultas.

Las consultas que me pides son **Fase 7**, y no podemos saltar de Fase 1 a Fase 7 sin pasar por 2, 3, 4, 5, 6. Si las escribimos ahora, las escribimos a ciegas.

---

### 🔍 Pero te doy algo de valor ahora (sin romper la metodología)

Para que no sientas que te dejo esperando, te doy **pistas de diseño** de las 3 consultas — **no el SQL**, sino **las preguntas que debes responder antes de escribirlas**:

#### Consulta 1 — Pedidos pendientes por fecha

❓ **Pregúntate:**

- ¿"Pendiente" es `estado = 'Pendiente'` o también incluye `pagado = 0`? (Son dimensiones distintas: un pedido puede estar `Pendiente` + `pagado = 1`.)
- ¿Quieres una fila por pedido, o una fila por **producto agregado** (para saber cuántos tamales de rajas cocinar en total)? Son dos reportes distintos.
- ¿Qué pasa con pedidos `Pendiente` cuya `fecha_entrega` **ya pasó**? ¿Son "atrasados"? ¿Los incluyes?

#### Consulta 2 — Productos más pedidos

❓ **Pregúntate:**

- ¿"Más pedidos" = **más unidades** (`SUM(cantidad)`) o **más veces aparecen en pedidos** (`COUNT(*)`)? No es lo mismo: 1 pedido de 50 tamales vs. 50 pedidos de 1 tamal.
- ¿Excluyes pedidos `Cancelado`? ¿Y los `Pendiente`? ¿Cuentan como "pedidos" o solo los `Entregado`?
- ¿Filtas por rango de fechas (último mes, todo el histórico)? Doña Tere quiere decidir **qué preparar**, eso sugiere una ventana reciente, no todo el histórico.

#### Consulta 3 — Ventas del mes

❓ **Pregúntate:**

- ¿"Ventas" = pedidos **entregados** en el mes, o pedidos **registrados** en el mes? (Ya te lo pregunté antes y no lo cerramos.)
- ¿`pagado = 1` es requisito para contar como venta? ¿O una venta `pagado = 0` (debe) también cuenta?
- ¿`Cancelado` se excluye? (Tu query anterior sí lo excluía — bien.)
- ¿Filtra por `fecha_entrega` o por `fecha_registro`? (Tu query anterior usaba `fecha_entrega` — ¿es lo que quieres?)

---

### 📝 Tu tarea ahora (elige una)

**Opción A (recomendada):** Responde las 3 preguntas pendientes de Fase 1 (disponibilidad por fecha). Con eso cerramos y avanzamos ordenados.

**Opción B:** Si insistes en las consultas ahora, responde primero las preguntas de diseño de arriba (consulta 1, 2 y 3). Con tus respuestas, te doy **pseudocódigo** de cada una (no SQL completo), y las validamos. Pero te aviso: **el modelo sigue teniendo el hueco de disponibilidad**, y eso afecta la consulta 1 y 2.

---

### ❓ Mis 2 preguntas para ti

1. **¿Cerramos Fase 1 primero** (disponibilidad por fecha) o **quieres las consultas ya** aceptando que el modelo tiene un pendiente?
2. De la consulta 3: **¿"ventas del mes" son pedidos entregados en el mes o pedidos registrados en el mes?** Esta respuesta cambia la query por completo, y necesito que la decidas tú, no yo.

Responde esas 2 y avanzamos. 💪

---

# 8、1.Cerramos prim...

**问题详情：**
1.Cerramos primero la Fase 1.Prefiero revisar y resolver lo de la disponibilidad por fecha antes de continuar con las consultas para evitar problemas en el modelo de datos y asegurar que los pedidos registrados sean correctos

2 Las ventas del mes serán los pedidos entregados durante ese mesConsidero que es más adecuado porque quiero conocer cuánto vendió realmente Doña Tere durante ese periodo, sin contar pedidos que todavía están pendientes de entregar

---

**回答（Answer）：**

## ✅ Excelente decisión — Cerramos Fase 1 y luego Fase 7

Me gusta tu razonamiento en ambas. Vamos a cerrar Fase 1 **bien** antes de tocar consultas.

---

### Revisión de tu respuesta 2 (ventas del mes)

✅ **Bien:** "Ventas del mes = pedidos **entregados** durante ese mes." Es la definición correcta de **venta real**: lo que salió de la cocina y se cobró. Un pedido `Pendiente` aún no es venta; un `Cancelado` nunca lo fue.

⚠️ **Revisa esto (matiz):** Dijiste "sin contar pedidos pendientes". Pero, ¿y un pedido **`Entregado` + `pagado = 0`** (entregado pero debe)? ¿Cuenta como venta o no? **Son dos dimensiones distintas:** `estado` (¿se entregó?) y `pagado` (¿se cobró?). Doña Tere quiere saber *"cuánto vendí"* — eso es **entregado**, independientemente de si ya le pagaron. Pero *"cuánto dinero tengo"* es **pagado**. ❓ **Pregúntate:** ¿Tu reporte de ventas del mes es de **ingresos devengados** (entregado) o de **ingresos cobrados** (pagado)? Tendrás que decidirlo al escribir la query. Lo dejamos anotado para Fase 7.

---

### 🔍 Ahora sí: cerramos Fase 1 — Disponibilidad por fecha

Te recuerdo dónde quedamos. Tu modelo actual tiene:

```sql
productos.disponible TINYINT(1)  -- un booleano global
```

Y te hice 3 preguntas que no respondiste. Te las reformulo **más simples**, una por una.

---

#### ❓ Pregunta 1 (la más importante)

**Escenario:** Hoy es **martes**. Doña Tere registra un pedido de `Pastelito de piña` para el **jueves**. El `disponible` del producto hoy es `1`.

**El jueves a las 6 AM**, Doña Tere se da cuenta de que **no consiguió piña** y marca `disponible = 0`.

👉 **¿El sistema debe impedir ese pedido del martes? ¿Cómo lo detecta, si el pedido ya se registró cuando `disponible` era `1`?**

Responde con tus palabras. No hay respuesta "correcta" única — quiero ver **cómo lo resolverías tú**.

---

#### ❓ Pregunta 2 (la estructural)

Si tu respuesta a la Pregunta 1 es *"no lo detecta"* o *"habría que revisar al momento de entregar"*, entonces:

👉 **¿Qué estructura de datos necesitas para saber "el producto X está disponible el día Y"?**

No me des el `CREATE TABLE`. Solo dime en texto: **¿qué información mínima necesitas guardar por cada fila?** (Pista: ¿basta con `producto_id` y `fecha`? ¿Falta un campo de estado? ¿Y qué pasa si no hay fila para una fecha?)

---

#### ❓ Pregunta 3 (el default)

Si creas una tabla `disponibilidad_producto(producto_id, fecha, disponible)`:

👉 **Si NO existe fila para `(producto_id=4, fecha='2026-12-31')`, ¿el producto está disponible o NO disponible ese día?**

Elige uno y **justifica**:

- **Default "disponible":** si no hay fila, se asume que sí. Riesgo: Doña Tere olvida marcar el 31 y el sistema acepta pedidos de un producto que no hará.
- **Default "no disponible":** si no hay fila, se asume que no. Riesgo: Doña Tere tiene que marcar **cada producto, cada día** que sí hará — tedioso.

❓ **Pregúntate:** ¿Cuál default es **más seguro** para Doña Tere? ¿Y cuál es **más cómodo**? ¿Puedes tener lo mejor de ambos con alguna estrategia (ej. copiar disponibilidad de ayer, o marcar "todo disponible por defecto" y solo registrar las excepciones)?

---

### 📝 Tu tarea (responde las 3)

```text
1. En el escenario del martes→jueves, el sistema ______ porque ______.

2. La estructura mínima que necesito es: campos ______.
   (No SQL, solo nombres de campos y para qué sirve cada uno.)

3. Default: ______ (disponible / no disponible) porque ______.
   Estrategia para que sea cómodo para Doña Tere: ______.
```

Cuando respondas esto, **cerramos Fase 1** y pasamos a **Fase 2: estructura del proyecto C#** (carpetas, capas, configuración). Ahí sí avanzamos rápido. 💪

---

# 9、En el escenario...

**问题详情：**
En el escenario del martes → jueves, el sistema permite registrar el pedido porque se está solicitando con anticipación de al menos un día y debe comprobar que el producto esté disponible específicamente el jueves                La estructura mínima que necesito es:
- IdDisponibilidad: identificador único del registro.
- IdProducto: identifica qué producto se está evaluando.
- Fecha: indica el día para el que se establece la disponibilidad.
- Disponible: indica si el producto se puede pedir ese día (sí/no).Además, la combinación de IdProducto y Fecha debe ser única para evitar registros duplicados.

3. Default: no disponible porque prefiero evitar que se registren pedidos de productos que Doña Tere todavía no ha confirmado que puede preparar

---

**回答（Answer）：**

## ✅ Fase 1 cerrada — Muy bien pensado

Vamos a revisar tus 3 respuestas. Hay una **decisión de diseño muy madura** en la #3 que quiero destacar.

---

### Revisión

#### 1. Escenario martes → jueves ✅

✅ **Bien:** Entendiste que el sistema debe **comprobar la disponibilidad del jueves**, no la del martes. Esa es exactamente la regla de negocio: *"no permitir productos NO disponibles **ese día**"* (el día de entrega).

⚠️ **Revisa esto (matiz):** Dijiste *"el sistema permite registrar el pedido porque se está solicitando con anticipación"*. Cuidado: la anticipación y la disponibilidad son **dos validaciones independientes**. El pedido se acepta solo si **ambas** se cumplen. Si el jueves está marcado como no disponible, **no se acepta**, aunque tenga anticipación. ¿Estás de acuerdo, o crees que la anticipación "pisa" la disponibilidad? (No — son AND, no OR.)

---

#### 2. Estructura mínima ✅✅

✅ **Bien:** Campos correctos: `id`, `producto_id`, `fecha`, `disponible`.
✅ **Bien:** `UNIQUE (producto_id, fecha)` — evita duplicados. Excelente instinto, igual que en `detalles_pedido`.

⚠️ **Revisa esto (nombre):** Pusiste `IdDisponibilidad`. En tu esquema actual usas `id` para el PK de todas las tablas. Sé consistente: `id`, no `IdDisponibilidad`. (En C# la propiedad será `Id`, en SQL la columna `id`.)

❓ **Pregúntate:** ¿La tabla necesita `activo` (soft delete)? **No**, porque una fila de disponibilidad es un hecho histórico por fecha; si Doña Tere se equivocó, **cambia `disponible`**, no borra la fila. Pero, ¿qué pasa si quiere "deshacer" la disponibilidad de una fecha? ¿Borra la fila o la marca `disponible=0`? (Pista: con default "no disponible", borrar la fila = no disponible. Consistente.)

---

#### 3. Default "no disponible" ✅✅✅ (decisión madura)

✅ **Bien:** Elegiste el default **seguro**: si no hay fila, **no disponible**. Tu razón es sólida: *"evitar pedidos de productos que Doña Tere todavía no ha confirmado"*. Eso es **defensivo** y correcto para un negocio donde un pedido mal aceptado = ingredientes comprados de más.

⚠️ **Revisa esto (costo):** El default seguro tiene un **costo de usabilidad**: Doña Tere tendría que marcar **cada producto, cada día** que sí hará. Con 7 productos y 30 días, son 210 filas al mes. ❓ **Pregúntate:** ¿Es sostenible para una señora que odia el cuaderno? ¿Qué estrategia propones para que sea **cómodo** sin perder el default seguro?

**Pistas para la estrategia (elige una o combina):**

- **A) "Copiar de ayer":** un botón/endpoint que copia la disponibilidad de ayer a hoy. Doña Tere ajusta solo las excepciones.
- **B) "Marcar todo disponible":** un endpoint que crea filas `disponible=1` para todos los productos activos en una fecha. Ella desmarca los que no hará.
- **C) "Plantilla semanal":** guardar un patrón (ej. "todos los sábados hay tamales") y aplicarlo.

❓ **Pregúntate:** ¿Cuál de estas se acerca más a cómo trabaja Doña Tere (que cocina "desde la noche anterior" y decide según lo que encuentra en la merced)? ¿O prefieres otra?

---

### 🎯 Decisión de diseño documentada (Fase 1)

| Decisión | Por qué | Alternativa descartada | Riesgo |
| --- | --- | --- | --- |
| Tabla `disponibilidad_producto(id, producto_id, fecha, disponible)` | Permite validar disponibilidad en **fecha de entrega** | `productos.disponible` global — no valida fechas futuras | Requiere JOIN en validaciones; más filas |
| `UNIQUE (producto_id, fecha)` | Evita duplicados | Sin unique — filas duplicadas con estados contradictorios | — |
| Default **"no disponible"** si no hay fila | Evita aceptar pedidos no confirmados | Default "disponible" — arriesga pedidos de productos que no hará | Doña Tere debe marcar cada día (mitigable con estrategia) |
| Sin `activo` en esta tabla | Es un hecho por fecha; se corrige con `disponible=0` | Soft delete — innecesario, complica consultas | — |

---

### 📝 Tu tarea ahora (responde esto)

```text
Estrategia de usabilidad para el default "no disponible": ______
Por qué es adecuada para Doña Tere: ______

¿Estás de acuerdo con que anticipación y disponibilidad son validaciones
independientes (AND, no OR)? Sí / No, porque ______.
```

---

### 🚀 Lo que viene: Fase 2 — Estructura del proyecto C#

Cuando respondas lo de arriba, entramos a Fase 2. Te adelanto **qué haremos** (no código aún):

- **¿Qué carpetas crear?** (`Controllers`, `Services`, `Repositories`, `Models/Entities`, `DTOs`, `Validators`, `Data`)
- **¿Qué es un DTO y por qué NO exponer la entidad directamente?**
- **¿Dónde va la configuración de MySQL (Pomelo)?** (`appsettings.json` + `Program.cs`)
- **¿Qué es la inyección de dependencias y por qué la usamos?** (para que `PedidoService` reciba `IPedidoRepository` sin `new`)

❓ **Pregúntate antes de responder:** ¿Sabes qué es un **DTO** y en qué se diferencia de una **entidad**? Si no lo sabes, dímelo y te lo explico con una analogía antes de entrar a Fase 2. No hay pena — es mejor preguntar que fingir.

Responde las 2 preguntas de tarea y dime si quieres que te explique DTO vs Entidad. 💪