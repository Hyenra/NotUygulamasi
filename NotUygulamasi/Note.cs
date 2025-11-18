using System;

namespace NotUygulamasi
{
    // Not sınıfı - Nesne tabanlı programlama için
    public class Note
    {
        // Özellikler (Properties)
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Constructor (Yapıcı metod)
        public Note()
        {
            CreatedDate = DateTime.Now;
            ModifiedDate = DateTime.Now;
        }

        // Parametreli Constructor
        public Note(string title, string content)
        {
            Title = title;
            Content = content;
            CreatedDate = DateTime.Now;
            ModifiedDate = DateTime.Now;
        }

        // ToString metodu - Notu string olarak gösterir
        public override string ToString()
        {
            return $"{Title} - {ModifiedDate:dd/MM/yyyy HH:mm}";
        }

        // Notu güncelleme metodu
        public void Update(string title, string content)
        {
            Title = title;
            Content = content;
            ModifiedDate = DateTime.Now;
        }
    }
}