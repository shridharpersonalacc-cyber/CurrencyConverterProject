using CurrencyConverterApi.Model;
using CurrencyConverterApi.Service;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverterApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ConvertController : ControllerBase
    {
        private readonly IExchangeRateService _exchangeRateService;
        private readonly ILogger<ConvertController> _logger;

        public ConvertController(IExchangeRateService exchangeRateService, ILogger<ConvertController> logger)
        {
            _exchangeRateService = exchangeRateService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Convert(
            string sourceCurrency,
            string targetCurrency,
            decimal amount)
        {
            if (amount <= 0)
                return BadRequest(new { error = "Amount must be greater than zero" });

            try
            {
                var rate = _exchangeRateService.GetExchangeRate(
                    sourceCurrency,
                    targetCurrency);

                var convertedAmount = amount * rate;

                _logger.LogInformation(
                    "Converted {Amount} {Source} to {Target}",
                    amount, sourceCurrency, targetCurrency);

                return Ok(new ConversionResponse
                {
                    ExchangeRate = rate,
                    ConvertedAmount = convertedAmount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Conversion failed");
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
