using System.Net.WebSockets;
using System.Text;

var ws = new ClientWebSocket();

// Ask for username input.
string name;
while (true)
{
    Console.Write("Input name: ");
    name = Console.ReadLine();
    break;
}

// Connect to the server.
Console.WriteLine("Connecting to the server");
await ws.ConnectAsync(new Uri($"ws://localhost:6969/ws?name={name}"), CancellationToken.None);
Console.WriteLine("Connected!");

var sendTask = Task.Run(async () =>
{
    while (true)
    {
        var message = Console.ReadLine();
        if (message == "exit")
        {
            break;
        }

        var bytes = Encoding.UTF8.GetBytes(message);
        await ws.SendAsync(
            new ArraySegment<byte>(bytes), 
            WebSocketMessageType.Text, 
            endOfMessage: true, 
            CancellationToken.None);
    }
});

var receiveTask = Task.Run(async () =>
{
    var buffer = new byte[1024];

    while (true)
    {
        var result = await ws.ReceiveAsync(
            new ArraySegment<byte>(buffer),
            CancellationToken.None);

        if (result.MessageType == WebSocketMessageType.Close)
        {
            break;
        }

        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
        Console.WriteLine(message);
    }
});

await Task.WhenAny(sendTask, receiveTask);

if (ws.State != WebSocketState.Closed)
{
    await ws.CloseAsync(
        WebSocketCloseStatus.NormalClosure, 
        statusDescription: "Closing", 
        CancellationToken.None);
}

await Task.WhenAll(sendTask, receiveTask);
