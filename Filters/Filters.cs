namespace ServiceBus.Emulator.Filters
{
	public class Filters
	{
		public static async Task ProgramminFilters()
		{
			var connection = "Endpoint=sb://localhost:5672;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;";
			var client = new ServiceBusClient(connection);
			var administrationClient = new ServiceBusAdministrationClient(connection);

			// Sql Filter
			var options = new CreateSubscriptionOptions("topic.1", "subscription.1");
			var sqlRule = new SqlRuleFilter("name='Adonis'");
			var rule = new CreateRuleOptions("sql-filter-1", sqlRule);
			await administrationClient.CreateSubscriptionAsync(options, rule);

			// Send Message
			var sender = client.CreateSender("topic.1");
			var obj1 = new { name = "Adonis", age = 25 };

			var messages = new ServiceBusMessage()
			{
				ApplicationProperties = { { "name", obj1.name }, { "age", obj1.age } }
			};
			await sender.SendMessageAsync(messages);

			messages = new ServiceBusMessage()
			{
				ApplicationProperties = { { "name", "Dionisio" }, { "age", "45" } }
			};
			await sender.SendMessageAsync(messages);			
		}
	}
}