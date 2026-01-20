using Dapper;
using Microsoft.AspNetCore.Mvc;
using WebApplicationAPI1.Data.DbContexts;
using WebApplicationAPI1.Entities.Categories;

namespace WebApplicationAPI1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IDapperConnection dapperConnection;

        public CategoriesController(IDapperConnection dapperConnection)
        {
            this.dapperConnection = dapperConnection;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetAllCategories()
        {
            using var connection = dapperConnection.CreateConnection();
            var sql = "SELECT Id, Name, Description FROM TLCategory";

            var categories = await connection.QueryAsync<Category>(sql);
            return Ok(categories);
        }
        [HttpGet("{id}/Id")]
        public async Task<ActionResult<Category>> GetCategoryById(int id)
        {
            using var connection = dapperConnection.CreateConnection();
            var sql = "SELECT Id, Name, Description FROM TLCategory WHERE Id = @Id";
            var category = await connection.QuerySingleOrDefaultAsync<Category>(sql, new { Id = id });
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
        [HttpPost]
        public async Task<ActionResult> CreateCategory([FromBody] Category category)
        {
            using var connection = dapperConnection.CreateConnection();
            // validate model
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var sql = "INSERT INTO TLCategory (Name, Description) VALUES (@Name, @Description); SELECT CAST(SCOPE_IDENTITY() as int);";
            var parameters = new { Name = category.Name, Description = category.Description };
            var newCategoryId = await connection.QuerySingleAsync<int>(sql, parameters);
            category.Id = newCategoryId;
            return CreatedAtAction(nameof(GetAllCategories), new { id = newCategoryId }, category);
        }
        [HttpPut]
        public async Task<ActionResult<Category>> UpdateCategory([FromBody] Category category)
        {
            using var connection = dapperConnection.CreateConnection();
            var categoryExists = await GetCategoryById(category.Id);
            if (categoryExists == null)
            {
                return NotFound();
            }
            var sql = "UPDATE TLCategory SET Name = @Name, Description = @Description WHERE Id = @Id";
            var parameters = new { Name = category.Name, Description = category.Description, Id = category.Id };
            var rowsAffected = await connection.ExecuteAsync(sql, parameters);
            // get rows
            var categoryUpdated = await connection.QuerySingleOrDefaultAsync<Category>("SELECT Id, Name, Description FROM TLCategory WHERE Id = @Id", new { Id = category.Id });

            if (rowsAffected == 0)
            {
                return NotFound();
            }
            return Ok(categoryUpdated);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<string>> DeleteCategory(int id)
        {
            using var connection = dapperConnection.CreateConnection();
            var categoryExists = await GetCategoryById(id);
            if (categoryExists == null)
            {
                return NotFound();
            }
            var sql = "DELETE FROM TLCategory WHERE Id = @Id";
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            if (rowsAffected == 0)
            {
                return NotFound();
            }
            return Ok("Category delete succeed!");
        }
    }
}
