using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System.ClientModel;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var openAISection = config.GetSection("OpenAI");
string model = openAISection["Model"] ?? throw new InvalidOperationException("LLM is missing!");
string apiKey = openAISection["ApiKey"] ?? throw new InvalidOperationException("API key is missing!");
string endpoint = openAISection["Endpoint"] ?? throw new InvalidOperationException("Endpoint is missing!");

IChatClient chatClient = new ChatClient(
    model,
    new ApiKeyCredential(apiKey),
    new OpenAI.OpenAIClientOptions { Endpoint = new Uri(endpoint) }
).AsIChatClient();

Console.ForegroundColor = ConsoleColor.Red;

Console.WriteLine("Chat Application - Type 'exit' to quit from the chat application");
Console.WriteLine();

List<ChatMessage> messages = [];

while (true)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("You: ");
    string userInput = Console.ReadLine() ?? string.Empty;

    if (string.IsNullOrWhiteSpace(userInput))
    {
        continue;
    }

    if (userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Exiting the chat application. Goodbye!");
        Console.ResetColor();
        break;
    }

    messages.Add(new ChatMessage(ChatRole.User, userInput));

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Assistant: ");
    string responseText = string.Empty;

    await foreach (var response in chatClient.GetStreamingResponseAsync(messages))
    {
        Console.Write(response.Text);
        responseText += response.Text;
    }

    messages.Add(new ChatMessage(ChatRole.Assistant, responseText));
    Console.WriteLine();
}