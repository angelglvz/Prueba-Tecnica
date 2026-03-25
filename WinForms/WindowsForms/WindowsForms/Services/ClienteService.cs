using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using WindowsForms.Models;

namespace WindowsForms.Services
{
    public class ClienteService
    {
        private readonly string _storePath;

        public ClienteService()
        {
            var folder = Path.Combine(
              AppDomain.CurrentDomain.BaseDirectory, "data");
            Directory.CreateDirectory(folder);
            _storePath = Path.Combine(folder, "clientes_store.json");
        }

        // ── Persistencia ──────────────────────────────────────────

        public List<Cliente> CargarDescoFichero()
        {
            if (!File.Exists(_storePath)) return new List<Cliente>();
            var json = File.ReadAllText(_storePath);
            return JsonConvert.DeserializeObject<List<Cliente>>(json)
                   ?? new List<Cliente>();
        }

        public void GuardarEnFichero(List<Cliente> clientes)
        {
            var json = JsonConvert.SerializeObject(clientes, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(_storePath, json);
        }

        // ── Importación ───────────────────────────────────────────

        public List<Cliente> ImportarCsv(string path)
        {
            var clientes = new List<Cliente>();
            var lines = File.ReadAllLines(path);

            // Saltamos la cabecera
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length < 6) continue;

                clientes.Add(new Cliente
                {
                    Dni = parts[0].Trim(),
                    Nombre = parts[1].Trim(),
                    Apellidos = parts[2].Trim(),
                    FechaNacimiento = parts[3].Trim(),
                    Telefono = parts[4].Trim(),
                    Email = parts[5].Trim()
                });
            }
            return clientes;
        }

        public List<Cliente> ImportarJson(string path)
        {
            var json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<List<Cliente>>(json)
                   ?? new List<Cliente>();
        }

        // ── Validación ────────────────────────────────────────────

        public List<string> Validar(Cliente c)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(c.Dni))
                errors.Add("DNI no puede estar vacío.");

            if (!DateTime.TryParseExact(c.FechaNacimiento, "yyyy-MM-dd",
                  null, System.Globalization.DateTimeStyles.None, out _))
                errors.Add("FechaNacimiento debe tener formato yyyy-MM-dd.");

            if (!Regex.IsMatch(c.Email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errors.Add("Email no válido.");

            if (!Regex.IsMatch(c.Telefono ?? "", @"^\+?[\d\s\-]{7,15}$"))
                errors.Add("Teléfono no válido.");

            return errors;
        }
    }
}