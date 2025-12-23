namespace ServiceBus.Emulator.Filters.Sql.Consumer;

public class ConsumerSQLFilter
{
	public static async Task ConsumSQLFilter(string topic, string subscription)
	{
		var client = new ServiceBusClient("Endpoint=sb://localhost:5672;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;");
		var receiver = client.CreateReceiver(topic, subscription);

		var message = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(4));
		if (message != null)
		{
			Console.WriteLine("Message received!  (Reading its properties without validation)\n");

			// Inspect message properties
			Console.WriteLine($"Body: {message.Body}");
			Console.WriteLine($"MessageId: {message.MessageId}");
			Console.WriteLine($"userProp1: {message.ApplicationProperties["userProp1"]}");
			Console.WriteLine($"To (modified by Action): {message.To}");
			
			await receiver.CompleteMessageAsync(message); // Mark as processed
		}
		await client.DisposeAsync();
		await receiver.DisposeAsync();
	}
}