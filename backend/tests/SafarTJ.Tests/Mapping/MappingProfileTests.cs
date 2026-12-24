using AutoMapper;
using SafarTJ.Application.Mapping;

namespace SafarTJ.Tests.Mapping;

public class MappingProfileTests
{
    // Catches a DTO that AutoMapper cannot construct before it turns into a 500 in an endpoint.
    [Fact]
    public void MappingProfile_Configuration_IsValid()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());

        configuration.AssertConfigurationIsValid();
    }
}
