using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;

namespace MotoApi.Controllers
{
    /// <summary>
    /// Endpoints de previsão de risco de manutenção utilizando um modelo simples de ML.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/ml")] 
    public class MlController : ControllerBase
    {
        /// <summary>
        /// Dados de entrada para a predição de risco de manutenção.
        /// </summary>
        public class ManutencaoInput
        {
            /// <summary>
            /// Quilometragem atual da moto.
            /// </summary>
            public float Quilometragem { get; set; }
            /// <summary>
            /// Anos de uso da moto.
            /// </summary>
            public float AnosUso { get; set; }
        }

        /// <summary>
        /// Resultado da predição de risco de manutenção.
        /// </summary>
        public class ManutencaoOutput
        {
            /// <summary>
            /// Score de risco previsto (quanto maior, maior o risco de manutenção).
            /// </summary>
            public float Score { get; set; }
        }

        /// <summary>
        /// Prediz o score de risco de manutenção com base na quilometragem e anos de uso.
        /// </summary>
        /// <param name="input">Objeto contendo quilometragem e anos de uso.</param>
        /// <returns>Objeto com o score de risco previsto.</returns>
        [HttpPost("predict")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<ManutencaoOutput> Predict([FromBody] ManutencaoInput input)
        {
            var ml = new MLContext(seed: 1);

            var samples = new List<ManutencaoInput>
            {
                new ManutencaoInput { Quilometragem = 10000, AnosUso = 1 },
                new ManutencaoInput { Quilometragem = 20000, AnosUso = 2 },
                new ManutencaoInput { Quilometragem = 40000, AnosUso = 3 },
                new ManutencaoInput { Quilometragem = 60000, AnosUso = 5 },
                new ManutencaoInput { Quilometragem = 80000, AnosUso = 7 },
            };

            
            var labeled = samples.Select(s => new ModelRow
            {
                Quilometragem = s.Quilometragem,
                AnosUso = s.AnosUso,
                Risco = (s.Quilometragem / 10000f) + (s.AnosUso * 0.7f)
            }).ToList();

            var data = ml.Data.LoadFromEnumerable(labeled);

            var pipeline = ml.Transforms.Concatenate("Features", nameof(ModelRow.Quilometragem), nameof(ModelRow.AnosUso))
                .Append(ml.Regression.Trainers.Sdca(labelColumnName: nameof(ModelRow.Risco), featureColumnName: "Features"));

            var model = pipeline.Fit(data);

            var predEngine = ml.Model.CreatePredictionEngine<ModelRow, Prediction>(model);
            var prediction = predEngine.Predict(new ModelRow
            {
                Quilometragem = input.Quilometragem,
                AnosUso = input.AnosUso,
                Risco = 0
            });

            return Ok(new ManutencaoOutput { Score = prediction.Score });
        }

        private class ModelRow
        {
            public float Quilometragem { get; set; }
            public float AnosUso { get; set; }
            public float Risco { get; set; }
        }

        private class Prediction
        {
            public float Score { get; set; }
        }
    }
}


