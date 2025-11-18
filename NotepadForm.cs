using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SimpleNotepad
{
    public class NotepadForm : Form
    {
        private RichTextBox editor;
        private MenuStrip menu;
        private StatusStrip status;
        private ToolStripStatusLabel statusLabel;

        private OpenFileDialog openDlg;
        private SaveFileDialog saveDlg;

        private string currentFile = null;
        private bool modified = false;

        public NotepadForm()
        {
            Text = "Notepad";
            Width = 900;
            Height = 600;

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            editor = new RichTextBox();
            editor.Dock = DockStyle.Fill;
            editor.Font = new System.Drawing.Font("Consolas", 11);
            editor.TextChanged += (s, e) => { modified = true; UpdateTitle(); UpdateStatus(); };
            editor.SelectionChanged += (s, e) => UpdateStatus();
            Controls.Add(editor);

            // Menu
            menu = new MenuStrip();
            var file = new ToolStripMenuItem("File");

            file.DropDownItems.Add(new ToolStripMenuItem("New", null, NewFile) { ShortcutKeys = Keys.Control | Keys.N });
            file.DropDownItems.Add(new ToolStripMenuItem("Open", null, Open) { ShortcutKeys = Keys.Control | Keys.O });
            file.DropDownItems.Add(new ToolStripMenuItem("Save", null, Save) { ShortcutKeys = Keys.Control | Keys.S });
            file.DropDownItems.Add(new ToolStripMenuItem("Save As", null, SaveAs));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(new ToolStripMenuItem("Exit", null, (s, e) => Close()));

            menu.Items.Add(file);

            Controls.Add(menu);
            MainMenuStrip = menu;

            // Status bar
            status = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Ln 1, Col 1");
            status.Items.Add(statusLabel);
            Controls.Add(status);

            openDlg = new OpenFileDialog();
            openDlg.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

            saveDlg = new SaveFileDialog();
            saveDlg.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

            FormClosing += OnClose;
        }

        private void NewFile(object sender, EventArgs e)
        {
            if (!AskToSave()) return;

            editor.Clear();
            currentFile = null;
            modified = false;
            UpdateTitle();
        }

        private void Open(object sender, EventArgs e)
        {
            if (!AskToSave()) return;

            if (openDlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                editor.Text = File.ReadAllText(openDlg.FileName, Encoding.UTF8);
                currentFile = openDlg.FileName;
                modified = false;
                UpdateTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya açılamadı: " + ex.Message);
            }
        }

        private void Save(object sender, EventArgs e)
        {
            if (currentFile == null)
            {
                SaveAs(sender, e);
                return;
            }

            TrySave(currentFile);
        }

        private void SaveAs(object sender, EventArgs e)
        {
            if (saveDlg.ShowDialog() != DialogResult.OK) return;

            TrySave(saveDlg.FileName);
        }

        private void TrySave(string path)
        {
            try
            {
                File.WriteAllText(path, editor.Text, Encoding.UTF8);
                currentFile = path;
                modified = false;
                UpdateTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydedilemedi: " + ex.Message);
            }
        }

        private bool AskToSave()
        {
            if (!modified) return true;

            var result = MessageBox.Show("Değişiklikler kaydedilsin mi?", "Kaydet", MessageBoxButtons.YesNoCancel);

            if (result == DialogResult.Cancel) return false;
            if (result == DialogResult.Yes)
            {
                if (currentFile == null)
                {
                    if (saveDlg.ShowDialog() != DialogResult.OK) return false;
                    TrySave(saveDlg.FileName);
                }
                else
                {
                    TrySave(currentFile);
                }
            }

            return true;
        }

        private void OnClose(object sender, FormClosingEventArgs e)
        {
            if (!AskToSave()) e.Cancel = true;
        }

        private void UpdateTitle()
        {
            string name = currentFile == null ? "Untitled" : Path.GetFileName(currentFile);
            Text = (modified ? "*" : "") + name + " - Notepad";
        }

        private void UpdateStatus()
        {
            int index = editor.SelectionStart;
            int line = editor.GetLineFromCharIndex(index);
            int col = index - editor.GetFirstCharIndexFromLine(line);

            statusLabel.Text = $"Ln {line + 1}, Col {col + 1}";
        }
    }
}
