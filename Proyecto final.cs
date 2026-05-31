using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AgenteInteligenteUnico
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Title = "Agente Interfaz Inteligente - C#";

            // ==========================================
            // REQUISITO 2: SEGURIDAD (Configuración)
            // ==========================================
            // Para cumplir con "no hardcoded", lo ideal es leerlo de una variable de entorno.
            // Puedes crear una variable de entorno en tu PC llamada 'LLM_API_KEY' 
            // o reemplazar temporalmente aquí para pruebas rápidas.
            string apiKey = Environment.GetEnvironmentVariable("LLM_API_KEY") ?? "TU_API_KEY_AQUI";
            
            // Configuración del endpoint (Ejemplo con OpenAI, funciona igual con Groq cambiando la URL)
            string baseUrl = "https://api.openai.com/v1/chat/completions";
            string model = "gpt-4o-mini"; 

            // ==========================================
            // REQUISITO 3: INGENIERÍA DE PROMPTS
            // ==========================================
            string systemPrompt = "Eres un Consultor de Código experto y Auditor Logístico. " +
                                  "Tu objetivo es optimizar procesos de desarrollo y flujos de cadena de suministro. " +
                                  "Sé conciso, técnico y habla siempre en español.";

            // Validar que tengamos una API Key antes de iniciar
            if (apiKey == "TU_API_KEY_AQUI" || string.IsNullOrEmpty(apiKey))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("⚠️ Alerta: No se detectó una API Key válida.");
                Console.WriteLine("Por favor, introduce tu clave directamente en el código o configúrala en tus variables de entorno.");
                Console.ResetColor();
                Console.Write("\nIntroduce tu API Key para continuar: ");
                apiKey = Console.ReadLine() ?? "";
            }

            // Inicializar el cliente de red y el historial con el System Prompt
            using var httpClient = new HttpClient();
            var chatHistory = new List<ChatMessage>
            {
                new ChatMessage { Role = "system", Content = systemPrompt }
            };

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=========================================================");
            Console.WriteLine("🤖 AGENTE INTELIGENTE INICIALIZADO (Todo en Uno)");
            Console.WriteLine("Rol: Consultor de Código & Auditor Logístico");
            Console.WriteLine("Escribe 'salir' para terminar la simulación.");
            Console.WriteLine("=========================================================\n");
            Console.ResetColor();

            // ==========================================
            // REQUISITO 4: CICLO DE INTERACCIÓN (Loop)
            // ==========================================
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("👤 Tú: ");
                Console.ResetColor();

                string userInput = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(userInput)) continue;
                if (userInput.ToLower() == "salir") break;

                // Añadir mensaje del usuario al historial
                chatHistory.Add(new ChatMessage { Role = "user", Content = userInput });

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("🤖 Pensando...");
                Console.ResetColor();

                // ==========================================
                // REQUISITO 1: CONECTIVIDAD (Petición HTTP REST)
                // ==========================================
                try
                {
                    // Armar el objeto que requiere la API
                    var requestBody = new ChatRequest { Model = model, Messages = chatHistory };
                    
                    var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    string jsonString = JsonSerializer.Serialize(requestBody, jsonOptions);
                    var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

                    // Configurar la petición con la cabecera de autorización Bearer Token
                    var request = new HttpRequestMessage(HttpMethod.Post, baseUrl);
                    request.Content = content;
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                    // Enviar y esperar respuesta
                    HttpResponseMessage response = await httpClient.SendAsync(request);
                    response.EnsureSuccessStatusCode();

                    string responseString = await response.Content.ReadAsStringAsync();

                    // Deserializar la respuesta JSON del LLM
                    var result = JsonSerializer.Deserialize<ChatResponse>(responseString);
                    string assistantReply = result?.Choices?.FirstOrDefault()?.Message?.Content ?? "Sin respuesta.";

                    // Borrar el texto "Pensando..." para limpiar la pantalla
                    Console.Write("\r" + new string(' ', Console.WindowWidth - 1) + "\r");

                    // Mostrar respuesta del agente
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"🤖 Agente:\n{assistantReply}");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine(new string('-', 60));
                    Console.ResetColor();

                    // Guardar en el historial para que el agente tenga memoria en el próximo turno
                    chatHistory.Add(new ChatMessage { Role = "assistant", Content = assistantReply });
                }
                catch (Exception ex)
                {
                    Console.Write("\r");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"❌ Error al conectar con la API: {ex.Message}");
                    Console.ResetColor();
                }
            }

            Console.WriteLine("\nPrograma finalizado. ¡Hasta luego!");
        }
    }

    // =========================================================================
    // CLASES DE MODELADO DE DATOS (Mapeo JSON)
    // Colocadas al final del archivo para mantener el flujo limpio
    // =========================================================================

    public class ChatRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("messages")]
        public List<ChatMessage> Messages { get; set; }
    }

    public class ChatMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }
    }

    public class ChatResponse
    {
        [JsonPropertyName("choices")]
        public List<Choice> Choices { get; set; }
    }

    public class Choice
    {
        [JsonPropertyName("message")]
        public ChatMessage Message { get; set; }
    }
}