// Processing Queue
// await Publisher.RunPublisher();
// await Consumer.RunComsumer();

// Topic filters and actions
// https://learn.microsoft.com/en-us/azure/service-bus-messaging/topic-filters

// await PublisherWithSubscription.RunPublisherWithSubscription("topic.1");
// await ConsumerWithSubscription.RunConsumerWithSubscription("topic.1", "subscription.1");
// await ConsumerWithSubscription.RunConsumerWithSubscription("topic.1", "subscription.2");
// await ConsumerWithSubscription.RunConsumerWithSubscription("topic.1", "subscription.3");
// await ConsumerWithSubscription.RunConsumerWithSubscription("topic.1", "subscription.4");


// Working with subscription.4
// Console.WriteLine("Publishing Message with Sql Rule");
// await PublisherSQLFilter.PublishSQLFilter("topic.1", "Message with Sql Rule");
// Thread.Sleep(1000);

// Console.WriteLine("\nConsuming Message from topic.1 and susbscription.4\nPress any key to continue");
// await ConsumerSQLFilter.ConsumSQLFilter("topic.1", "subscription.4");
// Console.WriteLine("\n\nEnd Sql Filter Process ...");


// Working with subscription.1
// Console.WriteLine("Publishing Message with Correlation Rule");
// await PublishCorrelation.PublishingWithCorrelation("topic.1", "Message with Correlation Rule");
// Thread.Sleep(500);

// Console.WriteLine("\nConsuming Message Correlated from topic.1 and susbscription.1\nPress any key to continue");
// await ConsumerCorrelation.ConsumerWithCorrection("topic.1", "subscription.1");

// Console.WriteLine("\n\nReading topic.1 and subscription.3 that subscription.3 have not correlation ...\n");
// await ConsumerWithSubscription.RunConsumerWithSubscription("topic.1", "subscription.3");


// // Working with subscription.2
// Console.WriteLine("Publishing Message Using Property Rule");
// await PublishProperties.PublishingUsingProperties("topic.1", "Message using property");
// Thread.Sleep(500);

// // Console.WriteLine("\n\nReading topic.1 and subscription.3 that subscription.3 have not rules ...\n");
// await ConsumerWithSubscription.RunConsumerWithSubscription("topic.1", "subscription.3");

// Console.WriteLine("\n\nReading topic.1 and subscription.2\n");
// await ConsumerProperties.ConsumWithProperties("topic.1", "subscription.2");


// const string serviceBusConnectionString ="Endpoint=sb://localhost:5672;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;";
// const string queueName = "queue.1";

// const int maxNumberOfMessages = 3;

// // The sender or publisher
// ServiceBusClient client = new (serviceBusConnectionString);
// ServiceBusSender sender = client.CreateSender(queueName);

// using ServiceBusMessageBatch batch = await sender.CreateMessageBatchAsync();
// for(int i = 1; i <= maxNumberOfMessages; i ++)
// {
//   if(!batch.TryAddMessage(new ServiceBusMessage($"Greetings Adonis - {i}")))
//   {
//     Console.WriteLine($"Message {i} was not added to the batch");
//   }
// }
// try
// {
//   await sender.SendMessagesAsync(batch);
//   Console.WriteLine("Message Sent");
// }
// catch (Exception ex)
// {
//   Console.WriteLine($"Exception {ex.Message}");
// }
// finally 
// {
//   await sender.DisposeAsync();
//   await client.DisposeAsync();
// }


// // Consumer
// client = new (serviceBusConnectionString);
// ServiceBusProcessor processor = client.CreateProcessor(queueName);

// try 
// {
//   processor.ProcessMessageAsync += MessageHandler;
//   processor.ProcessErrorAsync += ErrorHandler;
  
//   await processor.StartProcessingAsync();
//   Console.WriteLine("Press any key to end the processing");
//   Console.Read();

//   Console.WriteLine("\nStopping the receiver ...");
//   await processor.StopProcessingAsync();
//   Console.WriteLine("Stopped receiving messages");
// }
// catch(Exception ex)
// {
//   Console.WriteLine($"Exception: {ex.Message}");
// }
// finally
// {
//   await processor.DisposeAsync();
//   await client.DisposeAsync();
// }


// async Task MessageHandler(ProcessMessageEventArgs args)
// {
//   var body = args.Message.Body.ToString();
//   Console.WriteLine(body);
//   await args.CompleteMessageAsync(args.Message);
// }

// Task ErrorHandler(ProcessErrorEventArgs args)
// {
//   Console.WriteLine(args.Exception.ToString());
//   return Task.CompletedTask;
// }