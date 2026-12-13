using AutoMapper;

namespace Tests.TestData
{
    /// <summary>The application's real AutoMapper profile, so tests check the actual mappings.</summary>
    public static class TestMapper
    {
        public static IMapper Create() =>
            new MapperConfiguration(cfg => cfg.AddProfile<Service.Mapping>()).CreateMapper();
    }
}
