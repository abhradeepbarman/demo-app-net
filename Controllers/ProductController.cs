using CsvHelper;
using DemoApp.Db;
using DemoApp.Dto;
using DemoApp.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SharpCompress.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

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
