using Azure.Messaging.ServiceBus;

namespace ServiceBus.Emulator.Filters.Sql.Consumer
{
	public class ConsumerProperties
	{
		public static async Task ConsumWithProperties(string topic, string subscription)
		{
			var client = new ServiceBusClient("Endpoint=sb://localhost:5672;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;");
			var receiver = client.CreateReceiver(topic, subscription, new ServiceBusReceiverOptions());

			var message = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(5));
			if (message != null)
			{
				Console.WriteLine("Message received!");

				// Inspect message properties before processing
				Console.WriteLine($"Body: {message.Body}");
				Console.WriteLine($"ContentType: {message.ContentType}");
				Console.WriteLine($"CorrelationId: {message.CorrelationId}");
				Console.WriteLine($"Subject: {message.Subject}");
				Console.WriteLine($"MessageId: {message.MessageId}");
				Console.WriteLine($"ReplyTo: {message.ReplyTo}");
				Console.WriteLine($"ReplyToSessionId: {message.ReplyToSessionId}");
				Console.WriteLine($"SessionId: {message.SessionId}");
				Console.WriteLine($"To: {message.To}");
				Console.WriteLine($"prop1: {message.ApplicationProperties["prop1"]}");
				await receiver.CompleteMessageAsync(message);
			}
			await receiver.DisposeAsync();
			await client.DisposeAsync();
		}
	}
}


