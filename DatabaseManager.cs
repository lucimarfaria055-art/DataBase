using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Parkour2D 
{
    // A estrutura de cada registro dentro do banco
    public class DataRow
    {
        public string NomeArquivo { get; set; } = "";
        public string Tipo { get; set; } = "String"; // "String" ou "Numero"
        public string Conteudo { get; set; } = "";
    }

    public static class DatabaseManager
    {
        // Arquivo físico que guardará os dados na pasta do projeto
        private static string dbPath = "meubanco.json";

        // Gera a chave aleatória misturada (ex: A1B2-C3D4)
        public static string GerarChaveMemoria()
        {
            Random random = new Random();
            string letras = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string numeros = "0123456789";

            List<char> caracteres = new List<char>();
            
            // Sorteia 4 letras e 4 números
            for (int i = 0; i < 4; i++) caracteres.Add(letras[random.Next(letras.Length)]);
            for (int i = 0; i < 4; i++) caracteres.Add(numeros[random.Next(numeros.Length)]);

            // Mistura tudo para não ficarem separados
            var misturado = caracteres.OrderBy(x => random.Next()).ToArray();
            
            // Retorna formatado com um hífen no meio: XXXX-XXXX
            return $"{new string(misturado, 0, 4)}-{new string(misturado, 4, 4)}";
        }

        // Carrega os dados salvos do arquivo JSON
        public static Dictionary<string, DataRow> CarregarBanco()
        {
            if (!File.Exists(dbPath)) return new Dictionary<string, DataRow>();
            
            try
            {
                string json = File.ReadAllText(dbPath);
                return JsonSerializer.Deserialize<Dictionary<string, DataRow>>(json) ?? new Dictionary<string, DataRow>();
            }
            catch
            {
                return new Dictionary<string, DataRow>();
            }
        }

        // Grava as informações atualizadas de volta no arquivo do HD
        public static void SalvarRegistro(string chaveMemoria, DataRow linha)
        {
            var banco = CarregarBanco();
            banco[chaveMemoria] = linha;
            
            var opcoes = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(banco, opcoes);
            
            File.WriteAllText(dbPath, json);
        }

        // Pega as chaves existentes para mostrar nas sugestões de busca
        public static string[] ObterListaDeMemorias()
        {
            return CarregarBanco().Keys.ToArray();
        }
    }
}