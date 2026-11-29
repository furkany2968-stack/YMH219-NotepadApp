using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services
{
    public class NotDosyaServisi
    {
        private readonly string _dosyaYolu;
        private readonly JsonSerializerOptions _jsonAyarlari;

        public NotDosyaServisi(string? dosyaYolu = null)
        {
            _dosyaYolu = dosyaYolu ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notlar.json");
            _jsonAyarlari = new JsonSerializerOptions
            {
                WriteIndented = true
            };
        }

        public string DosyaYolu => _dosyaYolu;

        public bool KayitDosyasiVarMi()
        {
            return File.Exists(_dosyaYolu);
        }

        public List<Not> NotlariYukle()
        {
            if (!File.Exists(_dosyaYolu))
            {
                throw new FileNotFoundException("Not kayıt dosyası bulunamadı.", _dosyaYolu);
            }

            using var reader = new StreamReader(_dosyaYolu, Encoding.UTF8);
            string jsonIcerik = reader.ReadToEnd();

            if (string.IsNullOrWhiteSpace(jsonIcerik))
            {
                return new List<Not>();
            }

            List<Not>? notlar = JsonSerializer.Deserialize<List<Not>>(jsonIcerik, _jsonAyarlari);
            return notlar ?? new List<Not>();
        }

        public void NotlariKaydet(List<Not> notlar)
        {
            string? klasor = Path.GetDirectoryName(_dosyaYolu);
            if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            string jsonIcerik = JsonSerializer.Serialize(notlar, _jsonAyarlari);
            using var writer = new StreamWriter(_dosyaYolu, false, Encoding.UTF8);
            writer.Write(jsonIcerik);
        }

        public void MetinOlarakDisaAktar(Not not, string hedefDosyaYolu)
        {
            using var writer = new StreamWriter(hedefDosyaYolu, false, Encoding.UTF8);
            writer.WriteLine($"Başlık: {not.Baslik}");
            writer.WriteLine($"Oluşturma Tarihi: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
            writer.WriteLine($"Düzenleme Tarihi: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
            writer.WriteLine(new string('-', 40));
            writer.Write(not.Icerik);
        }
    }
}
