namespace ServiceBus.Emulator.PublisherWithSubscription;

public class PublisherWithSubscription
{
	public static async Task RunPublisherWithSubscription(string topic)
	{
		const int numOfMessages = 3;
		var client = new ServiceBusClient("Endpoint=sb://localhost:5672;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;");

    // We pass the Topic Name.
		// Here, the information is sent to the topic only and all subscription are poluated with the same topic.
		var sender = client.CreateSender(topic, new ServiceBusSenderOptions());  
		
		using var messageBatch = await sender.CreateMessageBatchAsync();

		for(var i =1; i<= numOfMessages; i++)
		{
			if (!messageBatch.TryAddMessage(new ServiceBusMessage($"Greetins Adonis {topic} - {i}")))
			{
				throw new Exception($"The message {i} is to large to fit in the batch.");
			}
		}

		try 
		{
			await sender.SendMessagesAsync(messageBatch);
			Console.WriteLine($"A batch of {numOfMessages} messages on the {topic} has been puslished");
		}
		finally 
		{
			await sender.DisposeAsync();
			await client.DisposeAsync();
		}
	}
}