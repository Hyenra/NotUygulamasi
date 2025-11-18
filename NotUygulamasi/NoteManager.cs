using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace NotUygulamasi
{
    // Not yönetimi için sınıf
    public class NoteManager
    {
        private List<Note> notes;
        private string filePath;

        // Constructor
        public NoteManager()
        {
            notes = new List<Note>();
            filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NotlarIM.xml");
        }

        // Tüm notları getir
        public List<Note> GetAllNotes()
        {
            return new List<Note>(notes);
        }

        // Yeni not ekle
        public void AddNote(Note note)
        {
            notes.Add(note);
            SaveNotes();
        }

        // Not güncelle
        public void UpdateNote(int index, string title, string content)
        {
            if (index >= 0 && index < notes.Count)
            {
                notes[index].Update(title, content);
                SaveNotes();
            }
        }

        // Not sil
        public void DeleteNote(int index)
        {
            if (index >= 0 && index < notes.Count)
            {
                notes.RemoveAt(index);
                SaveNotes();
            }
        }

        // Belirli bir notu getir
        public Note GetNote(int index)
        {
            if (index >= 0 && index < notes.Count)
            {
                return notes[index];
            }
            return null;
        }

        // Notları dosyaya kaydet (XML formatında)
        public void SaveNotes()
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Note>));
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    serializer.Serialize(writer, notes);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Notlar kaydedilirken hata oluştu: " + ex.Message);
            }
        }

        // Notları dosyadan yükle
        public void LoadNotes()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Note>));
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        notes = (List<Note>)serializer.Deserialize(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Notlar yüklenirken hata oluştu: " + ex.Message);
            }
        }

        // Not sayısını getir
        public int GetNoteCount()
        {
            return notes.Count;
        }
    }
}