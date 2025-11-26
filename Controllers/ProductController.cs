using CsvHelper;
using DemoApp.Db;
using DemoApp.Dto;
using DemoApp.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Globalization;

namespace DemoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly DbContext _dbContext;
        public ProductController(DbContext context)
        {
            _dbContext = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var filter = Builders<Product>.Filter.Empty;
                var products = await _dbContext.Products.Find(filter).ToListAsync();
                return Ok(products);
            } catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            try
            {
                var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
                var product = await _dbContext.Products.Aggregate()
                    .Match(filter)
                    .Lookup("Users", "user._id", "_id", "user") 
                    .AppendStage<BsonDocument>(
                      new BsonDocument("$addFields",
                        new BsonDocument("user", 
                            new BsonDocument("$first", "$user")
                        )
                      )
                    )
                    .ToListAsync();

                var productRes = product.Select(p => new ProductResponseModel
                {
                    ProductCode = p.TryGetValue("product_code", out var code) ? code.AsString : "",
                    ProductName = p.TryGetValue("product_name", out var name) ? name.AsString : "Unknown",
                    Price = p.TryGetValue("price", out var price) ? price.ToDouble() : 0.0,
                    UserName = p.TryGetValue("user", out var user) && user.AsBsonDocument.TryGetValue("name", out var uName)
                            ? uName.AsString : "",
                    UserEmail = p.TryGetValue("user", out user) && user.AsBsonDocument.TryGetValue("email", out var uEmail)
                            ? uEmail.AsString : "",
                    UserAddress = p.TryGetValue("user", out user) && user.AsBsonDocument.TryGetValue("address", out var uAddr)
                            ? uAddr.AsString : ""
                });


                return Ok(productRes);
            } catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ProductRequestModel model)
        {
            try
            {
                if (!ObjectId.TryParse(model.UserId, out _))
                {
                    throw new Exception("Invalid user id");
                }

                var userDetails = await _dbContext.Users.Find(u => u.Id == model.UserId).FirstOrDefaultAsync();

                if (userDetails == null)
                {
                    throw new Exception("User not found");
                }


                var product = new Product
                {
                    ProductName = model.ProductName,
                    ProductCode = model.ProductCode,
                    Price = model.Price,
                    User = new IdNameModel
                    {
                        Id = ObjectId.Parse(userDetails.Id),
                        Name = userDetails.Name
                    }
                };

                await _dbContext.Products.InsertOneAsync(product);
                return Ok(product);
            }
            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Bulk")]
        public async Task<IActionResult> BulkPost()
        {
            try
            {
                using (var reader = new StreamReader(@"C:\MyThing\web-dev\DemoApp\Files\products.csv"))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    var records = csv.GetRecords<ProductsCSV>().ToList();
                    var products = records.Select((r) => new Product
                    {
                        ProductName = r.ProductName,
                        ProductCode = r.ProductCode,
                        Price = double.Parse(r.Price)
                    }).ToList();

                    await _dbContext.Products.InsertManyAsync(products);
                    return Ok(products);
                }
            }
            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] ProductRequestModel model)
        {
            try
            {
                var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
                var update = Builders<Product>.Update
                    .Set(p => p.ProductName, model.ProductName)
                    .Set(p => p.ProductCode, model.ProductCode)
                    .Set(p => p.Price, model.Price);
                
                var res = await _dbContext.Products.FindOneAndUpdateAsync(
                    filter, update, new FindOneAndUpdateOptions<Product>
                    {
                        ReturnDocument = ReturnDocument.After
                    });

                if (res == null)
                    return NotFound("Product not found");

                return Ok(res);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("Bulk")]
        public async Task<IActionResult> BulkPut()
        {
            try
            {
                var filter = Builders<Product>.Filter.Gte(p => p.Price, 30);
                var update = Builders<Product>.Update.Set(p => p.Price, 30);

                var res = await _dbContext.Products.UpdateManyAsync(filter, update);
                return Ok(res);
            } catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
                var res = await _dbContext.Products.FindOneAndDeleteAsync(filter);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        
        [HttpDelete("Bulk")]
        public async Task<IActionResult> BulkDelete()
        {
            try
            {
                var filter = Builders<Product>.Filter.Eq(p => p.Price, 30);
                var res = await _dbContext.Products.DeleteManyAsync(filter);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
