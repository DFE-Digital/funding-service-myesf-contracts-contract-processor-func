using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SharePoint.Client;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Pds.Contracts.ContractEventProcessor.Services.Configurations;
using Pds.Contracts.ContractEventProcessor.Services.Interfaces;
using Pds.Contracts.ContractEventProcessor.Services.SharePointClient;
using Pds.Core.Utils.Interfaces;
using System;

namespace Pds.Contracts.ContractEventProcessor.Services.Tests.Unit
{
    [TestClass, TestCategory("Unit")]
    public class SPClientContextFactoryTests
    {
        private readonly IDateTimeProvider _mockDateTimeProvider
          = Mock.Of<IDateTimeProvider>(MockBehavior.Strict);

        private readonly ISPAuthenticationTokenService _mockSPAuthenticationTokenService
          = Mock.Of<ISPAuthenticationTokenService>(MockBehavior.Strict);

        private readonly ILogger<SPClientContextFactory> _mockLogger
           = Mock.Of<ILogger<SPClientContextFactory>>(MockBehavior.Strict);

        private readonly IOptions<SPClientServiceConfiguration> _mockSPClientServiceConfiguration
            = Mock.Of<IOptions<SPClientServiceConfiguration>>(MockBehavior.Strict);

        [TestMethod]
        public void GetSPClientContext_ExpectedResult()
        {
            //Arrange
            SetMockSetup_GetSPClientContext();
            var spClientContextFactory = new SPClientContextFactory(_mockDateTimeProvider, _mockSPAuthenticationTokenService, _mockLogger, _mockSPClientServiceConfiguration);

            //Act
            var result = spClientContextFactory.GetSPClientContext();

            //Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<ClientContext>();
            Mock.Get(_mockSPAuthenticationTokenService)
                .Verify(x => x.AcquireSPTokenAsync(), Times.Never);
            Mock.Get(_mockSPClientServiceConfiguration).VerifyAll();
            Mock.Get(_mockLogger).VerifyAll();
        }

        private void SetMockSetup_GetSPClientContext()
        {
            var spClientServiceConfiguration = GetSPClientServiceConfiguration();
            var token = GetAccessToken();
            Mock.Get(_mockSPClientServiceConfiguration)
               .Setup(x => x.Value)
               .Returns(spClientServiceConfiguration)
               .Verifiable();

            Mock.Get(_mockSPAuthenticationTokenService)
              .Setup(x => x.AcquireSPTokenAsync())
              .ReturnsAsync(token)
              .Verifiable();

            SetMockSetup_Logger(LogLevel.Information);
        }

        private void SetMockSetup_Logger(LogLevel logLevel)
        {
            Mock.Get(_mockLogger)
            .Setup(logger => logger.Log(
            It.Is<LogLevel>(l => l == logLevel),
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception>(),
            (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()));
        }

        private SPClientServiceConfiguration GetSPClientServiceConfiguration()
        {
            return new SPClientServiceConfiguration()
            {
                ApiBaseAddress = "https://testgovuk.sharepoint.com",
                AppUri = "00000034563456345600000000000/testgovuk.sharepoint.com",
                Authority = "https://accounts.accesscontrol.windows.net/",
                ClientId = "fasdfasdfasdfasdfasdf",
                ClientSecret = "asdfasdfasdfasdfasdf",
                PublicationFolderSuffix = "Outputfolder",
                RelativeSiteURL = "/sites/pdstest",
                Resource = "0000003456345600000000000",
                TenantId = "3423wertwet234542345"
            };
        }

        private string GetAccessToken()
        {
            return $"eyJhbGciOiJQUzM4NCIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiYWRtaW4iOnRydWUsImlhdCI6MTc5NzQ0MTY2NX0.INHSTco_LQGpMupr3a_8wtulN5bQfsN0iIi7HyG2yozelSOKYKfdie1pPVXTYIaYBjTxUyfaVL7qOinSSJPDTNwlPugi0q5wii-eipmYLQUFNM88aRPMWJsKpcEbiP1KbDgl6hURglMExJIEd1cb7ggej53UeUI2GAU69Eh3500kpPIDrT9HIQ4IK3XVWqhCe_JLPI6f0Voxmj1QP2QsNY_6V4A6heHa1utOsVEyoAk7mzKWoiKTiTr3w_ob8M7nJB_dMoUANkG61xC5qMCIq7be7jChmWMd0EBiwbbhcmZRbnYJxPnoGA-xkh2rcSLNNxYQVyl9L1Oi0dbw6bdQTg";
        }
    }
}
