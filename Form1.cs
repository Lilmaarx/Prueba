/*
-----------------------------------------------------------
   Proyecto: Administrador de Procesos en C#
   Descripción: Simulación de un administrador de tareas que
                lista procesos activos, permite actualizarlos,
                detenerlos y cerrar la aplicación.
   Última modificación: 25/09/2025
-----------------------------------------------------------
   Autores y aportes:

   Alejandra Hernández – Interfaz y estructura
      Carnet: 0901-23-20066
      - Diseñó la interfaz gráfica (tabla, botones, textbox).
      - Inicializó los componentes visuales.
      - Activó el contador de procesos.

   Melani Aparicio – Carga de procesos
      Carnet: 0901-23-980
      - Programó el método UpdateProcessList().
      - Mostró nombre, ID, memoria y sesión de cada proceso.
      - Programó el contador de procesos activos.

   Marissa Mejía – Acciones y pruebas
      Carnet: 0901-23-979
      - Implementó botones (Actualizar, Detener, Salir).
      - Vinculó la selección de proceso en la tabla con el textbox.
      - Hizo pruebas y manejó errores al detener procesos.

-----------------------------------------------------------
   Historial de cambios:
   - 21/09/2025: Creación del proyecto (Alejandra Hernández).
   - 23/09/2025: Carga de Procesos (Persona B).
   - 24/09/2025: Botones y pruebas (Persona C).
   - 25/09/2025: Documentación final.
===========================================================
*/

// Bibliotecas que usa el programa para funcionar (manejo de procesos, ventanas, controles, etc.)
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;   // Sirve para obtener la lista de procesos del sistema
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prueba   // Nombre del proyecto o espacio donde está la aplicación
{
    // La clase principal de la ventana, hereda de MetroForm para dar estilo moderno
    public partial class Form1 : MetroFramework.Forms.MetroForm
    {

        // Constructor: se ejecuta al abrir la aplicación
        public Form1()
        {
            InitializeComponent();   // Inicializa todos los elementos de la ventana
            UpdateProcessList();     // Llama al método que llena la tabla con los procesos actuales
            txtContador.Enabled = true; // Activa el cuadro de texto que muestra el número de procesos
        }

        // Método para actualizar la lista de procesos
        private void UpdateProcessList()
        {

            dgvAdministrador.Rows.Clear();   // Limpia la tabla antes de volver a llenarla

            // Recorre todos los procesos que el sistema tiene en ejecución
            foreach (Process p in Process.GetProcesses())
            {
                int n = dgvAdministrador.Rows.Add(); // Agrega una fila nueva en la tabla
                dgvAdministrador.Rows[n].Cells[0].Value = p.ProcessName;         // Nombre del proceso
                dgvAdministrador.Rows[n].Cells[1].Value = p.Id;                   // ID único
                dgvAdministrador.Rows[n].Cells[2].Value = p.WorkingSet64;         // Memoria física usada
                dgvAdministrador.Rows[n].Cells[3].Value = p.VirtualMemorySize64;  // Memoria virtual usada
                dgvAdministrador.Rows[n].Cells[4].Value = p.SessionId;            // Número de sesión
            }
            // Muestra en pantalla cuántos procesos hay actualmente
            txtContador.Text = "Procesos Actuales: " + dgvAdministrador.Rows.Count.ToString();
        }

        // Evento que se activa al cargar el formulario (ahora está vacío)
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // Botón "Actualizar": recarga la tabla de procesos
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            UpdateProcessList();
        }

        // Botón "Detener": sirve para finalizar un proceso
        private void btnDetener_Click(object sender, EventArgs e)
        {
            try
            {
                // Busca entre todos los procesos del sistema
                foreach (Process p in Process.GetProcesses())
                {
                    // Si el nombre del proceso coincide con lo que está en el cuadro de texto...
                    if (p.ProcessName == txtProceso.Text)
                    {
                        p.Kill(); // ...lo finaliza
                    }
                }
            }
            catch (Exception x)
            {
                // Si no se seleccionó nada o ocurre un error, muestra un mensaje en pantalla
                MessageBox.Show("no selecciono ningun proceso " + x, "error al eliminar", MessageBoxButtons.OK);
            }

        }

        // Botón "Salir": cierra la aplicación
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Evento al hacer clic en una celda de la tabla
        private void dgvAdministrador_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Pasa automáticamente el nombre del proceso seleccionado a la caja de texto
            txtProceso.Text = dgvAdministrador.CurrentRow.Cells[0].Value.ToString();
        }
    }
}


