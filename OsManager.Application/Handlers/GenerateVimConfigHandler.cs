using MediatR;
using Microsoft.Extensions.Logging;
using OsManager.Application.Commands;
using OsManager.Domain.Interfaces;
using OsManager.Domain.ValueObjects;

namespace OsManager.Application.Handlers;

public class GenerateVimConfigHandler : IRequestHandler<GenerateVimConfigCommand, ConfigurationStatus>
{
    private readonly IConfigurationService _configurationService;
    private readonly ILogger<GenerateVimConfigHandler> _logger;

    public GenerateVimConfigHandler(IConfigurationService configurationService, ILogger<GenerateVimConfigHandler> logger)
    {
        _configurationService = configurationService;
        _logger = logger;
    }

    public async Task<ConfigurationStatus> Handle(GenerateVimConfigCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Generating vim configuration file");
        
        try
        {
            var result = await _configurationService.GenerateVimConfigurationAsync(request.CustomPath, cancellationToken);
            
            _logger.LogInformation("Vim configuration generation completed with result: {Result}", result.Result);
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while generating vim configuration");
            return new ConfigurationStatus(Domain.Enums.ConfigurationResult.UnknownError, ex.Message);
        }
    }
}