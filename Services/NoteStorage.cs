using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Services
{
    public class NoteStorage
    {
        public static void StoreNotes(List<INote> notes, string filePath)
        {
            var json = JsonSerializer.Serialize(notes, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public static List<INote> LoadNotes(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new List<INote>();
            }
            var json = File.ReadAllText(filePath);
            var notes = JsonSerializer.Deserialize<List<INote>>(json);
            return notes ?? new List<INote>();
        }

    }
}
