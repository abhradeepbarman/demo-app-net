using DemoApp.Db;
using DemoApp.Dto;
using DemoApp.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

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
                var product = await _dbContext.Products.Find(filter).FirstOrDefaultAsync();
                return Ok(product);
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
                var product = new Product
                {
                    ProductName = model.ProductName,
                    ProductCode = model.ProductCode,
                    Price = model.Price
                };

                await _dbContext.Products.InsertOneAsync(product);
                return Ok(product);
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
    }
}
