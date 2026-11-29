using System;

namespace YMH219_NotepadApp.Models
{
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        // ListBox içerisinde notun başlığının görünmesi için
        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(Baslik) ? "(Başlıksız Not)" : Baslik;
        }
    }
}
