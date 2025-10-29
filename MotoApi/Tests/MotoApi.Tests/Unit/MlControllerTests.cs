using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using MotoApi.Controllers;
using Xunit;

namespace MotoApi.Tests.Unit
{
    public class MlControllerTests
    {
        [Fact]
        public void Predict_Should_Return_Higher_Score_For_Higher_Risk()
        {
            var controller = new MlController();

            var low = controller.Predict(new MlController.ManutencaoInput
            {
                Quilometragem = 10000,
                AnosUso = 1
            }).Result as OkObjectResult;

            var high = controller.Predict(new MlController.ManutencaoInput
            {
                Quilometragem = 80000,
                AnosUso = 7
            }).Result as OkObjectResult;

            low.Should().NotBeNull();
            high.Should().NotBeNull();

            var lowScore = (low!.Value as MlController.ManutencaoOutput)!.Score;
            var highScore = (high!.Value as MlController.ManutencaoOutput)!.Score;

            highScore.Should().BeGreaterThan(lowScore);
        }
    }
}


