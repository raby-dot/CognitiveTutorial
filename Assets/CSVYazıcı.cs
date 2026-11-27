using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// Static helper class: no need to attach it to a GameObject
public static class CSVYazici
{
    public static void Kaydet(string dosyaAdi, string[] basliklar, List<string[]> satirlar)
    {
        string yol = Path.Combine(Application.persistentDataPath, dosyaAdi);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine(SatirOlustur(basliklar));
        foreach (string[] satir in satirlar)
        {
            sb.AppendLine(SatirOlustur(satir));
        }

        File.WriteAllText(yol, sb.ToString(), Encoding.UTF8);
        Debug.Log("CSV kaydedildi: " + yol);
    }

    static string SatirOlustur(string[] hucreler)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < hucreler.Length; i++)
        {
            if (i > 0) sb.Append(";");
            sb.Append(Guvenli(hucreler[i]));
        }
        return sb.ToString();
    }

    // Wraps a cell in quotes if it contains ; or " or a line break
    static string Guvenli(string metin)
    {
        if (metin.Contains(";") || metin.Contains("\"") || metin.Contains("\n"))
            return "\"" + metin.Replace("\"", "\"\"") + "\"";
        return metin;
    }
}