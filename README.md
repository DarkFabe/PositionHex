# PositionHex para Torrente Online

**PositionHex** es una herramienta para Windows que permite leer posiciones de jugador en formato hexadecimal desde el proceso `torrente.exe`.  
Está diseñado como una **aplicación de escritorio WinForms**, con interfaz sencilla y visualización en tiempo real de punteros específicos del juego.

---

## 🖥️ Capturas de pantalla

<img width="395" height="299" alt="Captura de pantalla 2026-01-06 234103" src="https://github.com/user-attachments/assets/a4612c2a-c85e-4d7f-b665-0a3a61f9a8c2" />


---

## ⚡ Funcionalidades principales

- Conectar/desconectar a `torrente.exe` de manera segura.  
- Lectura de **punteros** específicos dentro del proceso del juego
- Visualización en **tiempo real** de los valores hexadecimales en la interfaz.  
- Actualización automática mediante `Timer`.  
- Control de estado con `lblStatus` indicando **Activo / Desactivado**.  
- Compatible con **DPI diferentes** usando `AutoScaleMode.None`.  
- Limpieza de memoria automática al desconectar (`GC.Collect()`).

---

## 🛠️ Requisitos

- Windows 10 o superior.
- .NET Framework 4.7.2 o superior.
- Acceso al proceso `torrente.exe` (ejecutando PositionHex con permisos adecuados si es necesario).

---

## 🚀 Cómo usar

1. Abrir **PositionHex.exe**.
2. Pulsar el botón **Conectar** para enlazar con `torrente.exe`.
3. Los valores de los punteros se mostrarán en:
   - `En el primer box` → Posicion para objetos XZY
   - `En el segundo box` → Posicion para el player XZY + Rotacion
4. Para desconectar, pulsar nuevamente **Desconectar**.  
   - Esto limpia el handle y la memoria usada automáticamente.

---


