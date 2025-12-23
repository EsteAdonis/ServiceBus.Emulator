namespace ServiceBus.Emulator.consumer
{
	public class Consumer
	{
		public static async Task RunComsumer()
		{
			var client = new ServiceBusClient("Endpoint=sb://localhost:5672;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;");
			var processor = client.CreateProcessor("queue.1", new ServiceBusProcessorOptions());

			try {
				processor.ProcessMessageAsync += MessageHandler;
				processor.ProcessErrorAsync += ErrorHandler;

				await processor.StartProcessingAsync();

				Console.WriteLine("Wait for a minute and then press any key to end the process");
				Console.Read();

				Console.WriteLine("\nStopping the receiver...");
				await processor.StopProcessingAsync();
				Console.WriteLine("Stopped receiving Messages");
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Exception: {ex.Message}");
			}		
			finally {
				await processor.DisposeAsync();
				await client.DisposeAsync();
			}

			async Task MessageHandler(ProcessMessageEventArgs args)
			{
				var body = args.Message.Body.ToString();
				Console.WriteLine($"Message Consumed: {body}");
				Console.WriteLine($"Body: {args.Message.Body}");
				Console.WriteLine($"ContentType: {args.Message.ContentType}");
				Console.WriteLine($"CorrelationId: {args.Message.CorrelationId}");
				Console.WriteLine($"Subject: {args.Message.Subject}");
				Console.WriteLine($"MessageId: {args.Message.MessageId}");
				Console.WriteLine($"ReplyTo: {args.Message.ReplyTo}");
				Console.WriteLine($"ReplyToSessionId: {args.Message.ReplyToSessionId}");
				Console.WriteLine($"SessionId: {args.Message.SessionId}");
				Console.WriteLine($"To: {args.Message.To}");			
				await args.CompleteMessageAsync(args.Message);
			}

			Task ErrorHandler(ProcessErrorEventArgs args)
			{
				Console.WriteLine(args.Exception.ToString());
				return Task.CompletedTask;
			}
		}
	}
}