using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Automatas
{
    public partial class Form1 : Form
    {
        private string _currentFilePath = string.Empty;

        public Form1()
        {
            InitializeComponent();
            // txtEditor.Scroll += TxtEditor_VScroll;
            RefreshLineNumbers();
            RefreshSyntaxErrors();
        }

        // ─── Eventos UI ───────────────────────────────────────────

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Archivos de texto (*.txt)|*.txt",
                Title = "Seleccionar archivo de texto"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                txtEditor.Text = File.ReadAllText(dialog.FileName);
                _currentFilePath = dialog.FileName;
                lblArchivo.Text = $"Archivo: {Path.GetFileName(dialog.FileName)}";
                btnGuardar.Enabled = true;
                RefreshSyntaxErrors();
            }
            catch (Exception ex)
            {
                ShowError("Error al abrir el archivo", ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath)) return;

            try
            {
                File.WriteAllText(_currentFilePath, txtEditor.Text);
                ShowInfo("Guardado", "Archivo guardado exitosamente.");
            }
            catch (Exception ex)
            {
                ShowError("Error al guardar el archivo", ex.Message);
            }
        }

        private void btnGuardarComo_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Archivos de texto (*.txt)|*.txt",
                Title = "Guardar archivo como",
                FileName = Path.GetFileName(_currentFilePath)
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                File.WriteAllText(dialog.FileName, txtEditor.Text);
                _currentFilePath = dialog.FileName;
                lblArchivo.Text = $"Archivo: {Path.GetFileName(dialog.FileName)}";
                btnGuardar.Enabled = true;
                ShowInfo("Guardado", "Archivo guardado exitosamente.");
            }
            catch (Exception ex)
            {
                ShowError("Error al guardar el archivo", ex.Message);
            }
        }

        private void btnCompilar_Click(object sender, EventArgs e)
        {
            string text = txtEditor.Text ?? string.Empty;
            string originalPath = string.IsNullOrEmpty(_currentFilePath)
                ? Path.Combine(Environment.CurrentDirectory, "JuniorLang.txt")
                : _currentFilePath;

            var result = JuniorLangAnalyzer.AnalyzeAndClean(text, originalPath);

            var sb = new StringBuilder();

            if (result.InvalidCharacters.Count > 0)
            {
                sb.AppendLine("Caracteres inválidos encontrados:");
                foreach (var inv in result.InvalidCharacters)
                    sb.AppendLine($"  - {inv}");
            }
            else
            {
                sb.AppendLine("1) Validación de caracteres: OK");
            }

            sb.AppendLine();
            sb.AppendLine(string.IsNullOrEmpty(result.CleanedFilePath)
                ? "2) No se generó archivo limpio."
                : $"2) Archivo limpio generado en: {result.CleanedFilePath}");

            sb.AppendLine();
            if (result.SemanticErrors.Count > 0)
            {
                sb.AppendLine("3) Errores semánticos / uso de variables:");
                foreach (var err in result.SemanticErrors)
                    sb.AppendLine($"  - {err}");
            }
            else
            {
                sb.AppendLine("3) Verificación de declaraciones: OK");
            }

            MessageBox.Show(sb.ToString(), "Resultado de COMPILAR",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtEditor_TextChanged(object sender, EventArgs e)
        {
            RefreshLineNumbers();
            RefreshSyntaxErrors();
        }

        // ─── Números de línea ─────────────────────────────────────

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_VSCROLL = 0x115;
        private const int SB_VERT = 1;

        private void TxtEditor_VScroll(object sender, EventArgs e) =>
            SendMessage(txtLineas.Handle, WM_VSCROLL, (IntPtr)SB_VERT, IntPtr.Zero);

        private void RefreshLineNumbers()
        {
            int count = txtEditor.Lines.Length;
            var sb = new StringBuilder(count * 3);
            for (int i = 1; i <= count; i++)
                sb.AppendLine(i.ToString());
            txtLineas.Text = sb.ToString();
        }

        // ─── Sintaxis en tiempo real ──────────────────────────────

        private void RefreshSyntaxErrors()
        {
            string text = txtEditor.Text ?? string.Empty;
            var result = JuniorLangAnalyzer.AnalyzeAndClean(text);
            var sintaxErrors = JuniorLangAnalyzer.SintaxErrors(result.CleanedText);
            var semanticErrors = JuniorLangAnalyzer.SemanticErrors(result.CleanedText);

            var sb = new StringBuilder();
            if (sintaxErrors.Count > 0)
            {
                sb.AppendLine("Errores sintácticos:");
                foreach (var err in sintaxErrors)
                    sb.AppendLine($"  - {err}");
            }
            else
            {
                sb.AppendLine("Sintaxis: OK");
            }

            if (semanticErrors.Count > 0)
            {
                sb.AppendLine("Errores semánticos:");
                foreach (var err in semanticErrors)
                    sb.AppendLine($"  - {err}");
            }
            else
            {
                sb.AppendLine("Semantica: OK");
            }

            txtErrors.Text = sb.ToString();
        }

        // ─── Helpers de UI ────────────────────────────────────────

        private static void ShowError(string title, string message) =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

        private static void ShowInfo(string title, string message) =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}