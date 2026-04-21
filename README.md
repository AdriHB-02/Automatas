# JuniorLang

> Un lenguaje de programación diseñado para ser intuitivo, expresivo y divertido, inspirado en el comportamiento curious y alegre de un perro llamado Junior.

## Hola, soy Junior

JuniorLang es un lenguaje de programación cuya filosofía es simple: **programar debe sentirse natural, como enseñarle trucos a tu mejor amigo peludo**.

---

## Características

- ✅ Sintaxis intuitiva y divertida
- ✅ Palabras reservadas con temática canina
- ✅ Soporte para tipos de datos comunes
- ✅ Estructuras de control (if/else, for, while)
- ✅ Entrada y salida de datos

---

## Alfabeto

### Alfabético

JuniorLang acepta los siguientes caracteres alfabéticos:

- **Mayúsculas**: A–Z (Sin contar la Ñ)
- **Minúsculas**: a–z (Sin contar la ñ)

> Las palabras reservadas deben escribirse en minúsculas.

### Numérico

- **Enteros**: 0-9
- **Decimales/Flotantes**: 3.14, 0.99, -2.5

### Símbolos

| Símbolo | Instrucci\u00f3n |
|---------|-----------------|
| °       | Fin de instrucci\u00f3n (equivale a `;`) |
| ¿?      | Inicio y fin de bloque (equivalen a `{}`) |
| =>      | Asignaci\u00f3n |
| " "     | Texto |
| *.*     | Comentario |

### Operadores Matemáticos

| Operador | Instrucci\u00f3n |
|----------|------------------|
| +        | Suma |
| -        | Resta |
| *        | Multiplicaci\u00f3n |
| /        | División |
| %        | Módulo |
| ^        | Potencia |

### Operadores Lógicos

| Operador | Instrucci\u00f3n |
|----------|------------------|
| ==       | Igual |
| !=       | Diferente |
| >        | Mayor |
| <        | Menor |
| >=       | Mayor o igual |
| <=       | Menor o igual |
| &&       | Y lógico (AND) |
| \|\|     | O lógico (OR) |
| !        | Negaci\u00f3n (NOT) |

---

## Reglas del Lenguaje

### Sintaxis

- Cada instrucci\u00f3n termina con `°`
- Los bloques comienzan con `¿` y terminan con `?`
- Los comentarios se escriben con `*.*`
- Las palabras reservadas no se pueden usar como nombres de variables

### Estructura

Una estructura básica de programa en JuniorLang:

```
salaChis "Hola, soy JuniorLang"°
sniff texto nombre°
quierePollo "¿Cómo te llamas?" => nombre°
siJunior (nombre != "") ¿
salaChis "Hola " + nombre + "!"°
?
```

### Variables

Las variables se declaran con `sniff`:

```
sniff texto nombre = "Junior"°
sniff booleano tieneHambre = verdadero°
```

**Tipos disponibles**: entero, decimal, flotante, texto, booleano, caracter.

> Cualquier nombre que se asigna a una variable tiene que empezar con cualquier caracter alfabético, no puede empezar con caracteres numéricos o símbolos.

---

## Palabras Reservadas

### Asignación de Variables

Palabras clave: `sniff`, `entero`, `decimal`, `flotante`, `texto`, `booleano`, `caracter`.

Formato: `sniff tipo nombre = valor°`

```
sniff entero edad = 6°
```

### Decisiones

Palabras clave: `siJunior` (if), `sinoJunior` (else)

```
siJunior (condición) ¿ ... ? sinoJunior ¿ ... ?
```

### Entrada y Salida

- `quierePollo` → entrada de datos
- `salaChis` → salida de datos

### Ciclos

- `persigue` → for
- `mueveCola` → while

**Ejemplo for:**

```
persigue (sniff entero i = 0° i < 5° i = i + 1°) ¿
salaChis i°
?
```

**Ejemplo while:**

```
sniff entero energia = 3°
mueveCola (energia > 0) ¿
salaChis "Junior mueve la cola"°
energia = energia - 1°
?
```

---

## Ejemplos

### Hola Mundo

```
salaChis "Hola, soy JuniorLang"°
```

### Serie Fibonacci

```
salaChis "Serie Fibonacci con JuniorLang"°
sniff entero n°
quierePollo "¿Cuántos términos deseas ver?" => n°

*.* Condicional que evalua el valor de n, si es menor o igual a 1
no se puede realizar el resto de la serie fibonacci *.*

siJunior(n <= 1) ¿
salaChis "1.- " + n°
?
sinoJunior ¿
sniff entier a = 0°
sniff entier b = 1°
sniffientero temp°
sniff entier conteo = 1°
persigue (sniff entier i = 1° i < n° i = i + 1°) ¿
temp = a + b°
a = b°
b = temp°
salaChis conteo + ".- " + b°
conteo = conteo + 1°
?
?
```

---

## Licencia

MIT