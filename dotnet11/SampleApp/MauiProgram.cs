using Microsoft.Extensions.Logging;

namespace SampleApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				fonts.AddFont("fa-solid-900.otf", "FontAwesome7Free-Solid");
				fonts.AddFont("fa-regular-400.otf", "FontAwesome7Free-Regular");
				fonts.AddFont("fa-brands-400.otf", "FontAwesome7Brands-Regular");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
