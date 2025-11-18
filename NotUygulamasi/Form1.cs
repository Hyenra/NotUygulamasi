using System;
using System.Windows.Forms;

namespace NotUygulamasi
{
    public partial class Form1 : Form
    {
        private NoteManager noteManager;
        private int selectedNoteIndex = -1;

        // Constructor
        public Form1()
        {
            InitializeComponent();
            noteManager = new NoteManager();
        }

        // Form yüklendiğinde
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                noteManager.LoadNotes();
                RefreshNoteList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar yüklenirken hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Not listesini yenile
        private void RefreshNoteList()
        {
            listBoxNotes.Items.Clear();
            var notes = noteManager.GetAllNotes();

            foreach (var note in notes)
            {
                listBoxNotes.Items.Add(note);
            }

            lblNotCount.Text = $"Toplam Not: {noteManager.GetNoteCount()}";
        }

        // Not seçildiğinde
        private void listBoxNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxNotes.SelectedIndex != -1)
            {
                selectedNoteIndex = listBoxNotes.SelectedIndex;
                Note selectedNote = noteManager.GetNote(selectedNoteIndex);

                if (selectedNote != null)
                {
                    txtTitle.Text = selectedNote.Title;
                    txtContent.Text = selectedNote.Content;
                }
            }
        }

        // Yeni not butonu
        private void btnNew_Click(object sender, EventArgs e)
        {
            txtTitle.Clear();
            txtContent.Clear();
            txtTitle.Focus();
            selectedNoteIndex = -1;
            listBoxNotes.SelectedIndex = -1;
        }

        // Kaydet butonu
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Lütfen not başlığı girin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            try
            {
                if (selectedNoteIndex == -1)
                {
                    // Yeni not ekle
                    Note newNote = new Note(txtTitle.Text, txtContent.Text);
                    noteManager.AddNote(newNote);
                    MessageBox.Show("Not başarıyla kaydedildi!", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Mevcut notu güncelle
                    noteManager.UpdateNote(selectedNoteIndex, txtTitle.Text, txtContent.Text);
                    MessageBox.Show("Not başarıyla güncellendi!", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                RefreshNoteList();
                txtTitle.Clear();
                txtContent.Clear();
                selectedNoteIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Not kaydedilirken hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sil butonu
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedNoteIndex == -1)
            {
                MessageBox.Show("Lütfen silmek için bir not seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bu notu silmek istediğinizden emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    noteManager.DeleteNote(selectedNoteIndex);
                    RefreshNoteList();
                    txtTitle.Clear();
                    txtContent.Clear();
                    selectedNoteIndex = -1;
                    MessageBox.Show("Not başarıyla silindi!", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Not silinirken hata: " + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}