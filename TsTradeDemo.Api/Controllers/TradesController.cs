using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using TsTradeDemo.Api.Models;

namespace TsTradeDemo.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TradesController : ControllerBase
    {


        private readonly IConfiguration _configuration;

        public TradesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetTrades()
        {
            var connectionString =
       _configuration.GetConnectionString("DefaultConnection");

            using var connection = new SqlConnection(connectionString);

            var sql = "SELECT * FROM Trades";

            var trades = connection.Query<Trade>(sql).ToList();


            return Ok(trades);

        }

        [HttpGet("{id}")]

        public IActionResult GetTrade(int id) 
        {
            var connectionString =
         _configuration.GetConnectionString("DefaultConnection");

            using var connection = new SqlConnection(connectionString);

            var sql = "SELECT * FROM Trades WHERE Id = @Id";

            var trade = connection.QueryFirstOrDefault<Trade>(
                sql,
                new { Id = id }
            );
            if(trade == null)
            {
                return NotFound();
            }
            return Ok(trade);

        }

        [HttpPost]
        public IActionResult CreateTrade(Trade trade)
        {
            var connectionString =
       _configuration.GetConnectionString("DefaultConnection");

            using var connection = new SqlConnection(connectionString);

          
            var sql = @"
    INSERT INTO Trades
    (
        StockCode,
        StockName,
        TradeType,
        Quantity,
        Price,
        TradeDate
    )
OUTPUT INSERTED.Id
    VALUES
    (
        @StockCode,
        @StockName,
        @TradeType,
        @Quantity,
        @Price,
        @TradeDate
    )";

            var newId = connection.QuerySingle<int>(sql, trade);

            trade.Id = newId;

            return Ok(trade);
        }


        [HttpPut("{id}")]
        public IActionResult UpdateTrade(int id, Trade trade)
        {

            var connectionString =
       _configuration.GetConnectionString("DefaultConnection");

            using var connection = new SqlConnection(connectionString);

            var sql = @"
    UPDATE Trades
    SET
        StockCode = @StockCode,
        StockName = @StockName,
        TradeType = @TradeType,
        Quantity = @Quantity,
        Price = @Price,
        TradeDate = @TradeDate
    WHERE Id = @Id";

            trade.Id = id;

            var rows = connection.Execute(sql, trade);

            if(rows == 0)
            {
                return NotFound();
            }
            return Ok(trade);
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteTrade(int id)
        {
            var connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            using var connection = new SqlConnection(connectionString);

            var sql = @"DELETE FROM Trades WHERE Id = @Id";

            var rows = connection.Execute(sql, new { Id = id });

            if (rows == 0)
            {
                return NotFound();
            }

            return Ok(id);
        }
    }
}
