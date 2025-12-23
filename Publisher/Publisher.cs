using System.Runtime.CompilerServices;

namespace ServiceBus.Emulator.publisher;

public class Publisher
{
	public static async Task RunPublisher()
	{
		const int numOfMessages = 3;
		var client = new ServiceBusClient("Endpoint=sb://localhost:5672;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;");
		var sender = client.CreateSender("queue.1");

		using var messageBatch = await sender.CreateMessageBatchAsync();

		for(var i =1; i<= numOfMessages; i++)
		{
			if (!messageBatch.TryAddMessage(new ServiceBusMessage($"Greetins Adonis Prometeo Perseso Adonis queue.1 - {i}")))
			{
				throw new Exception($"The message {i} is to large to fit in the batch.");
			}
		}

		try
		{
			await sender.SendMessagesAsync(messageBatch);
			Console.WriteLine($"A batch of {numOfMessages} message has been puslished");

			// Peeking message
			var receiver = client.CreateReceiver("queue.1");
			var messages = await receiver.PeekMessagesAsync(20);
			foreach (var message in messages)
			{
				Console.WriteLine(message.Body);
			}
			Console.WriteLine(messages == null ? $"\nTotal Peeked message: {messages?.Count}" : "");		

		}
		finally 
		{
			await sender.DisposeAsync();
			await sender.DisposeAsync();
			await client.DisposeAsync();
		}
		// Console.WriteLine("Press any key to end the application");
		// Console.ReadKey();
	}
}