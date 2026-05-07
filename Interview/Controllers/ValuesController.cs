using Interview.Models;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Interview.Controllers
{
    [Route("api/fruits")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        // GET: api/<ValuesController>
        private readonly IConfiguration _config;

        public ValuesController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet]
        public IActionResult GetFruits()
        {
            var fruits = new List<object>();

            using var conn = new OracleConnection(
                _config.GetConnectionString("OracleDB")
            );

            conn.Open();

            string str = "select * from fruits";

            var command = conn.CreateCommand();
            command.CommandText = str;
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id= reader.GetInt16(0);
                string name = reader.GetString(1);
                int qty = reader.GetInt16(2);
                string type = reader.GetString(2);
                decimal price = reader.GetDecimal(3);

                Fruits fruit = new Fruits{
                    Fruit_Name = name,
                    F_id = id,
                    Fruit_Type = type,
                    Price = price,
                    Quantity = qty
                };

                fruits.Add(fruit);
            }

            return Ok(fruits);
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ValuesController>
        [HttpPost]
        public IActionResult AddFruit([FromBody] Fruits fruit)
        {
            using var conn = new OracleConnection(
                _config.GetConnectionString("OracleDB")
            );

            conn.Open();

            var str = "insert into fruits (fruit_name, quantity, price, fruit_type) values(:name, :qty, :price, :type)";
            using var command = conn.CreateCommand();
            command.CommandText = str;
            command.Parameters.Add("name", fruit.Fruit_Name);
            command.Parameters.Add("qty", fruit.Quantity);
            command.Parameters.Add("price", fruit.Price);
            command.Parameters.Add("type", fruit.Fruit_Type);


            command.ExecuteNonQuery();

            return Ok("Fruit Added");
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Fruits fruit)
        {
            using var conn = new OracleConnection(
               _config.GetConnectionString("OracleDB")
            );

            conn.Open();

            var str = "update fruits set fruit_name=:name, quantity=:quantity, price=:price, Fruit_Type=:type";
            using var command = conn.CreateCommand();
            command.CommandText = str;
            command.Parameters.Add("f_id", DateTime.Now);
            command.Parameters.Add("name", fruit.Fruit_Name);
            command.Parameters.Add("qty", fruit.Quantity);
            command.Parameters.Add("price", fruit.Price);
            command.Parameters.Add("type", fruit.Fruit_Type);

            command.ExecuteNonQuery();

            return Ok("Fruit updated");

        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
