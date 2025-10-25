using System;
using Microsoft.Extensions.Configuration;

namespace AutomationTestStore.UI.Utilities
{
	public static class Config
	{
		private static IConfiguration configuration;

		static Config()
		{
			configuration = new ConfigurationBuilder()
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
				.Build();
		}

		public static string BaseUrl => configuration["BaseUrl"];
		public static string Browser => configuration["Browser"];

		public static bool Headless => bool.TryParse(configuration["Headless"], out var result) && result;

        public static string ValidUsername => configuration["ValidUser:Username"];
        public static string ValidPassword => configuration["ValidUser:Password"];

        public static string InvalidUsername => configuration["InvalidUser:username"];
        public static string InvalidPassword => configuration["InvalidUser:password"];
    }
}